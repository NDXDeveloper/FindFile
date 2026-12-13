//------------------------------------------------------------------------------
//
//  FindFile - start of the program
//
//  Copyright (c) 2026 NdxDev (ndxdev@gmail.com)
//  Released under the MIT license, see LICENSE.txt
//
//------------------------------------------------------------------------------

using System;
using System.Windows.Forms;

namespace FindFileApp;

internal static class Program
{
    /// <summary>
    /// The main entry point for the application.
    /// </summary>
    [STAThread]
    private static void Main()
    {
        // Applies the settings of the project file (see ApplicationHighDpiMode in
        // FindFile.csproj): visual styles, and the same display as the .NET Framework
        // edition of FindFile on a screen scaled above 100 %
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}
