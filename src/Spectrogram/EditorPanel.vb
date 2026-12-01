Option Strict On
Option Explicit On

Imports System.Collections.Generic
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Drawing.Imaging
Imports System.IO
Imports System.Threading.Tasks
Imports System.Windows.Forms

''' <summary>Paint / erase on a spectrogram (or any picture), then send it back to be turned into sound.</summary>
Public Class EditorPanel

    ''' <summary>Raised when the user presses "Send to Image >> Sound".</summary>
    Public Event SendToSound(bmp As Bitmap, fromSpectrogram As Boolean)

    ''' <summary>Raised when the user asks for the spectrogram of the sound loaded on the Sound >> Image tab.</summary>
    Public Event RequestSpectrogram()

    Private Const MaxUndo As Integer = 20

    Private _img As Bitmap
    Private ReadOnly _undo As New Stack(Of Bitmap)()
    Private _drawing As Boolean
    Private _last As PointF
    Private _fromSpectrogram As Boolean

    Private Sub EditorPanel_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If DesignMode Then Return
        UpdateButtons()
    End Sub

    Private Sub EditorPanel_Disposed(sender As Object, e As EventArgs) Handles Me.Disposed
        pbEdit.Image = Nothing
        _img?.Dispose()
        For Each b As Bitmap In _undo
            b.Dispose()
        Next
        _undo.Clear()
    End Sub

#Region "Image handling"

    ''' <summary>Replaces the picture being edited. The panel takes ownership of the bitmap.</summary>
    Public Sub SetImage(bmp As Bitmap, isSpectrogram As Boolean)
        Dim copy As New Bitmap(bmp.Width, bmp.Height, PixelFormat.Format32bppArgb)
        Using g As Graphics = Graphics.FromImage(copy)
            g.DrawImageUnscaled(bmp, 0, 0)
        End Using
        bmp.Dispose()

        ClearUndo()
        pbEdit.Image = Nothing
        _img?.Dispose()
        _img = copy
        _fromSpectrogram = isSpectrogram
        pbEdit.Image = _img
        UpdateButtons()
    End Sub

    ''' <summary>Opens an image file for editing (also used for drag and drop).</summary>
    Public Async Function LoadFileAsync(path As String) As Task
        Try
            Dim bmp As Bitmap = Await Task.Run(Function() ImageLoader.LoadBitmap(path))
            SetImage(bmp, False)
        Catch ex As Exception
            MessageBox.Show(Me, "Could not open the image: " & ex.Message, "Editor", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Function

    Private Sub UpdateButtons()
        Dim has As Boolean = _img IsNot Nothing
        btnEdUndo.Enabled = _undo.Count > 0
        btnEdClear.Enabled = has
        btnEdSave.Enabled = has
        btnEdSend.Enabled = has
    End Sub

    Private Sub ClearUndo()
        For Each b As Bitmap In _undo
            b.Dispose()
        Next
        _undo.Clear()
    End Sub

    Private Sub PushUndo()
        If _img Is Nothing Then Return
        _undo.Push(New Bitmap(_img))
        If _undo.Count > MaxUndo Then
            ' drop the oldest entry
            Dim items As Bitmap() = _undo.ToArray()   ' newest first
            _undo.Clear()
            items(items.Length - 1).Dispose()
            For i As Integer = items.Length - 2 To 0 Step -1
                _undo.Push(items(i))
            Next
        End If
        UpdateButtons()
    End Sub

    Private Async Sub btnEdOpen_Click(sender As Object, e As EventArgs) Handles btnEdOpen.Click
        Using dlg As New OpenFileDialog()
            dlg.Title = "Open image"
            dlg.Filter = ImageLoader.OpenFilter
            If dlg.ShowDialog(Me) <> DialogResult.OK Then Return
            Await LoadFileAsync(dlg.FileName)
        End Using
    End Sub

    Private Sub btnEdFromSpec_Click(sender As Object, e As EventArgs) Handles btnEdFromSpec.Click
        RaiseEvent RequestSpectrogram()
    End Sub

    Private Sub btnEdUndo_Click(sender As Object, e As EventArgs) Handles btnEdUndo.Click
        If _undo.Count = 0 Then Return
        Dim prev As Bitmap = _undo.Pop()
        pbEdit.Image = Nothing
        _img?.Dispose()
        _img = prev
        pbEdit.Image = _img
        UpdateButtons()
    End Sub

    Private Sub btnEdClear_Click(sender As Object, e As EventArgs) Handles btnEdClear.Click
        If _img Is Nothing Then Return
        PushUndo()
        Using g As Graphics = Graphics.FromImage(_img)
            g.Clear(Color.Black)
        End Using
        pbEdit.Invalidate()
    End Sub

    Private Sub btnEdSave_Click(sender As Object, e As EventArgs) Handles btnEdSave.Click
        If _img Is Nothing Then Return
        Using dlg As New SaveFileDialog()
            dlg.Title = "Save image"
            dlg.Filter = "PNG image|*.png|JPEG image|*.jpg|Bitmap|*.bmp"
            dlg.FileName = "edited-spectrogram.png"
            If dlg.ShowDialog(Me) <> DialogResult.OK Then Return
            Try
                Dim fmt As ImageFormat = ImageFormat.Png
                Select Case Path.GetExtension(dlg.FileName).ToLowerInvariant()
                    Case ".jpg", ".jpeg" : fmt = ImageFormat.Jpeg
                    Case ".bmp" : fmt = ImageFormat.Bmp
                End Select
                _img.Save(dlg.FileName, fmt)
            Catch ex As Exception
                MessageBox.Show(Me, "Could not save the image: " & ex.Message, "Save", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End Using
    End Sub

    Private Sub btnEdSend_Click(sender As Object, e As EventArgs) Handles btnEdSend.Click
        If _img Is Nothing Then Return
        RaiseEvent SendToSound(New Bitmap(_img), _fromSpectrogram)
    End Sub

#End Region

#Region "Painting"

    ' Converts a mouse position (picture box coordinates, Zoom mode) to image pixel coordinates.
    Private Function ToImagePoint(p As Point) As PointF
        Dim cw As Single = pbEdit.ClientSize.Width
        Dim ch As Single = pbEdit.ClientSize.Height
        Dim s As Single = Math.Min(cw / _img.Width, ch / _img.Height)
        Dim ox As Single = (cw - _img.Width * s) / 2.0F
        Dim oy As Single = (ch - _img.Height * s) / 2.0F
        Return New PointF((p.X - ox) / s, (p.Y - oy) / s)
    End Function

    Private Sub DrawTo(target As PointF)
        Dim v As Integer = If(rdoEdErase.Checked, 0, CInt(Math.Round(CDbl(nudEdLevel.Value) * 255.0 / 100.0)))
        Dim size As Single = CSng(nudEdBrush.Value)
        Using g As Graphics = Graphics.FromImage(_img)
            g.SmoothingMode = SmoothingMode.AntiAlias
            Using pen As New Pen(Color.FromArgb(v, v, v), size),
                  br As New SolidBrush(Color.FromArgb(v, v, v))
                pen.StartCap = LineCap.Round
                pen.EndCap = LineCap.Round
                g.DrawLine(pen, _last, target)
                g.FillEllipse(br, target.X - size / 2.0F, target.Y - size / 2.0F, size, size)
            End Using
        End Using
        _last = target
        pbEdit.Invalidate()
    End Sub

    Private Sub pbEdit_MouseDown(sender As Object, e As MouseEventArgs) Handles pbEdit.MouseDown
        If _img Is Nothing OrElse e.Button <> MouseButtons.Left Then Return
        PushUndo()
        _drawing = True
        pbEdit.Capture = True
        _last = ToImagePoint(e.Location)
        DrawTo(_last)
    End Sub

    Private Sub pbEdit_MouseMove(sender As Object, e As MouseEventArgs) Handles pbEdit.MouseMove
        If Not _drawing OrElse _img Is Nothing Then Return
        DrawTo(ToImagePoint(e.Location))
    End Sub

    Private Sub pbEdit_MouseUp(sender As Object, e As MouseEventArgs) Handles pbEdit.MouseUp
        _drawing = False
        pbEdit.Capture = False
    End Sub

#End Region

End Class
