Option Strict On
Option Explicit On

Imports System.Drawing
Imports System.Windows.Forms

''' <summary>Shows what is new in a release and asks whether to install it.
''' DialogResult.Yes = update now (or open the download page), DialogResult.No = later.</summary>
Public Class UpdateForm

    Private ReadOnly _info As UpdateInfo
    Private ReadOnly _canInstall As Boolean

    Public Sub New(info As UpdateInfo, canInstall As Boolean)
        InitializeComponent()
        _info = info
        _canInstall = canInstall
    End Sub

    Private Sub UpdateForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Icon = AppIcon.Load()
        lblTitle.Text = "Spectrogram " & _info.Tag & " is available"
        lblVersions.Text = "You have version " & Updater.CurrentVersion().ToString() & "."

        If _info.Notes <> "" Then
            txtNotes.Text = _info.Notes
        Else
            txtNotes.Text = "No release notes were published for this version."
        End If
        txtNotes.SelectionStart = 0
        txtNotes.SelectionLength = 0

        If _canInstall Then
            btnUpdate.Text = "Update now"
        Else
            btnUpdate.Text = "Open download page"
            lblVersions.Text &= "  This copy cannot update itself."
        End If
    End Sub

End Class
