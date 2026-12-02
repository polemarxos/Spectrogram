Option Strict On
Option Explicit On

Imports System.Diagnostics
Imports System.Drawing
Imports System.Drawing.Imaging
Imports System.Globalization
Imports System.IO
Imports System.Media
Imports System.Threading
Imports System.Threading.Tasks
Imports System.Windows.Forms

Public Class MainForm

    Private _srcImage As Bitmap
    Private _resultImage As Bitmap
    Private _resultAudio As Single()
    Private _resultRate As Integer
    Private _loadedAudio As AudioData
    Private _player As SoundPlayer
    Private _playStream As MemoryStream
    Private _cts As CancellationTokenSource
    Private _lastOptions As ImageToSoundOptions
    Private _lastAspect As Double = 1.0
    Private _lastSource As Bitmap
    Private _lastS2I As SoundToImageOptions
    Private _lastS2IDuration As Double
    Private _editorBase As SoundToImageOptions
    Private _editorBaseDuration As Double
    Private _editorBaseRate As Integer
    Private _updating As Boolean

#Region "Form lifetime"

    Private Sub MainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Icon = AppIcon.Load()
        cboI2SRate.SelectedIndex = 1     ' 44100
        cboI2SScale.SelectedIndex = 0    ' Linear
        cboS2IFft.SelectedIndex = 1      ' 2048
        cboS2IScale.SelectedIndex = 0    ' Linear
        cboS2IMag.SelectedIndex = 0      ' Linear
        cboS2IColor.SelectedIndex = 0    ' Grayscale
        SetBusy(False)
        UpdateButtons()

        batchPanel.Init(Function() BuildI2SOptions(True), Function() BuildS2IOptions(0, True))
        HookDrop(Me)

        Updater.CleanupOld()
        tsUpdate.Text = "v" & Updater.CurrentVersion().ToString() & "   Updates"
        miUpdateAuto.Checked = AppSettings.GetBool("AutoUpdate", True)
    End Sub

    Private Sub MainForm_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        _cts?.Cancel()
        livePanel.StopCapture()
        StopPlayback()
        _srcImage?.Dispose()
        _lastSource?.Dispose()
        _resultImage?.Dispose()
    End Sub

#End Region

