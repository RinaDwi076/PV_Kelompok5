Public Class Form1

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
    End Sub

    Private Sub MasukToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles MasukToolStripMenuItem.Click
        Me.Show()
    End Sub

    Private Sub BukuToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BukuToolStripMenuItem.Click
        Dim info As New _12bukupengunjung
        info.Source = "Form1"
        info.Show()
        Me.Hide()
    End Sub

    Private Sub LoginToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles LoginToolStripMenuItem1.Click
        Dim frmLogin As New Form2()
        frmLogin.Show()
        Me.Hide()
    End Sub

    Private Sub InformasiToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles InformasiToolStripMenuItem.Click
        Dim info As New _11informasi
        info.Source = "Form1"
        info.Show()
        Me.Hide()
    End Sub

End Class