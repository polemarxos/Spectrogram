Option Strict On
Option Explicit On

Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Drawing.Imaging
Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Text
Imports System.Threading
Imports System.Threading.Tasks

#Region "Types"

Public Enum FreqScale
    Linear
    Logarithmic
End Enum

Public Enum MagnitudeMode
    Linear
    Decibel
End Enum

Public Enum ColorMapKind
    Grayscale
    Fire
    Rainbow
    Viridis
    Magma
    Inferno
End Enum

Public Class AudioData
    Public Property SampleRate As Integer
    Public Property Samples As Single()
End Class

Public Class ImageToSoundOptions
    Public Property DurationSeconds As Double = 10
    Public Property SampleRate As Integer = 44100
    Public Property MinFrequency As Double = 100
    Public Property MaxFrequency As Double = 12000
    Public Property Rows As Integer = 256
    Public Property Scale As FreqScale = FreqScale.Linear
    Public Property Invert As Boolean = False
    Public Property ColorMode As Boolean = False
End Class

Public Class SoundToImageOptions
    Public Property FftSize As Integer = 2048
    Public Property MinFrequency As Double = 20
    Public Property MaxFrequency As Double = 12000
    Public Property Width As Integer = 1024
    Public Property Height As Integer = 512
    Public Property Scale As FreqScale = FreqScale.Linear
    Public Property Magnitude As MagnitudeMode = MagnitudeMode.Linear
    Public Property DynamicRangeDb As Double = 60
    Public Property ColorMap As ColorMapKind = ColorMapKind.Grayscale
    Public Property ColorMode As Boolean = False
End Class

#End Region

#Region "WAV file I/O"

