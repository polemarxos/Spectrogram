Option Strict On
Option Explicit On

Imports System.Collections.Generic
Imports System.Diagnostics
Imports System.Drawing
Imports System.Drawing.Imaging
Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Windows.Forms
Imports NAudio.CoreAudioApi
Imports NAudio.Wave

''' <summary>Scrolling real-time spectrogram fed by a microphone or by the computer's sound output (loopback).</summary>
Public Class LivePanel

    Private Const ImgW As Integer = 1000
    Private Const ImgH As Integer = 400
    Private Const Stride As Integer = ImgW * 4
    Private Const RingSize As Integer = 48000 * 12

    ' One entry of the "Input source" list.
    Private Class InputSource
        Public IsLoopback As Boolean
        Public DeviceNumber As Integer
        Public DeviceId As String = ""
        Public Title As String = ""
        Public Overrides Function ToString() As String
            Return Title
        End Function
    End Class

    ''' <summary>Raised when the user wants to analyse the last recording on the Sound >> Image tab.</summary>
    Public Event RecordingToAnalyze(audio As AudioData)

    Private Const MaxRecordSeconds As Integer = 600

    Private _ring(RingSize - 1) As Single
    Private _lvl(ImgW * ImgH - 1) As Byte
    Private _paused As Boolean
    Private _recording As Boolean
    Private _rec As List(Of Single)
    Private _recAudio As AudioData
    Private _total As Long
    Private ReadOnly _lock As New Object()

    Private _capture As IWaveIn
    Private _capFormat As WaveFormat
    Private _isLoopback As Boolean
    Private _rate As Integer = 44100
    Private _startTicks As Long

    Private WithEvents _timer As New System.Windows.Forms.Timer() With {.Interval = 25}
    Private _lastTicks As Long
    Private _colAccum As Double

    Private _bmp As Bitmap
    Private _pix(ImgW * ImgH * 4 - 1) As Byte
    Private _palette As Color()

    Private _fftN As Integer
    Private _window As Double()
    Private _re As Double()
    Private _im As Double()
    Private _mag As Double()
    Private _i0 As Integer()
    Private _i1 As Integer()
    Private _pos As Double()
    Private _ready As Boolean
    Private ReadOnly _tip As New ToolTip()

