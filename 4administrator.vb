Public Class Form3
    Private Sub KeluarToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles KeluarToolStripMenuItem.Click
        Form1.Show()
        Me.Hide()
    End Sub

    Private Sub InformasiToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles InformasiToolStripMenuItem.Click
        Dim info As New _11informasi
        info.Source = "Admin"
        info.Show()
        Me.Hide()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim daftarbukuadmin As New daftarbuku()
        daftarbukuadmin.Show()
        Me.Hide()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim daftaranggota As New _6daftaranggota()
        daftaranggota.Show()
        Me.Hide()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim info As New _10riwayat_transaksi
        info.Source = "Admin"
        info.Show()
        Me.Hide()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim info As New _8peminjaman
        info.Source = "Admin"
        info.Show()
        Me.Hide()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Dim frmpengembalian As New _9pengembalian()
        frmpengembalian.Show()
        Me.Hide()
    End Sub
End Class