Public Module WavFile

    ''' <summary>Reads a PCM (8/16/24/32-bit) or IEEE-float WAV file and mixes it down to mono.</summary>
    Public Function ReadWav(path As String) As AudioData
        Dim fmtTag As Integer = 0
        Dim channels As Integer = 0
        Dim rate As Integer = 0
        Dim bits As Integer = 0
        Dim data As Byte() = Nothing

        Using fs As New FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read)
            Using br As New BinaryReader(fs, Encoding.ASCII)
                If fs.Length < 12 OrElse Encoding.ASCII.GetString(br.ReadBytes(4)) <> "RIFF" Then
                    Throw New InvalidDataException("This is not a RIFF/WAV file.")
                End If
                br.ReadInt32()
                If Encoding.ASCII.GetString(br.ReadBytes(4)) <> "WAVE" Then
                    Throw New InvalidDataException("This is not a WAVE file.")
                End If

                While fs.Position + 8 <= fs.Length
                    Dim id As String = Encoding.ASCII.GetString(br.ReadBytes(4))
                    Dim size As Long = CLng(br.ReadUInt32())
                    Dim bodyStart As Long = fs.Position
                    Dim chunkEnd As Long = Math.Min(bodyStart + size + (size And 1L), fs.Length)

                    If id = "fmt " Then
                        fmtTag = br.ReadUInt16()
                        channels = br.ReadUInt16()
                        rate = br.ReadInt32()
                        br.ReadInt32()
                        br.ReadUInt16()
                        bits = br.ReadUInt16()
                        If fmtTag = 65534 AndAlso size >= 26 Then
                            br.ReadUInt16()
                            br.ReadUInt16()
                            br.ReadInt32()
                            fmtTag = br.ReadUInt16()
                        End If
                    ElseIf id = "data" Then
                        Dim len As Long = Math.Min(size, fs.Length - bodyStart)
                        data = br.ReadBytes(CInt(len))
                    End If

                    fs.Position = chunkEnd
                End While
            End Using
        End Using

        If data Is Nothing OrElse channels < 1 OrElse rate < 1 Then
            Throw New InvalidDataException("The WAV file is missing its format or data chunk.")
        End If
        If Not (fmtTag = 1 OrElse fmtTag = 3) Then
            Throw New NotSupportedException("Only PCM and IEEE-float WAV files are supported (compressed WAVs are not).")
        End If
        If fmtTag = 1 AndAlso Not (bits = 8 OrElse bits = 16 OrElse bits = 24 OrElse bits = 32) Then
            Throw New NotSupportedException("Unsupported PCM bit depth: " & bits.ToString() & ".")
        End If
        If fmtTag = 3 AndAlso Not (bits = 32 OrElse bits = 64) Then
            Throw New NotSupportedException("Unsupported float bit depth: " & bits.ToString() & ".")
        End If

        Dim bytesPer As Integer = bits \ 8
        Dim frameSize As Integer = bytesPer * channels
        Dim frames As Integer = data.Length \ frameSize
        If frames < 1 Then Throw New InvalidDataException("The WAV file contains no audio.")

        Dim mono(frames - 1) As Single
        For f As Integer = 0 To frames - 1
            Dim acc As Double = 0
            Dim p As Integer = f * frameSize
            For ch As Integer = 0 To channels - 1
                acc += ReadSample(data, p + ch * bytesPer, bits, fmtTag)
            Next
            mono(f) = CSng(acc / channels)
        Next

        Return New AudioData With {.SampleRate = rate, .Samples = mono}
    End Function

    Private Function ReadSample(d As Byte(), i As Integer, bits As Integer, tag As Integer) As Double
        If tag = 3 Then
            If bits = 32 Then Return BitConverter.ToSingle(d, i)
            Return BitConverter.ToDouble(d, i)
        End If
        Select Case bits
            Case 8
                Return (d(i) - 128) / 128.0
            Case 16
                Return BitConverter.ToInt16(d, i) / 32768.0
            Case 24
                Dim v As Integer = d(i) Or (CInt(d(i + 1)) << 8) Or (CInt(d(i + 2)) << 16)
                If v >= &H800000 Then v -= &H1000000
                Return v / 8388608.0
            Case Else
                Return BitConverter.ToInt32(d, i) / 2147483648.0
        End Select
    End Function

    ''' <summary>Writes mono 16-bit PCM WAV data to a stream.</summary>
    Public Sub WriteWav(target As Stream, samples As Single(), sampleRate As Integer)
        Dim dataBytes As Integer = samples.Length * 2
        Using bw As New BinaryWriter(target, Encoding.ASCII, True)
            bw.Write(Encoding.ASCII.GetBytes("RIFF"))
            bw.Write(36 + dataBytes)
            bw.Write(Encoding.ASCII.GetBytes("WAVE"))
            bw.Write(Encoding.ASCII.GetBytes("fmt "))
            bw.Write(16)
            bw.Write(CShort(1))               ' PCM
            bw.Write(CShort(1))               ' mono
            bw.Write(sampleRate)
            bw.Write(sampleRate * 2)          ' byte rate
            bw.Write(CShort(2))               ' block align
            bw.Write(CShort(16))              ' bits per sample
            bw.Write(Encoding.ASCII.GetBytes("data"))
            bw.Write(dataBytes)

            Dim buf(dataBytes - 1) As Byte
            For i As Integer = 0 To samples.Length - 1
                Dim v As Integer = Math.Clamp(CInt(Math.Round(samples(i) * 32767.0F)), -32768, 32767)
                buf(2 * i) = CByte(v And &HFF)
                buf(2 * i + 1) = CByte((v >> 8) And &HFF)
            Next
            bw.Write(buf)
        End Using
    End Sub

End Module

#End Region

#Region "FFT"

