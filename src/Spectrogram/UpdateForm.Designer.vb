Imports System.Drawing
Imports System.Windows.Forms

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class UpdateForm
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
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.lblVersions = New System.Windows.Forms.Label()
        Me.txtNotes = New System.Windows.Forms.TextBox()
        Me.pnlButtons = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnLater = New System.Windows.Forms.Button()
        Me.btnUpdate = New System.Windows.Forms.Button()
        Me.pnlButtons.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblTitle
        '
        Me.lblTitle.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Padding = New System.Windows.Forms.Padding(12, 12, 12, 0)
        Me.lblTitle.Size = New System.Drawing.Size(560, 42)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "A new version is available"
        '
        'lblVersions
        '
        Me.lblVersions.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblVersions.Name = "lblVersions"
        Me.lblVersions.Padding = New System.Windows.Forms.Padding(12, 0, 12, 4)
        Me.lblVersions.Size = New System.Drawing.Size(560, 26)
        Me.lblVersions.TabIndex = 1
        Me.lblVersions.Text = "Version"
        '
        'txtNotes
        '
        Me.txtNotes.BackColor = System.Drawing.SystemColors.Window
        Me.txtNotes.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtNotes.Multiline = True
        Me.txtNotes.Name = "txtNotes"
        Me.txtNotes.ReadOnly = True
        Me.txtNotes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtNotes.TabIndex = 2
        '
        'pnlButtons
        '
        Me.pnlButtons.Controls.Add(Me.btnLater)
        Me.pnlButtons.Controls.Add(Me.btnUpdate)
        Me.pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft
        Me.pnlButtons.Name = "pnlButtons"
        Me.pnlButtons.Padding = New System.Windows.Forms.Padding(8)
        Me.pnlButtons.Size = New System.Drawing.Size(560, 58)
        Me.pnlButtons.TabIndex = 3
        '
        'btnLater
        '
        Me.btnLater.DialogResult = System.Windows.Forms.DialogResult.No
        Me.btnLater.Name = "btnLater"
        Me.btnLater.Size = New System.Drawing.Size(120, 38)
        Me.btnLater.TabIndex = 1
        Me.btnLater.Text = "Later"
        Me.btnLater.UseVisualStyleBackColor = True
        '
        'btnUpdate
        '
        Me.btnUpdate.DialogResult = System.Windows.Forms.DialogResult.Yes
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(180, 38)
        Me.btnUpdate.TabIndex = 0
        Me.btnUpdate.Text = "Update now"
        Me.btnUpdate.UseVisualStyleBackColor = True
        '
        'UpdateForm
        '
        Me.AcceptButton = Me.btnUpdate
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.btnLater
        Me.ClientSize = New System.Drawing.Size(560, 440)
        Me.Controls.Add(Me.txtNotes)
        Me.Controls.Add(Me.pnlButtons)
        Me.Controls.Add(Me.lblVersions)
        Me.Controls.Add(Me.lblTitle)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(420, 320)
        Me.Name = "UpdateForm"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Spectrogram update"
        Me.pnlButtons.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents lblVersions As System.Windows.Forms.Label
    Friend WithEvents txtNotes As System.Windows.Forms.TextBox
    Friend WithEvents pnlButtons As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents btnLater As System.Windows.Forms.Button
    Friend WithEvents btnUpdate As System.Windows.Forms.Button

End Class
