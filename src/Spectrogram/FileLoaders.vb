Option Strict On
Option Explicit On

Imports System.Drawing
Imports System.IO
Imports NAudio.Vorbis
Imports NAudio.Wave

''' <summary>Loads many image formats (HEIC/HEIF, AVIF, WebP, PSD ...) into a System.Drawing.Bitmap.</summary>
Public Module ImageLoader

    Public ReadOnly OpenFilter As String =
        "All supported images|*.png;*.jpg;*.jpeg;*.jpe;*.bmp;*.gif;*.tif;*.tiff;*.ico;*.heic;*.heif;*.avif;*.webp;*.psd;*.tga;*.dds;*.pcx;*.ppm;*.pgm" &
        "|HEIC / HEIF|*.heic;*.heif" &
        "|PNG|*.png|JPEG|*.jpg;*.jpeg;*.jpe|WebP / AVIF|*.webp;*.avif" &
        "|All files|*.*"

    Private ReadOnly NativeExtensions As String() = {".png", ".jpg", ".jpeg", ".jpe", ".bmp", ".gif", ".tif", ".tiff", ".ico"}

    ''' <summary>All image file extensions the app can open (lower case, with the dot).</summary>
    Public ReadOnly Extensions As String() = {".png", ".jpg", ".jpeg", ".jpe", ".bmp", ".gif", ".tif", ".tiff", ".ico",
                                              ".heic", ".heif", ".avif", ".webp", ".psd", ".tga", ".dds", ".pcx", ".ppm", ".pgm"}

    Public Function IsImageFile(fileName As String) As Boolean
        Return Array.IndexOf(Extensions, Path.GetExtension(fileName).ToLowerInvariant()) >= 0
    End Function

    Public Function LoadBitmap(file As String) As Bitmap
        Dim ext As String = Path.GetExtension(file).ToLowerInvariant()

        ' Fast path: formats built into Windows GDI+
        If Array.IndexOf(NativeExtensions, ext) >= 0 Then
            Try
                Using img As Image = Image.FromFile(file)
                    Return New Bitmap(img)
                End Using
            Catch ex As Exception
                ' fall through to ImageMagick
            End Try
        End If

        ' Everything else (and GDI+ failures) goes through ImageMagick.
        Using mi As New ImageMagick.MagickImage(file)
            mi.AutoOrient()   ' honour EXIF rotation (phone photos)
            Using ms As New MemoryStream()
                mi.Write(ms, ImageMagick.MagickFormat.Png)
                ms.Position = 0
                Using img As Image = Image.FromStream(ms)
                    Return New Bitmap(img)
                End Using
            End Using
        End Using
    End Function

End Module

''' <summary>Loads many audio formats (MP3, OGG, FLAC, M4A, AAC, WMA, WAV ...) as mono float samples.</summary>
Public Module AudioLoader

    Public ReadOnly OpenFilter As String =
        "All supported audio|*.wav;*.mp3;*.ogg;*.oga;*.flac;*.m4a;*.aac;*.wma;*.mp4;*.aif;*.aiff" &
        "|MP3|*.mp3|OGG Vorbis|*.ogg;*.oga|FLAC|*.flac|M4A / AAC|*.m4a;*.aac;*.mp4|WAV|*.wav" &
        "|All files|*.*"

    ''' <summary>All audio file extensions the app can open (lower case, with the dot).</summary>
    Public ReadOnly Extensions As String() = {".wav", ".mp3", ".ogg", ".oga", ".flac", ".m4a", ".aac", ".wma", ".mp4", ".aif", ".aiff"}

    Public Function IsAudioFile(fileName As String) As Boolean
        Return Array.IndexOf(Extensions, Path.GetExtension(fileName).ToLowerInvariant()) >= 0
    End Function

    Public Function ReadAudio(file As String) As AudioData
        Dim ext As String = Path.GetExtension(file).ToLowerInvariant()

        If ext = ".wav" Then
            Try
                Return WavFile.ReadWav(file)
            Catch ex As Exception
                ' unusual WAV (ADPCM etc.) -> try Media Foundation below
            End Try
        End If

        If ext = ".ogg" OrElse ext = ".oga" Then
            Using vr As New VorbisWaveReader(file)
                Return Drain(vr)
            End Using
        End If

        Try
            Using mf As New MediaFoundationReader(file)
                Return Drain(mf.ToSampleProvider())
            End Using
        Catch ex As Exception When ext = ".mp3" OrElse ext = ".aif" OrElse ext = ".aiff" OrElse ext = ".wav"
            Using afr As New AudioFileReader(file)
                Return Drain(afr)
            End Using
        End Try
    End Function

    Private Function Drain(source As ISampleProvider) As AudioData
        Dim channels As Integer = source.WaveFormat.Channels
        Dim rate As Integer = source.WaveFormat.SampleRate
        Dim buf(channels * 16384 - 1) As Single
        Dim mono As New List(Of Single)()

        Do
            Dim n As Integer = source.Read(buf, 0, buf.Length)
            If n <= 0 Then Exit Do
            For f As Integer = 0 To n \ channels - 1
                Dim acc As Single = 0
                For ch As Integer = 0 To channels - 1
                    acc += buf(f * channels + ch)
                Next
                mono.Add(acc / channels)
            Next
        Loop

        If mono.Count = 0 Then Throw New InvalidDataException("The file contains no audio.")
        Return New AudioData With {.SampleRate = rate, .Samples = mono.ToArray()}
    End Function

End Module
