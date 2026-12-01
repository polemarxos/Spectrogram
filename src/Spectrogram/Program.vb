Option Strict On
Option Explicit On

Imports System.Drawing
Imports System.Reflection
Imports System.Windows.Forms

Module Program

    <STAThread()>
    Public Sub Main()
        Application.SetHighDpiMode(HighDpiMode.SystemAware)
        Application.EnableVisualStyles()
        Application.Run(New MainForm())
    End Sub

End Module

''' <summary>Gives every window the application icon (embedded resource "app.ico").</summary>
Public Module AppIcon

    Private _icon As Icon

    Public Function Load() As Icon
        If _icon Is Nothing Then
            Using s As IO.Stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("app.ico")
                If s IsNot Nothing Then _icon = New Icon(s)
            End Using
        End If
        Return _icon
    End Function

End Module