Public Module Fft

    ''' <summary>In-place radix-2 FFT. Array length must be a power of two.</summary>
    Public Sub Transform(re As Double(), im As Double())
        Dim n As Integer = re.Length

        Dim j As Integer = 0
        For i As Integer = 1 To n - 1
            Dim bit As Integer = n >> 1
            While (j And bit) <> 0
                j = j Xor bit
                bit >>= 1
            End While
            j = j Xor bit
            If i < j Then
                Dim tr As Double = re(i) : re(i) = re(j) : re(j) = tr
                Dim ti As Double = im(i) : im(i) = im(j) : im(j) = ti
            End If
        Next

        Dim size As Integer = 2
        While size <= n
            Dim halfSize As Integer = size \ 2
            Dim ang As Double = -2.0 * Math.PI / size
            Dim wr As Double = Math.Cos(ang)
            Dim wi As Double = Math.Sin(ang)
            For start As Integer = 0 To n - 1 Step size
                Dim cr As Double = 1.0
                Dim ci As Double = 0.0
                For k As Integer = 0 To halfSize - 1
                    Dim a As Integer = start + k
                    Dim b As Integer = a + halfSize
                    Dim tr As Double = re(b) * cr - im(b) * ci
                    Dim ti As Double = re(b) * ci + im(b) * cr
                    re(b) = re(a) - tr
                    im(b) = im(a) - ti
                    re(a) += tr
                    im(a) += ti
                    Dim ncr As Double = cr * wr - ci * wi
                    ci = cr * wi + ci * wr
                    cr = ncr
                Next
            Next
            size <<= 1
        End While
    End Sub

End Module

#End Region

#Region "Converters"

Public Module Sonifier

    ''' <summary>Longest sound Image >> Sound will make (seconds).</summary>
    Public Const MaxDurationSeconds As Integer = 600

    ' Row index (0 = top of image) -> position in the frequency range (0 = lowest, 1 = highest).
    ' Colour mode uses cell-centred mapping so the three RGB bands split the range exactly in thirds.
    Friend Function RowToT(v As Integer, total As Integer, cellCentered As Boolean) As Double
        If cellCentered Then Return 1.0 - (v + 0.5) / total
        Return (total - 1 - v) / CDbl(total - 1)
    End Function

    Friend Function FrequencyAt(t As Double, fMin As Double, fMax As Double, scale As FreqScale) As Double
        If scale = FreqScale.Linear Then Return fMin + t * (fMax - fMin)
        Return fMin * Math.Pow(fMax / fMin, t)
    End Function

    ' ------------------------------------------------------------------
    '  IMAGE -> SOUND
    '  X axis = time, Y axis = frequency (top = high), brightness = loudness.
    '  Colour mode: the frequency range is split in three bands, top to bottom
    '  Blue, Green, Red, each carrying that channel of the image.
    ' ------------------------------------------------------------------
    Public Function ImageToSound(src As Bitmap, o As ImageToSoundOptions,
                                 progress As IProgress(Of Integer),
                                 ct As CancellationToken) As Single()

        Dim rate As Integer = o.SampleRate
        Dim total As Integer = CInt(Math.Round(o.DurationSeconds * rate))
        If total < 1 Then Throw New ArgumentException("Duration is too short.")
        If o.DurationSeconds > MaxDurationSeconds Then Throw New ArgumentException("Duration is too long (the limit is " & MaxDurationSeconds.ToString() & " seconds).")

        Dim colorMode As Boolean = o.ColorMode
        Dim cols As Integer = Math.Max(2, Math.Min(src.Width, 4096))
        Dim planes As Single(,,) = GetPlanes(src, cols, o.Rows)
        Dim lum As Single(,) = BuildAmplitudeGrid(planes, cols, o.Rows, colorMode, o.Invert)
        Dim rows As Integer = If(colorMode, o.Rows * 3, o.Rows)

        Dim fMin As Double = o.MinFrequency
        Dim fMax As Double = o.MaxFrequency
        Dim scale As FreqScale = o.Scale

        Dim mix(total - 1) As Single
        Dim sync As New Object()
        Dim done As Integer = 0
        ' Every worker keeps its own full-length buffer, so long sounds use fewer workers to stay within ~1.5 GB.
        Dim bytesPerBuffer As Double = CDbl(total) * 4.0
        Dim workers As Integer = CInt(Math.Clamp(Math.Floor(1500000000.0 / bytesPerBuffer), 1.0, CDbl(Environment.ProcessorCount)))
        Dim opts As New ParallelOptions With {.CancellationToken = ct, .MaxDegreeOfParallelism = workers}

        Parallel.For(Of Single())(0, rows, opts,
            Function() New Single(total - 1) {},
            Function(r As Integer, state As ParallelLoopState, local As Single()) As Single()
                ct.ThrowIfCancellationRequested()

                Dim rowMax As Single = 0
                For c As Integer = 0 To cols - 1
                    If lum(c, r) > rowMax Then rowMax = lum(c, r)
                Next

                If rowMax >= 0.002F Then
                    Dim t As Double = RowToT(r, rows, colorMode)
                    Dim freq As Double = FrequencyAt(t, fMin, fMax, scale)
                    Dim dphi As Double = 2.0 * Math.PI * freq / rate
                    Dim rnd As New Random(r * 7919 + 13)
                    Dim phase As Double = rnd.NextDouble() * 2.0 * Math.PI

                    For c As Integer = 0 To cols - 1
                        Dim s0 As Integer = CInt((CLng(c) * total) \ cols)
                        Dim s1 As Integer = CInt((CLng(c + 1) * total) \ cols)
                        Dim len As Integer = s1 - s0
                        If len <= 0 Then Continue For

                        Dim a0 As Double = lum(c, r)
                        Dim a1 As Double = lum(Math.Min(c + 1, cols - 1), r)

                        If a0 < 0.001 AndAlso a1 < 0.001 Then
                            phase += dphi * len
                        Else
                            Dim da As Double = (a1 - a0) / len
                            Dim a As Double = a0
                            For i As Integer = s0 To s1 - 1
                                local(i) += CSng(a * Math.Sin(phase))
                                phase += dphi
                                a += da
                            Next
                        End If
                        phase = phase Mod (2.0 * Math.PI)
                    Next
                End If

                Dim pct As Integer = Interlocked.Increment(done) * 95 \ rows
                progress?.Report(pct)
                Return local
            End Function,
            Sub(local As Single())
                SyncLock sync
                    For i As Integer = 0 To total - 1
                        mix(i) += local(i)
                    Next
                End SyncLock
            End Sub)

        Dim peak As Single = 0
        For i As Integer = 0 To total - 1
            Dim v As Single = Math.Abs(mix(i))
            If v > peak Then peak = v
        Next
        If peak < 0.000000001F Then
            Throw New InvalidOperationException("The image is completely black, so there is nothing to play. Try the 'Invert' option.")
        End If

        Dim gain As Single = 0.9F / peak
        For i As Integer = 0 To total - 1
            mix(i) *= gain
        Next

        progress?.Report(100)
        Return mix
    End Function

    ' Resizes the image to w x h and returns its R, G, B planes (0..1). Index 2 of the last dimension: 0 = R, 1 = G, 2 = B.
    Private Function GetPlanes(src As Bitmap, w As Integer, h As Integer) As Single(,,)
        Dim result(w - 1, h - 1, 2) As Single

        Using tmp As New Bitmap(w, h, PixelFormat.Format32bppArgb)
            Using gfx As Graphics = Graphics.FromImage(tmp)
                gfx.Clear(Color.Black)
                gfx.InterpolationMode = InterpolationMode.HighQualityBicubic
                gfx.PixelOffsetMode = PixelOffsetMode.HighQuality
                gfx.DrawImage(src, New Rectangle(0, 0, w, h), 0, 0, src.Width, src.Height, GraphicsUnit.Pixel)
            End Using

            Dim bd As BitmapData = tmp.LockBits(New Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb)
            Try
                Dim bytes(bd.Stride * h - 1) As Byte
                Marshal.Copy(bd.Scan0, bytes, 0, bytes.Length)
                For y As Integer = 0 To h - 1
                    For x As Integer = 0 To w - 1
                        Dim i As Integer = y * bd.Stride + x * 4
                        result(x, y, 0) = bytes(i + 2) / 255.0F   ' R
                        result(x, y, 1) = bytes(i + 1) / 255.0F   ' G
                        result(x, y, 2) = bytes(i) / 255.0F       ' B
                    Next
                Next
            Finally
                tmp.UnlockBits(bd)
            End Try
        End Using

        Return result
    End Function

    ' Builds the amplitude grid (columns x rows). Grayscale: h rows. Colour: 3h rows (B on top, then G, then R).
    Private Function BuildAmplitudeGrid(p As Single(,,), w As Integer, h As Integer,
                                        colorMode As Boolean, invert As Boolean) As Single(,)
        Dim bands As Integer = If(colorMode, 3, 1)
        Dim grid(w - 1, h * bands - 1) As Single

        For x As Integer = 0 To w - 1
            For y As Integer = 0 To h - 1
                Dim r As Single = p(x, y, 0)
                Dim g As Single = p(x, y, 1)
                Dim b As Single = p(x, y, 2)
                If invert Then
                    r = 1.0F - r
                    g = 1.0F - g
                    b = 1.0F - b
                End If
                If colorMode Then
                    grid(x, y) = b
                    grid(x, h + y) = g
                    grid(x, 2 * h + y) = r
                Else
                    grid(x, y) = 0.299F * r + 0.587F * g + 0.114F * b
                End If
            Next
        Next

        Return grid
    End Function

    ' ------------------------------------------------------------------
    '  SOUND -> IMAGE
    '  Short-time Fourier transform (spectrogram) rendered as a bitmap.
    '  Colour mode reads the three RGB bands written by ImageToSound.
    ' ------------------------------------------------------------------
    Public Function AudioToImage(audio As AudioData, o As SoundToImageOptions,
                                 progress As IProgress(Of Integer),
                                 ct As CancellationToken) As Bitmap

        Dim n As Integer = o.FftSize
        Dim half As Integer = n \ 2
        Dim cols As Integer = o.Width
        Dim outH As Integer = o.Height
        Dim colorMode As Boolean = o.ColorMode
        Dim rows As Integer = If(colorMode, outH * 3, outH)
        Dim samples As Single() = audio.Samples
        Dim rate As Integer = audio.SampleRate
        Dim fMin As Double = o.MinFrequency
        Dim fMax As Double = o.MaxFrequency
        Dim scale As FreqScale = o.Scale

        Dim window(n - 1) As Double
        For k As Integer = 0 To n - 1
            window(k) = 0.5 - 0.5 * Math.Cos(2.0 * Math.PI * k / n)
        Next

        ' Pre-compute which FFT bins feed each (virtual) row.
        Dim i0(rows - 1) As Integer
        Dim i1(rows - 1) As Integer
        Dim pos(rows - 1) As Double
        Dim dt As Double = If(colorMode, 0.5 / rows, 0.5 / (rows - 1))
        For r As Integer = 0 To rows - 1
            Dim t As Double = RowToT(r, rows, colorMode)
            Dim fLo As Double = FrequencyAt(Math.Max(0.0, t - dt), fMin, fMax, scale)
            Dim fHi As Double = FrequencyAt(Math.Min(1.0, t + dt), fMin, fMax, scale)
            Dim bLo As Double = fLo * n / rate
            Dim bHi As Double = fHi * n / rate
            i0(r) = Math.Clamp(CInt(Math.Ceiling(bLo)), 0, half)
            i1(r) = Math.Clamp(CInt(Math.Floor(bHi)), 0, half)
            pos(r) = (bLo + bHi) / 2.0
        Next

        Dim mag(cols - 1, rows - 1) As Single
        Dim done As Integer = 0
        Dim opts As New ParallelOptions With {.CancellationToken = ct}

        Parallel.For(0, cols, opts,
            Sub(c As Integer)
                ct.ThrowIfCancellationRequested()

                Dim re(n - 1) As Double
                Dim im(n - 1) As Double
                Dim center As Long = CLng(Math.Floor((c + 0.5) * samples.Length / cols))
                Dim start As Long = center - half
                For k As Integer = 0 To n - 1
                    Dim idx As Long = start + k
                    If idx >= 0 AndAlso idx < samples.Length Then
                        re(k) = samples(CInt(idx)) * window(k)
                    End If
                Next

                Fft.Transform(re, im)

                Dim m(half) As Double
                For k As Integer = 0 To half
                    m(k) = Math.Sqrt(re(k) * re(k) + im(k) * im(k))
                Next

                For r As Integer = 0 To rows - 1
                    Dim v As Double
                    If i1(r) >= i0(r) Then
                        v = 0
                        For k As Integer = i0(r) To i1(r)
                            If m(k) > v Then v = m(k)
                        Next
                    Else
                        Dim p As Double = pos(r)
                        Dim ip As Integer = Math.Clamp(CInt(Math.Floor(p)), 0, half)
                        Dim ip2 As Integer = Math.Min(ip + 1, half)
                        Dim fr As Double = p - Math.Floor(p)
                        v = m(ip) * (1.0 - fr) + m(ip2) * fr
                    End If
                    mag(c, r) = CSng(v)
                Next

                Dim pct As Integer = Interlocked.Increment(done) * 90 \ cols
                progress?.Report(pct)
            End Sub)

        Dim peak As Single = 0
        For Each v As Single In mag
            If v > peak Then peak = v
        Next
        If peak <= 0 Then peak = 1

        Dim toLevel As Func(Of Single, Double) =
            Function(m As Single) As Double
                Dim norm As Double = m / peak
                Dim lv As Double
                If o.Magnitude = MagnitudeMode.Decibel Then
                    lv = 1.0 + 20.0 * Math.Log10(Math.Max(norm, 0.000000000001)) / o.DynamicRangeDb
                Else
                    lv = norm
                End If
                Return Math.Clamp(lv, 0.0, 1.0)
            End Function

        Dim palette As Color() = BuildPalette(o.ColorMap)
        Dim bmp As New Bitmap(cols, outH, PixelFormat.Format32bppArgb)
        Dim bd As BitmapData = bmp.LockBits(New Rectangle(0, 0, cols, outH), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb)
        Try
            Dim pixels(bd.Stride * outH - 1) As Byte
            For y As Integer = 0 To outH - 1
                For c As Integer = 0 To cols - 1
                    Dim i As Integer = y * bd.Stride + c * 4
                    If colorMode Then
                        pixels(i) = CByte(Math.Round(toLevel(mag(c, y)) * 255.0))               ' B (top band)
                        pixels(i + 1) = CByte(Math.Round(toLevel(mag(c, outH + y)) * 255.0))    ' G (middle band)
                        pixels(i + 2) = CByte(Math.Round(toLevel(mag(c, 2 * outH + y)) * 255.0)) ' R (bottom band)
                    Else
                        Dim col As Color = palette(CInt(Math.Round(toLevel(mag(c, y)) * 255.0)))
                        pixels(i) = col.B
                        pixels(i + 1) = col.G
                        pixels(i + 2) = col.R
                    End If
                    pixels(i + 3) = 255
                Next
            Next
            Marshal.Copy(pixels, 0, bd.Scan0, pixels.Length)
        Finally
            bmp.UnlockBits(bd)
        End Try

        progress?.Report(100)
        Return bmp
    End Function

    ' ---- colour maps ---------------------------------------------------
    Private ReadOnly ViridisStops As Integer() = {68, 1, 84, 71, 44, 122, 59, 81, 139, 44, 113, 142, 33, 144, 141, 39, 173, 129, 92, 200, 99, 170, 220, 50, 253, 231, 37}
    Private ReadOnly MagmaStops As Integer() = {0, 0, 4, 28, 16, 68, 79, 18, 123, 129, 37, 129, 181, 54, 122, 229, 80, 100, 251, 135, 97, 254, 194, 135, 252, 253, 191}
    Private ReadOnly InfernoStops As Integer() = {0, 0, 4, 31, 12, 72, 85, 15, 109, 136, 34, 106, 186, 54, 85, 227, 89, 51, 249, 140, 10, 249, 201, 50, 252, 255, 164}

    Private Function FromStops(s As Integer()) As Color()
        Dim n As Integer = s.Length \ 3
        Dim pal(255) As Color
        For i As Integer = 0 To 255
            Dim p As Double = i / 255.0 * (n - 1)
            Dim k As Integer = Math.Min(CInt(Math.Floor(p)), n - 2)
            Dim f As Double = p - k
            Dim r As Integer = CInt(Math.Round(s(3 * k) + (s(3 * k + 3) - s(3 * k)) * f))
            Dim g As Integer = CInt(Math.Round(s(3 * k + 1) + (s(3 * k + 4) - s(3 * k + 1)) * f))
            Dim b As Integer = CInt(Math.Round(s(3 * k + 2) + (s(3 * k + 5) - s(3 * k + 2)) * f))
            pal(i) = Color.FromArgb(Math.Clamp(r, 0, 255), Math.Clamp(g, 0, 255), Math.Clamp(b, 0, 255))
        Next
        Return pal
    End Function

    Friend Function BuildPalette(kind As ColorMapKind) As Color()
        Select Case kind
            Case ColorMapKind.Viridis : Return FromStops(ViridisStops)
            Case ColorMapKind.Magma : Return FromStops(MagmaStops)
            Case ColorMapKind.Inferno : Return FromStops(InfernoStops)
        End Select

        Dim pal(255) As Color
        For i As Integer = 0 To 255
            Dim v As Double = i / 255.0
            Select Case kind
                Case ColorMapKind.Grayscale
                    pal(i) = Color.FromArgb(i, i, i)
                Case ColorMapKind.Fire
                    Dim r As Integer = CInt(Math.Clamp(v * 3.0, 0.0, 1.0) * 255)
                    Dim g As Integer = CInt(Math.Clamp(v * 3.0 - 1.0, 0.0, 1.0) * 255)
                    Dim b As Integer = CInt(Math.Clamp(v * 3.0 - 2.0, 0.0, 1.0) * 255)
                    pal(i) = Color.FromArgb(r, g, b)
                Case Else
                    pal(i) = FromHsv((1.0 - v) * 240.0, 1.0, Math.Min(1.0, v * 4.0))
            End Select
        Next
        Return pal
    End Function

    Private Function FromHsv(h As Double, s As Double, v As Double) As Color
        Dim c As Double = v * s
        Dim x As Double = c * (1.0 - Math.Abs((h / 60.0) Mod 2.0 - 1.0))
        Dim m As Double = v - c
        Dim r As Double, g As Double, b As Double
        Select Case CInt(Math.Floor(h / 60.0)) Mod 6
            Case 0 : r = c : g = x : b = 0
            Case 1 : r = x : g = c : b = 0
            Case 2 : r = 0 : g = c : b = x
            Case 3 : r = 0 : g = x : b = c
            Case 4 : r = x : g = 0 : b = c
            Case Else : r = c : g = 0 : b = x
        End Select
        Return Color.FromArgb(CInt(Math.Round((r + m) * 255)), CInt(Math.Round((g + m) * 255)), CInt(Math.Round((b + m) * 255)))
    End Function

End Module

#End Region
