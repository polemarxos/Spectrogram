Imports System.Drawing
Imports System.Windows.Forms

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class TextImageForm
    Inherits System.Windows.Forms.Form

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
        Me.tlpText = New System.Windows.Forms.TableLayoutPanel()
        Me.lblText = New System.Windows.Forms.Label()
        Me.txtText = New System.Windows.Forms.TextBox()
        Me.lblFont = New System.Windows.Forms.Label()
        Me.cboFont = New System.Windows.Forms.ComboBox()
        Me.lblSize = New System.Windows.Forms.Label()
        Me.nudSize = New System.Windows.Forms.NumericUpDown()
        Me.lblStyle = New System.Windows.Forms.Label()
        Me.flpStyle = New System.Windows.Forms.FlowLayoutPanel()
        Me.chkBold = New System.Windows.Forms.CheckBox()
        Me.chkItalic = New System.Windows.Forms.CheckBox()
        Me.pbPreview = New System.Windows.Forms.PictureBox()
        Me.pnlButtons = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnCancel = New System.Windows.Forms.Button()
        Me.btnOk = New System.Windows.Forms.Button()
        Me.tlpText.SuspendLayout()
        CType(Me.nudSize, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.flpStyle.SuspendLayout()
        CType(Me.pbPreview, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlButtons.SuspendLayout()
        Me.SuspendLayout()
        '
        'tlpText
        '
        Me.tlpText.ColumnCount = 2
        Me.tlpText.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 70.0!))
        Me.tlpText.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpText.Controls.Add(Me.lblText, 0, 0)
        Me.tlpText.Controls.Add(Me.txtText, 1, 0)
        Me.tlpText.Controls.Add(Me.lblFont, 0, 1)
        Me.tlpText.Controls.Add(Me.cboFont, 1, 1)
        Me.tlpText.Controls.Add(Me.lblSize, 0, 2)
        Me.tlpText.Controls.Add(Me.nudSize, 1, 2)
        Me.tlpText.Controls.Add(Me.lblStyle, 0, 3)
        Me.tlpText.Controls.Add(Me.flpStyle, 1, 3)
        Me.tlpText.Dock = System.Windows.Forms.DockStyle.Top
        Me.tlpText.Name = "tlpText"
        Me.tlpText.Padding = New System.Windows.Forms.Padding(8, 8, 8, 0)
        Me.tlpText.RowCount = 4
        Me.tlpText.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 84.0!))
        Me.tlpText.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpText.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpText.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpText.Size = New System.Drawing.Size(700, 196)
        Me.tlpText.TabIndex = 0
        '
        'lblText
        '
        Me.lblText.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblText.AutoSize = True
        Me.lblText.Name = "lblText"
        Me.lblText.Text = "Text"
        '
        'txtText
        '
        Me.txtText.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtText.Multiline = True
        Me.txtText.Name = "txtText"
        Me.txtText.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtText.TabIndex = 0
        Me.txtText.Text = "HELLO"
        '
        'lblFont
        '
        Me.lblFont.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblFont.AutoSize = True
        Me.lblFont.Name = "lblFont"
        Me.lblFont.Text = "Font"
        '
        'cboFont
        '
        Me.cboFont.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cboFont.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboFont.Name = "cboFont"
        Me.cboFont.TabIndex = 1
        '
        'lblSize
        '
        Me.lblSize.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblSize.AutoSize = True
        Me.lblSize.Name = "lblSize"
        Me.lblSize.Text = "Size (px)"
        '
        'nudSize
        '
        Me.nudSize.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.nudSize.Increment = 8D
        Me.nudSize.Minimum = 24D
        Me.nudSize.Maximum = 600D
        Me.nudSize.Name = "nudSize"
        Me.nudSize.Size = New System.Drawing.Size(100, 23)
        Me.nudSize.TabIndex = 2
        Me.nudSize.Value = 120D
        '
        'lblStyle
        '
        Me.lblStyle.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblStyle.AutoSize = True
        Me.lblStyle.Name = "lblStyle"
        Me.lblStyle.Text = "Style"
        '
        'flpStyle
        '
        Me.flpStyle.Controls.Add(Me.chkBold)
        Me.flpStyle.Controls.Add(Me.chkItalic)
        Me.flpStyle.Dock = System.Windows.Forms.DockStyle.Fill
        Me.flpStyle.Name = "flpStyle"
        Me.flpStyle.TabIndex = 3
        '
        'chkBold
        '
        Me.chkBold.AutoSize = True
        Me.chkBold.Checked = True
        Me.chkBold.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkBold.Name = "chkBold"
        Me.chkBold.TabIndex = 0
        Me.chkBold.Text = "Bold (recommended)"
        Me.chkBold.UseVisualStyleBackColor = True
        '
        'chkItalic
        '
        Me.chkItalic.AutoSize = True
        Me.chkItalic.Name = "chkItalic"
        Me.chkItalic.TabIndex = 1
        Me.chkItalic.Text = "Italic"
        Me.chkItalic.UseVisualStyleBackColor = True
        '
        'pbPreview
        '
        Me.pbPreview.BackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(24, Byte), Integer))
        Me.pbPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pbPreview.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pbPreview.Name = "pbPreview"
        Me.pbPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pbPreview.TabStop = False
        '
        'pnlButtons
        '
        Me.pnlButtons.Controls.Add(Me.btnCancel)
        Me.pnlButtons.Controls.Add(Me.btnOk)
        Me.pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft
        Me.pnlButtons.Name = "pnlButtons"
        Me.pnlButtons.Padding = New System.Windows.Forms.Padding(8)
        Me.pnlButtons.Size = New System.Drawing.Size(700, 56)
        Me.pnlButtons.TabIndex = 2
        '
        'btnCancel
        '
        Me.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(110, 36)
        Me.btnCancel.TabIndex = 1
        Me.btnCancel.Text = "Cancel"
        Me.btnCancel.UseVisualStyleBackColor = True
        '
        'btnOk
        '
        Me.btnOk.Name = "btnOk"
        Me.btnOk.Size = New System.Drawing.Size(110, 36)
        Me.btnOk.TabIndex = 0
        Me.btnOk.Text = "Use image"
        Me.btnOk.UseVisualStyleBackColor = True
        '
        'TextImageForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.btnCancel
        Me.ClientSize = New System.Drawing.Size(700, 520)
        Me.Controls.Add(Me.pbPreview)
        Me.Controls.Add(Me.pnlButtons)
        Me.Controls.Add(Me.tlpText)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(520, 440)
        Me.Name = "TextImageForm"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Create image from text"
        Me.tlpText.ResumeLayout(False)
        Me.tlpText.PerformLayout()
        CType(Me.nudSize, System.ComponentModel.ISupportInitialize).EndInit()
        Me.flpStyle.ResumeLayout(False)
        Me.flpStyle.PerformLayout()
        CType(Me.pbPreview, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlButtons.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents tlpText As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents lblText As System.Windows.Forms.Label
    Friend WithEvents txtText As System.Windows.Forms.TextBox
    Friend WithEvents lblFont As System.Windows.Forms.Label
    Friend WithEvents cboFont As System.Windows.Forms.ComboBox
    Friend WithEvents lblSize As System.Windows.Forms.Label
    Friend WithEvents nudSize As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblStyle As System.Windows.Forms.Label
    Friend WithEvents flpStyle As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents chkBold As System.Windows.Forms.CheckBox
    Friend WithEvents chkItalic As System.Windows.Forms.CheckBox
    Friend WithEvents pbPreview As System.Windows.Forms.PictureBox
    Friend WithEvents pnlButtons As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents btnCancel As System.Windows.Forms.Button
    Friend WithEvents btnOk As System.Windows.Forms.Button

End Class
