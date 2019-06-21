Public Class Form1

    Private Sub CheckBox1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckBox1.CheckedChanged
        If CheckBox1.Checked = True Then
            TextBox1.UseSystemPasswordChar = False
            TextBox1.Focus()
        Else
            TextBox1.UseSystemPasswordChar = True
            TextBox1.Focus()
        End If
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        My.Settings.VideoList.Clear()
        For Each item In VideoList.Items
            My.Settings.VideoList.Add(item.ToString)
        Next
        My.Settings.Password = TextBox1.Text
        My.Settings.StartUpEnabled = CheckBox2.Checked
        My.Settings.Save()
        End
    End Sub

    Private Sub Form1_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        VideoPlayer.Show()
        VideoPlayer.Focus()
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        For Each item In My.Settings.VideoList
            VideoList.Items.Add(item.ToString)
        Next
        TextBox1.Text = My.Settings.Password
        CheckBox2.Checked = My.Settings.StartUpEnabled
    End Sub

    Private Sub LinkLabel2_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel2.LinkClicked
        Try
            VideoList.Focus()
            VideoList.SelectedIndex = 0
        Catch ex As Exception
        End Try
        Dim OpenFileDialog1 As New OpenFileDialog
        OpenFileDialog1.Filter = "MP4|*.mp4|MP3|*.mp3"
        If OpenFileDialog1.ShowDialog = Windows.Forms.DialogResult.OK Then
            Try
                VideoList.Items.Add(OpenFileDialog1.FileName)
            Catch ex As Exception
                Dim msgresult As DialogResult = MessageBox.Show("Sorry this file is unrecognizable!", _
"Error opening data : E01", _
MessageBoxButtons.OK, _
MessageBoxIcon.Error, _
MessageBoxDefaultButton.Button1)
            End Try
        End If
    End Sub

    Private Sub LinkLabel3_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel3.LinkClicked
        Try
            VideoList.Focus()
        Catch ex As Exception
        End Try
        Dim msgresult As DialogResult = MessageBox.Show("Would you like to remove the selected item?", _
"Clear buffer...", _
MessageBoxButtons.YesNo, _
MessageBoxIcon.Exclamation, _
MessageBoxDefaultButton.Button1)
        If msgresult = DialogResult.Yes Then
            VideoList.Items.Remove(VideoList.SelectedItem)
        End If
    End Sub

    Private Sub LinkLabel4_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel4.LinkClicked
        Dim msgresult As DialogResult = MessageBox.Show("Would you like to remove all?", _
"Clear buffer...", _
MessageBoxButtons.YesNo, _
MessageBoxIcon.Exclamation, _
MessageBoxDefaultButton.Button1)
        If msgresult = DialogResult.Yes Then
            VideoList.Items.Clear()
        End If
    End Sub

    Private Sub LinkLabel5_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel5.LinkClicked
        VideoPlayer.Show()
        VideoPlayer.Focus()
        Me.Close()
    End Sub

    Private Sub LinkLabel1_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        Dim msgresult As DialogResult = MessageBox.Show("This copy of the software is made by Shannon Fonseka. (c)2019", _
"About", _
MessageBoxButtons.OK, _
MessageBoxIcon.None, _
MessageBoxDefaultButton.Button1)
    End Sub

    Private Sub CheckBox2_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckBox2.CheckedChanged
        Try
            If CheckBox2.Checked = True Then
                My.Computer.Registry.LocalMachine.OpenSubKey("SOFTWARE\Microsoft\Windows\CurrentVersion\Run", True).SetValue(Application.ProductName, Application.ExecutablePath)
            Else
                My.Computer.Registry.LocalMachine.OpenSubKey("SOFTWARE\Microsoft\Windows\CurrentVersion\Run", True).DeleteValue(Application.ProductName)
            End If
        Catch ex As Exception
        End Try
    End Sub
End Class
