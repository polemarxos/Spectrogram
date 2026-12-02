Option Strict On
Option Explicit On

Imports System.Diagnostics
Imports System.IO
Imports System.Net.Http
Imports System.Reflection
Imports System.Security.Cryptography
Imports System.Text
Imports System.Text.Json
Imports System.Threading
Imports System.Threading.Tasks

''' <summary>Information about a newer release found on GitHub.</summary>
Public Class UpdateInfo
    Public Property Version As Version
    Public Property Tag As String = ""
    Public Property AssetUrl As String = ""
    Public Property ChecksumUrl As String = ""
    Public Property SizeBytes As Long
    Public Property PageUrl As String = ""
    Public Property Notes As String = ""
End Class

''' <summary>Tiny settings file kept in %APPDATA%\Spectrogram\settings.ini (key=value lines).</summary>
Public Module AppSettings

    Private Function FilePath() As String
        Dim dir As String = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Spectrogram")
        Return Path.Combine(dir, "settings.ini")
    End Function

    Public Function GetBool(key As String, defaultValue As Boolean) As Boolean
        Try
            If File.Exists(FilePath()) Then
                For Each line As String In File.ReadAllLines(FilePath())
                    Dim p As Integer = line.IndexOf("="c)
                    If p > 0 AndAlso line.Substring(0, p).Trim().Equals(key, StringComparison.OrdinalIgnoreCase) Then
                        Return line.Substring(p + 1).Trim() = "1"
                    End If
                Next
            End If
        Catch ex As Exception
            ' unreadable settings: use the default
        End Try
        Return defaultValue
    End Function

    Public Sub SetBool(key As String, value As Boolean)
        Try
            Dim lines As New List(Of String)()
            If File.Exists(FilePath()) Then
                For Each line As String In File.ReadAllLines(FilePath())
                    Dim p As Integer = line.IndexOf("="c)
                    If Not (p > 0 AndAlso line.Substring(0, p).Trim().Equals(key, StringComparison.OrdinalIgnoreCase)) Then
                        lines.Add(line)
                    End If
                Next
            End If
            lines.Add(key & "=" & If(value, "1", "0"))
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath()))
            File.WriteAllLines(FilePath(), lines)
        Catch ex As Exception
            ' settings are best effort
        End Try
    End Sub

End Module

