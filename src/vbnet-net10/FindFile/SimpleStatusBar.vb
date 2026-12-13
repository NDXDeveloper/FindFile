'------------------------------------------------------------------------------
'
'  FindFile - status bar of the main window
'
'  Copyright (c) 2026 NdxDev (ndxdev@gmail.com)
'  Released under the MIT license, see LICENSE.txt
'
'------------------------------------------------------------------------------

Imports System.ComponentModel
Imports System.Runtime.InteropServices

''' <summary>
''' Status bar with one line of text: the status bar control of Windows itself.
''' <para>The StatusBar control of the .NET Framework cannot be used in .NET any more, and
''' the StatusStrip control which replaces it is slow when its text changes very often
''' (the main window shows every folder that is searched).</para>
''' </summary>
<System.ComponentModel.DesignerCategory("Code")>
Public Class SimpleStatusBar
    Inherits Control

    Private Const WM_USER As Integer = &H400
    Private Const SB_SIMPLE As Integer = WM_USER + 9
    Private Const SB_SETTEXT As Integer = WM_USER + 11      ' SB_SETTEXTW
    Private Const SB_SIMPLEID As Integer = &HFF
    Private Const SBT_NOBORDERS As Integer = &H100
    Private Const SBARS_SIZEGRIP As Integer = &H100
    Private Const CCS_NORESIZE As Integer = &H4
    Private Const CCS_NOPARENTALIGN As Integer = &H8

    Private fText As String = String.Empty

    Public Sub New()
        ' The control is drawn by Windows, not by Windows Forms
        SetStyle(ControlStyles.UserPaint Or ControlStyles.Selectable, False)
        MyBase.Dock = DockStyle.Bottom
        MyBase.TabStop = False
    End Sub

    Protected Overrides ReadOnly Property CreateParams As CreateParams
        Get
            Dim params = MyBase.CreateParams
            params.ClassName = "msctls_statusbar32"
            ' The position and the size are those given by Windows Forms (see Dock); the
            ' grip in the corner resizes the window
            params.Style = params.Style Or CCS_NOPARENTALIGN Or CCS_NORESIZE Or SBARS_SIZEGRIP
            Return params
        End Get
    End Property

    Protected Overrides ReadOnly Property DefaultSize As Size
        Get
            Return New Size(100, 22)
        End Get
    End Property

    ''' <summary>Text shown by the status bar.</summary>
    <DefaultValue("")>
    <Localizable(True)>
    Public Overrides Property Text As String
        Get
            Return fText
        End Get
        Set(value As String)
            If value Is Nothing Then value = String.Empty
            If String.Equals(fText, value, StringComparison.Ordinal) Then Return
            fText = value
            ShowText()
            OnTextChanged(EventArgs.Empty)
        End Set
    End Property

    <DefaultValue(DockStyle.Bottom)>
    Public Overrides Property Dock As DockStyle
        Get
            Return MyBase.Dock
        End Get
        Set(value As DockStyle)
            MyBase.Dock = value
        End Set
    End Property

    <DefaultValue(False)>
    Public Shadows Property TabStop As Boolean
        Get
            Return MyBase.TabStop
        End Get
        Set(value As Boolean)
            MyBase.TabStop = value
        End Set
    End Property

    Protected Overrides Sub OnHandleCreated(e As EventArgs)
        MyBase.OnHandleCreated(e)
        ' "Simple" mode: a single part, as wide as the bar
        SendMessage(Handle, SB_SIMPLE, New IntPtr(1), IntPtr.Zero)
        ShowText()
    End Sub

    Private Sub ShowText()
        If IsHandleCreated Then
            SendMessage(Handle, SB_SETTEXT, New IntPtr(SB_SIMPLEID Or SBT_NOBORDERS), fText)
        End If
    End Sub

    <DllImport("user32.dll", EntryPoint:="SendMessageW")>
    Private Shared Function SendMessage(hWnd As IntPtr, msg As Integer, wParam As IntPtr, lParam As IntPtr) As IntPtr
    End Function

    <DllImport("user32.dll", EntryPoint:="SendMessageW", CharSet:=CharSet.Unicode)>
    Private Shared Function SendMessage(hWnd As IntPtr, msg As Integer, wParam As IntPtr, lParam As String) As IntPtr
    End Function

End Class
