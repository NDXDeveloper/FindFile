//------------------------------------------------------------------------------
//
//  FindFile - status bar of the main window
//
//  Copyright (c) 2026 NdxDev (ndxdev@gmail.com)
//  Released under the MIT license, see LICENSE.txt
//
//------------------------------------------------------------------------------

using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace FindFileApp;

/// <summary>
/// Status bar with one line of text: the status bar control of Windows itself.
/// <para>The StatusBar control of the .NET Framework cannot be used in .NET any more, and
/// the StatusStrip control which replaces it is slow when its text changes very often
/// (the main window shows every folder that is searched).</para>
/// </summary>
[DesignerCategory("Code")]
public class SimpleStatusBar : Control
{
    private const int WM_USER = 0x400;
    private const int SB_SIMPLE = WM_USER + 9;
    private const int SB_SETTEXT = WM_USER + 11;        // SB_SETTEXTW
    private const int SB_SIMPLEID = 0xFF;
    private const int SBT_NOBORDERS = 0x100;
    private const int SBARS_SIZEGRIP = 0x100;
    private const int CCS_NORESIZE = 0x4;
    private const int CCS_NOPARENTALIGN = 0x8;

    private string _text = string.Empty;

    public SimpleStatusBar()
    {
        // The control is drawn by Windows, not by Windows Forms
        SetStyle(ControlStyles.UserPaint | ControlStyles.Selectable, false);
        base.Dock = DockStyle.Bottom;
        base.TabStop = false;
    }

    protected override CreateParams CreateParams
    {
        get
        {
            CreateParams createParams = base.CreateParams;
            createParams.ClassName = "msctls_statusbar32";
            // The position and the size are those given by Windows Forms (see Dock); the
            // grip in the corner resizes the window
            createParams.Style = createParams.Style | CCS_NOPARENTALIGN | CCS_NORESIZE | SBARS_SIZEGRIP;
            return createParams;
        }
    }

    protected override Size DefaultSize
    {
        get
        {
            return new Size(100, 22);
        }
    }

    /// <summary>Text shown by the status bar.</summary>
    [DefaultValue("")]
    [Localizable(true)]
    [AllowNull]
    public override string Text
    {
        get
        {
            return _text;
        }
        set
        {
            value ??= string.Empty;
            if (string.Equals(_text, value, StringComparison.Ordinal)) return;
            _text = value;
            ShowText();
            OnTextChanged(EventArgs.Empty);
        }
    }

    [DefaultValue(DockStyle.Bottom)]
    public override DockStyle Dock
    {
        get
        {
            return base.Dock;
        }
        set
        {
            base.Dock = value;
        }
    }

    [DefaultValue(false)]
    public new bool TabStop
    {
        get
        {
            return base.TabStop;
        }
        set
        {
            base.TabStop = value;
        }
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        // "Simple" mode: a single part, as wide as the bar
        SendMessage(Handle, SB_SIMPLE, new IntPtr(1), IntPtr.Zero);
        ShowText();
    }

    private void ShowText()
    {
        if (IsHandleCreated)
        {
            SendMessage(Handle, SB_SETTEXT, new IntPtr(SB_SIMPLEID | SBT_NOBORDERS), _text);
        }
    }

    [DllImport("user32.dll", EntryPoint = "SendMessageW")]
    private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

    [DllImport("user32.dll", EntryPoint = "SendMessageW", CharSet = CharSet.Unicode)]
    private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);
}
