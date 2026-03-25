Imports MySql.Data.MySqlClient

Public Class _12bukupengunjung

    Public Source As String
    Dim conn As New MySqlConnection("server=localhost;port=3306;username=root;password=;database=pustakara")
    Dim dr As MySqlDataReader

    '   TAMPIL DATA BUKU
    Public Sub tampil()
        DataGridView1.Rows.Clear()

        Try
            conn.Open()
            Dim cmd As New MySqlCommand("SELECT * FROM buku", conn)
            dr = cmd.ExecuteReader

            While dr.Read
                DataGridView1.Rows.Add(
                    dr.Item("id_buku"),
                    dr.Item("judul"),
                    dr.Item("pengarang"),
                    dr.Item("penerbit"),
                    dr.Item("tahun"),
                    dr.Item("stok")
                )
            End While

        Catch ex As Exception
            MsgBox(ex.Message)

        Finally
            conn.Close()
        End Try
    End Sub

    '   LOAD FORM
    Private Sub _12bukupengunjung_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        tampil()
    End Sub

    '   SEARCH (SEMUA KOLOM)
    Private Sub TextBox6_TextChanged(sender As Object, e As EventArgs) Handles TextBox6.TextChanged
        DataGridView1.Rows.Clear()

        Try
            conn.Open()
            Dim cmd As New MySqlCommand("
                SELECT * FROM buku
                WHERE id_buku LIKE '%" & TextBox6.Text & "%'
                OR judul LIKE '%" & TextBox6.Text & "%'
                OR pengarang LIKE '%" & TextBox6.Text & "%'
                OR penerbit LIKE '%" & TextBox6.Text & "%'
                OR tahun LIKE '%" & TextBox6.Text & "%'
                OR stok LIKE '%" & TextBox6.Text & "%'
            ", conn)

            dr = cmd.ExecuteReader

            While dr.Read
                DataGridView1.Rows.Add(
                    dr.Item("id_buku"),
                    dr.Item("judul"),
                    dr.Item("pengarang"),
                    dr.Item("penerbit"),
                    dr.Item("tahun"),
                    dr.Item("stok")
                )
            End While

        Catch ex As Exception
            MsgBox(ex.Message)

        Finally
            conn.Close()
        End Try
    End Sub

    '   KEMBALI
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If Source = "Pengunjung" Then
            _4visitor.Show()
        Else
            Form1.Show()
        End If
        Me.Hide()
    End Sub

End Class