#Region "Setup / teardown"

    Private Sub LivePanel_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If DesignMode Then Return

        _bmp = New Bitmap(ImgW, ImgH, PixelFormat.Format32bppArgb)
        pbLive.Image = _bmp

        ' Microphones
        Try
            For i As Integer = 0 To WaveInEvent.DeviceCount - 1
                cboLiveDevice.Items.Add(New InputSource With {
                    .IsLoopback = False,
                    .DeviceNumber = i,
                    .Title = "Microphone: " & WaveInEvent.GetCapabilities(i).ProductName})
            Next
        Catch ex As Exception
            ' no capture devices
        End Try

        ' Computer sound (what you hear through speakers / headphones)
        Try
            cboLiveDevice.Items.Add(New InputSource With {
                .IsLoopback = True,
                .DeviceId = "",
                .Title = "Computer sound (default output)"})
            Using en As New MMDeviceEnumerator()
                For Each dev As MMDevice In en.EnumerateAudioEndPoints(DataFlow.Render, DeviceState.Active)
                    cboLiveDevice.Items.Add(New InputSource With {
                        .IsLoopback = True,
                        .DeviceId = dev.ID,
                        .Title = "Computer sound: " & dev.FriendlyName})
                Next
            End Using
        Catch ex As Exception
            ' loopback list unavailable
        End Try

        ' Make the drop-down list wide enough to show the full device names.
        Dim listWidth As Integer = cboLiveDevice.Width
        For Each item As Object In cboLiveDevice.Items
            Dim textWidth As Integer = TextRenderer.MeasureText(item.ToString(), cboLiveDevice.Font).Width
            listWidth = Math.Max(listWidth, textWidth + SystemInformation.VerticalScrollBarWidth + 12)
        Next
        cboLiveDevice.DropDownWidth = Math.Min(listWidth, 800)

        If cboLiveDevice.Items.Count = 0 Then
            btnLiveStart.Enabled = False
        Else
            cboLiveDevice.SelectedIndex = 0
        End If
        cboLiveFft.SelectedIndex = 1      ' 2048
        cboLiveScale.SelectedIndex = 1    ' Logarithmic
        cboLiveColor.SelectedIndex = 5    ' Inferno

        _ready = True
        RebuildMapper()
        ClearImage()
        UpdateLiveButtons()
    End Sub

    Private Sub LivePanel_Disposed(sender As Object, e As EventArgs) Handles Me.Disposed
        ReleaseDevice()
        _timer.Dispose()
        _tip.Dispose()
        _bmp?.Dispose()
    End Sub

    ' Full name as a tooltip, because the closed box is narrow.
    Private Sub cboLiveDevice_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboLiveDevice.SelectedIndexChanged
        If cboLiveDevice.SelectedItem IsNot Nothing Then
            _tip.SetToolTip(cboLiveDevice, cboLiveDevice.SelectedItem.ToString())
        End If
    End Sub

    Private Sub ReleaseDevice()
        _timer.Stop()
        If _capture IsNot Nothing Then
            RemoveHandler _capture.DataAvailable, AddressOf OnData
            RemoveHandler _capture.RecordingStopped, AddressOf OnStopped
            Try
                _capture.StopRecording()
            Catch ex As Exception
                ' ignore errors while shutting down
            End Try
            _capture.Dispose()
            _capture = Nothing
        End If
    End Sub

    ''' <summary>Stops listening (called when the main window closes).</summary>
    Public Sub StopCapture()
        ReleaseDevice()
        If _recording Then FinishRecording()
        _paused = False
        btnLivePause.Text = "Pause"
        btnLiveStart.Text = "Start"
        cboLiveDevice.Enabled = True
        UpdateLiveButtons()
    End Sub

#End Region

#Region "Capture"

    Private Sub btnLiveStart_Click(sender As Object, e As EventArgs) Handles btnLiveStart.Click
        If _capture IsNot Nothing Then
            StopCapture()
            Return
        End If

        Dim src As InputSource = TryCast(cboLiveDevice.SelectedItem, InputSource)
        If src Is Nothing Then Return

        Try
            Dim cap As IWaveIn
            If src.IsLoopback Then
                If src.DeviceId = "" Then
                    cap = New WasapiLoopbackCapture()
                Else
                    Using en As New MMDeviceEnumerator()
                        cap = New WasapiLoopbackCapture(en.GetDevice(src.DeviceId))
                    End Using
                End If
            Else
                cap = New WaveInEvent() With {
                    .DeviceNumber = src.DeviceNumber,
                    .WaveFormat = New WaveFormat(44100, 16, 1),
                    .BufferMilliseconds = 30}
            End If

            Dim wf As WaveFormat = cap.WaveFormat
            If TypeOf wf Is WaveFormatExtensible Then
                wf = CType(wf, WaveFormatExtensible).ToStandardWaveFormat()
            End If

            SyncLock _lock
                Array.Clear(_ring, 0, _ring.Length)
                _total = 0
            End SyncLock

            _capFormat = wf
            _rate = wf.SampleRate
            _isLoopback = src.IsLoopback
            RebuildMapper()

            _capture = cap
            AddHandler cap.DataAvailable, AddressOf OnData
            AddHandler cap.RecordingStopped, AddressOf OnStopped
            _startTicks = Stopwatch.GetTimestamp()
            cap.StartRecording()

            _lastTicks = _startTicks
            _colAccum = 0
            _timer.Start()
            btnLiveStart.Text = "Stop"
            cboLiveDevice.Enabled = False
            UpdateLiveButtons()
        Catch ex As Exception
            ReleaseDevice()
            MessageBox.Show(Me, "Could not open the input: " & ex.Message & Environment.NewLine &
                            "For a microphone, check that Windows Settings > Privacy > Microphone allows desktop apps.",
                            "Live Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    ' Runs on the audio thread. Mixes any channel layout / bit depth down to mono floats.
    Private Sub OnData(sender As Object, e As WaveInEventArgs)
        Dim wf As WaveFormat = _capFormat
        Dim ch As Integer = Math.Max(1, wf.Channels)
        Dim bps As Integer = wf.BitsPerSample \ 8
        If bps < 2 Then Return
        Dim frameBytes As Integer = bps * ch
        Dim frames As Integer = e.BytesRecorded \ frameBytes
        Dim isFloat As Boolean = (wf.Encoding = WaveFormatEncoding.IeeeFloat)

        SyncLock _lock
            For f As Integer = 0 To frames - 1
                Dim acc As Single = 0
                Dim p As Integer = f * frameBytes
                For c As Integer = 0 To ch - 1
                    acc += ReadSample(e.Buffer, p + c * bps, bps, isFloat)
                Next
                Dim mono As Single = acc / ch
                _ring(CInt(_total Mod RingSize)) = mono
                If _recording Then _rec.Add(mono)
                _total += 1
            Next
        End SyncLock
    End Sub

    Private Shared Function ReadSample(b As Byte(), i As Integer, bps As Integer, isFloat As Boolean) As Single
        If isFloat Then
            If bps = 4 Then Return BitConverter.ToSingle(b, i)
            Return CSng(BitConverter.ToDouble(b, i))
        End If
        Select Case bps
            Case 2
                Return BitConverter.ToInt16(b, i) / 32768.0F
            Case 3
                Dim v As Integer = b(i) Or (CInt(b(i + 1)) << 8) Or (CInt(b(i + 2)) << 16)
                If v >= &H800000 Then v -= &H1000000
                Return v / 8388608.0F
            Case Else
                Return BitConverter.ToInt32(b, i) / 2147483648.0F
        End Select
    End Function

    Private Sub OnStopped(sender As Object, e As StoppedEventArgs)
        If e.Exception Is Nothing OrElse Not IsHandleCreated Then Return
        Dim msg As String = e.Exception.Message
        BeginInvoke(New Action(Sub()
                                   StopCapture()
                                   MessageBox.Show(Me, "The input stopped: " & msg, "Live Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                               End Sub))
    End Sub

#End Region

#Region "Pause, record and hover"

    Private Sub UpdateLiveButtons()
        Dim capturing As Boolean = _capture IsNot Nothing
        btnLivePause.Enabled = capturing
        btnLiveRecord.Enabled = capturing
        btnLiveSaveRec.Enabled = _recAudio IsNot Nothing AndAlso Not _recording
        btnLiveSend.Enabled = _recAudio IsNot Nothing AndAlso Not _recording
        btnLiveRecord.Text = If(_recording, "Stop rec", "Record")
    End Sub

    Private Sub btnLivePause_Click(sender As Object, e As EventArgs) Handles btnLivePause.Click
        _paused = Not _paused
        btnLivePause.Text = If(_paused, "Resume", "Pause")
        If Not _paused Then
            _lastTicks = Stopwatch.GetTimestamp()
            _colAccum = 0
        End If
    End Sub

    Private Sub btnLiveRecord_Click(sender As Object, e As EventArgs) Handles btnLiveRecord.Click
        If _recording Then
            FinishRecording()
        ElseIf _capture IsNot Nothing Then
            SyncLock _lock
                _rec = New List(Of Single)(_rate * 30)
                _recording = True
            End SyncLock
            _recAudio = Nothing
            UpdateLiveButtons()
        End If
    End Sub

    Private Sub UpdateRecordButton()
        Dim secs As Double = _rec.Count / CDbl(Math.Max(1, _rate))
        btnLiveRecord.Text = String.Format("Stop ({0}:{1:00})", CInt(secs) \ 60, CInt(secs) Mod 60)
        If secs >= MaxRecordSeconds Then
            FinishRecording()
            MessageBox.Show(Me, "The recording reached the 10 minute limit and was stopped.", "Live Input",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub FinishRecording()
        Dim data As Single()
        SyncLock _lock
            _recording = False
            data = If(_rec Is Nothing, Array.Empty(Of Single)(), _rec.ToArray())
            _rec = Nothing
        End SyncLock
        If data.Length > _rate \ 10 Then
            _recAudio = New AudioData With {.SampleRate = _rate, .Samples = data}
            lblLiveHover.Text = String.Format("Recorded {0:0.0} s. Use 'Save WAV...' or 'Send to Sound >> Image'.", data.Length / CDbl(_rate))
        Else
            _recAudio = Nothing
        End If
        UpdateLiveButtons()
    End Sub

    Private Sub btnLiveSaveRec_Click(sender As Object, e As EventArgs) Handles btnLiveSaveRec.Click
        If _recAudio Is Nothing Then Return
        Using dlg As New SaveFileDialog()
            dlg.Title = "Save recording"
            dlg.Filter = "WAV audio|*.wav"
            dlg.FileName = "recording.wav"
            If dlg.ShowDialog(Me) <> DialogResult.OK Then Return
            Try
                Using fs As New FileStream(dlg.FileName, FileMode.Create, FileAccess.Write)
                    WavFile.WriteWav(fs, _recAudio.Samples, _recAudio.SampleRate)
                End Using
                lblLiveHover.Text = "Saved " & dlg.FileName
            Catch ex As Exception
                MessageBox.Show(Me, "Could not save the file: " & ex.Message, "Save", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End Using
    End Sub

    Private Sub btnLiveSend_Click(sender As Object, e As EventArgs) Handles btnLiveSend.Click
        If _recAudio IsNot Nothing Then RaiseEvent RecordingToAnalyze(_recAudio)
    End Sub

    Private Sub pbLive_MouseMove(sender As Object, e As MouseEventArgs) Handles pbLive.MouseMove
        If Not _ready OrElse pbLive.ClientSize.Width < 2 OrElse pbLive.ClientSize.Height < 2 Then Return
        Dim ix As Integer = Math.Clamp(CInt(e.X * ImgW / CDbl(pbLive.ClientSize.Width)), 0, ImgW - 1)
        Dim iy As Integer = Math.Clamp(CInt(e.Y * ImgH / CDbl(pbLive.ClientSize.Height)), 0, ImgH - 1)

        Dim t As Double = Sonifier.RowToT(iy, ImgH, False)
        Dim freq As Double = Sonifier.FrequencyAt(t, FMin(), FMax(), CurrentScale())
        Dim lv As Integer = _lvl(iy * ImgW + ix)
        Dim floorDb As Double = CDbl(nudLiveFloor.Value)
        Dim ceilDb As Double = CDbl(nudLiveCeil.Value)
        Dim level As String = If(lv = 0, "below floor", String.Format("{0:0} dB", floorDb + lv / 255.0 * (ceilDb - floorDb)))
        Dim ago As Double = (ImgW - 1 - ix) / Math.Max(1.0, CDbl(nudLiveSpeed.Value))

        Dim fText As String = If(freq >= 1000.0, (freq / 1000.0).ToString("0.00") & " kHz", CInt(freq).ToString() & " Hz")
        lblLiveHover.Text = String.Format("Cursor: {0}   {1}   {2:0.0} s ago", fText, level, ago)
    End Sub

    Private Sub pbLive_MouseLeave(sender As Object, e As EventArgs) Handles pbLive.MouseLeave
        If _recAudio Is Nothing Then lblLiveHover.Text = "Move the mouse over the picture to read the frequency and level."
    End Sub

#End Region

#Region "Spectrogram rendering"

    Private Sub SettingsChanged(sender As Object, e As EventArgs) Handles cboLiveFft.SelectedIndexChanged,
        nudLiveMin.ValueChanged, nudLiveMax.ValueChanged, cboLiveScale.SelectedIndexChanged, cboLiveColor.SelectedIndexChanged
        If _ready Then RebuildMapper()
    End Sub

    Private Function CurrentScale() As FreqScale
        Return If(cboLiveScale.SelectedIndex = 1, FreqScale.Logarithmic, FreqScale.Linear)
    End Function

    Private Function FMin() As Double
        Return CDbl(nudLiveMin.Value)
    End Function

    ' Highest displayed frequency, never above Nyquist for the current input.
    Private Function FMax() As Double
        Dim hi As Double = Math.Min(CDbl(nudLiveMax.Value), _rate / 2.0 - 1.0)
        Return Math.Max(hi, FMin() + 1.0)
    End Function

    Private Sub RebuildMapper()
        _fftN = Integer.Parse(CStr(cboLiveFft.SelectedItem))
        Dim n As Integer = _fftN
        Dim half As Integer = n \ 2

        _window = New Double(n - 1) {}
        _re = New Double(n - 1) {}
        _im = New Double(n - 1) {}
        _mag = New Double(half) {}
        For k As Integer = 0 To n - 1
            _window(k) = 0.5 - 0.5 * Math.Cos(2.0 * Math.PI * k / n)
        Next

        Dim fLow As Double = FMin()
        Dim fHigh As Double = FMax()
        Dim scale As FreqScale = CurrentScale()

        _i0 = New Integer(ImgH - 1) {}
        _i1 = New Integer(ImgH - 1) {}
        _pos = New Double(ImgH - 1) {}
        Dim dt As Double = 0.5 / (ImgH - 1)
        For r As Integer = 0 To ImgH - 1
            Dim t As Double = Sonifier.RowToT(r, ImgH, False)
            Dim fLo As Double = Sonifier.FrequencyAt(Math.Max(0.0, t - dt), fLow, fHigh, scale)
            Dim fHi As Double = Sonifier.FrequencyAt(Math.Min(1.0, t + dt), fLow, fHigh, scale)
            Dim bLo As Double = fLo * n / _rate
            Dim bHi As Double = fHi * n / _rate
            _i0(r) = Math.Clamp(CInt(Math.Ceiling(bLo)), 0, half)
            _i1(r) = Math.Clamp(CInt(Math.Floor(bHi)), 0, half)
            _pos(r) = (bLo + bHi) / 2.0
        Next

        _palette = Sonifier.BuildPalette(CType(Math.Max(0, cboLiveColor.SelectedIndex), ColorMapKind))
        pbLive.Invalidate()
    End Sub

    Private Sub _timer_Tick(sender As Object, e As EventArgs) Handles _timer.Tick
        Dim nowTicks As Long = Stopwatch.GetTimestamp()
        Dim dt As Double = (nowTicks - _lastTicks) / CDbl(Stopwatch.Frequency)
        _lastTicks = nowTicks

        ' Loopback delivers no data while the computer is silent: keep the timeline moving with zeros.
        If _isLoopback Then
            Dim should As Long = CLng((nowTicks - _startTicks) / CDbl(Stopwatch.Frequency) * _rate)
            SyncLock _lock
                Dim lag As Long = Math.Min(should - _total, CLng(RingSize))
                If lag > _rate \ 20 Then
                    For i As Long = 0 To lag - 1
                        _ring(CInt((_total + i) Mod RingSize)) = 0.0F
                        If _recording Then _rec.Add(0.0F)
                    Next
                    _total += lag
                End If
            End SyncLock
        End If

        If _recording Then UpdateRecordButton()
        If _paused Then Return

        Dim speed As Double = CDbl(nudLiveSpeed.Value)
        _colAccum += dt * speed
        Dim k As Integer = CInt(Math.Floor(_colAccum))
        If k < 1 Then Return
        _colAccum -= k
        k = Math.Min(k, ImgW)

        Dim latest As Long
        SyncLock _lock
            latest = _total
        End SyncLock

        Dim samplesPerColumn As Double = _rate / speed
        ShiftLeft(k)
        For j As Integer = 0 To k - 1
            Dim endIdx As Long = latest - CLng((k - 1 - j) * samplesPerColumn)
            RenderColumn(endIdx, ImgW - k + j, j = k - 1)
        Next
        PushToBitmap()
    End Sub

    Private Sub ShiftLeft(k As Integer)
        If k >= ImgW Then Return
        For y As Integer = 0 To ImgH - 1
            Array.Copy(_pix, y * Stride + k * 4, _pix, y * Stride, (ImgW - k) * 4)
            Array.Copy(_lvl, y * ImgW + k, _lvl, y * ImgW, ImgW - k)
        Next
    End Sub

    Private Sub RenderColumn(endIdx As Long, x As Integer, isLast As Boolean)
        Dim n As Integer = _fftN
        Dim half As Integer = n \ 2
        Dim startIdx As Long = endIdx - n

        SyncLock _lock
            For i As Integer = 0 To n - 1
                Dim a As Long = startIdx + i
                Dim v As Double = 0
                If a >= 0 AndAlso a < _total AndAlso (_total - a) <= RingSize Then
                    v = _ring(CInt(a Mod RingSize))
                End If
                _re(i) = v * _window(i)
                _im(i) = 0
            Next
        End SyncLock

        Fft.Transform(_re, _im)

        ' Normalise so a full-scale sine wave = 1.0 (0 dB).
        Dim norm As Double = n / 4.0
        For k As Integer = 0 To half
            _mag(k) = Math.Sqrt(_re(k) * _re(k) + _im(k) * _im(k)) / norm
        Next

        Dim floorDb As Double = CDbl(nudLiveFloor.Value)
        Dim ceilDb As Double = CDbl(nudLiveCeil.Value)
        If ceilDb <= floorDb Then ceilDb = floorDb + 1.0

        For r As Integer = 0 To ImgH - 1
            Dim v As Double
            If _i1(r) >= _i0(r) Then
                v = 0
                For k As Integer = _i0(r) To _i1(r)
                    If _mag(k) > v Then v = _mag(k)
                Next
            Else
                Dim p As Double = _pos(r)
                Dim ip As Integer = Math.Clamp(CInt(Math.Floor(p)), 0, half)
                Dim ip2 As Integer = Math.Min(ip + 1, half)
                Dim fr As Double = p - Math.Floor(p)
                v = _mag(ip) * (1.0 - fr) + _mag(ip2) * fr
            End If

            Dim db As Double = 20.0 * Math.Log10(Math.Max(v, 0.000000001))
            Dim lv As Double = Math.Clamp((db - floorDb) / (ceilDb - floorDb), 0.0, 1.0)
            Dim col As Color = _palette(CInt(lv * 255.0))
            _lvl(r * ImgW + x) = CByte(CInt(lv * 255.0))
            Dim idx As Integer = r * Stride + x * 4
            _pix(idx) = col.B
            _pix(idx + 1) = col.G
            _pix(idx + 2) = col.R
            _pix(idx + 3) = 255
        Next

        If isLast Then UpdatePeak(half)
    End Sub

    Private Sub UpdatePeak(half As Integer)
        Dim kMin As Integer = Math.Max(1, CInt(FMin() * _fftN / _rate))
        Dim kMax As Integer = Math.Min(half, CInt(FMax() * _fftN / _rate))
        Dim best As Integer = -1
        Dim bestV As Double = 0
        For k As Integer = kMin To kMax
            If _mag(k) > bestV Then
                bestV = _mag(k)
                best = k
            End If
        Next
        Dim db As Double = 20.0 * Math.Log10(Math.Max(bestV, 0.000000001))
        If best < 0 OrElse db < CDbl(nudLiveFloor.Value) Then
            lblLivePeak.Text = "Peak: -"
        Else
            Dim freq As Double = best * _rate / CDbl(_fftN)
            lblLivePeak.Text = String.Format("Peak: {0:0} Hz   {1:0.0} dB", freq, db)
        End If
    End Sub

    Private Sub PushToBitmap()
        Dim bd As BitmapData = _bmp.LockBits(New Rectangle(0, 0, ImgW, ImgH), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb)
        Try
            Marshal.Copy(_pix, 0, bd.Scan0, _pix.Length)
        Finally
            _bmp.UnlockBits(bd)
        End Try
        pbLive.Invalidate()
    End Sub

    Private Sub ClearImage()
        Array.Clear(_lvl, 0, _lvl.Length)
        Dim c As Color = _palette(0)
        For i As Integer = 0 To _pix.Length - 4 Step 4
            _pix(i) = c.B
            _pix(i + 1) = c.G
            _pix(i + 2) = c.R
            _pix(i + 3) = 255
        Next
        PushToBitmap()
        lblLivePeak.Text = "Peak: -"
    End Sub

    Private Sub btnLiveClear_Click(sender As Object, e As EventArgs) Handles btnLiveClear.Click
        ClearImage()
    End Sub

    Private Sub btnLiveSave_Click(sender As Object, e As EventArgs) Handles btnLiveSave.Click
        Using dlg As New SaveFileDialog()
            dlg.Title = "Save spectrogram"
            dlg.Filter = "PNG image|*.png|JPEG image|*.jpg|Bitmap|*.bmp"
            dlg.FileName = "live-spectrogram.png"
            If dlg.ShowDialog(Me) <> DialogResult.OK Then Return
            Try
                Dim fmt As ImageFormat = ImageFormat.Png
                Select Case Path.GetExtension(dlg.FileName).ToLowerInvariant()
                    Case ".jpg", ".jpeg" : fmt = ImageFormat.Jpeg
                    Case ".bmp" : fmt = ImageFormat.Bmp
                End Select
                _bmp.Save(dlg.FileName, fmt)
            Catch ex As Exception
                MessageBox.Show(Me, "Could not save the image: " & ex.Message, "Save", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End Using
    End Sub

    ' Frequency axis drawn on top of the picture.
    Private Sub pbLive_Paint(sender As Object, e As PaintEventArgs) Handles pbLive.Paint
        If Not _ready Then Return
        Dim g As Graphics = e.Graphics
        Dim h As Integer = pbLive.ClientSize.Height
        Dim fLow As Double = FMin()
        Dim fHigh As Double = FMax()
        Dim scale As FreqScale = CurrentScale()

        Using f As New Font(Font.FontFamily, 8.0F),
              br As New SolidBrush(Color.FromArgb(230, 255, 255, 255)),
              shadow As New SolidBrush(Color.FromArgb(200, 0, 0, 0)),
              pen As New Pen(Color.FromArgb(180, 255, 255, 255))
            For i As Integer = 0 To 5
                Dim t As Double = i / 5.0
                Dim freq As Double = Sonifier.FrequencyAt(t, fLow, fHigh, scale)
                Dim y As Single = CSng((1.0 - t) * (h - 1))
                g.DrawLine(pen, 0.0F, y, 8.0F, y)
                Dim txt As String = If(freq >= 1000, (freq / 1000.0).ToString("0.0") & " kHz", CInt(freq).ToString() & " Hz")
                Dim yy As Single = Math.Min(Math.Max(y - 7.0F, 0.0F), h - 14.0F)
                g.DrawString(txt, f, shadow, 11.0F, yy + 1.0F)
                g.DrawString(txt, f, br, 10.0F, yy)
            Next
        End Using
    End Sub

#End Region

End Class
