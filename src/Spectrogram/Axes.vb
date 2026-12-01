Option Strict On
Option Explicit On

Imports System.Collections.Generic
Imports System.Drawing
Imports System.Drawing.Imaging
Imports System.Drawing.Text
Imports System.Globalization

''' <summary>Adds frequency / time axes and a colour legend around a spectrogram bitmap (for saving or printing).</summary>
Public Module AxisRenderer

    Private ReadOnly Inv As CultureInfo = CultureInfo.InvariantCulture

    ''' <param name="src">Spectrogram produced by Sonifier.AudioToImage with the options o.</param>
    ''' <param name="durationSec">Length of the sound that was analysed.</param>
    Public Function Compose(src As Bitmap, o As SoundToImageOptions, durationSec As Double) As Bitmap
        Dim showBar As Boolean = Not o.ColorMode
        Dim marginL As Integer = 80
        Dim marginT As Integer = 20
        Dim marginB As Integer = 50
        Dim marginR As Integer = If(showBar, 110, 24)
        Dim w As Integer = src.Width
        Dim h As Integer = src.Height
        Dim dur As Double = Math.Max(durationSec, 0.001)

        Dim result As New Bitmap(w + marginL + marginR, h + marginT + marginB, PixelFormat.Format32bppArgb)
        Using g As Graphics = Graphics.FromImage(result)
            g.Clear(Color.White)
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit
            g.DrawImageUnscaled(src, marginL, marginT)

            Using font As New Font(FontFamily.GenericSansSerif, 9.0F),
                  titleFont As New Font(FontFamily.GenericSansSerif, 10.0F, FontStyle.Bold),
                  brush As New SolidBrush(Color.Black),
                  pen As New Pen(Color.Black)

                g.DrawRectangle(pen, marginL - 1, marginT - 1, w + 1, h + 1)

                ' ----- time axis -----
                Dim tStep As Double = NiceStep(dur / Math.Max(2.0, w / 100.0))
                Dim t As Double = 0
                While t <= dur + tStep * 0.001
                    Dim x As Single = CSng(marginL + t / dur * w)
                    If x > marginL + w Then x = marginL + w
                    g.DrawLine(pen, x, marginT + h, x, marginT + h + 5.0F)
                    Dim txt As String = FormatTime(t, dur)
                    Dim sz As SizeF = g.MeasureString(txt, font)
                    g.DrawString(txt, font, brush, x - sz.Width / 2.0F, marginT + h + 7.0F)
                    t += tStep
                End While
                Dim timeTitle As String = If(dur >= 120, "Time (minutes:seconds)", "Time (seconds)")
                Dim tsz As SizeF = g.MeasureString(timeTitle, titleFont)
                g.DrawString(timeTitle, titleFont, brush, marginL + (w - tsz.Width) / 2.0F, marginT + h + 26.0F)

                ' ----- frequency axis -----
                If Not o.ColorMode Then
                    For Each f As Double In FreqTicks(o.MinFrequency, o.MaxFrequency, o.Scale, h)
                        Dim y As Single = TickY(f, o, marginT, h)
                        g.DrawLine(pen, marginL - 5.0F, y, CSng(marginL), y)
                        Dim txt As String = FormatFreq(f)
                        Dim sz As SizeF = g.MeasureString(txt, font)
                        g.DrawString(txt, font, brush, marginL - 8.0F - sz.Width, y - sz.Height / 2.0F)
                    Next
                    DrawRotated(g, "Frequency", titleFont, brush, 6.0F, marginT + h / 2.0F)
                Else
                    DrawRotated(g, "Image rows (RGB colour mode)", titleFont, brush, 6.0F, marginT + h / 2.0F)
                End If

                ' ----- colour legend -----
                If showBar Then
                    DrawLegend(g, o, font, titleFont, brush, pen, marginL + w + 18, marginT, h)
                End If
            End Using
        End Using
        Return result
    End Function

    Private Sub DrawRotated(g As Graphics, text As String, font As Font, brush As Brush, x As Single, yCenter As Single)
        Dim state As Drawing2D.GraphicsState = g.Save()
        Dim sz As SizeF = g.MeasureString(text, font)
        g.TranslateTransform(x, yCenter + sz.Width / 2.0F)
        g.RotateTransform(-90.0F)
        g.DrawString(text, font, brush, 0.0F, 0.0F)
        g.Restore(state)
    End Sub

    Private Sub DrawLegend(g As Graphics, o As SoundToImageOptions, font As Font, titleFont As Font,
                           brush As Brush, pen As Pen, x As Integer, top As Integer, h As Integer)
        Dim palette As Color() = Sonifier.BuildPalette(o.ColorMap)
        Dim barW As Integer = 18
        For i As Integer = 0 To h - 1
            Dim level As Double = 1.0 - i / CDbl(Math.Max(1, h - 1))
            Using b As New SolidBrush(palette(CInt(Math.Round(level * 255.0))))
                g.FillRectangle(b, x, top + i, barW, 1)
            End Using
        Next
        g.DrawRectangle(pen, x - 1, top - 1, barW + 1, h + 1)
        g.DrawString("Level", titleFont, brush, x - 2.0F, top - 19.0F)

        If o.Magnitude = MagnitudeMode.Decibel Then
            Dim range As Double = Math.Max(1.0, o.DynamicRangeDb)
            Dim stepDb As Integer = If(range <= 30, 5, If(range <= 60, 10, 20))
            Dim db As Integer = 0
            While db >= -range
                Dim y As Single = CSng(top + (1.0 - (1.0 + db / range)) * (h - 1) + 0.5)
                g.DrawLine(pen, x + barW, y, x + barW + 4.0F, y)
                g.DrawString(db.ToString(Inv) & " dB", font, brush, x + barW + 6.0F, y - 8.0F)
                db -= stepDb
            End While
        Else
            For Each v As Double In New Double() {0.0, 0.25, 0.5, 0.75, 1.0}
                Dim y As Single = CSng(top + (1.0 - v) * (h - 1) + 0.5)
                g.DrawLine(pen, x + barW, y, x + barW + 4.0F, y)
                g.DrawString(v.ToString("0.00", Inv), font, brush, x + barW + 6.0F, y - 8.0F)
            Next
        End If
    End Sub

    Private Function TickY(f As Double, o As SoundToImageOptions, top As Integer, h As Integer) As Single
        Dim t As Double
        If o.Scale = FreqScale.Logarithmic Then
            t = Math.Log(f / o.MinFrequency) / Math.Log(o.MaxFrequency / o.MinFrequency)
        Else
            t = (f - o.MinFrequency) / (o.MaxFrequency - o.MinFrequency)
        End If
        Return CSng(top + (1.0 - t) * (h - 1) + 0.5)
    End Function

    Private Function FreqTicks(fMin As Double, fMax As Double, scale As FreqScale, heightPx As Integer) As List(Of Double)
        Dim res As New List(Of Double)()
        If fMax <= fMin Then Return res

        If scale = FreqScale.Logarithmic Then
            Dim p As Double = Math.Floor(Math.Log10(fMin))
            While Math.Pow(10.0, p) <= fMax
                For Each m As Double In New Double() {1.0, 2.0, 5.0}
                    Dim f As Double = m * Math.Pow(10.0, p)
                    If f >= fMin AndAlso f <= fMax Then res.Add(f)
                Next
                p += 1.0
            End While
        Else
            Dim stepHz As Double = NiceStep((fMax - fMin) / Math.Max(2.0, heightPx / 48.0))
            Dim f As Double = Math.Ceiling(fMin / stepHz) * stepHz
            While f <= fMax + stepHz * 0.001
                res.Add(f)
                f += stepHz
            End While
        End If
        Return res
    End Function

    Private Function NiceStep(raw As Double) As Double
        If raw <= 0 Then Return 1.0
        Dim mag As Double = Math.Pow(10.0, Math.Floor(Math.Log10(raw)))
        Dim f As Double = raw / mag
        Dim n As Double = If(f <= 1.0, 1.0, If(f <= 2.0, 2.0, If(f <= 5.0, 5.0, 10.0)))
        Return n * mag
    End Function

    Private Function FormatFreq(f As Double) As String
        If f >= 1000.0 Then Return (f / 1000.0).ToString("0.##", Inv) & " kHz"
        Return f.ToString("0.##", Inv) & " Hz"
    End Function

    Private Function FormatTime(t As Double, total As Double) As String
        If total >= 120.0 Then
            Dim s As Integer = CInt(Math.Round(t))
            Return String.Format(Inv, "{0}:{1:00}", s \ 60, s Mod 60)
        End If
        Return t.ToString("0.##", Inv)
    End Function

End Module
