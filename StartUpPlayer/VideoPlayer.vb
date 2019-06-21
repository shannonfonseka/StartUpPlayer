Public Class VideoPlayer

    Private Sub SettingsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SettingsToolStripMenuItem.Click
        Checker.Show()
        Checker.Focus()
        Me.Close()
        Checker.RadioButton1.Checked = True
    End Sub

    Private Sub VideoPlayer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            If My.Settings.VideoList.Count = 0 Or My.Settings.Password = "" Then
                ListBox1.SelectedIndex = 0
                Me.WindowState = FormWindowState.Minimized
                Checker.Show()
                Checker.Focus()
                Checker.RadioButton1.Checked = True
            End If
            For Each item In My.Settings.VideoList
                ListBox1.Items.Add(item)
            Next
        Catch ex As Exception
            Dim msgresult As DialogResult = MessageBox.Show("The setup is not complete, check your content or password!", _
"Error opening list!", _
MessageBoxButtons.OK, _
MessageBoxIcon.Error, _
MessageBoxDefaultButton.Button1)
            PlaylistToolStripMenuItem.Enabled = False
        End Try
    End Sub

    Private Sub PlaylistToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PlaylistToolStripMenuItem.Click
        Try
            If ListBox1.Visible = True Then
                Panel1.Visible = False
            Else
                Panel1.Visible = True
                ListBox1.Focus()
                ListBox1.SelectedIndex = 0
            End If
        Catch ex As Exception
            Dim msgresult As DialogResult = MessageBox.Show("The setup is not complete, check your content or password!", _
"Error opening list!", _
MessageBoxButtons.OK, _
MessageBoxIcon.Warning, _
MessageBoxDefaultButton.Button1)
            PlaylistToolStripMenuItem.Enabled = False
        End Try
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        VideoPlay.URL = ListBox1.SelectedItem
        PlayToolStripMenuItem.Enabled = True
        PlayToolStripMenuItem.Text = "Pause"
        StopToolStripMenuItem.Enabled = True
        Panel1.Hide()
    End Sub

    Private Sub VideoPlay_ClickEvent(ByVal sender As Object, ByVal e As AxWMPLib._WMPOCXEvents_ClickEvent) Handles VideoPlay.ClickEvent
        Panel1.Visible = False
    End Sub

    Private Sub PlayToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PlayToolStripMenuItem.Click
        StopToolStripMenuItem.Enabled = True
        If PlayToolStripMenuItem.Text = "Pause" Then
            VideoPlay.Ctlcontrols.pause()
            PlayToolStripMenuItem.Text = "Play"
        Else
            VideoPlay.Ctlcontrols.play()
            PlayToolStripMenuItem.Text = "Pause"
        End If
    End Sub

    Private Sub StopToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles StopToolStripMenuItem.Click
        StopToolStripMenuItem.Enabled = False
        PlayToolStripMenuItem.Enabled = False
        VideoPlay.Ctlcontrols.stop()
        PlayToolStripMenuItem.Text = "Play"
    End Sub

    Private Sub VideoPlay_PlayStateChange(ByVal sender As Object, ByVal e As AxWMPLib._WMPOCXEvents_PlayStateChangeEvent) Handles VideoPlay.PlayStateChange
        If VideoPlay.playState = WMPLib.WMPPlayState.wmppsMediaEnded Then
            PlayToolStripMenuItem.Text = "Play"
            StopToolStripMenuItem.Enabled = False
        ElseIf VideoPlay.playState = WMPLib.WMPPlayState.wmppsStopped Then
            PlayToolStripMenuItem.Text = "Play"
            StopToolStripMenuItem.Enabled = False
            PlayToolStripMenuItem.Enabled = False
        ElseIf VideoPlay.playState = WMPLib.WMPPlayState.wmppsReady Then
            PlayToolStripMenuItem.Text = "Play"
            StopToolStripMenuItem.Enabled = False
        End If
    End Sub

    Private Sub VideoPlay_Warning(ByVal sender As Object, ByVal e As AxWMPLib._WMPOCXEvents_WarningEvent) Handles VideoPlay.Warning
        Dim msgresult As DialogResult = MessageBox.Show("The media is unavailable!", _
"Error opening list!", _
MessageBoxButtons.OK, _
MessageBoxIcon.Warning, _
MessageBoxDefaultButton.Button1)
    End Sub

    Private Sub AboutToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AboutToolStripMenuItem.Click
        Dim msgresult As DialogResult = MessageBox.Show("This copy of the software is made by Shannon Fonseka. (c)2019", _
"About", _
MessageBoxButtons.OK, _
MessageBoxIcon.None, _
MessageBoxDefaultButton.Button1)
    End Sub
End Class