Imports System.Drawing
Imports System.Windows.Forms

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class EditorPanel
    Inherits System.Windows.Forms.UserControl

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.flpEdTop = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnEdOpen = New System.Windows.Forms.Button()
        Me.btnEdFromSpec = New System.Windows.Forms.Button()
        Me.btnEdUndo = New System.Windows.Forms.Button()
        Me.btnEdClear = New System.Windows.Forms.Button()
        Me.btnEdSave = New System.Windows.Forms.Button()
        Me.btnEdSend = New System.Windows.Forms.Button()
        Me.grpEdTool = New System.Windows.Forms.GroupBox()
        Me.flpEdTool = New System.Windows.Forms.FlowLayoutPanel()
        Me.rdoEdPaint = New System.Windows.Forms.RadioButton()
        Me.rdoEdErase = New System.Windows.Forms.RadioButton()
        Me.lblEdBrush = New System.Windows.Forms.Label()
        Me.nudEdBrush = New System.Windows.Forms.NumericUpDown()
        Me.lblEdLevel = New System.Windows.Forms.Label()
        Me.nudEdLevel = New System.Windows.Forms.NumericUpDown()
        Me.pbEdit = New System.Windows.Forms.PictureBox()
        Me.lblEdHelp = New System.Windows.Forms.Label()
        Me.flpEdTop.SuspendLayout()
        Me.grpEdTool.SuspendLayout()
        Me.flpEdTool.SuspendLayout()
        CType(Me.nudEdBrush, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nudEdLevel, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pbEdit, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pbEdit
        '
        Me.pbEdit.BackColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(32, Byte), Integer))
        Me.pbEdit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pbEdit.Cursor = System.Windows.Forms.Cursors.Cross
        Me.pbEdit.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pbEdit.Name = "pbEdit"
        Me.pbEdit.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pbEdit.TabStop = False
        '
        'lblEdHelp
        '
        Me.lblEdHelp.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.lblEdHelp.Name = "lblEdHelp"
        Me.lblEdHelp.Size = New System.Drawing.Size(100, 30)
        Me.lblEdHelp.Text = "Draw bright shapes to add sound and erase to remove it. Then press 'Send to Image >> Sound' to hear your edit."
        Me.lblEdHelp.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'flpEdTop
        '
        Me.flpEdTop.Controls.Add(Me.btnEdOpen)
        Me.flpEdTop.Controls.Add(Me.btnEdFromSpec)
        Me.flpEdTop.Controls.Add(Me.btnEdUndo)
        Me.flpEdTop.Controls.Add(Me.btnEdClear)
        Me.flpEdTop.Controls.Add(Me.btnEdSave)
        Me.flpEdTop.Controls.Add(Me.btnEdSend)
        Me.flpEdTop.Dock = System.Windows.Forms.DockStyle.Top
        Me.flpEdTop.Name = "flpEdTop"
        Me.flpEdTop.Size = New System.Drawing.Size(900, 48)
        Me.flpEdTop.TabIndex = 0
        '
        'btnEdOpen
        '
        Me.btnEdOpen.Name = "btnEdOpen"
        Me.btnEdOpen.Size = New System.Drawing.Size(130, 38)
        Me.btnEdOpen.TabIndex = 0
        Me.btnEdOpen.Text = "Open image..."
        Me.btnEdOpen.UseVisualStyleBackColor = True
        '
        'btnEdFromSpec
        '
        Me.btnEdFromSpec.Name = "btnEdFromSpec"
        Me.btnEdFromSpec.Size = New System.Drawing.Size(230, 38)
        Me.btnEdFromSpec.TabIndex = 1
        Me.btnEdFromSpec.Text = "Load spectrogram of loaded sound"
        Me.btnEdFromSpec.UseVisualStyleBackColor = True
        '
        'btnEdUndo
        '
        Me.btnEdUndo.Name = "btnEdUndo"
        Me.btnEdUndo.Size = New System.Drawing.Size(90, 38)
        Me.btnEdUndo.TabIndex = 2
        Me.btnEdUndo.Text = "Undo"
        Me.btnEdUndo.UseVisualStyleBackColor = True
        '
        'btnEdClear
        '
        Me.btnEdClear.Name = "btnEdClear"
        Me.btnEdClear.Size = New System.Drawing.Size(110, 38)
        Me.btnEdClear.TabIndex = 3
        Me.btnEdClear.Text = "Clear (black)"
        Me.btnEdClear.UseVisualStyleBackColor = True
        '
        'btnEdSave
        '
        Me.btnEdSave.Name = "btnEdSave"
        Me.btnEdSave.Size = New System.Drawing.Size(120, 38)
        Me.btnEdSave.TabIndex = 4
        Me.btnEdSave.Text = "Save image..."
        Me.btnEdSave.UseVisualStyleBackColor = True
        '
        'btnEdSend
        '
        Me.btnEdSend.Name = "btnEdSend"
        Me.btnEdSend.Size = New System.Drawing.Size(210, 38)
        Me.btnEdSend.TabIndex = 5
        Me.btnEdSend.Text = "Send to Image >> Sound"
        Me.btnEdSend.UseVisualStyleBackColor = True
        '
        'grpEdTool
        '
        Me.grpEdTool.Controls.Add(Me.flpEdTool)
        Me.grpEdTool.Dock = System.Windows.Forms.DockStyle.Top
        Me.grpEdTool.Name = "grpEdTool"
        Me.grpEdTool.Size = New System.Drawing.Size(900, 56)
        Me.grpEdTool.TabStop = False
        Me.grpEdTool.Text = "Brush"
        '
        'flpEdTool
        '
        Me.flpEdTool.Controls.Add(Me.rdoEdPaint)
        Me.flpEdTool.Controls.Add(Me.rdoEdErase)
        Me.flpEdTool.Controls.Add(Me.lblEdBrush)
        Me.flpEdTool.Controls.Add(Me.nudEdBrush)
        Me.flpEdTool.Controls.Add(Me.lblEdLevel)
        Me.flpEdTool.Controls.Add(Me.nudEdLevel)
        Me.flpEdTool.Dock = System.Windows.Forms.DockStyle.Fill
        Me.flpEdTool.Name = "flpEdTool"
        Me.flpEdTool.TabIndex = 0
        '
        'rdoEdPaint
        '
        Me.rdoEdPaint.AutoSize = True
        Me.rdoEdPaint.Checked = True
        Me.rdoEdPaint.Name = "rdoEdPaint"
        Me.rdoEdPaint.TabIndex = 0
        Me.rdoEdPaint.TabStop = True
        Me.rdoEdPaint.Text = "Paint (adds sound)"
        Me.rdoEdPaint.UseVisualStyleBackColor = True
        '
        'rdoEdErase
        '
        Me.rdoEdErase.AutoSize = True
        Me.rdoEdErase.Name = "rdoEdErase"
        Me.rdoEdErase.TabIndex = 1
        Me.rdoEdErase.Text = "Erase (silence)"
        Me.rdoEdErase.UseVisualStyleBackColor = True
        '
        'lblEdBrush
        '
        Me.lblEdBrush.AutoSize = True
        Me.lblEdBrush.Margin = New System.Windows.Forms.Padding(16, 5, 3, 0)
        Me.lblEdBrush.Name = "lblEdBrush"
        Me.lblEdBrush.Text = "Brush size (px)"
        '
        'nudEdBrush
        '
        Me.nudEdBrush.Maximum = New Decimal(New Integer() {400, 0, 0, 0})
        Me.nudEdBrush.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.nudEdBrush.Name = "nudEdBrush"
        Me.nudEdBrush.Size = New System.Drawing.Size(70, 23)
        Me.nudEdBrush.TabIndex = 2
        Me.nudEdBrush.Value = New Decimal(New Integer() {12, 0, 0, 0})
        '
        'lblEdLevel
        '
        Me.lblEdLevel.AutoSize = True
        Me.lblEdLevel.Margin = New System.Windows.Forms.Padding(16, 5, 3, 0)
        Me.lblEdLevel.Name = "lblEdLevel"
        Me.lblEdLevel.Text = "Loudness of paint (%)"
        '
        'nudEdLevel
        '
        Me.nudEdLevel.Increment = New Decimal(New Integer() {5, 0, 0, 0})
        Me.nudEdLevel.Maximum = New Decimal(New Integer() {100, 0, 0, 0})
        Me.nudEdLevel.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.nudEdLevel.Name = "nudEdLevel"
        Me.nudEdLevel.Size = New System.Drawing.Size(70, 23)
        Me.nudEdLevel.TabIndex = 3
        Me.nudEdLevel.Value = New Decimal(New Integer() {100, 0, 0, 0})
        '
        'EditorPanel
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.pbEdit)
        Me.Controls.Add(Me.lblEdHelp)
        Me.Controls.Add(Me.grpEdTool)
        Me.Controls.Add(Me.flpEdTop)
        Me.Name = "EditorPanel"
        Me.Size = New System.Drawing.Size(900, 540)
        Me.flpEdTop.ResumeLayout(False)
        Me.grpEdTool.ResumeLayout(False)
        Me.flpEdTool.ResumeLayout(False)
        Me.flpEdTool.PerformLayout()
        CType(Me.nudEdBrush, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nudEdLevel, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pbEdit, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents flpEdTop As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents btnEdOpen As System.Windows.Forms.Button
    Friend WithEvents btnEdFromSpec As System.Windows.Forms.Button
    Friend WithEvents btnEdUndo As System.Windows.Forms.Button
    Friend WithEvents btnEdClear As System.Windows.Forms.Button
    Friend WithEvents btnEdSave As System.Windows.Forms.Button
    Friend WithEvents btnEdSend As System.Windows.Forms.Button
    Friend WithEvents grpEdTool As System.Windows.Forms.GroupBox
    Friend WithEvents flpEdTool As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents rdoEdPaint As System.Windows.Forms.RadioButton
    Friend WithEvents rdoEdErase As System.Windows.Forms.RadioButton
    Friend WithEvents lblEdBrush As System.Windows.Forms.Label
    Friend WithEvents nudEdBrush As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblEdLevel As System.Windows.Forms.Label
    Friend WithEvents nudEdLevel As System.Windows.Forms.NumericUpDown
    Friend WithEvents pbEdit As System.Windows.Forms.PictureBox
    Friend WithEvents lblEdHelp As System.Windows.Forms.Label

End Class
