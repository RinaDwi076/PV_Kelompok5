Public Class _4visitor
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim info As New _12bukupengunjung
        info.Source = "Pengunjung"
        info.Show()
        Me.Hide()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim info As New _10riwayat_transaksi
        info.Source = "Pengunjung"
        info.Show()
        Me.Hide()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim info As New _8peminjaman
        info.Source = "Pengunjung"
        info.Show()
        Me.Hide()
    End Sub

    Private Sub KeluarToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles KeluarToolStripMenuItem.Click
        Form1.Show()
        Me.Hide()
    End Sub

    Private Sub InformasiToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles InformasiToolStripMenuItem.Click
        Dim info As New _11informasi
        info.Source = "Pengunjung"
        info.Show()
        Me.Hide()
    End Sub
End Class