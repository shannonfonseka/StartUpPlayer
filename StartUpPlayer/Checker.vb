Public Class Checker

    Private Sub CheckBox1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckBox1.CheckedChanged
        If CheckBox1.Checked = True Then
            TextBox1.UseSystemPasswordChar = False
            TextBox1.Focus()
        Else
            TextBox1.UseSystemPasswordChar = True
            TextBox1.Focus()
        End If
    End Sub

    Private Sub Checker_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        TextBox1.Focus()
        Try
            If My.Settings.Password = "" Then
                Form1.Show()
                Form1.Focus()
                Me.Close()
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Me.Close()
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        If TextBox1.Text = My.Settings.Password Then
            If RadioButton1.Checked = True Then
                Form1.Show()
                Form1.Focus()
                Me.Close()
            Else
                VideoPlayer.Show()
                VideoPlayer.Focus()
                VideoPlayer.WindowState = FormWindowState.Normal
                Me.Close()
            End If
        Else
            Dim msgresult As DialogResult = MessageBox.Show("Password is incorrect!", _
"Error checking you!", _
MessageBoxButtons.OK, _
MessageBoxIcon.Error, _
MessageBoxDefaultButton.Button1)
            TextBox1.Focus()
        End If
    End Sub

    Private Sub RadioButton1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RadioButton1.CheckedChanged
        TextBox1.Focus()
    End Sub

    Private Sub RadioButton2_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RadioButton2.CheckedChanged
        TextBox1.Focus()
    End Sub
End Class