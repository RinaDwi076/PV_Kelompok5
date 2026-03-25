Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports MySql.Data.MySqlClient

Public Class daftarbuku

    Dim conn As New MySqlConnection("server=localhost;port=3306;username=root;password=;database=pustakara")
    Dim i As Integer
    Dim dr As MySqlDataReader

    '   TAMPILKAN DATA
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

    '   SIMPAN (TAMBAH)
    Public Sub simpan()

        Try
            conn.Open()
            Dim cmd As New MySqlCommand("
                INSERT INTO buku (id_buku, judul, pengarang, penerbit, tahun, stok)
                VALUES (@id_buku, @judul, @pengarang, @penerbit, @tahun, @stok)
            ", conn)

            cmd.Parameters.Clear()
            cmd.Parameters.AddWithValue("@id_buku", TextBox7.Text)
            cmd.Parameters.AddWithValue("@judul", TextBox1.Text)
            cmd.Parameters.AddWithValue("@pengarang", TextBox2.Text)
            cmd.Parameters.AddWithValue("@penerbit", TextBox3.Text)
            cmd.Parameters.AddWithValue("@tahun", TextBox4.Text)
            cmd.Parameters.AddWithValue("@stok", TextBox5.Text)

            i = cmd.ExecuteNonQuery

            If i > 0 Then
                MessageBox.Show("Data buku berhasil disimpan!", "Tambah Data")
            Else
                MessageBox.Show("Data gagal disimpan!", "Tambah Data")
            End If

        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            conn.Close()
            tampil()
        End Try

    End Sub

    '   HAPUS DATA
    Public Sub hapus()

        If MsgBox("Hapus buku ini?", MsgBoxStyle.Question + vbYesNo) = vbYes Then
            Try
                conn.Open()
                Dim cmd As New MySqlCommand("DELETE FROM buku WHERE id_buku=@id", conn)

                cmd.Parameters.Clear()
                cmd.Parameters.AddWithValue("@id", DataGridView1.CurrentRow.Cells(0).Value)

                i = cmd.ExecuteNonQuery

                If i > 0 Then
                    MessageBox.Show("Data buku berhasil dihapus!", "Hapus Data")
                Else
                    MessageBox.Show("Gagal menghapus data!", "Hapus Data")
                End If

            Catch ex As Exception
                MsgBox(ex.Message)
            Finally
                conn.Close()
                tampil()
                reset()
            End Try
        End If

    End Sub

    '   UBAH DATA
    Public Sub ubah()

        Try
            conn.Open()
            Dim cmd As New MySqlCommand("
                UPDATE buku SET
                    judul=@judul,
                    pengarang=@pengarang,
                    penerbit=@penerbit,
                    tahun=@tahun,
                    stok=@stok
                WHERE id_buku=@id_buku
            ", conn)

            cmd.Parameters.Clear()
            cmd.Parameters.AddWithValue("@id_buku", TextBox7.Text)
            cmd.Parameters.AddWithValue("@judul", TextBox1.Text)
            cmd.Parameters.AddWithValue("@pengarang", TextBox2.Text)
            cmd.Parameters.AddWithValue("@penerbit", TextBox3.Text)
            cmd.Parameters.AddWithValue("@tahun", TextBox4.Text)
            cmd.Parameters.AddWithValue("@stok", TextBox5.Text)

            i = cmd.ExecuteNonQuery

            If i > 0 Then
                MessageBox.Show("Data buku berhasil diubah!", "Ubah Data")
            Else
                MessageBox.Show("Gagal mengubah data!", "Ubah Data")
            End If

        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            conn.Close()
            tampil()
        End Try

    End Sub

    '   RESET INPUT
    Public Sub reset()
        TextBox7.Clear()
        TextBox1.Clear()
        TextBox2.Clear()
        TextBox3.Clear()
        TextBox4.Clear()
        TextBox5.Clear()

        Button1.Enabled = True
        TextBox7.Focus()
    End Sub

    '   PILIH ROW → ISI TEXTBOX
    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) _
        Handles DataGridView1.CellClick

        TextBox7.Text = DataGridView1.CurrentRow.Cells(0).Value
        TextBox1.Text = DataGridView1.CurrentRow.Cells(1).Value
        TextBox2.Text = DataGridView1.CurrentRow.Cells(2).Value
        TextBox3.Text = DataGridView1.CurrentRow.Cells(3).Value
        TextBox4.Text = DataGridView1.CurrentRow.Cells(4).Value
        TextBox5.Text = DataGridView1.CurrentRow.Cells(5).Value

        Button1.Enabled = False

    End Sub

    '   SEARCH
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

    '   BUTTON TAMBAH
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        simpan()
        reset()
        tampil()
    End Sub

    '   BUTTON UBAH
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        ubah()
        reset()
    End Sub

    '   BUTTON HAPUS
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        hapus()
    End Sub

    '   BUTTON KEMBALI
    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Form3.Show()
        Me.Hide()
    End Sub

    '   LOAD FORM
    Private Sub _7daftarbuku_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        tampil()
        reset()
    End Sub

End Class