Imports System.Drawing
Imports System.Windows.Forms

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MainForm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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
        Me.tabMain = New System.Windows.Forms.TabControl()
        Me.tabI2S = New System.Windows.Forms.TabPage()
        Me.grpI2SImage = New System.Windows.Forms.GroupBox()
        Me.pbSource = New System.Windows.Forms.PictureBox()
        Me.btnOpenImage = New System.Windows.Forms.Button()
        Me.grpI2SSettings = New System.Windows.Forms.GroupBox()
        Me.tlpI2S = New System.Windows.Forms.TableLayoutPanel()
        Me.lblI2SDuration = New System.Windows.Forms.Label()
        Me.nudI2SDuration = New System.Windows.Forms.NumericUpDown()
        Me.lblI2SRate = New System.Windows.Forms.Label()
        Me.cboI2SRate = New System.Windows.Forms.ComboBox()
        Me.lblI2SMin = New System.Windows.Forms.Label()
        Me.nudI2SMin = New System.Windows.Forms.NumericUpDown()
        Me.lblI2SMax = New System.Windows.Forms.Label()
        Me.nudI2SMax = New System.Windows.Forms.NumericUpDown()
        Me.lblI2SBins = New System.Windows.Forms.Label()
        Me.nudI2SBins = New System.Windows.Forms.NumericUpDown()
        Me.lblI2SScale = New System.Windows.Forms.Label()
        Me.cboI2SScale = New System.Windows.Forms.ComboBox()
        Me.chkI2SInvert = New System.Windows.Forms.CheckBox()
        Me.chkI2SColor = New System.Windows.Forms.CheckBox()
        Me.flpI2SButtons = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnI2SConvert = New System.Windows.Forms.Button()
        Me.btnI2SCancel = New System.Windows.Forms.Button()
        Me.btnI2SPlay = New System.Windows.Forms.Button()
        Me.btnI2SStop = New System.Windows.Forms.Button()
        Me.btnI2SSave = New System.Windows.Forms.Button()
        Me.tabS2I = New System.Windows.Forms.TabPage()
        Me.grpS2IResult = New System.Windows.Forms.GroupBox()
        Me.pbResult = New System.Windows.Forms.PictureBox()
        Me.grpS2ISettings = New System.Windows.Forms.GroupBox()
        Me.tlpS2I = New System.Windows.Forms.TableLayoutPanel()
        Me.lblS2IFft = New System.Windows.Forms.Label()
        Me.cboS2IFft = New System.Windows.Forms.ComboBox()
        Me.lblS2IMin = New System.Windows.Forms.Label()
        Me.nudS2IMin = New System.Windows.Forms.NumericUpDown()
        Me.lblS2IMax = New System.Windows.Forms.Label()
        Me.nudS2IMax = New System.Windows.Forms.NumericUpDown()
        Me.lblS2IWidth = New System.Windows.Forms.Label()
        Me.nudS2IWidth = New System.Windows.Forms.NumericUpDown()
        Me.lblS2IHeight = New System.Windows.Forms.Label()
        Me.nudS2IHeight = New System.Windows.Forms.NumericUpDown()
        Me.lblS2IScale = New System.Windows.Forms.Label()
        Me.cboS2IScale = New System.Windows.Forms.ComboBox()
        Me.lblS2IMag = New System.Windows.Forms.Label()
        Me.cboS2IMag = New System.Windows.Forms.ComboBox()
        Me.lblS2IRange = New System.Windows.Forms.Label()
        Me.nudS2IRange = New System.Windows.Forms.NumericUpDown()
        Me.lblS2IColor = New System.Windows.Forms.Label()
        Me.cboS2IColor = New System.Windows.Forms.ComboBox()
        Me.chkS2IColor = New System.Windows.Forms.CheckBox()
        Me.flpS2IButtons = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnS2IConvert = New System.Windows.Forms.Button()
        Me.btnS2ICancel = New System.Windows.Forms.Button()
        Me.btnS2IPlay = New System.Windows.Forms.Button()
        Me.btnS2IStop = New System.Windows.Forms.Button()
        Me.btnS2ISave = New System.Windows.Forms.Button()
        Me.pnlS2ITop = New System.Windows.Forms.Panel()
        Me.btnOpenWav = New System.Windows.Forms.Button()
        Me.lblWavInfo = New System.Windows.Forms.Label()
        Me.statusMain = New System.Windows.Forms.StatusStrip()
        Me.tsStatus = New System.Windows.Forms.ToolStripStatusLabel()
        Me.tsProgress = New System.Windows.Forms.ToolStripProgressBar()
        Me.tsRestart = New System.Windows.Forms.ToolStripButton()
        Me.tsUpdate = New System.Windows.Forms.ToolStripDropDownButton()
        Me.miUpdateCheck = New System.Windows.Forms.ToolStripMenuItem()
        Me.miUpdateAuto = New System.Windows.Forms.ToolStripMenuItem()
        Me.tabEditor = New System.Windows.Forms.TabPage()
        Me.editorPanel = New EditorPanel()
        Me.tabBatch = New System.Windows.Forms.TabPage()
        Me.batchPanel = New BatchPanel()
        Me.btnI2SMix = New System.Windows.Forms.Button()
        Me.tabLive = New System.Windows.Forms.TabPage()
        Me.livePanel = New LivePanel()
        Me.flpImageButtons = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnFromText = New System.Windows.Forms.Button()
        Me.btnUseGenerated = New System.Windows.Forms.Button()
        Me.tabMain.SuspendLayout()
        Me.tabI2S.SuspendLayout()
        Me.grpI2SImage.SuspendLayout()
        CType(Me.pbSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grpI2SSettings.SuspendLayout()
        Me.tlpI2S.SuspendLayout()
        CType(Me.nudI2SDuration, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nudI2SMin, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nudI2SMax, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nudI2SBins, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.flpI2SButtons.SuspendLayout()
        Me.tabS2I.SuspendLayout()
        Me.grpS2IResult.SuspendLayout()
        CType(Me.pbResult, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grpS2ISettings.SuspendLayout()
        Me.tlpS2I.SuspendLayout()
        CType(Me.nudS2IMin, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nudS2IMax, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nudS2IWidth, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nudS2IHeight, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nudS2IRange, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.flpS2IButtons.SuspendLayout()
        Me.pnlS2ITop.SuspendLayout()
        Me.statusMain.SuspendLayout()
        Me.SuspendLayout()
        '
        'tabMain
        '
        Me.tabMain.Controls.Add(Me.tabI2S)
        Me.tabMain.Controls.Add(Me.tabS2I)
        Me.tabMain.Controls.Add(Me.tabEditor)
        Me.tabMain.Controls.Add(Me.tabLive)
        Me.tabMain.Controls.Add(Me.tabBatch)
        Me.tabMain.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabMain.Name = "tabMain"
        Me.tabMain.SelectedIndex = 0
        Me.tabMain.TabIndex = 0
        '
        'tabI2S
        '
        Me.tabI2S.Controls.Add(Me.grpI2SImage)
        Me.tabI2S.Controls.Add(Me.grpI2SSettings)
        Me.tabI2S.Name = "tabI2S"
        Me.tabI2S.Padding = New System.Windows.Forms.Padding(8)
        Me.tabI2S.Text = "Image  >>  Sound"
        Me.tabI2S.UseVisualStyleBackColor = True
        '
        'grpI2SImage
        '
        Me.grpI2SImage.Controls.Add(Me.pbSource)
        Me.grpI2SImage.Controls.Add(Me.flpImageButtons)
        Me.grpI2SImage.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grpI2SImage.Name = "grpI2SImage"
        Me.grpI2SImage.Padding = New System.Windows.Forms.Padding(8)
        Me.grpI2SImage.TabStop = False
        Me.grpI2SImage.Text = "Source image"
        '
        'pbSource
        '
        Me.pbSource.BackColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(32, Byte), Integer))
        Me.pbSource.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pbSource.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pbSource.Name = "pbSource"
        Me.pbSource.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pbSource.TabStop = False
        '
        'btnOpenImage
        '
        Me.btnOpenImage.Name = "btnOpenImage"
        Me.btnOpenImage.Size = New System.Drawing.Size(160, 36)
        Me.btnOpenImage.TabIndex = 0
        Me.btnOpenImage.Text = "Open image..."
        Me.btnOpenImage.UseVisualStyleBackColor = True
        '
        'flpImageButtons
        '
        Me.flpImageButtons.Controls.Add(Me.btnOpenImage)
        Me.flpImageButtons.Controls.Add(Me.btnFromText)
        Me.flpImageButtons.Dock = System.Windows.Forms.DockStyle.Top
        Me.flpImageButtons.Name = "flpImageButtons"
        Me.flpImageButtons.Size = New System.Drawing.Size(100, 44)
        Me.flpImageButtons.TabIndex = 1
        '
        'btnFromText
        '
        Me.btnFromText.Name = "btnFromText"
        Me.btnFromText.Size = New System.Drawing.Size(180, 36)
        Me.btnFromText.TabIndex = 1
        Me.btnFromText.Text = "Create from text..."
        Me.btnFromText.UseVisualStyleBackColor = True
        '
        'grpI2SSettings
        '
        Me.grpI2SSettings.Controls.Add(Me.tlpI2S)
        Me.grpI2SSettings.Controls.Add(Me.flpI2SButtons)
        Me.grpI2SSettings.Dock = System.Windows.Forms.DockStyle.Left
        Me.grpI2SSettings.Name = "grpI2SSettings"
        Me.grpI2SSettings.Padding = New System.Windows.Forms.Padding(8)
        Me.grpI2SSettings.Size = New System.Drawing.Size(360, 100)
        Me.grpI2SSettings.TabStop = False
        Me.grpI2SSettings.Text = "Sound settings"
        '
        'tlpI2S
        '
        Me.tlpI2S.ColumnCount = 2
        Me.tlpI2S.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55.0!))
        Me.tlpI2S.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45.0!))
        Me.tlpI2S.Controls.Add(Me.lblI2SDuration, 0, 0)
        Me.tlpI2S.Controls.Add(Me.nudI2SDuration, 1, 0)
        Me.tlpI2S.Controls.Add(Me.lblI2SRate, 0, 1)
        Me.tlpI2S.Controls.Add(Me.cboI2SRate, 1, 1)
        Me.tlpI2S.Controls.Add(Me.lblI2SMin, 0, 2)
        Me.tlpI2S.Controls.Add(Me.nudI2SMin, 1, 2)
        Me.tlpI2S.Controls.Add(Me.lblI2SMax, 0, 3)
        Me.tlpI2S.Controls.Add(Me.nudI2SMax, 1, 3)
        Me.tlpI2S.Controls.Add(Me.lblI2SBins, 0, 4)
        Me.tlpI2S.Controls.Add(Me.nudI2SBins, 1, 4)
        Me.tlpI2S.Controls.Add(Me.lblI2SScale, 0, 5)
        Me.tlpI2S.Controls.Add(Me.cboI2SScale, 1, 5)
        Me.tlpI2S.Controls.Add(Me.chkI2SInvert, 0, 6)
        Me.tlpI2S.Controls.Add(Me.chkI2SColor, 0, 7)
        Me.tlpI2S.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpI2S.Name = "tlpI2S"
        Me.tlpI2S.RowCount = 9
        Me.tlpI2S.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpI2S.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpI2S.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpI2S.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpI2S.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpI2S.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpI2S.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpI2S.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpI2S.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpI2S.TabIndex = 0
        '
        'lblI2SDuration
        '
        Me.lblI2SDuration.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblI2SDuration.AutoSize = True
        Me.lblI2SDuration.Name = "lblI2SDuration"
        Me.lblI2SDuration.Text = "Duration (seconds)"
        '
        'nudI2SDuration
        '
        Me.nudI2SDuration.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.nudI2SDuration.DecimalPlaces = 1
        Me.nudI2SDuration.Maximum = New Decimal(New Integer() {600, 0, 0, 0})
        Me.nudI2SDuration.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.nudI2SDuration.Name = "nudI2SDuration"
        Me.nudI2SDuration.TabIndex = 1
        Me.nudI2SDuration.Value = New Decimal(New Integer() {10, 0, 0, 0})
        '
        'lblI2SRate
        '
        Me.lblI2SRate.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblI2SRate.AutoSize = True
        Me.lblI2SRate.Name = "lblI2SRate"
        Me.lblI2SRate.Text = "Sample rate (Hz)"
        '
        'cboI2SRate
        '
        Me.cboI2SRate.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cboI2SRate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboI2SRate.Items.AddRange(New Object() {"22050", "44100", "48000"})
        Me.cboI2SRate.Name = "cboI2SRate"
        Me.cboI2SRate.TabIndex = 2
        '
        'lblI2SMin
        '
        Me.lblI2SMin.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblI2SMin.AutoSize = True
        Me.lblI2SMin.Name = "lblI2SMin"
        Me.lblI2SMin.Text = "Lowest frequency (Hz)"
        '
        'nudI2SMin
        '
        Me.nudI2SMin.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.nudI2SMin.Increment = New Decimal(New Integer() {50, 0, 0, 0})
        Me.nudI2SMin.Maximum = New Decimal(New Integer() {20000, 0, 0, 0})
        Me.nudI2SMin.Minimum = New Decimal(New Integer() {20, 0, 0, 0})
        Me.nudI2SMin.Name = "nudI2SMin"
        Me.nudI2SMin.TabIndex = 3
        Me.nudI2SMin.Value = New Decimal(New Integer() {100, 0, 0, 0})
        '
        'lblI2SMax
        '
        Me.lblI2SMax.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblI2SMax.AutoSize = True
        Me.lblI2SMax.Name = "lblI2SMax"
        Me.lblI2SMax.Text = "Highest frequency (Hz)"
        '
        'nudI2SMax
        '
        Me.nudI2SMax.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.nudI2SMax.Increment = New Decimal(New Integer() {100, 0, 0, 0})
        Me.nudI2SMax.Maximum = New Decimal(New Integer() {24000, 0, 0, 0})
        Me.nudI2SMax.Minimum = New Decimal(New Integer() {100, 0, 0, 0})
        Me.nudI2SMax.Name = "nudI2SMax"
        Me.nudI2SMax.TabIndex = 4
        Me.nudI2SMax.Value = New Decimal(New Integer() {12000, 0, 0, 0})
        '
        'lblI2SBins
        '
        Me.lblI2SBins.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblI2SBins.AutoSize = True
        Me.lblI2SBins.Name = "lblI2SBins"
        Me.lblI2SBins.Text = "Frequency bands (rows)"
        '
        'nudI2SBins
        '
        Me.nudI2SBins.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.nudI2SBins.Increment = New Decimal(New Integer() {16, 0, 0, 0})
        Me.nudI2SBins.Maximum = New Decimal(New Integer() {1024, 0, 0, 0})
        Me.nudI2SBins.Minimum = New Decimal(New Integer() {16, 0, 0, 0})
        Me.nudI2SBins.Name = "nudI2SBins"
        Me.nudI2SBins.TabIndex = 5
        Me.nudI2SBins.Value = New Decimal(New Integer() {256, 0, 0, 0})
        '
        'lblI2SScale
        '
        Me.lblI2SScale.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblI2SScale.AutoSize = True
        Me.lblI2SScale.Name = "lblI2SScale"
        Me.lblI2SScale.Text = "Frequency scale"
        '
        'cboI2SScale
        '
        Me.cboI2SScale.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cboI2SScale.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboI2SScale.Items.AddRange(New Object() {"Linear", "Logarithmic"})
        Me.cboI2SScale.Name = "cboI2SScale"
        Me.cboI2SScale.TabIndex = 6
        '
        'chkI2SInvert
        '
        Me.chkI2SInvert.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.chkI2SInvert.AutoSize = True
        Me.tlpI2S.SetColumnSpan(Me.chkI2SInvert, 2)
        Me.chkI2SInvert.Name = "chkI2SInvert"
        Me.chkI2SInvert.TabIndex = 7
        Me.chkI2SInvert.Text = "Invert brightness (dark = loud)"
        Me.chkI2SInvert.UseVisualStyleBackColor = True
        '
        'chkI2SColor
        '
        Me.chkI2SColor.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.chkI2SColor.AutoSize = True
        Me.tlpI2S.SetColumnSpan(Me.chkI2SColor, 2)
        Me.chkI2SColor.Name = "chkI2SColor"
        Me.chkI2SColor.TabIndex = 8
        Me.chkI2SColor.Text = "Color mode (store RGB in 3 frequency bands)"
        Me.chkI2SColor.UseVisualStyleBackColor = True
        '
        'flpI2SButtons
        '
        Me.flpI2SButtons.Controls.Add(Me.btnI2SConvert)
        Me.flpI2SButtons.Controls.Add(Me.btnI2SCancel)
        Me.flpI2SButtons.Controls.Add(Me.btnI2SPlay)
        Me.flpI2SButtons.Controls.Add(Me.btnI2SStop)
        Me.flpI2SButtons.Controls.Add(Me.btnI2SSave)
        Me.flpI2SButtons.Controls.Add(Me.btnI2SMix)
        Me.flpI2SButtons.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.flpI2SButtons.Name = "flpI2SButtons"
        Me.flpI2SButtons.Size = New System.Drawing.Size(344, 92)
        Me.flpI2SButtons.TabIndex = 1
        '
        'btnI2SConvert
        '
        Me.btnI2SConvert.Name = "btnI2SConvert"
        Me.btnI2SConvert.Size = New System.Drawing.Size(108, 38)
        Me.btnI2SConvert.TabIndex = 0
        Me.btnI2SConvert.Text = "Convert"
        Me.btnI2SConvert.UseVisualStyleBackColor = True
        '
        'btnI2SCancel
        '
        Me.btnI2SCancel.Name = "btnI2SCancel"
        Me.btnI2SCancel.Size = New System.Drawing.Size(108, 38)
        Me.btnI2SCancel.TabIndex = 1
        Me.btnI2SCancel.Text = "Cancel"
        Me.btnI2SCancel.UseVisualStyleBackColor = True
        '
        'btnI2SPlay
        '
        Me.btnI2SPlay.Name = "btnI2SPlay"
        Me.btnI2SPlay.Size = New System.Drawing.Size(108, 38)
        Me.btnI2SPlay.TabIndex = 2
        Me.btnI2SPlay.Text = "Play"
        Me.btnI2SPlay.UseVisualStyleBackColor = True
        '
        'btnI2SStop
        '
        Me.btnI2SStop.Name = "btnI2SStop"
        Me.btnI2SStop.Size = New System.Drawing.Size(108, 38)
        Me.btnI2SStop.TabIndex = 3
        Me.btnI2SStop.Text = "Stop"
        Me.btnI2SStop.UseVisualStyleBackColor = True
        '
        'btnI2SSave
        '
        Me.btnI2SSave.Name = "btnI2SSave"
        Me.btnI2SSave.Size = New System.Drawing.Size(108, 38)
        Me.btnI2SSave.TabIndex = 4
        Me.btnI2SSave.Text = "Save WAV..."
        Me.btnI2SSave.UseVisualStyleBackColor = True
        '
        'tabS2I
        '
        Me.tabS2I.Controls.Add(Me.grpS2IResult)
        Me.tabS2I.Controls.Add(Me.grpS2ISettings)
        Me.tabS2I.Name = "tabS2I"
        Me.tabS2I.Padding = New System.Windows.Forms.Padding(8)
        Me.tabS2I.Text = "Sound  >>  Image"
        Me.tabS2I.UseVisualStyleBackColor = True
        '
        'grpS2IResult
        '
        Me.grpS2IResult.Controls.Add(Me.pbResult)
        Me.grpS2IResult.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grpS2IResult.Name = "grpS2IResult"
        Me.grpS2IResult.Padding = New System.Windows.Forms.Padding(8)
        Me.grpS2IResult.TabStop = False
        Me.grpS2IResult.Text = "Spectrogram image"
        '
        'pbResult
        '
        Me.pbResult.BackColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(32, Byte), Integer))
        Me.pbResult.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pbResult.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pbResult.Name = "pbResult"
        Me.pbResult.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pbResult.TabStop = False
        '
        'grpS2ISettings
        '
        Me.grpS2ISettings.Controls.Add(Me.tlpS2I)
        Me.grpS2ISettings.Controls.Add(Me.flpS2IButtons)
        Me.grpS2ISettings.Controls.Add(Me.pnlS2ITop)
        Me.grpS2ISettings.Dock = System.Windows.Forms.DockStyle.Left
        Me.grpS2ISettings.Name = "grpS2ISettings"
        Me.grpS2ISettings.Padding = New System.Windows.Forms.Padding(8)
        Me.grpS2ISettings.Size = New System.Drawing.Size(360, 100)
        Me.grpS2ISettings.TabStop = False
        Me.grpS2ISettings.Text = "Image settings"
        '
        'tlpS2I
        '
        Me.tlpS2I.ColumnCount = 2
        Me.tlpS2I.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55.0!))
        Me.tlpS2I.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45.0!))
        Me.tlpS2I.Controls.Add(Me.lblS2IFft, 0, 0)
        Me.tlpS2I.Controls.Add(Me.cboS2IFft, 1, 0)
        Me.tlpS2I.Controls.Add(Me.lblS2IMin, 0, 1)
        Me.tlpS2I.Controls.Add(Me.nudS2IMin, 1, 1)
        Me.tlpS2I.Controls.Add(Me.lblS2IMax, 0, 2)
        Me.tlpS2I.Controls.Add(Me.nudS2IMax, 1, 2)
        Me.tlpS2I.Controls.Add(Me.lblS2IWidth, 0, 3)
        Me.tlpS2I.Controls.Add(Me.nudS2IWidth, 1, 3)
        Me.tlpS2I.Controls.Add(Me.lblS2IHeight, 0, 4)
        Me.tlpS2I.Controls.Add(Me.nudS2IHeight, 1, 4)
        Me.tlpS2I.Controls.Add(Me.lblS2IScale, 0, 5)
        Me.tlpS2I.Controls.Add(Me.cboS2IScale, 1, 5)
        Me.tlpS2I.Controls.Add(Me.lblS2IMag, 0, 6)
        Me.tlpS2I.Controls.Add(Me.cboS2IMag, 1, 6)
        Me.tlpS2I.Controls.Add(Me.lblS2IRange, 0, 7)
        Me.tlpS2I.Controls.Add(Me.nudS2IRange, 1, 7)
        Me.tlpS2I.Controls.Add(Me.lblS2IColor, 0, 8)
        Me.tlpS2I.Controls.Add(Me.cboS2IColor, 1, 8)
        Me.tlpS2I.Controls.Add(Me.chkS2IColor, 0, 9)
        Me.tlpS2I.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpS2I.Name = "tlpS2I"
        Me.tlpS2I.RowCount = 11
        Me.tlpS2I.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpS2I.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpS2I.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpS2I.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpS2I.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpS2I.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpS2I.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpS2I.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpS2I.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpS2I.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpS2I.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpS2I.TabIndex = 0
        '
        'lblS2IFft
        '
        Me.lblS2IFft.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblS2IFft.AutoSize = True
        Me.lblS2IFft.Name = "lblS2IFft"
        Me.lblS2IFft.Text = "FFT window size"
        '
        'cboS2IFft
        '
        Me.cboS2IFft.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cboS2IFft.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboS2IFft.Items.AddRange(New Object() {"1024", "2048", "4096", "8192"})
        Me.cboS2IFft.Name = "cboS2IFft"
        Me.cboS2IFft.TabIndex = 1
        '
        'lblS2IMin
        '
        Me.lblS2IMin.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblS2IMin.AutoSize = True
        Me.lblS2IMin.Name = "lblS2IMin"
        Me.lblS2IMin.Text = "Lowest frequency (Hz)"
        '
        'nudS2IMin
        '
        Me.nudS2IMin.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.nudS2IMin.Increment = New Decimal(New Integer() {50, 0, 0, 0})
        Me.nudS2IMin.Maximum = New Decimal(New Integer() {95000, 0, 0, 0})
        Me.nudS2IMin.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.nudS2IMin.Name = "nudS2IMin"
        Me.nudS2IMin.TabIndex = 2
        Me.nudS2IMin.Value = New Decimal(New Integer() {100, 0, 0, 0})
        '
        'lblS2IMax
        '
        Me.lblS2IMax.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblS2IMax.AutoSize = True
        Me.lblS2IMax.Name = "lblS2IMax"
        Me.lblS2IMax.Text = "Highest frequency (Hz)"
        '
        'nudS2IMax
        '
        Me.nudS2IMax.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.nudS2IMax.Increment = New Decimal(New Integer() {100, 0, 0, 0})
        Me.nudS2IMax.Maximum = New Decimal(New Integer() {96000, 0, 0, 0})
        Me.nudS2IMax.Minimum = New Decimal(New Integer() {100, 0, 0, 0})
        Me.nudS2IMax.Name = "nudS2IMax"
        Me.nudS2IMax.TabIndex = 3
        Me.nudS2IMax.Value = New Decimal(New Integer() {12000, 0, 0, 0})
        '
        'lblS2IWidth
        '
        Me.lblS2IWidth.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblS2IWidth.AutoSize = True
        Me.lblS2IWidth.Name = "lblS2IWidth"
        Me.lblS2IWidth.Text = "Image width (px)"
        '
        'nudS2IWidth
        '
        Me.nudS2IWidth.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.nudS2IWidth.Increment = New Decimal(New Integer() {64, 0, 0, 0})
        Me.nudS2IWidth.Maximum = New Decimal(New Integer() {8192, 0, 0, 0})
        Me.nudS2IWidth.Minimum = New Decimal(New Integer() {64, 0, 0, 0})
        Me.nudS2IWidth.Name = "nudS2IWidth"
        Me.nudS2IWidth.TabIndex = 4
        Me.nudS2IWidth.Value = New Decimal(New Integer() {1024, 0, 0, 0})
        '
        'lblS2IHeight
        '
        Me.lblS2IHeight.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblS2IHeight.AutoSize = True
        Me.lblS2IHeight.Name = "lblS2IHeight"
        Me.lblS2IHeight.Text = "Image height (px)"
        '
        'nudS2IHeight
        '
        Me.nudS2IHeight.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.nudS2IHeight.Increment = New Decimal(New Integer() {16, 0, 0, 0})
        Me.nudS2IHeight.Maximum = New Decimal(New Integer() {2048, 0, 0, 0})
        Me.nudS2IHeight.Minimum = New Decimal(New Integer() {16, 0, 0, 0})
        Me.nudS2IHeight.Name = "nudS2IHeight"
        Me.nudS2IHeight.TabIndex = 5
        Me.nudS2IHeight.Value = New Decimal(New Integer() {512, 0, 0, 0})
        '
        'lblS2IScale
        '
        Me.lblS2IScale.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblS2IScale.AutoSize = True
        Me.lblS2IScale.Name = "lblS2IScale"
        Me.lblS2IScale.Text = "Frequency scale"
        '
        'cboS2IScale
        '
        Me.cboS2IScale.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cboS2IScale.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboS2IScale.Items.AddRange(New Object() {"Linear", "Logarithmic"})
        Me.cboS2IScale.Name = "cboS2IScale"
        Me.cboS2IScale.TabIndex = 6
        '
        'lblS2IMag
        '
        Me.lblS2IMag.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblS2IMag.AutoSize = True
        Me.lblS2IMag.Name = "lblS2IMag"
        Me.lblS2IMag.Text = "Brightness mapping"
        '
        'cboS2IMag
        '
        Me.cboS2IMag.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cboS2IMag.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboS2IMag.Items.AddRange(New Object() {"Linear", "Decibel (dB)"})
        Me.cboS2IMag.Name = "cboS2IMag"
        Me.cboS2IMag.TabIndex = 7
        '
        'lblS2IRange
        '
        Me.lblS2IRange.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblS2IRange.AutoSize = True
        Me.lblS2IRange.Name = "lblS2IRange"
        Me.lblS2IRange.Text = "Dynamic range (dB)"
        '
        'nudS2IRange
        '
        Me.nudS2IRange.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.nudS2IRange.Increment = New Decimal(New Integer() {5, 0, 0, 0})
        Me.nudS2IRange.Maximum = New Decimal(New Integer() {120, 0, 0, 0})
        Me.nudS2IRange.Minimum = New Decimal(New Integer() {10, 0, 0, 0})
        Me.nudS2IRange.Name = "nudS2IRange"
        Me.nudS2IRange.TabIndex = 8
        Me.nudS2IRange.Value = New Decimal(New Integer() {60, 0, 0, 0})
        '
        'lblS2IColor
        '
        Me.lblS2IColor.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblS2IColor.AutoSize = True
        Me.lblS2IColor.Name = "lblS2IColor"
        Me.lblS2IColor.Text = "Color map"
        '
        'cboS2IColor
        '
        Me.cboS2IColor.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cboS2IColor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboS2IColor.Items.AddRange(New Object() {"Grayscale", "Fire", "Rainbow", "Viridis", "Magma", "Inferno"})
        Me.cboS2IColor.Name = "cboS2IColor"
        Me.cboS2IColor.TabIndex = 9
        '
        'chkS2IColor
        '
        Me.chkS2IColor.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.chkS2IColor.AutoSize = True
        Me.tlpS2I.SetColumnSpan(Me.chkS2IColor, 2)
        Me.chkS2IColor.Name = "chkS2IColor"
        Me.chkS2IColor.TabIndex = 10
        Me.chkS2IColor.Text = "Decode RGB color mode (true-color image)"
        Me.chkS2IColor.UseVisualStyleBackColor = True
        '
        'flpS2IButtons
        '
        Me.flpS2IButtons.Controls.Add(Me.btnS2IConvert)
        Me.flpS2IButtons.Controls.Add(Me.btnS2ICancel)
        Me.flpS2IButtons.Controls.Add(Me.btnS2IPlay)
        Me.flpS2IButtons.Controls.Add(Me.btnS2IStop)
        Me.flpS2IButtons.Controls.Add(Me.btnS2ISave)
        Me.flpS2IButtons.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.flpS2IButtons.Name = "flpS2IButtons"
        Me.flpS2IButtons.Size = New System.Drawing.Size(344, 92)
        Me.flpS2IButtons.TabIndex = 1
        '
        'btnS2IConvert
        '
        Me.btnS2IConvert.Name = "btnS2IConvert"
        Me.btnS2IConvert.Size = New System.Drawing.Size(108, 38)
        Me.btnS2IConvert.TabIndex = 0
        Me.btnS2IConvert.Text = "Convert"
        Me.btnS2IConvert.UseVisualStyleBackColor = True
        '
        'btnS2ICancel
        '
        Me.btnS2ICancel.Name = "btnS2ICancel"
        Me.btnS2ICancel.Size = New System.Drawing.Size(108, 38)
        Me.btnS2ICancel.TabIndex = 1
        Me.btnS2ICancel.Text = "Cancel"
        Me.btnS2ICancel.UseVisualStyleBackColor = True
        '
        'btnS2IPlay
        '
        Me.btnS2IPlay.Name = "btnS2IPlay"
        Me.btnS2IPlay.Size = New System.Drawing.Size(108, 38)
        Me.btnS2IPlay.TabIndex = 2
        Me.btnS2IPlay.Text = "Play audio"
        Me.btnS2IPlay.UseVisualStyleBackColor = True
        '
        'btnS2IStop
        '
        Me.btnS2IStop.Name = "btnS2IStop"
        Me.btnS2IStop.Size = New System.Drawing.Size(108, 38)
        Me.btnS2IStop.TabIndex = 3
        Me.btnS2IStop.Text = "Stop"
        Me.btnS2IStop.UseVisualStyleBackColor = True
        '
        'btnS2ISave
        '
        Me.btnS2ISave.Name = "btnS2ISave"
        Me.btnS2ISave.Size = New System.Drawing.Size(108, 38)
        Me.btnS2ISave.TabIndex = 4
        Me.btnS2ISave.Text = "Save image..."
        Me.btnS2ISave.UseVisualStyleBackColor = True
        '
        'pnlS2ITop
        '
        Me.pnlS2ITop.Controls.Add(Me.btnOpenWav)
        Me.pnlS2ITop.Controls.Add(Me.btnUseGenerated)
        Me.pnlS2ITop.Controls.Add(Me.lblWavInfo)
        Me.pnlS2ITop.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlS2ITop.Name = "pnlS2ITop"
        Me.pnlS2ITop.Size = New System.Drawing.Size(344, 84)
        Me.pnlS2ITop.TabIndex = 2
        '
        'btnOpenWav
        '
        Me.btnOpenWav.Location = New System.Drawing.Point(0, 4)
        Me.btnOpenWav.Name = "btnOpenWav"
        Me.btnOpenWav.Size = New System.Drawing.Size(160, 34)
        Me.btnOpenWav.TabIndex = 0
        Me.btnOpenWav.Text = "Open audio file..."
        Me.btnOpenWav.UseVisualStyleBackColor = True
        '
        'btnUseGenerated
        '
        Me.btnUseGenerated.Location = New System.Drawing.Point(166, 4)
        Me.btnUseGenerated.Name = "btnUseGenerated"
        Me.btnUseGenerated.Size = New System.Drawing.Size(176, 34)
        Me.btnUseGenerated.TabIndex = 1
        Me.btnUseGenerated.Text = "Use generated sound"
        Me.btnUseGenerated.UseVisualStyleBackColor = True
        '
        'lblWavInfo
        '
        Me.lblWavInfo.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblWavInfo.Location = New System.Drawing.Point(0, 44)
        Me.lblWavInfo.Name = "lblWavInfo"
        Me.lblWavInfo.Size = New System.Drawing.Size(344, 36)
        Me.lblWavInfo.Text = "No audio loaded."
        '
        'tabLive
        '
        Me.tabLive.Controls.Add(Me.livePanel)
        Me.tabLive.Name = "tabLive"
        Me.tabLive.Padding = New System.Windows.Forms.Padding(8)
        Me.tabLive.Text = "Live Input"
        Me.tabLive.UseVisualStyleBackColor = True
        '
        'livePanel
        '
        Me.livePanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.livePanel.Name = "livePanel"
        Me.livePanel.TabIndex = 0
        '
        'btnI2SMix
        '
        Me.btnI2SMix.Name = "btnI2SMix"
        Me.btnI2SMix.Size = New System.Drawing.Size(108, 38)
        Me.btnI2SMix.TabIndex = 5
        Me.btnI2SMix.Text = "Hide in song..."
        Me.btnI2SMix.UseVisualStyleBackColor = True
        '
        'tabEditor
        '
        Me.tabEditor.Controls.Add(Me.editorPanel)
        Me.tabEditor.Name = "tabEditor"
        Me.tabEditor.Padding = New System.Windows.Forms.Padding(8)
        Me.tabEditor.Text = "Spectrogram editor"
        Me.tabEditor.UseVisualStyleBackColor = True
        '
        'editorPanel
        '
        Me.editorPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.editorPanel.Name = "editorPanel"
        Me.editorPanel.TabIndex = 0
        '
        'tabBatch
        '
        Me.tabBatch.Controls.Add(Me.batchPanel)
        Me.tabBatch.Name = "tabBatch"
        Me.tabBatch.Padding = New System.Windows.Forms.Padding(8)
        Me.tabBatch.Text = "Batch"
        Me.tabBatch.UseVisualStyleBackColor = True
        '
        'batchPanel
        '
        Me.batchPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.batchPanel.Name = "batchPanel"
        Me.batchPanel.TabIndex = 0
        '
        'tsRestart
        '
        Me.tsRestart.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(214, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.tsRestart.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.tsRestart.Name = "tsRestart"
        Me.tsRestart.Text = "Restart to update"
        Me.tsRestart.Visible = False
        '
        'tsUpdate
        '
        Me.tsUpdate.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.tsUpdate.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.miUpdateCheck, Me.miUpdateAuto})
        Me.tsUpdate.Name = "tsUpdate"
        Me.tsUpdate.Text = "Updates"
        '
        'miUpdateCheck
        '
        Me.miUpdateCheck.Name = "miUpdateCheck"
        Me.miUpdateCheck.Text = "Check for updates now"
        '
        'miUpdateAuto
        '
        Me.miUpdateAuto.Checked = True
        Me.miUpdateAuto.CheckOnClick = True
        Me.miUpdateAuto.CheckState = System.Windows.Forms.CheckState.Checked
        Me.miUpdateAuto.Name = "miUpdateAuto"
        Me.miUpdateAuto.Text = "Check for updates at start"
        '
        'statusMain
        '
        Me.statusMain.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.tsStatus, Me.tsRestart, Me.tsUpdate, Me.tsProgress})
        Me.statusMain.Name = "statusMain"
        Me.statusMain.TabIndex = 1
        '
        'tsStatus
        '
        Me.tsStatus.Name = "tsStatus"
        Me.tsStatus.Spring = True
        Me.tsStatus.Text = "Ready."
        Me.tsStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'tsProgress
        '
        Me.tsProgress.Name = "tsProgress"
        Me.tsProgress.Size = New System.Drawing.Size(220, 16)
        '
        'MainForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1040, 700)
        Me.Controls.Add(Me.tabMain)
        Me.Controls.Add(Me.statusMain)
        Me.MinimumSize = New System.Drawing.Size(900, 640)
        Me.Name = "MainForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Spectrogram"
        Me.tabMain.ResumeLayout(False)
        Me.tabI2S.ResumeLayout(False)
        Me.grpI2SImage.ResumeLayout(False)
        CType(Me.pbSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpI2SSettings.ResumeLayout(False)
        Me.tlpI2S.ResumeLayout(False)
        Me.tlpI2S.PerformLayout()
        CType(Me.nudI2SDuration, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nudI2SMin, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nudI2SMax, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nudI2SBins, System.ComponentModel.ISupportInitialize).EndInit()
        Me.flpI2SButtons.ResumeLayout(False)
        Me.tabS2I.ResumeLayout(False)
        Me.grpS2IResult.ResumeLayout(False)
        CType(Me.pbResult, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpS2ISettings.ResumeLayout(False)
        Me.tlpS2I.ResumeLayout(False)
        Me.tlpS2I.PerformLayout()
        CType(Me.nudS2IMin, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nudS2IMax, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nudS2IWidth, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nudS2IHeight, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nudS2IRange, System.ComponentModel.ISupportInitialize).EndInit()
        Me.flpS2IButtons.ResumeLayout(False)
        Me.pnlS2ITop.ResumeLayout(False)
        Me.statusMain.ResumeLayout(False)
        Me.statusMain.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents tabMain As System.Windows.Forms.TabControl
    Friend WithEvents tabI2S As System.Windows.Forms.TabPage
    Friend WithEvents grpI2SImage As System.Windows.Forms.GroupBox
    Friend WithEvents pbSource As System.Windows.Forms.PictureBox
    Friend WithEvents btnOpenImage As System.Windows.Forms.Button
    Friend WithEvents grpI2SSettings As System.Windows.Forms.GroupBox
    Friend WithEvents tlpI2S As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents lblI2SDuration As System.Windows.Forms.Label
    Friend WithEvents nudI2SDuration As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblI2SRate As System.Windows.Forms.Label
    Friend WithEvents cboI2SRate As System.Windows.Forms.ComboBox
    Friend WithEvents lblI2SMin As System.Windows.Forms.Label
    Friend WithEvents nudI2SMin As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblI2SMax As System.Windows.Forms.Label
    Friend WithEvents nudI2SMax As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblI2SBins As System.Windows.Forms.Label
    Friend WithEvents nudI2SBins As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblI2SScale As System.Windows.Forms.Label
    Friend WithEvents cboI2SScale As System.Windows.Forms.ComboBox
    Friend WithEvents chkI2SInvert As System.Windows.Forms.CheckBox
    Friend WithEvents chkI2SColor As System.Windows.Forms.CheckBox
    Friend WithEvents flpI2SButtons As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents btnI2SConvert As System.Windows.Forms.Button
    Friend WithEvents btnI2SCancel As System.Windows.Forms.Button
    Friend WithEvents btnI2SPlay As System.Windows.Forms.Button
    Friend WithEvents btnI2SStop As System.Windows.Forms.Button
    Friend WithEvents btnI2SSave As System.Windows.Forms.Button
    Friend WithEvents tabS2I As System.Windows.Forms.TabPage
    Friend WithEvents grpS2IResult As System.Windows.Forms.GroupBox
    Friend WithEvents pbResult As System.Windows.Forms.PictureBox
    Friend WithEvents grpS2ISettings As System.Windows.Forms.GroupBox
    Friend WithEvents tlpS2I As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents lblS2IFft As System.Windows.Forms.Label
    Friend WithEvents cboS2IFft As System.Windows.Forms.ComboBox
    Friend WithEvents lblS2IMin As System.Windows.Forms.Label
    Friend WithEvents nudS2IMin As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblS2IMax As System.Windows.Forms.Label
    Friend WithEvents nudS2IMax As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblS2IWidth As System.Windows.Forms.Label
    Friend WithEvents nudS2IWidth As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblS2IHeight As System.Windows.Forms.Label
    Friend WithEvents nudS2IHeight As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblS2IScale As System.Windows.Forms.Label
    Friend WithEvents cboS2IScale As System.Windows.Forms.ComboBox
    Friend WithEvents lblS2IMag As System.Windows.Forms.Label
    Friend WithEvents cboS2IMag As System.Windows.Forms.ComboBox
    Friend WithEvents lblS2IRange As System.Windows.Forms.Label
    Friend WithEvents nudS2IRange As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblS2IColor As System.Windows.Forms.Label
    Friend WithEvents cboS2IColor As System.Windows.Forms.ComboBox
    Friend WithEvents chkS2IColor As System.Windows.Forms.CheckBox
    Friend WithEvents flpS2IButtons As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents btnS2IConvert As System.Windows.Forms.Button
    Friend WithEvents btnS2ICancel As System.Windows.Forms.Button
    Friend WithEvents btnS2IPlay As System.Windows.Forms.Button
    Friend WithEvents btnS2IStop As System.Windows.Forms.Button
    Friend WithEvents btnS2ISave As System.Windows.Forms.Button
    Friend WithEvents pnlS2ITop As System.Windows.Forms.Panel
    Friend WithEvents btnOpenWav As System.Windows.Forms.Button
    Friend WithEvents lblWavInfo As System.Windows.Forms.Label
    Friend WithEvents statusMain As System.Windows.Forms.StatusStrip
    Friend WithEvents tsStatus As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents tsProgress As System.Windows.Forms.ToolStripProgressBar
    Friend WithEvents tsRestart As System.Windows.Forms.ToolStripButton
    Friend WithEvents tsUpdate As System.Windows.Forms.ToolStripDropDownButton
    Friend WithEvents miUpdateCheck As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents miUpdateAuto As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents tabEditor As System.Windows.Forms.TabPage
    Friend WithEvents editorPanel As EditorPanel
    Friend WithEvents tabBatch As System.Windows.Forms.TabPage
    Friend WithEvents batchPanel As BatchPanel
    Friend WithEvents btnI2SMix As System.Windows.Forms.Button
    Friend WithEvents tabLive As System.Windows.Forms.TabPage
    Friend WithEvents livePanel As LivePanel
    Friend WithEvents flpImageButtons As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents btnFromText As System.Windows.Forms.Button
    Friend WithEvents btnUseGenerated As System.Windows.Forms.Button

End Class
