Imports System.Drawing
Imports System.Windows.Forms

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class BatchPanel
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
        Me.tlpBatch = New System.Windows.Forms.TableLayoutPanel()
        Me.lblBatchMode = New System.Windows.Forms.Label()
        Me.flpBatchMode = New System.Windows.Forms.FlowLayoutPanel()
        Me.rdoBatchImg = New System.Windows.Forms.RadioButton()
        Me.rdoBatchAud = New System.Windows.Forms.RadioButton()
        Me.lblBatchIn = New System.Windows.Forms.Label()
        Me.txtBatchIn = New System.Windows.Forms.TextBox()
        Me.btnBatchIn = New System.Windows.Forms.Button()
        Me.lblBatchOut = New System.Windows.Forms.Label()
        Me.txtBatchOut = New System.Windows.Forms.TextBox()
        Me.btnBatchOut = New System.Windows.Forms.Button()
        Me.chkBatchAxes = New System.Windows.Forms.CheckBox()
        Me.lblBatchNote = New System.Windows.Forms.Label()
        Me.flpBatchButtons = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnBatchStart = New System.Windows.Forms.Button()
        Me.btnBatchCancel = New System.Windows.Forms.Button()
        Me.prgBatch = New System.Windows.Forms.ProgressBar()
        Me.lstBatch = New System.Windows.Forms.ListBox()
        Me.tlpBatch.SuspendLayout()
        Me.flpBatchMode.SuspendLayout()
        Me.flpBatchButtons.SuspendLayout()
        Me.SuspendLayout()
        '
        'lstBatch
        '
        Me.lstBatch.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lstBatch.FormattingEnabled = True
        Me.lstBatch.HorizontalScrollbar = True
        Me.lstBatch.Name = "lstBatch"
        Me.lstBatch.TabIndex = 1
        '
        'tlpBatch
        '
        Me.tlpBatch.AutoSize = True
        Me.tlpBatch.ColumnCount = 3
        Me.tlpBatch.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110.0!))
        Me.tlpBatch.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpBatch.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120.0!))
        Me.tlpBatch.Controls.Add(Me.lblBatchMode, 0, 0)
        Me.tlpBatch.Controls.Add(Me.flpBatchMode, 1, 0)
        Me.tlpBatch.Controls.Add(Me.lblBatchIn, 0, 1)
        Me.tlpBatch.Controls.Add(Me.txtBatchIn, 1, 1)
        Me.tlpBatch.Controls.Add(Me.btnBatchIn, 2, 1)
        Me.tlpBatch.Controls.Add(Me.lblBatchOut, 0, 2)
        Me.tlpBatch.Controls.Add(Me.txtBatchOut, 1, 2)
        Me.tlpBatch.Controls.Add(Me.btnBatchOut, 2, 2)
        Me.tlpBatch.Controls.Add(Me.chkBatchAxes, 1, 3)
        Me.tlpBatch.Controls.Add(Me.lblBatchNote, 1, 4)
        Me.tlpBatch.Controls.Add(Me.flpBatchButtons, 1, 5)
        Me.tlpBatch.Controls.Add(Me.prgBatch, 0, 6)
        Me.tlpBatch.Dock = System.Windows.Forms.DockStyle.Top
        Me.tlpBatch.Name = "tlpBatch"
        Me.tlpBatch.Padding = New System.Windows.Forms.Padding(8)
        Me.tlpBatch.RowCount = 7
        Me.tlpBatch.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.tlpBatch.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.tlpBatch.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.tlpBatch.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.tlpBatch.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.tlpBatch.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.tlpBatch.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.tlpBatch.Size = New System.Drawing.Size(900, 230)
        Me.tlpBatch.TabIndex = 0
        '
        'lblBatchMode
        '
        Me.lblBatchMode.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblBatchMode.AutoSize = True
        Me.lblBatchMode.Name = "lblBatchMode"
        Me.lblBatchMode.Text = "Mode"
        '
        'flpBatchMode
        '
        Me.flpBatchMode.AutoSize = True
        Me.tlpBatch.SetColumnSpan(Me.flpBatchMode, 2)
        Me.flpBatchMode.Controls.Add(Me.rdoBatchImg)
        Me.flpBatchMode.Controls.Add(Me.rdoBatchAud)
        Me.flpBatchMode.Name = "flpBatchMode"
        Me.flpBatchMode.TabIndex = 0
        '
        'rdoBatchImg
        '
        Me.rdoBatchImg.AutoSize = True
        Me.rdoBatchImg.Checked = True
        Me.rdoBatchImg.Name = "rdoBatchImg"
        Me.rdoBatchImg.TabIndex = 0
        Me.rdoBatchImg.TabStop = True
        Me.rdoBatchImg.Text = "Images  >>  WAV sounds"
        Me.rdoBatchImg.UseVisualStyleBackColor = True
        '
        'rdoBatchAud
        '
        Me.rdoBatchAud.AutoSize = True
        Me.rdoBatchAud.Name = "rdoBatchAud"
        Me.rdoBatchAud.TabIndex = 1
        Me.rdoBatchAud.Text = "Audio files  >>  spectrogram images (PNG)"
        Me.rdoBatchAud.UseVisualStyleBackColor = True
        '
        'lblBatchIn
        '
        Me.lblBatchIn.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblBatchIn.AutoSize = True
        Me.lblBatchIn.Name = "lblBatchIn"
        Me.lblBatchIn.Text = "Input folder"
        '
        'txtBatchIn
        '
        Me.txtBatchIn.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtBatchIn.Name = "txtBatchIn"
        Me.txtBatchIn.TabIndex = 1
        '
        'btnBatchIn
        '
        Me.btnBatchIn.Name = "btnBatchIn"
        Me.btnBatchIn.Size = New System.Drawing.Size(110, 30)
        Me.btnBatchIn.TabIndex = 2
        Me.btnBatchIn.Text = "Browse..."
        Me.btnBatchIn.UseVisualStyleBackColor = True
        '
        'lblBatchOut
        '
        Me.lblBatchOut.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblBatchOut.AutoSize = True
        Me.lblBatchOut.Name = "lblBatchOut"
        Me.lblBatchOut.Text = "Output folder"
        '
        'txtBatchOut
        '
        Me.txtBatchOut.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtBatchOut.Name = "txtBatchOut"
        Me.txtBatchOut.TabIndex = 3
        '
        'btnBatchOut
        '
        Me.btnBatchOut.Name = "btnBatchOut"
        Me.btnBatchOut.Size = New System.Drawing.Size(110, 30)
        Me.btnBatchOut.TabIndex = 4
        Me.btnBatchOut.Text = "Browse..."
        Me.btnBatchOut.UseVisualStyleBackColor = True
        '
        'chkBatchAxes
        '
        Me.chkBatchAxes.AutoSize = True
        Me.tlpBatch.SetColumnSpan(Me.chkBatchAxes, 2)
        Me.chkBatchAxes.Name = "chkBatchAxes"
        Me.chkBatchAxes.TabIndex = 5
        Me.chkBatchAxes.Text = "Draw axes and legend on the images (audio >> image only)"
        Me.chkBatchAxes.UseVisualStyleBackColor = True
        '
        'lblBatchNote
        '
        Me.lblBatchNote.AutoSize = True
        Me.tlpBatch.SetColumnSpan(Me.lblBatchNote, 2)
        Me.lblBatchNote.Name = "lblBatchNote"
        Me.lblBatchNote.Padding = New System.Windows.Forms.Padding(0, 4, 0, 4)
        Me.lblBatchNote.Text = "Every file uses the current settings of the Image >> Sound tab (images) or the Sound >> Image tab (audio). Existing files with the same name are replaced."
        '
        'flpBatchButtons
        '
        Me.flpBatchButtons.AutoSize = True
        Me.tlpBatch.SetColumnSpan(Me.flpBatchButtons, 2)
        Me.flpBatchButtons.Controls.Add(Me.btnBatchStart)
        Me.flpBatchButtons.Controls.Add(Me.btnBatchCancel)
        Me.flpBatchButtons.Name = "flpBatchButtons"
        Me.flpBatchButtons.TabIndex = 6
        '
        'btnBatchStart
        '
        Me.btnBatchStart.Name = "btnBatchStart"
        Me.btnBatchStart.Size = New System.Drawing.Size(130, 38)
        Me.btnBatchStart.TabIndex = 0
        Me.btnBatchStart.Text = "Start"
        Me.btnBatchStart.UseVisualStyleBackColor = True
        '
        'btnBatchCancel
        '
        Me.btnBatchCancel.Enabled = False
        Me.btnBatchCancel.Name = "btnBatchCancel"
        Me.btnBatchCancel.Size = New System.Drawing.Size(130, 38)
        Me.btnBatchCancel.TabIndex = 1
        Me.btnBatchCancel.Text = "Cancel"
        Me.btnBatchCancel.UseVisualStyleBackColor = True
        '
        'prgBatch
        '
        Me.tlpBatch.SetColumnSpan(Me.prgBatch, 3)
        Me.prgBatch.Dock = System.Windows.Forms.DockStyle.Fill
        Me.prgBatch.Name = "prgBatch"
        Me.prgBatch.Size = New System.Drawing.Size(100, 18)
        Me.prgBatch.TabIndex = 7
        '
        'BatchPanel
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.lstBatch)
        Me.Controls.Add(Me.tlpBatch)
        Me.Name = "BatchPanel"
        Me.Size = New System.Drawing.Size(900, 540)
        Me.tlpBatch.ResumeLayout(False)
        Me.tlpBatch.PerformLayout()
        Me.flpBatchMode.ResumeLayout(False)
        Me.flpBatchMode.PerformLayout()
        Me.flpBatchButtons.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents tlpBatch As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents lblBatchMode As System.Windows.Forms.Label
    Friend WithEvents flpBatchMode As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents rdoBatchImg As System.Windows.Forms.RadioButton
    Friend WithEvents rdoBatchAud As System.Windows.Forms.RadioButton
    Friend WithEvents lblBatchIn As System.Windows.Forms.Label
    Friend WithEvents txtBatchIn As System.Windows.Forms.TextBox
    Friend WithEvents btnBatchIn As System.Windows.Forms.Button
    Friend WithEvents lblBatchOut As System.Windows.Forms.Label
    Friend WithEvents txtBatchOut As System.Windows.Forms.TextBox
    Friend WithEvents btnBatchOut As System.Windows.Forms.Button
    Friend WithEvents chkBatchAxes As System.Windows.Forms.CheckBox
    Friend WithEvents lblBatchNote As System.Windows.Forms.Label
    Friend WithEvents flpBatchButtons As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents btnBatchStart As System.Windows.Forms.Button
    Friend WithEvents btnBatchCancel As System.Windows.Forms.Button
    Friend WithEvents prgBatch As System.Windows.Forms.ProgressBar
    Friend WithEvents lstBatch As System.Windows.Forms.ListBox

End Class
