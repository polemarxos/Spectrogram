Option Strict On
Option Explicit On

''' <summary>Small helpers for combining sounds (used to hide a picture inside a song).</summary>
Public Module AudioTools

    ''' <summary>Linear-interpolation sample rate conversion.</summary>
    Public Function Resample(src As Single(), srcRate As Integer, dstRate As Integer) As Single()
        If srcRate = dstRate OrElse src.Length < 2 Then Return CType(src.Clone(), Single())

        Dim n As Integer = CInt(Math.Max(1L, CLng(src.Length) * dstRate \ srcRate))
        Dim dst(n - 1) As Single
        Dim ratio As Double = srcRate / CDbl(dstRate)
        For i As Integer = 0 To n - 1
            Dim p As Double = i * ratio
            Dim i0 As Integer = Math.Min(CInt(Math.Floor(p)), src.Length - 1)
            Dim i1 As Integer = Math.Min(i0 + 1, src.Length - 1)
            Dim f As Double = p - Math.Floor(p)
            dst(i) = CSng(src(i0) * (1.0 - f) + src(i1) * f)
        Next
        Return dst
    End Function

    ''' <summary>Mixes the picture sound over the music. The music is looped or cut to the picture's length.</summary>
    ''' <param name="pictureLevel">0..1, loudness of the picture sound relative to the music.</param>
    Public Function MixPictureIntoMusic(picture As Single(), music As Single(), pictureLevel As Double) As Single()
        Dim n As Integer = picture.Length
        Dim result(n - 1) As Single

        Dim peakMusic As Single = 0
        For i As Integer = 0 To Math.Min(n, music.Length) - 1
            Dim v As Single = Math.Abs(music(i))
            If v > peakMusic Then peakMusic = v
        Next
        Dim musicGain As Single = If(peakMusic > 0.000001F, 0.7F / peakMusic, 0.0F)

        Dim peak As Single = 0
        For i As Integer = 0 To n - 1
            Dim m As Single = 0
            If music.Length > 0 Then m = music(i Mod music.Length) * musicGain
            Dim v As Single = m + picture(i) * CSng(pictureLevel)
            result(i) = v
            If Math.Abs(v) > peak Then peak = Math.Abs(v)
        Next

        If peak > 0.000001F Then
            Dim gain As Single = 0.9F / peak
            For i As Integer = 0 To n - 1
                result(i) *= gain
            Next
        End If
        Return result
    End Function

End Module