#Region "Helpers"

    Private Sub OnProgress(value As Integer)
        tsProgress.Value = Math.Clamp(value, 0, 100)
    End Sub

    Private Sub SetBusy(busy As Boolean, Optional message As String = "")
        btnI2SConvert.Enabled = Not busy
        btnS2IConvert.Enabled = Not busy
        btnI2SCancel.Enabled = busy
        btnS2ICancel.Enabled = busy
        btnOpenImage.Enabled = Not busy
        btnOpenWav.Enabled = Not busy
        tsProgress.Value = 0
        If message <> "" Then tsStatus.Text = message
    End Sub

    Private Sub UpdateButtons()
        Dim hasAudio As Boolean = _resultAudio IsNot Nothing
        btnI2SPlay.Enabled = hasAudio
        btnI2SSave.Enabled = hasAudio
        btnS2IPlay.Enabled = _loadedAudio IsNot Nothing
        btnS2ISave.Enabled = _resultImage IsNot Nothing
    End Sub

    Private Function ScaleFrom(cbo As ComboBox) As FreqScale
        Return If(cbo.SelectedIndex = 1, FreqScale.Logarithmic, FreqScale.Linear)
    End Function

    Private Sub PlaySamples(samples As Single(), rate As Integer)
        StopPlayback()
        _playStream = New MemoryStream()
        WavFile.WriteWav(_playStream, samples, rate)
        _playStream.Position = 0
        _player = New SoundPlayer(_playStream)
        _player.Play()
    End Sub

    Private Sub StopPlayback()
        If _player IsNot Nothing Then
            _player.Stop()
            _player.Dispose()
            _player = Nothing
        End If
        If _playStream IsNot Nothing Then
            _playStream.Dispose()
            _playStream = Nothing
        End If
    End Sub

    Private Sub ShowError(message As String)
        MessageBox.Show(Me, message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
    End Sub

#End Region

#Region "Image -> Sound"

    Private Async Sub btnOpenImage_Click(sender As Object, e As EventArgs) Handles btnOpenImage.Click
        Using dlg As New OpenFileDialog()
            dlg.Title = "Open image"
            dlg.Filter = ImageLoader.OpenFilter
            If dlg.ShowDialog(Me) <> DialogResult.OK Then Return
            Await LoadImageFileAsync(dlg.FileName)
        End Using
    End Sub

    Private Async Function LoadImageFileAsync(file As String) As Task
        SetBusy(True, "Loading image...")
        Try
            Dim bmp As Bitmap = Await Task.Run(Function() ImageLoader.LoadBitmap(file))
            pbSource.Image = bmp
            _srcImage?.Dispose()
            _srcImage = bmp
            tsStatus.Text = String.Format("Loaded {0} ({1} x {2}).", Path.GetFileName(file), bmp.Width, bmp.Height)
        Catch ex As Exception
            tsStatus.Text = "Failed."
            ShowError("Could not open the image: " & ex.Message)
        Finally
            SetBusy(False)
            UpdateButtons()
        End Try
    End Function

    ' Reads the Image >> Sound settings. Returns Nothing (after showing a message) when they are invalid.
    Private Function BuildI2SOptions(showErrors As Boolean) As ImageToSoundOptions
        Dim rate As Integer = Integer.Parse(CStr(cboI2SRate.SelectedItem))
        Dim fMin As Double = CDbl(nudI2SMin.Value)
        Dim fMax As Double = CDbl(nudI2SMax.Value)
        If fMin >= fMax Then
            If showErrors Then ShowError("The lowest frequency must be smaller than the highest frequency.")
            Return Nothing
        End If
        If fMax >= rate / 2.0 Then
            If showErrors Then ShowError("The highest frequency must be below half the sample rate (" & (rate \ 2).ToString() & " Hz).")
            Return Nothing
        End If

        Return New ImageToSoundOptions With {
            .DurationSeconds = CDbl(nudI2SDuration.Value),
            .SampleRate = rate,
            .MinFrequency = fMin,
            .MaxFrequency = fMax,
            .Rows = CInt(nudI2SBins.Value),
            .Scale = ScaleFrom(cboI2SScale),
            .Invert = chkI2SInvert.Checked,
            .ColorMode = chkI2SColor.Checked
        }
    End Function

    ' Reads the Sound >> Image settings. rate = 0 skips the check against the sound's sample rate.
    Private Function BuildS2IOptions(rate As Integer, showErrors As Boolean) As SoundToImageOptions
        Dim fMin As Double = CDbl(nudS2IMin.Value)
        Dim fMax As Double = CDbl(nudS2IMax.Value)
        If fMin >= fMax Then
            If showErrors Then ShowError("The lowest frequency must be smaller than the highest frequency.")
            Return Nothing
        End If
        If rate > 0 AndAlso fMax > rate / 2.0 Then
            If showErrors Then ShowError("The highest frequency cannot exceed half the sample rate (" & (rate \ 2).ToString() & " Hz).")
            Return Nothing
        End If

        Return New SoundToImageOptions With {
            .FftSize = Integer.Parse(CStr(cboS2IFft.SelectedItem)),
            .MinFrequency = fMin,
            .MaxFrequency = fMax,
            .Width = CInt(nudS2IWidth.Value),
            .Height = CInt(nudS2IHeight.Value),
            .Scale = ScaleFrom(cboS2IScale),
            .Magnitude = If(cboS2IMag.SelectedIndex = 1, MagnitudeMode.Decibel, MagnitudeMode.Linear),
            .DynamicRangeDb = CDbl(nudS2IRange.Value),
            .ColorMap = CType(cboS2IColor.SelectedIndex, ColorMapKind),
            .ColorMode = chkS2IColor.Checked
        }
    End Function

    Private Async Sub btnI2SConvert_Click(sender As Object, e As EventArgs) Handles btnI2SConvert.Click
        If _srcImage Is Nothing Then
            MessageBox.Show(Me, "Open an image first.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim opts As ImageToSoundOptions = BuildI2SOptions(True)
        If opts Is Nothing Then Return
        Dim rate As Integer = opts.SampleRate

        StopPlayback()
        Dim copy As New Bitmap(_srcImage)
        Dim aspect As Double = _srcImage.Width / CDbl(_srcImage.Height)
        _cts = New CancellationTokenSource()
        Dim token As CancellationToken = _cts.Token
        Dim prog As IProgress(Of Integer) = New Progress(Of Integer)(AddressOf OnProgress)
        SetBusy(True, "Converting image to sound...")

        Try
            Dim result As Single() = Await Task.Run(Function() Sonifier.ImageToSound(copy, opts, prog, token))
            _resultAudio = result
            _resultRate = rate
            _lastOptions = opts
            _lastAspect = aspect
            _lastSource?.Dispose()
            _lastSource = New Bitmap(copy)
            tsStatus.Text = String.Format("Done: {0:0.0} s of audio generated. Press Play or Save WAV.", result.Length / CDbl(rate))
        Catch ex As Exception
            If token.IsCancellationRequested Then
                tsStatus.Text = "Cancelled."
            Else
                tsStatus.Text = "Failed."
                ShowError(ex.Message)
            End If
        Finally
            copy.Dispose()
            SetBusy(False)
            UpdateButtons()
        End Try
    End Sub

    Private Sub btnI2SPlay_Click(sender As Object, e As EventArgs) Handles btnI2SPlay.Click
        If _resultAudio Is Nothing Then Return
        Try
            PlaySamples(_resultAudio, _resultRate)
        Catch ex As Exception
            ShowError("Playback failed: " & ex.Message)
        End Try
    End Sub

    Private Sub btnI2SStop_Click(sender As Object, e As EventArgs) Handles btnI2SStop.Click
        StopPlayback()
    End Sub

    Private Sub btnI2SSave_Click(sender As Object, e As EventArgs) Handles btnI2SSave.Click
        If _resultAudio Is Nothing Then Return
        Using dlg As New SaveFileDialog()
            dlg.Title = "Save WAV"
            dlg.Filter = "WAV audio|*.wav"
            dlg.FileName = "image-sound.wav"
            If dlg.ShowDialog(Me) <> DialogResult.OK Then Return
            Try
                Using fs As New FileStream(dlg.FileName, FileMode.Create, FileAccess.Write)
                    WavFile.WriteWav(fs, _resultAudio, _resultRate)
                End Using
                tsStatus.Text = "Saved " & dlg.FileName
            Catch ex As Exception
                ShowError("Could not save the file: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub btnI2SCancel_Click(sender As Object, e As EventArgs) Handles btnI2SCancel.Click
        _cts?.Cancel()
    End Sub

#End Region

#Region "Sound -> Image"

    Private Async Sub btnOpenWav_Click(sender As Object, e As EventArgs) Handles btnOpenWav.Click
        Using dlg As New OpenFileDialog()
            dlg.Title = "Open audio file"
            dlg.Filter = AudioLoader.OpenFilter
            If dlg.ShowDialog(Me) <> DialogResult.OK Then Return
            Await LoadAudioFileAsync(dlg.FileName)
        End Using
    End Sub

    Private Async Function LoadAudioFileAsync(file As String) As Task
        SetBusy(True, "Reading audio...")
        Try
            Dim audio As AudioData = Await Task.Run(Function() AudioLoader.ReadAudio(file))
            SetLoadedAudio(audio, Path.GetFileName(file))
            tsStatus.Text = "Audio loaded. Adjust the settings and press Convert."
        Catch ex As Exception
            tsStatus.Text = "Failed."
            ShowError("Could not read the audio file: " & ex.Message)
        Finally
            SetBusy(False)
            UpdateButtons()
        End Try
    End Function

    Private Sub SetLoadedAudio(audio As AudioData, name As String)
        _loadedAudio = audio
        lblWavInfo.Text = String.Format("{0}{1}{2} Hz, {3:0.00} s (mixed to mono)",
                                        name, Environment.NewLine,
                                        audio.SampleRate, audio.Samples.Length / CDbl(audio.SampleRate))
        nudS2IMax.Value = Math.Min(nudS2IMax.Value, CDec(audio.SampleRate \ 2))
        UpdateButtons()
    End Sub

    Private Async Sub btnS2IConvert_Click(sender As Object, e As EventArgs) Handles btnS2IConvert.Click
        If _loadedAudio Is Nothing Then
            MessageBox.Show(Me, "Open a WAV file first.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim rate As Integer = _loadedAudio.SampleRate
        Dim opts As SoundToImageOptions = BuildS2IOptions(rate, True)
        If opts Is Nothing Then Return

        Dim audio As AudioData = _loadedAudio
        _cts = New CancellationTokenSource()
        Dim token As CancellationToken = _cts.Token
        Dim prog As IProgress(Of Integer) = New Progress(Of Integer)(AddressOf OnProgress)
        SetBusy(True, "Converting sound to image...")

        Try
            Dim bmp As Bitmap = Await Task.Run(Function() Sonifier.AudioToImage(audio, opts, prog, token))
            pbResult.Image = bmp
            _resultImage?.Dispose()
            _resultImage = bmp
            _lastS2I = opts
            _lastS2IDuration = audio.Samples.Length / CDbl(audio.SampleRate)
            tsStatus.Text = String.Format("Done: {0} x {1} image created.", bmp.Width, bmp.Height)
        Catch ex As Exception
            If token.IsCancellationRequested Then
                tsStatus.Text = "Cancelled."
            Else
                tsStatus.Text = "Failed."
                ShowError(ex.Message)
            End If
        Finally
            SetBusy(False)
            UpdateButtons()
        End Try
    End Sub

    Private Sub btnS2IPlay_Click(sender As Object, e As EventArgs) Handles btnS2IPlay.Click
        If _loadedAudio Is Nothing Then Return
        Try
            PlaySamples(_loadedAudio.Samples, _loadedAudio.SampleRate)
        Catch ex As Exception
            ShowError("Playback failed: " & ex.Message)
        End Try
    End Sub

    Private Sub btnS2IStop_Click(sender As Object, e As EventArgs) Handles btnS2IStop.Click
        StopPlayback()
    End Sub

    Private Sub btnS2ISave_Click(sender As Object, e As EventArgs) Handles btnS2ISave.Click
        If _resultImage Is Nothing Then Return
        Using dlg As New SaveFileDialog()
            dlg.Title = "Save image"
            dlg.Filter = "PNG with axes and legend|*.png|JPEG with axes and legend|*.jpg|PNG image|*.png|JPEG image|*.jpg|Bitmap|*.bmp"
            dlg.FileName = "sound-image.png"
            If dlg.ShowDialog(Me) <> DialogResult.OK Then Return
            Try
                Dim fmt As ImageFormat = ImageFormat.Png
                Select Case Path.GetExtension(dlg.FileName).ToLowerInvariant()
                    Case ".jpg", ".jpeg" : fmt = ImageFormat.Jpeg
                    Case ".bmp" : fmt = ImageFormat.Bmp
                End Select

                If dlg.FilterIndex <= 2 AndAlso _lastS2I IsNot Nothing Then
                    Using framed As Bitmap = AxisRenderer.Compose(_resultImage, _lastS2I, _lastS2IDuration)
                        framed.Save(dlg.FileName, fmt)
                    End Using
                Else
                    _resultImage.Save(dlg.FileName, fmt)
                End If
                tsStatus.Text = "Saved " & dlg.FileName
            Catch ex As Exception
                ShowError("Could not save the image: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub btnS2ICancel_Click(sender As Object, e As EventArgs) Handles btnS2ICancel.Click
        _cts?.Cancel()
    End Sub

#End Region

#Region "Colour mode"

    Private Sub chkI2SColor_CheckedChanged(sender As Object, e As EventArgs) Handles chkI2SColor.CheckedChanged
        If Not chkI2SColor.Checked Then Return
        ' Colour needs 3x the frequency bands, so use a wide range and a long duration for a sharp picture.
        nudI2SBins.Value = 160
        nudI2SMin.Value = 100
        nudI2SMax.Value = 20000
        nudI2SDuration.Value = Math.Max(nudI2SDuration.Value, 30D)
        cboI2SScale.SelectedIndex = 0
        tsStatus.Text = "Color mode: use 44.1/48 kHz. Decode with 'Decode RGB color mode' on the Sound >> Image tab using the same frequency range."
    End Sub

    Private Sub chkS2IColor_CheckedChanged(sender As Object, e As EventArgs) Handles chkS2IColor.CheckedChanged
        cboS2IColor.Enabled = Not chkS2IColor.Checked
        If Not chkS2IColor.Checked Then Return
        ' Match the defaults used by the encoder in color mode.
        cboS2IFft.SelectedIndex = 2        ' 4096
        cboS2IMag.SelectedIndex = 0        ' Linear
        cboS2IScale.SelectedIndex = 0
        nudS2IMin.Value = 100
        nudS2IMax.Value = 20000
        nudS2IHeight.Value = 160
        tsStatus.Text = "Color decode: frequency range and scale must match what was used when the image was converted to sound."
    End Sub

#End Region

#Region "Text to image / generated sound"

    Private Sub btnFromText_Click(sender As Object, e As EventArgs) Handles btnFromText.Click
        Using dlg As New TextImageForm()
            If dlg.ShowDialog(Me) <> DialogResult.OK OrElse dlg.ResultBitmap Is Nothing Then Return
            Dim bmp As Bitmap = dlg.ResultBitmap
            pbSource.Image = bmp
            _srcImage?.Dispose()
            _srcImage = bmp
            chkI2SInvert.Checked = False
            tsStatus.Text = String.Format("Text image created ({0} x {1}). Press Convert, then 'Use generated sound' on the Sound >> Image tab to see the text in the spectrogram.", bmp.Width, bmp.Height)
        End Using
    End Sub

    ' Picks the smallest FFT whose bin width is fine enough to separate neighbouring image rows.
    Private Function PickFft(rate As Integer, spacingHz As Double) As Integer
        Dim sizes As Integer() = {1024, 2048, 4096, 8192}
        For i As Integer = 0 To sizes.Length - 1
            If rate / CDbl(sizes(i)) <= spacingHz / 2.5 Then Return i
        Next
        Return sizes.Length - 1
    End Function

    Private Sub btnUseGenerated_Click(sender As Object, e As EventArgs) Handles btnUseGenerated.Click
        If _resultAudio Is Nothing OrElse _lastOptions Is Nothing Then
            MessageBox.Show(Me, "Convert an image or text to sound on the first tab first.", Text,
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        StopPlayback()
        Dim o As ImageToSoundOptions = _lastOptions
        _loadedAudio = New AudioData With {.SampleRate = _resultRate, .Samples = _resultAudio}
        lblWavInfo.Text = String.Format("Generated sound{0}{1} Hz, {2:0.00} s", Environment.NewLine,
                                        _resultRate, _resultAudio.Length / CDbl(_resultRate))

        ' Copy the encoder settings so the decoder matches them exactly.
        chkS2IColor.Checked = o.ColorMode
        cboS2IScale.SelectedIndex = If(o.Scale = FreqScale.Logarithmic, 1, 0)
        cboS2IMag.SelectedIndex = 0
        nudS2IMin.Value = CDec(o.MinFrequency)
        nudS2IMax.Value = CDec(o.MaxFrequency)

        Dim h As Integer = Math.Clamp(o.Rows, 16, 2048)
        nudS2IHeight.Value = h
        nudS2IWidth.Value = Math.Clamp(CInt(Math.Round(h * _lastAspect)), 64, 8192)

        Dim bands As Integer = If(o.ColorMode, 3, 1)
        Dim spacing As Double
        If o.Scale = FreqScale.Logarithmic Then
            spacing = o.MinFrequency * (Math.Pow(o.MaxFrequency / o.MinFrequency, 1.0 / (o.Rows * bands)) - 1.0)
        Else
            spacing = (o.MaxFrequency - o.MinFrequency) / (o.Rows * bands)
        End If
        cboS2IFft.SelectedIndex = PickFft(o.SampleRate, spacing)

        UpdateButtons()
        tabMain.SelectedTab = tabS2I
        tsStatus.Text = "Generated sound loaded. Press Convert to see its spectrogram."
    End Sub

#End Region

#Region "Hide a picture in a song"

    Private Shared Function FormatLength(seconds As Double) As String
        Dim s As Integer = CInt(Math.Round(seconds))
        Return String.Format("{0}:{1:00}", s \ 60, s Mod 60)
    End Function

    Private Shared Function CloneI2S(o As ImageToSoundOptions) As ImageToSoundOptions
        Return New ImageToSoundOptions With {
            .DurationSeconds = o.DurationSeconds, .SampleRate = o.SampleRate,
            .MinFrequency = o.MinFrequency, .MaxFrequency = o.MaxFrequency,
            .Rows = o.Rows, .Scale = o.Scale, .Invert = o.Invert, .ColorMode = o.ColorMode}
    End Function

    Private Async Sub btnI2SMix_Click(sender As Object, e As EventArgs) Handles btnI2SMix.Click
        If _resultAudio Is Nothing OrElse _lastOptions Is Nothing Then
            MessageBox.Show(Me, "Convert an image or text to sound first.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim file As String
        Using dlg As New OpenFileDialog()
            dlg.Title = "Choose the song to hide the picture in"
            dlg.Filter = AudioLoader.OpenFilter
            If dlg.ShowDialog(Me) <> DialogResult.OK Then Return
            file = dlg.FileName
        End Using

        ' 1. Read the song, so we know how long it is.
        Dim music As AudioData = Nothing
        SetBusy(True, "Reading the song...")
        Try
            music = Await Task.Run(Function() AudioLoader.ReadAudio(file))
        Catch ex As Exception
            tsStatus.Text = "Failed."
            ShowError("Could not read the song: " & ex.Message)
            Return
        Finally
            SetBusy(False)
            UpdateButtons()
        End Try

        Dim rate As Integer = _resultRate
        Dim songSec As Double = music.Samples.Length / CDbl(music.SampleRate)
        Dim pictureSec As Double = _resultAudio.Length / CDbl(rate)

        ' 2. Ask whether the picture should be stretched over the whole song.
        Dim stretch As Boolean = False
        If Math.Abs(songSec - pictureSec) > 0.5 Then
            Dim capNote As String = ""
            If songSec > Sonifier.MaxDurationSeconds Then
                capNote = Environment.NewLine & Environment.NewLine & "The picture sound is limited to " & FormatLength(Sonifier.MaxDurationSeconds) &
                          ", so only the first " & FormatLength(Sonifier.MaxDurationSeconds) & " of the song would be used."
            End If
            Dim choice As DialogResult = MessageBox.Show(Me,
                "The song is " & FormatLength(songSec) & " long and the picture sound is " & FormatLength(pictureSec) & "." & Environment.NewLine & Environment.NewLine &
                "Yes: stretch the picture over the whole song (the picture is converted again to fit)." & Environment.NewLine &
                "No: keep the picture length and loop or cut the song to fit." & capNote,
                Text, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question)
            If choice = DialogResult.Cancel Then Return
            stretch = (choice = DialogResult.Yes)
        End If
        If stretch AndAlso _lastSource Is Nothing Then
            ShowError("The picture is not available any more. Press Convert again, then try once more.")
            Return
        End If

        ' 3. Loudness of the picture relative to the song.
        Dim answer As String = Microsoft.VisualBasic.Interaction.InputBox(
            "How loud should the hidden picture be compared with the song (1-100 %)?" & Environment.NewLine &
            "Lower = harder to hear, but also fainter in a spectrogram.", Text, "35")
        If answer.Trim() = "" Then Return
        Dim pct As Double
        If Not Double.TryParse(answer, NumberStyles.Float, CultureInfo.CurrentCulture, pct) OrElse pct < 1 OrElse pct > 100 Then
            ShowError("Enter a number from 1 to 100.")
            Return
        End If

        ' 4. Convert again if needed, then mix.
        Dim picture As Single() = _resultAudio
        Dim newOpts As ImageToSoundOptions = Nothing
        Dim copy As Bitmap = Nothing
        If stretch Then
            newOpts = CloneI2S(_lastOptions)
            newOpts.DurationSeconds = Math.Min(Math.Max(songSec, 1.0), CDbl(Sonifier.MaxDurationSeconds))
            copy = New Bitmap(_lastSource)
        End If

        StopPlayback()
        _cts = New CancellationTokenSource()
        Dim token As CancellationToken = _cts.Token
        Dim prog As IProgress(Of Integer) = New Progress(Of Integer)(AddressOf OnProgress)
        SetBusy(True, If(stretch, "Stretching the picture over the song...", "Mixing the picture into the song..."))
        Try
            If stretch Then
                picture = Await Task.Run(Function() Sonifier.ImageToSound(copy, newOpts, prog, token))
            End If
            Dim pic As Single() = picture
            Dim mixed As Single() = Await Task.Run(
                Function()
                    Dim fitted As Single() = AudioTools.Resample(music.Samples, music.SampleRate, rate)
                    Return AudioTools.MixPictureIntoMusic(pic, fitted, pct / 100.0)
                End Function)

            _resultAudio = mixed
            If stretch Then
                _lastOptions = newOpts
                ClampSet(nudI2SDuration, Math.Round(newOpts.DurationSeconds, 1))
            End If
            tsStatus.Text = String.Format("Picture hidden in the song ({0}). Press Convert again to go back to the picture alone.",
                                          If(stretch, "stretched over " & FormatLength(mixed.Length / CDbl(rate)),
                                             "song looped or cut to " & FormatLength(mixed.Length / CDbl(rate))))
        Catch ex As Exception
            If token.IsCancellationRequested Then
                tsStatus.Text = "Cancelled."
            Else
                tsStatus.Text = "Failed."
                ShowError("Could not mix: " & ex.Message)
            End If
        Finally
            copy?.Dispose()
            SetBusy(False)
            UpdateButtons()
        End Try
    End Sub

#End Region

#Region "Editor and live recording"

    Private Sub ClampSet(nud As NumericUpDown, value As Double)
        nud.Value = Math.Min(Math.Max(CDec(value), nud.Minimum), nud.Maximum)
    End Sub

    Private Sub editorPanel_SendToSound(bmp As Bitmap, fromSpectrogram As Boolean) Handles editorPanel.SendToSound
        pbSource.Image = bmp
        _srcImage?.Dispose()
        _srcImage = bmp
        chkI2SInvert.Checked = False
        chkI2SColor.Checked = False

        If fromSpectrogram AndAlso _editorBase IsNot Nothing Then
            ' Use the same frequency mapping the spectrogram was made with, so the sound matches the picture.
            cboI2SScale.SelectedIndex = If(_editorBase.Scale = FreqScale.Logarithmic, 1, 0)
            ClampSet(nudI2SMin, _editorBase.MinFrequency)
            ClampSet(nudI2SMax, _editorBase.MaxFrequency)
            ClampSet(nudI2SBins, bmp.Height)
            ClampSet(nudI2SDuration, _editorBaseDuration)
            Dim idx As Integer = cboI2SRate.Items.IndexOf(_editorBaseRate.ToString())
            If idx >= 0 Then cboI2SRate.SelectedIndex = idx
        End If

        tabMain.SelectedTab = tabI2S
        tsStatus.Text = "Edited picture loaded. Press Convert to hear it."
    End Sub

    Private Async Sub editorPanel_RequestSpectrogram() Handles editorPanel.RequestSpectrogram
        If _loadedAudio Is Nothing Then
            MessageBox.Show(Me, "Open or record a sound first (Sound >> Image tab, or 'Send to Sound >> Image' on the Live Input tab).",
                            Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim audio As AudioData = _loadedAudio
        Dim opts As SoundToImageOptions = BuildS2IOptions(audio.SampleRate, True)
        If opts Is Nothing Then Return
        ' Plain grey, linear brightness: this is exactly what Image >> Sound reads back.
        opts.ColorMap = ColorMapKind.Grayscale
        opts.ColorMode = False
        opts.Magnitude = MagnitudeMode.Linear

        _cts = New CancellationTokenSource()
        Dim token As CancellationToken = _cts.Token
        Dim prog As IProgress(Of Integer) = New Progress(Of Integer)(AddressOf OnProgress)
        SetBusy(True, "Preparing the spectrogram for editing...")
        Try
            Dim bmp As Bitmap = Await Task.Run(Function() Sonifier.AudioToImage(audio, opts, prog, token))
            editorPanel.SetImage(bmp, True)
            _editorBase = opts
            _editorBaseDuration = audio.Samples.Length / CDbl(audio.SampleRate)
            _editorBaseRate = audio.SampleRate
            tsStatus.Text = "Spectrogram loaded in the editor."
        Catch ex As Exception
            If token.IsCancellationRequested Then
                tsStatus.Text = "Cancelled."
            Else
                tsStatus.Text = "Failed."
                ShowError(ex.Message)
            End If
        Finally
            SetBusy(False)
            UpdateButtons()
        End Try
    End Sub

    Private Sub livePanel_RecordingToAnalyze(audio As AudioData) Handles livePanel.RecordingToAnalyze
        SetLoadedAudio(audio, "Live recording")
        tabMain.SelectedTab = tabS2I
        tsStatus.Text = "Recording loaded. Adjust the settings and press Convert."
    End Sub

#End Region

#Region "Drag and drop"

    Private Sub HookDrop(c As Control)
        c.AllowDrop = True
        AddHandler c.DragEnter, AddressOf Files_DragEnter
        AddHandler c.DragDrop, AddressOf Files_DragDrop
        For Each child As Control In c.Controls
            HookDrop(child)
        Next
    End Sub

    Private Sub Files_DragEnter(sender As Object, e As DragEventArgs)
        If e.Data IsNot Nothing AndAlso e.Data.GetDataPresent(DataFormats.FileDrop) Then
            e.Effect = DragDropEffects.Copy
        Else
            e.Effect = DragDropEffects.None
        End If
    End Sub

    Private Async Sub Files_DragDrop(sender As Object, e As DragEventArgs)
        Dim files As String() = Nothing
        If e.Data IsNot Nothing Then files = TryCast(e.Data.GetData(DataFormats.FileDrop), String())
        If files Is Nothing OrElse files.Length = 0 Then Return
        If Not btnOpenImage.Enabled Then Return   ' busy converting

        If files.Length > 1 Then
            ShowError("Drop one file or one folder at a time. To convert many files, drop their folder or use the Batch tab.")
            Return
        End If

        Dim f As String = files(0)
        If Directory.Exists(f) Then
            batchPanel.SetInputFolder(f)
            tabMain.SelectedTab = tabBatch
            tsStatus.Text = "Folder set for batch conversion."
        ElseIf ImageLoader.IsImageFile(f) Then
            If tabMain.SelectedTab Is tabEditor Then
                Await editorPanel.LoadFileAsync(f)
            Else
                Await LoadImageFileAsync(f)
                tabMain.SelectedTab = tabI2S
            End If
        ElseIf AudioLoader.IsAudioFile(f) Then
            Await LoadAudioFileAsync(f)
            tabMain.SelectedTab = tabS2I
        Else
            tsStatus.Text = "Unsupported file type: " & Path.GetExtension(f)
        End If
    End Sub

#End Region

#Region "Updates"

    Private Async Sub MainForm_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        If Not miUpdateAuto.Checked Then Return
        Try
            Await Task.Delay(4000)
            If IsDisposed Then Return
            Await RunUpdateAsync(False)
        Catch ex As Exception
            ' never bother the user because of a background check
        End Try
    End Sub

    Private Async Sub miUpdateCheck_Click(sender As Object, e As EventArgs) Handles miUpdateCheck.Click
        Await RunUpdateAsync(True)
    End Sub

    Private Sub miUpdateAuto_Click(sender As Object, e As EventArgs) Handles miUpdateAuto.Click
        AppSettings.SetBool("AutoUpdate", miUpdateAuto.Checked)
    End Sub

    Private Sub tsRestart_Click(sender As Object, e As EventArgs) Handles tsRestart.Click
        Try
            Updater.StartNewInstance()
            Close()
        Catch ex As Exception
            ShowError("Could not restart: " & ex.Message)
        End Try
    End Sub

    Private Async Function RunUpdateAsync(manual As Boolean) As Task
        If _updating OrElse tsRestart.Visible Then
            If manual AndAlso tsRestart.Visible Then ShowError("An update is already installed. Press 'Restart to update'.")
            Return
        End If
        _updating = True
        Dim installing As Boolean = False
        Try
            If manual Then tsStatus.Text = "Checking for updates..."
            Dim info As UpdateInfo = Await Updater.CheckAsync(CancellationToken.None)

            If info Is Nothing Then
                If manual Then
                    tsStatus.Text = "You have the latest version."
                    MessageBox.Show(Me, "You have the latest version (v" & Updater.CurrentVersion().ToString() & ").", Text,
                                    MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
                Return
            End If

            tsStatus.Text = "Version " & info.Tag & " is available."
            ' A background check never pops up over another dialog; it asks again at the next start.
            If Not manual AndAlso (Not Enabled OrElse IsDisposed) Then Return
            Dim canInstall As Boolean = Updater.CanSelfUpdate()

            ' Show what is new first; nothing is downloaded until the user agrees.
            Dim answer As DialogResult
            Using dlg As New UpdateForm(info, canInstall)
                answer = dlg.ShowDialog(Me)
            End Using
            If answer <> DialogResult.Yes Then Return

            If Not canInstall Then
                Process.Start(New ProcessStartInfo(If(info.PageUrl <> "", info.PageUrl, Updater.ReleasesUrl)) With {.UseShellExecute = True})
                Return
            End If

            installing = True
            tsStatus.Text = "Downloading update " & info.Tag & "..."
            Dim prog As IProgress(Of Integer) = New Progress(Of Integer)(Sub(v As Integer) tsProgress.Value = Math.Clamp(v, 0, 100))
            Await Updater.InstallAsync(info, prog, CancellationToken.None)
            tsProgress.Value = 0
            tsRestart.Visible = True
            tsStatus.Text = "Version " & info.Tag & " is installed. Restart to use it."
        Catch ex As Exception
            tsProgress.Value = 0
            If manual OrElse installing Then
                tsStatus.Text = "Update failed."
                ShowError(If(installing, "Could not install the update: ", "Could not check for updates: ") & ex.Message)
            End If
        Finally
            _updating = False
        End Try
    End Function

#End Region

End Class
