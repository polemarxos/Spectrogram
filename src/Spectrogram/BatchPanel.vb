Option Strict On
Option Explicit On

Imports System.Collections.Generic
Imports System.Drawing
Imports System.Drawing.Imaging
Imports System.IO
Imports System.Linq
Imports System.Threading
Imports System.Threading.Tasks
Imports System.Windows.Forms

''' <summary>Converts every image (to WAV) or every audio file (to a spectrogram PNG) in a folder.</summary>
Public Class BatchPanel

    Private _imgOpts As Func(Of ImageToSoundOptions)
    Private _sndOpts As Func(Of SoundToImageOptions)
    Private _cts As CancellationTokenSource

    ''' <summary>Gives the panel access to the settings of the other tabs. Called once by the main window.</summary>
    Public Sub Init(imageOptions As Func(Of ImageToSoundOptions), soundOptions As Func(Of SoundToImageOptions))
        _imgOpts = imageOptions
        _sndOpts = soundOptions
    End Sub

    ''' <summary>Fills the input folder box (used by drag and drop of a folder).</summary>
    Public Sub SetInputFolder(folder As String)
        txtBatchIn.Text = folder
        If txtBatchOut.Text = "" Then txtBatchOut.Text = Path.Combine(folder, "converted")
    End Sub

    Private Sub BrowseInto(box As TextBox, title As String)
        Using dlg As New FolderBrowserDialog()
            dlg.Description = title
            If box.Text <> "" AndAlso Directory.Exists(box.Text) Then dlg.SelectedPath = box.Text
            If dlg.ShowDialog(Me) = DialogResult.OK Then box.Text = dlg.SelectedPath
        End Using
    End Sub

    Private Sub btnBatchIn_Click(sender As Object, e As EventArgs) Handles btnBatchIn.Click
        BrowseInto(txtBatchIn, "Choose the folder with the files to convert")
        If txtBatchIn.Text <> "" AndAlso txtBatchOut.Text = "" Then
            txtBatchOut.Text = Path.Combine(txtBatchIn.Text, "converted")
        End If
    End Sub

    Private Sub btnBatchOut_Click(sender As Object, e As EventArgs) Handles btnBatchOut.Click
        BrowseInto(txtBatchOut, "Choose the folder for the results")
    End Sub

    Private Sub btnBatchCancel_Click(sender As Object, e As EventArgs) Handles btnBatchCancel.Click
        _cts?.Cancel()
    End Sub

    Private Function CopyOf(o As SoundToImageOptions) As SoundToImageOptions
        Return New SoundToImageOptions With {
            .FftSize = o.FftSize, .MinFrequency = o.MinFrequency, .MaxFrequency = o.MaxFrequency,
            .Width = o.Width, .Height = o.Height, .Scale = o.Scale, .Magnitude = o.Magnitude,
            .DynamicRangeDb = o.DynamicRangeDb, .ColorMap = o.ColorMap, .ColorMode = o.ColorMode}
    End Function

    Private Async Sub btnBatchStart_Click(sender As Object, e As EventArgs) Handles btnBatchStart.Click
        Dim inDir As String = txtBatchIn.Text.Trim()
        Dim outDir As String = txtBatchOut.Text.Trim()
        If inDir = "" OrElse Not Directory.Exists(inDir) Then
            MessageBox.Show(Me, "Choose an existing input folder.", "Batch", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        If outDir = "" Then
            MessageBox.Show(Me, "Choose an output folder.", "Batch", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim imageMode As Boolean = rdoBatchImg.Checked
        Dim exts As String() = If(imageMode, ImageLoader.Extensions, AudioLoader.Extensions)
        Dim files As String() = Directory.EnumerateFiles(inDir).
            Where(Function(f) Array.IndexOf(exts, Path.GetExtension(f).ToLowerInvariant()) >= 0).
            OrderBy(Function(f) f, StringComparer.OrdinalIgnoreCase).ToArray()
        If files.Length = 0 Then
            MessageBox.Show(Me, "No " & If(imageMode, "image", "audio") & " files were found in that folder.", "Batch",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        ' Read the settings on the UI thread (they come from controls on other tabs).
        Dim imgOpts As ImageToSoundOptions = Nothing
        Dim sndOpts As SoundToImageOptions = Nothing
        If imageMode Then
            imgOpts = _imgOpts()
            If imgOpts Is Nothing Then Return
        Else
            sndOpts = _sndOpts()
            If sndOpts Is Nothing Then Return
        End If
        Dim axes As Boolean = chkBatchAxes.Checked

        Try
            Directory.CreateDirectory(outDir)
        Catch ex As Exception
            MessageBox.Show(Me, "Could not create the output folder: " & ex.Message, "Batch", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End Try

        lstBatch.Items.Clear()
        prgBatch.Value = 0
        btnBatchStart.Enabled = False
        btnBatchCancel.Enabled = True
        _cts = New CancellationTokenSource()
        Dim token As CancellationToken = _cts.Token
        Dim log As IProgress(Of String) = New Progress(Of String)(
            Sub(msg As String)
                lstBatch.Items.Add(msg)
                lstBatch.TopIndex = Math.Max(0, lstBatch.Items.Count - 1)
            End Sub)
        Dim pct As IProgress(Of Integer) = New Progress(Of Integer)(Sub(v As Integer) prgBatch.Value = Math.Clamp(v, 0, 100))

        Dim ok As Integer = 0
        Dim failed As Integer = 0
        Try
            Dim result As Integer() = Await Task.Run(Function() RunBatch(files, outDir, imageMode, imgOpts, sndOpts, axes, log, pct, token))
            ok = result(0)
            failed = result(1)
            If token.IsCancellationRequested Then
                log.Report("Cancelled.")
            Else
                log.Report(String.Format("Finished: {0} converted, {1} failed.", ok, failed))
            End If
        Catch ex As Exception
            log.Report("Stopped: " & ex.Message)
        Finally
            btnBatchStart.Enabled = True
            btnBatchCancel.Enabled = False
        End Try
    End Sub

    ' Runs on a background thread. Returns {converted, failed}.
    Private Function RunBatch(files As String(), outDir As String, imageMode As Boolean,
                              imgOpts As ImageToSoundOptions, sndOpts As SoundToImageOptions, axes As Boolean,
                              log As IProgress(Of String), pct As IProgress(Of Integer),
                              ct As CancellationToken) As Integer()
        Dim ok As Integer = 0
        Dim failed As Integer = 0
        Dim used As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)

        For i As Integer = 0 To files.Length - 1
            If ct.IsCancellationRequested Then Exit For
            Dim src As String = files(i)
            Dim baseName As String = Path.GetFileNameWithoutExtension(src)
            Dim outName As String = baseName
            Dim n As Integer = 2
            While Not used.Add(outName)
                outName = baseName & "-" & n.ToString()
                n += 1
            End While

            Try
                If imageMode Then
                    Dim target As String = Path.Combine(outDir, outName & ".wav")
                    Using bmp As Bitmap = ImageLoader.LoadBitmap(src)
                        Dim samples As Single() = Sonifier.ImageToSound(bmp, imgOpts, Nothing, ct)
                        Using fs As New FileStream(target, FileMode.Create, FileAccess.Write)
                            WavFile.WriteWav(fs, samples, imgOpts.SampleRate)
                        End Using
                    End Using
                    log.Report("OK   " & Path.GetFileName(src) & "  ->  " & Path.GetFileName(target))
                Else
                    Dim target As String = Path.Combine(outDir, outName & ".png")
                    Dim audio As AudioData = AudioLoader.ReadAudio(src)
                    Dim o As SoundToImageOptions = CopyOf(sndOpts)
                    o.MaxFrequency = Math.Min(o.MaxFrequency, audio.SampleRate / 2.0)
                    If o.MinFrequency >= o.MaxFrequency Then
                        Throw New InvalidOperationException("the lowest frequency is above half this file's sample rate")
                    End If
                    Using bmp As Bitmap = Sonifier.AudioToImage(audio, o, Nothing, ct)
                        If axes Then
                            Using framed As Bitmap = AxisRenderer.Compose(bmp, o, audio.Samples.Length / CDbl(audio.SampleRate))
                                framed.Save(target, ImageFormat.Png)
                            End Using
                        Else
                            bmp.Save(target, ImageFormat.Png)
                        End If
                    End Using
                    log.Report("OK   " & Path.GetFileName(src) & "  ->  " & Path.GetFileName(target))
                End If
                ok += 1
            Catch ex As OperationCanceledException
                Exit For
            Catch ex As Exception
                failed += 1
                log.Report("FAIL " & Path.GetFileName(src) & ": " & ex.Message)
            End Try
            pct.Report((i + 1) * 100 \ files.Length)
        Next
        Return New Integer() {ok, failed}
    End Function

End Class
