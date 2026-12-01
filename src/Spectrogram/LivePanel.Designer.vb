Imports System.Drawing
Imports System.Windows.Forms

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class LivePanel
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
        Me.lblLiveDevice = New System.Windows.Forms.Label()
        Me.cboLiveDevice = New System.Windows.Forms.ComboBox()
        Me.lblLiveFft = New System.Windows.Forms.Label()
        Me.cboLiveFft = New System.Windows.Forms.ComboBox()
        Me.lblLiveMin = New System.Windows.Forms.Label()
        Me.nudLiveMin = New System.Windows.Forms.NumericUpDown()
        Me.lblLiveMax = New System.Windows.Forms.Label()
        Me.nudLiveMax = New System.Windows.Forms.NumericUpDown()
        Me.lblLiveScale = New System.Windows.Forms.Label()
        Me.cboLiveScale = New System.Windows.Forms.ComboBox()
        Me.lblLiveSpeed = New System.Windows.Forms.Label()
        Me.nudLiveSpeed = New System.Windows.Forms.NumericUpDown()
        Me.lblLiveFloor = New System.Windows.Forms.Label()
        Me.nudLiveFloor = New System.Windows.Forms.NumericUpDown()
        Me.lblLiveCeil = New System.Windows.Forms.Label()
        Me.nudLiveCeil = New System.Windows.Forms.NumericUpDown()
        Me.lblLiveColor = New System.Windows.Forms.Label()
        Me.cboLiveColor = New System.Windows.Forms.ComboBox()
        Me.grpLiveSettings = New System.Windows.Forms.GroupBox()
        Me.tlpLive = New System.Windows.Forms.TableLayoutPanel()
        Me.flpLiveButtons = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnLiveStart = New System.Windows.Forms.Button()
        Me.btnLiveClear = New System.Windows.Forms.Button()
        Me.btnLiveSave = New System.Windows.Forms.Button()
        Me.btnLivePause = New System.Windows.Forms.Button()
        Me.btnLiveRecord = New System.Windows.Forms.Button()
        Me.btnLiveSaveRec = New System.Windows.Forms.Button()
        Me.btnLiveSend = New System.Windows.Forms.Button()
        Me.lblLiveHover = New System.Windows.Forms.Label()
        Me.grpLiveView = New System.Windows.Forms.GroupBox()
        Me.pbLive = New System.Windows.Forms.PictureBox()
        Me.lblLivePeak = New System.Windows.Forms.Label()
        Me.grpLiveSettings.SuspendLayout()
        Me.tlpLive.SuspendLayout()
        CType(Me.nudLiveMin, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nudLiveMax, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nudLiveSpeed, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nudLiveFloor, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nudLiveCeil, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.flpLiveButtons.SuspendLayout()
        Me.grpLiveView.SuspendLayout()
        CType(Me.pbLive, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'grpLiveView
        '
        Me.grpLiveView.Controls.Add(Me.pbLive)
        Me.grpLiveView.Controls.Add(Me.lblLivePeak)
        Me.grpLiveView.Controls.Add(Me.lblLiveHover)
        Me.grpLiveView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grpLiveView.Name = "grpLiveView"
        Me.grpLiveView.Padding = New System.Windows.Forms.Padding(8)
        Me.grpLiveView.TabStop = False
        Me.grpLiveView.Text = "Live spectrogram (newest sound on the right)"
        '
        'pbLive
        '
        Me.pbLive.BackColor = System.Drawing.Color.Black
        Me.pbLive.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pbLive.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pbLive.Name = "pbLive"
        Me.pbLive.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pbLive.TabStop = False
        '
        'lblLivePeak
        '
        Me.lblLivePeak.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.lblLivePeak.Name = "lblLivePeak"
        Me.lblLivePeak.Size = New System.Drawing.Size(100, 30)
        Me.lblLivePeak.Text = "Peak: -"
        Me.lblLivePeak.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'grpLiveSettings
        '
        Me.grpLiveSettings.Controls.Add(Me.tlpLive)
        Me.grpLiveSettings.Controls.Add(Me.flpLiveButtons)
        Me.grpLiveSettings.Dock = System.Windows.Forms.DockStyle.Left
        Me.grpLiveSettings.Name = "grpLiveSettings"
        Me.grpLiveSettings.Padding = New System.Windows.Forms.Padding(8)
        Me.grpLiveSettings.Size = New System.Drawing.Size(360, 100)
        Me.grpLiveSettings.TabStop = False
        Me.grpLiveSettings.Text = "Input settings"
        '
        'tlpLive
        '
        Me.tlpLive.ColumnCount = 2
        Me.tlpLive.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55.0!))
        Me.tlpLive.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45.0!))
        Me.tlpLive.Controls.Add(Me.lblLiveDevice, 0, 0)
        Me.tlpLive.Controls.Add(Me.cboLiveDevice, 1, 0)
        Me.tlpLive.Controls.Add(Me.lblLiveFft, 0, 1)
        Me.tlpLive.Controls.Add(Me.cboLiveFft, 1, 1)
        Me.tlpLive.Controls.Add(Me.lblLiveMin, 0, 2)
        Me.tlpLive.Controls.Add(Me.nudLiveMin, 1, 2)
        Me.tlpLive.Controls.Add(Me.lblLiveMax, 0, 3)
        Me.tlpLive.Controls.Add(Me.nudLiveMax, 1, 3)
        Me.tlpLive.Controls.Add(Me.lblLiveScale, 0, 4)
        Me.tlpLive.Controls.Add(Me.cboLiveScale, 1, 4)
        Me.tlpLive.Controls.Add(Me.lblLiveSpeed, 0, 5)
        Me.tlpLive.Controls.Add(Me.nudLiveSpeed, 1, 5)
        Me.tlpLive.Controls.Add(Me.lblLiveFloor, 0, 6)
        Me.tlpLive.Controls.Add(Me.nudLiveFloor, 1, 6)
        Me.tlpLive.Controls.Add(Me.lblLiveCeil, 0, 7)
        Me.tlpLive.Controls.Add(Me.nudLiveCeil, 1, 7)
        Me.tlpLive.Controls.Add(Me.lblLiveColor, 0, 8)
        Me.tlpLive.Controls.Add(Me.cboLiveColor, 1, 8)
        Me.tlpLive.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpLive.Name = "tlpLive"
        Me.tlpLive.RowCount = 10
        Me.tlpLive.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpLive.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpLive.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpLive.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpLive.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpLive.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpLive.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpLive.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpLive.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpLive.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpLive.TabIndex = 0
        '
        'lblLiveDevice
        '
        Me.lblLiveDevice.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblLiveDevice.AutoSize = True
        Me.lblLiveDevice.Name = "lblLiveDevice"
        Me.lblLiveDevice.Text = "Input source"
        '
        'cboLiveDevice
        '
        Me.cboLiveDevice.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cboLiveDevice.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboLiveDevice.Name = "cboLiveDevice"
        Me.cboLiveDevice.TabIndex = 1
        '
        'lblLiveFft
        '
        Me.lblLiveFft.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblLiveFft.AutoSize = True
        Me.lblLiveFft.Name = "lblLiveFft"
        Me.lblLiveFft.Text = "FFT window size"
        '
        'cboLiveFft
        '
        Me.cboLiveFft.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cboLiveFft.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboLiveFft.Items.AddRange(New Object() {"1024", "2048", "4096", "8192"})
        Me.cboLiveFft.Name = "cboLiveFft"
        Me.cboLiveFft.TabIndex = 2
        '
        'lblLiveMin
        '
        Me.lblLiveMin.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblLiveMin.AutoSize = True
        Me.lblLiveMin.Name = "lblLiveMin"
        Me.lblLiveMin.Text = "Lowest frequency (Hz)"
        '
        'nudLiveMin
        '
        Me.nudLiveMin.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.nudLiveMin.Increment = 50D
        Me.nudLiveMin.Minimum = 20D
        Me.nudLiveMin.Maximum = 20000D
        Me.nudLiveMin.Value = 50D
        Me.nudLiveMin.Name = "nudLiveMin"
        Me.nudLiveMin.TabIndex = 3
        '
        'lblLiveMax
        '
        Me.lblLiveMax.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblLiveMax.AutoSize = True
        Me.lblLiveMax.Name = "lblLiveMax"
        Me.lblLiveMax.Text = "Highest frequency (Hz)"
        '
        'nudLiveMax
        '
        Me.nudLiveMax.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.nudLiveMax.Increment = 100D
        Me.nudLiveMax.Minimum = 100D
        Me.nudLiveMax.Maximum = 24000D
        Me.nudLiveMax.Value = 12000D
        Me.nudLiveMax.Name = "nudLiveMax"
        Me.nudLiveMax.TabIndex = 4
        '
        'lblLiveScale
        '
        Me.lblLiveScale.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblLiveScale.AutoSize = True
        Me.lblLiveScale.Name = "lblLiveScale"
        Me.lblLiveScale.Text = "Frequency scale"
        '
        'cboLiveScale
        '
        Me.cboLiveScale.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cboLiveScale.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboLiveScale.Items.AddRange(New Object() {"Linear", "Logarithmic"})
        Me.cboLiveScale.Name = "cboLiveScale"
        Me.cboLiveScale.TabIndex = 5
        '
        'lblLiveSpeed
        '
        Me.lblLiveSpeed.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblLiveSpeed.AutoSize = True
        Me.lblLiveSpeed.Name = "lblLiveSpeed"
        Me.lblLiveSpeed.Text = "Scroll speed (px/s)"
        '
        'nudLiveSpeed
        '
        Me.nudLiveSpeed.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.nudLiveSpeed.Increment = 10D
        Me.nudLiveSpeed.Minimum = 20D
        Me.nudLiveSpeed.Maximum = 400D
        Me.nudLiveSpeed.Value = 100D
        Me.nudLiveSpeed.Name = "nudLiveSpeed"
        Me.nudLiveSpeed.TabIndex = 6
        '
        'lblLiveFloor
        '
        Me.lblLiveFloor.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblLiveFloor.AutoSize = True
        Me.lblLiveFloor.Name = "lblLiveFloor"
        Me.lblLiveFloor.Text = "Floor level (dB)"
        '
        'nudLiveFloor
        '
        Me.nudLiveFloor.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.nudLiveFloor.Increment = 5D
        Me.nudLiveFloor.Minimum = -120D
        Me.nudLiveFloor.Maximum = -30D
        Me.nudLiveFloor.Value = -90D
        Me.nudLiveFloor.Name = "nudLiveFloor"
        Me.nudLiveFloor.TabIndex = 7
        '
        'lblLiveCeil
        '
        Me.lblLiveCeil.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblLiveCeil.AutoSize = True
        Me.lblLiveCeil.Name = "lblLiveCeil"
        Me.lblLiveCeil.Text = "Ceiling level (dB)"
        '
        'nudLiveCeil
        '
        Me.nudLiveCeil.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.nudLiveCeil.Increment = 5D
        Me.nudLiveCeil.Minimum = -60D
        Me.nudLiveCeil.Maximum = 0D
        Me.nudLiveCeil.Value = -20D
        Me.nudLiveCeil.Name = "nudLiveCeil"
        Me.nudLiveCeil.TabIndex = 8
        '
        'lblLiveColor
        '
        Me.lblLiveColor.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblLiveColor.AutoSize = True
        Me.lblLiveColor.Name = "lblLiveColor"
        Me.lblLiveColor.Text = "Color map"
        '
        'cboLiveColor
        '
        Me.cboLiveColor.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cboLiveColor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboLiveColor.Items.AddRange(New Object() {"Grayscale", "Fire", "Rainbow", "Viridis", "Magma", "Inferno"})
        Me.cboLiveColor.Name = "cboLiveColor"
        Me.cboLiveColor.TabIndex = 9
        '
        'flpLiveButtons
        '
        Me.flpLiveButtons.Controls.Add(Me.btnLiveStart)
        Me.flpLiveButtons.Controls.Add(Me.btnLiveClear)
        Me.flpLiveButtons.Controls.Add(Me.btnLiveSave)
        Me.flpLiveButtons.Controls.Add(Me.btnLivePause)
        Me.flpLiveButtons.Controls.Add(Me.btnLiveRecord)
        Me.flpLiveButtons.Controls.Add(Me.btnLiveSaveRec)
        Me.flpLiveButtons.Controls.Add(Me.btnLiveSend)
        Me.flpLiveButtons.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.flpLiveButtons.Name = "flpLiveButtons"
        Me.flpLiveButtons.Size = New System.Drawing.Size(344, 150)
        Me.flpLiveButtons.TabIndex = 1
        '
        'btnLiveStart
        '
        Me.btnLiveStart.Name = "btnLiveStart"
        Me.btnLiveStart.Size = New System.Drawing.Size(108, 38)
        Me.btnLiveStart.TabIndex = 0
        Me.btnLiveStart.Text = "Start"
        Me.btnLiveStart.UseVisualStyleBackColor = True
        '
        'btnLiveClear
        '
        Me.btnLiveClear.Name = "btnLiveClear"
        Me.btnLiveClear.Size = New System.Drawing.Size(108, 38)
        Me.btnLiveClear.TabIndex = 1
        Me.btnLiveClear.Text = "Clear"
        Me.btnLiveClear.UseVisualStyleBackColor = True
        '
        'btnLiveSave
        '
        Me.btnLiveSave.Name = "btnLiveSave"
        Me.btnLiveSave.Size = New System.Drawing.Size(108, 38)
        Me.btnLiveSave.TabIndex = 2
        Me.btnLiveSave.Text = "Save image..."
        Me.btnLiveSave.UseVisualStyleBackColor = True
        '
        'btnLivePause
        '
        Me.btnLivePause.Name = "btnLivePause"
        Me.btnLivePause.Size = New System.Drawing.Size(108, 38)
        Me.btnLivePause.TabIndex = 3
        Me.btnLivePause.Text = "Pause"
        Me.btnLivePause.UseVisualStyleBackColor = True
        '
        'btnLiveRecord
        '
        Me.btnLiveRecord.Name = "btnLiveRecord"
        Me.btnLiveRecord.Size = New System.Drawing.Size(108, 38)
        Me.btnLiveRecord.TabIndex = 4
        Me.btnLiveRecord.Text = "Record"
        Me.btnLiveRecord.UseVisualStyleBackColor = True
        '
        'btnLiveSaveRec
        '
        Me.btnLiveSaveRec.Name = "btnLiveSaveRec"
        Me.btnLiveSaveRec.Size = New System.Drawing.Size(108, 38)
        Me.btnLiveSaveRec.TabIndex = 5
        Me.btnLiveSaveRec.Text = "Save WAV..."
        Me.btnLiveSaveRec.UseVisualStyleBackColor = True
        '
        'btnLiveSend
        '
        Me.btnLiveSend.Name = "btnLiveSend"
        Me.btnLiveSend.Size = New System.Drawing.Size(228, 38)
        Me.btnLiveSend.TabIndex = 6
        Me.btnLiveSend.Text = "Send to Sound >> Image"
        Me.btnLiveSend.UseVisualStyleBackColor = True
        '
        'lblLiveHover
        '
        Me.lblLiveHover.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.lblLiveHover.Name = "lblLiveHover"
        Me.lblLiveHover.Size = New System.Drawing.Size(100, 26)
        Me.lblLiveHover.Text = "Move the mouse over the picture to read the frequency and level."
        Me.lblLiveHover.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'LivePanel
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.grpLiveView)
        Me.Controls.Add(Me.grpLiveSettings)
        Me.Name = "LivePanel"
        Me.Size = New System.Drawing.Size(900, 540)
        Me.grpLiveSettings.ResumeLayout(False)
        Me.tlpLive.ResumeLayout(False)
        Me.tlpLive.PerformLayout()
        CType(Me.nudLiveMin, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nudLiveMax, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nudLiveSpeed, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nudLiveFloor, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nudLiveCeil, System.ComponentModel.ISupportInitialize).EndInit()
        Me.flpLiveButtons.ResumeLayout(False)
        Me.grpLiveView.ResumeLayout(False)
        CType(Me.pbLive, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents lblLiveDevice As System.Windows.Forms.Label
    Friend WithEvents cboLiveDevice As System.Windows.Forms.ComboBox
    Friend WithEvents lblLiveFft As System.Windows.Forms.Label
    Friend WithEvents cboLiveFft As System.Windows.Forms.ComboBox
    Friend WithEvents lblLiveMin As System.Windows.Forms.Label
    Friend WithEvents nudLiveMin As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblLiveMax As System.Windows.Forms.Label
    Friend WithEvents nudLiveMax As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblLiveScale As System.Windows.Forms.Label
    Friend WithEvents cboLiveScale As System.Windows.Forms.ComboBox
    Friend WithEvents lblLiveSpeed As System.Windows.Forms.Label
    Friend WithEvents nudLiveSpeed As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblLiveFloor As System.Windows.Forms.Label
    Friend WithEvents nudLiveFloor As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblLiveCeil As System.Windows.Forms.Label
    Friend WithEvents nudLiveCeil As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblLiveColor As System.Windows.Forms.Label
    Friend WithEvents cboLiveColor As System.Windows.Forms.ComboBox
    Friend WithEvents grpLiveSettings As System.Windows.Forms.GroupBox
    Friend WithEvents tlpLive As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents flpLiveButtons As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents btnLiveStart As System.Windows.Forms.Button
    Friend WithEvents btnLiveClear As System.Windows.Forms.Button
    Friend WithEvents btnLiveSave As System.Windows.Forms.Button
    Friend WithEvents btnLivePause As System.Windows.Forms.Button
    Friend WithEvents btnLiveRecord As System.Windows.Forms.Button
    Friend WithEvents btnLiveSaveRec As System.Windows.Forms.Button
    Friend WithEvents btnLiveSend As System.Windows.Forms.Button
    Friend WithEvents lblLiveHover As System.Windows.Forms.Label
    Friend WithEvents grpLiveView As System.Windows.Forms.GroupBox
    Friend WithEvents pbLive As System.Windows.Forms.PictureBox
    Friend WithEvents lblLivePeak As System.Windows.Forms.Label

End Class
