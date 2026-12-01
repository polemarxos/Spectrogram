Option Strict On
Option Explicit On

Imports System.Drawing
Imports System.Drawing.Text
Imports System.Windows.Forms

''' <summary>Dialog that renders text (white on black) to a bitmap used as the source for image-to-sound.</summary>
Public Class TextImageForm

    ''' <summary>The rendered image after the user pressed "Use image".</summary>
    <System.ComponentModel.Browsable(False),
     System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property ResultBitmap As Bitmap

    Private _preview As Bitmap
    Private _ready As Boolean

    Private Sub TextImageForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Icon = AppIcon.Load()
        Using fonts As New InstalledFontCollection()
            For Each fam As FontFamily In fonts.Families
                cboFont.Items.Add(fam.Name)
            Next
        End Using

        Dim idx As Integer = cboFont.Items.IndexOf("Arial")
        If idx < 0 Then idx = 0
        If cboFont.Items.Count > 0 Then cboFont.SelectedIndex = idx

        _ready = True
        RenderPreview()
    End Sub

    Private Sub TextImageForm_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        pbPreview.Image = Nothing
        _preview?.Dispose()
    End Sub

    Private Sub SettingsChanged(sender As Object, e As EventArgs) Handles txtText.TextChanged,
        cboFont.SelectedIndexChanged, nudSize.ValueChanged, chkBold.CheckedChanged, chkItalic.CheckedChanged
        If _ready Then RenderPreview()
    End Sub

    Private Sub RenderPreview()
        Dim bmp As Bitmap = Nothing
        Try
            If cboFont.SelectedItem IsNot Nothing Then
                bmp = RenderText(txtText.Text, CStr(cboFont.SelectedItem), CSng(nudSize.Value),
                                 chkBold.Checked, chkItalic.Checked)
            End If
        Catch ex As Exception
            bmp = Nothing
        End Try

        pbPreview.Image = bmp
        _preview?.Dispose()
        _preview = bmp
        btnOk.Enabled = bmp IsNot Nothing
        If bmp IsNot Nothing Then
            Text = String.Format("Create image from text - {0} x {1} px", bmp.Width, bmp.Height)
        Else
            Text = "Create image from text - (nothing to draw, or too large)"
        End If
    End Sub

    Private Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
        If _preview Is Nothing Then Return
        ResultBitmap = New Bitmap(_preview)
        DialogResult = DialogResult.OK
    End Sub

    ''' <summary>Renders white text on a black background. Returns Nothing when empty or too large.</summary>
    Public Shared Function RenderText(text As String, fontName As String, sizePx As Single,
                                      bold As Boolean, italic As Boolean) As Bitmap
        If String.IsNullOrWhiteSpace(text) Then Return Nothing

        Using fam As New FontFamily(fontName)
            Dim style As FontStyle = FontStyle.Regular
            If bold Then style = style Or FontStyle.Bold
            If italic Then style = style Or FontStyle.Italic

            If Not fam.IsStyleAvailable(style) Then
                Dim candidates As FontStyle() = {FontStyle.Regular, FontStyle.Bold, FontStyle.Italic, FontStyle.Bold Or FontStyle.Italic}
                For Each cand As FontStyle In candidates
                    If fam.IsStyleAvailable(cand) Then
                        style = cand
                        Exit For
                    End If
                Next
            End If

            Using font As New Font(fam, sizePx, style, GraphicsUnit.Pixel)
                Dim fmt As StringFormat = StringFormat.GenericTypographic
                Dim size As SizeF
                Using probe As New Bitmap(1, 1)
                    Using g As Graphics = Graphics.FromImage(probe)
                        size = g.MeasureString(text, font, New PointF(0, 0), fmt)
                    End Using
                End Using

                Dim pad As Integer = CInt(Math.Ceiling(sizePx * 0.25F))
                Dim w As Integer = CInt(Math.Ceiling(size.Width)) + 2 * pad
                Dim h As Integer = CInt(Math.Ceiling(size.Height)) + 2 * pad
                If w < 8 OrElse h < 8 OrElse w > 8000 OrElse h > 4000 Then Return Nothing

                Dim bmp As New Bitmap(w, h, Imaging.PixelFormat.Format32bppArgb)
                Using g As Graphics = Graphics.FromImage(bmp)
                    g.Clear(Color.Black)
                    g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit
                    g.DrawString(text, font, Brushes.White, New PointF(pad, pad), fmt)
                End Using
                Return bmp
            End Using
        End Using
    End Function

End Class