''' <summary>Checks GitHub releases and replaces the running exe with the newest one.</summary>
Public Module Updater

    Public Const Repository As String = "polemarxos/Spectrogram"
    Public Const ReleasesUrl As String = "https://github.com/polemarxos/Spectrogram/releases"
    Private Const AssetName As String = "Spectrogram.exe"

    Private ReadOnly Http As HttpClient = CreateClient()

    Private Function CreateClient() As HttpClient
        Dim c As New HttpClient()
        c.Timeout = TimeSpan.FromMinutes(10)
        c.DefaultRequestHeaders.UserAgent.ParseAdd("Spectrogram-Updater/1.0")
        c.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json")
        Return c
    End Function

    Public Function CurrentVersion() As Version
        Dim v As Version = Assembly.GetExecutingAssembly().GetName().Version
        If v Is Nothing Then Return New Version(0, 0, 0)
        Return New Version(v.Major, v.Minor, Math.Max(0, v.Build))
    End Function

    Public Function ExePath() As String
        Return If(Environment.ProcessPath, "")
    End Function

    ''' <summary>True when the running program is the published Spectrogram.exe in a folder we can write to.</summary>
    Public Function CanSelfUpdate() As Boolean
        Try
            Dim exe As String = ExePath()
            If exe = "" OrElse Not Path.GetFileName(exe).Equals(AssetName, StringComparison.OrdinalIgnoreCase) Then Return False
            Dim probe As String = Path.Combine(Path.GetDirectoryName(exe), ".spectrogram-write-test")
            File.WriteAllText(probe, "x")
            File.Delete(probe)
            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function

    ''' <summary>Deletes the previous exe left behind by the last update.</summary>
    Public Sub CleanupOld()
        Try
            Dim old As String = ExePath() & ".old"
            If File.Exists(old) Then File.Delete(old)
        Catch ex As Exception
            ' still locked: try again next start
        End Try
    End Sub

    ''' <summary>Returns the newest release if it is newer than this program, otherwise Nothing.
    ''' Throws on network errors; a repository with no release gives Nothing.</summary>
    Public Async Function CheckAsync(ct As CancellationToken) As Task(Of UpdateInfo)
        Dim url As String = "https://api.github.com/repos/" & Repository & "/releases/latest"
        Using resp As HttpResponseMessage = Await Http.GetAsync(url, ct)
            If resp.StatusCode = Net.HttpStatusCode.NotFound Then Return Nothing
            resp.EnsureSuccessStatusCode()
            Dim json As String = Await resp.Content.ReadAsStringAsync(ct)

            Using doc As JsonDocument = JsonDocument.Parse(json)
                Dim root As JsonElement = doc.RootElement
                Dim tag As String = root.GetProperty("tag_name").GetString()
                Dim parsed As Version = Nothing
                If Not Version.TryParse(tag.TrimStart("v"c, "V"c), parsed) Then Return Nothing
                Dim latest As New Version(parsed.Major, parsed.Minor, Math.Max(0, parsed.Build))
                If latest <= CurrentVersion() Then Return Nothing

                Dim info As New UpdateInfo With {.Version = latest, .Tag = tag}
                Dim pageEl As JsonElement
                If root.TryGetProperty("html_url", pageEl) Then info.PageUrl = pageEl.GetString()
                Dim bodyEl As JsonElement
                If root.TryGetProperty("body", bodyEl) AndAlso bodyEl.ValueKind = JsonValueKind.String Then
                    info.Notes = bodyEl.GetString().Replace(vbCrLf, vbLf).Replace(vbLf, vbCrLf).Trim()
                End If

                Dim assets As JsonElement
                If root.TryGetProperty("assets", assets) Then
                    For Each a As JsonElement In assets.EnumerateArray()
                        Dim name As String = a.GetProperty("name").GetString()
                        Dim dl As String = a.GetProperty("browser_download_url").GetString()
                        If name.Equals(AssetName, StringComparison.OrdinalIgnoreCase) Then
                            info.AssetUrl = dl
                            info.SizeBytes = a.GetProperty("size").GetInt64()
                        ElseIf name.Equals(AssetName & ".sha256", StringComparison.OrdinalIgnoreCase) Then
                            info.ChecksumUrl = dl
                        End If
                    Next
                End If
                If info.AssetUrl = "" Then Return Nothing   ' release without the exe attached
                Return info
            End Using
        End Using
    End Function

    ''' <summary>Downloads the new exe, checks it and swaps it in. The running program keeps working;
    ''' the new version starts the next time the program is opened.</summary>
    Public Async Function InstallAsync(info As UpdateInfo, progress As IProgress(Of Integer), ct As CancellationToken) As Task
        If Not CanSelfUpdate() Then Throw New InvalidOperationException("This copy cannot update itself (the folder is read-only or it is not Spectrogram.exe).")

        Dim exe As String = ExePath()
        Dim tmp As String = exe & ".download"
        Dim old As String = exe & ".old"

        Try
            Using resp As HttpResponseMessage = Await Http.GetAsync(info.AssetUrl, HttpCompletionOption.ResponseHeadersRead, ct)
                resp.EnsureSuccessStatusCode()
                Dim total As Long = If(resp.Content.Headers.ContentLength, info.SizeBytes)
                Using src As Stream = Await resp.Content.ReadAsStreamAsync(ct)
                    Using dst As New FileStream(tmp, FileMode.Create, FileAccess.Write, FileShare.None)
                        Dim buf(81919) As Byte
                        Dim done As Long = 0
                        Do
                            Dim n As Integer = Await src.ReadAsync(buf, 0, buf.Length, ct)
                            If n <= 0 Then Exit Do
                            Await dst.WriteAsync(buf, 0, n, ct)
                            done += n
                            If total > 0 Then progress?.Report(CInt(done * 100L \ total))
                        Loop
                    End Using
                End Using
            End Using

            ' Sanity checks: Windows executable header and (when published) the SHA-256 checksum.
            Using fs As New FileStream(tmp, FileMode.Open, FileAccess.Read)
                If fs.Length < 1024 * 1024 OrElse fs.ReadByte() <> AscW("M"c) OrElse fs.ReadByte() <> AscW("Z"c) Then
                    Throw New InvalidDataException("The downloaded file is not a valid program.")
                End If
            End Using
            If info.ChecksumUrl <> "" Then
                Dim text As String = Await Http.GetStringAsync(info.ChecksumUrl, ct)
                Dim expected As String = text.Trim().Split(New Char() {" "c, ControlChars.Tab, ControlChars.Cr, ControlChars.Lf}, StringSplitOptions.RemoveEmptyEntries)(0)
                Dim actual As String
                Using fs As New FileStream(tmp, FileMode.Open, FileAccess.Read)
                    actual = Convert.ToHexString(SHA256.HashData(fs))
                End Using
                If Not actual.Equals(expected, StringComparison.OrdinalIgnoreCase) Then
                    Throw New InvalidDataException("The downloaded update failed its checksum test and was discarded.")
                End If
            End If

            ' A running exe can be renamed on Windows, so: current -> .old, new -> current.
            If File.Exists(old) Then File.Delete(old)
            File.Move(exe, old)
            Try
                File.Move(tmp, exe)
            Catch
                File.Move(old, exe)   ' put the working version back
                Throw
            End Try
            progress?.Report(100)
        Finally
            Try
                If File.Exists(tmp) Then File.Delete(tmp)
            Catch ex As Exception
                ' ignore
            End Try
        End Try
    End Function

    ''' <summary>Starts the (updated) exe again. The caller then closes the current window.</summary>
    Public Sub StartNewInstance()
        Process.Start(New ProcessStartInfo(ExePath()) With {.UseShellExecute = True})
    End Sub

End Module
