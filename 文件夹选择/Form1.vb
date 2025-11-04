Imports System.Runtime.InteropServices
Imports System.Text
Imports ClassFolderSelectDialog
Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.Window

Public Class Form1


    Private Delegate Function BrowseCallbackProc(ByVal hwnd As IntPtr, ByVal uMsg As UInteger, ByVal lParam As IntPtr, ByVal lpData As IntPtr) As Integer
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim folderBrowserDialog1 As New FolderBrowserDialog() 'OpenFileDialog1
        If folderBrowserDialog1.ShowDialog() = DialogResult.OK Then
            Dim selectedFolder As String = folderBrowserDialog1.SelectedPath
            TextBox1.Text = (selectedFolder)
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim dialog As FolderSelectDialog = New FolderSelectDialog()
        dialog.InitialDirectory = "E:\win7虚拟机"
        If (dialog.ShowDialog(Me.Handle)) Then
            textBox1.Text = dialog.FileName
        End If



    End Sub
End Class
