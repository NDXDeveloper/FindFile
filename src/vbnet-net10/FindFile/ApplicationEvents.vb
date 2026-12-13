'------------------------------------------------------------------------------
'
'  FindFile - settings of the application
'
'  Copyright (c) 2026 NdxDev (ndxdev@gmail.com)
'  Released under the MIT license, see LICENSE.txt
'
'------------------------------------------------------------------------------

Imports Microsoft.VisualBasic.ApplicationServices

Namespace My

    Partial Friend Class MyApplication

        Private Sub MyApplication_ApplyApplicationDefaults(sender As Object, e As ApplyApplicationDefaultsEventArgs) Handles Me.ApplyApplicationDefaults
            ' Same display as the .NET Framework edition of FindFile: on a screen scaled above
            ' 100 %, Windows enlarges the window as a whole.
            ' Without this line a .NET program is "system aware": the text is sharper on such
            ' screens, but the columns of the list keep their width in pixels and cut their
            ' text - they have to be scaled in MainForm before this mode is used.
            e.HighDpiMode = HighDpiMode.DpiUnaware
        End Sub

    End Class

End Namespace
