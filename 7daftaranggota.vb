Imports MySql.Data.MySqlClient

Public Class _6daftaranggota

    Dim conn As New MySqlConnection("server=localhost;port=3306;username=root;password=;database=pustakara")
    Dim i As Integer
    Dim dr As MySqlDataReader

    '  TAMPIL DATA
    Public Sub tampil()
        DataGridView1.Rows.Clear()
        Try
            conn.Open()
            Dim cmd As New MySqlCommand("SELECT * FROM users", conn)
            dr = cmd.ExecuteReader
            While dr.Read
                DataGridView1.Rows.Add(
                    dr.Item("id"),
                    dr.Item("nama_lengkap"),
                    dr.Item("email"),
                    dr.Item("no_telepon"),
                    dr.Item("nama_pengguna"),
                    dr.Item("kata_sandi"),
                    dr.Item("peran")
                )
            End While
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    '   SIMPAN DATA
    Public Sub simpan()
        Try
            conn.Open()
            Dim cmd As New MySqlCommand("
                INSERT INTO users 
                (nama_lengkap, email, no_telepon, nama_pengguna, kata_sandi, peran) 
                VALUES (@nama_lengkap,@email,@no_telepon,@nama_pengguna,@kata_sandi,@peran);
            ", conn)

            cmd.Parameters.Clear()
            cmd.Parameters.AddWithValue("@nama_lengkap", TextBox7.Text)
            cmd.Parameters.AddWithValue("@email", TextBox3.Text)
            cmd.Parameters.AddWithValue("@no_telepon", TextBox4.Text)
            cmd.Parameters.AddWithValue("@nama_pengguna", TextBox1.Text)
            cmd.Parameters.AddWithValue("@kata_sandi", TextBox2.Text)
            cmd.Parameters.AddWithValue("@peran", ComboBox1.Text)

            i = cmd.ExecuteNonQuery
            If i > 0 Then
                MessageBox.Show("Data berhasil disimpan", "Tambah Data")
            Else
                MessageBox.Show("Data gagal disimpan", "Tambah Data")
            End If

        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    '   HAPUS
    Public Sub hapus()
        If MsgBox("Hapus data ini?", MsgBoxStyle.Question + vbYesNo) = vbYes Then
            Try
                conn.Open()
                Dim cmd As New MySqlCommand("DELETE FROM users WHERE id=@id", conn)
                cmd.Parameters.Clear()
                cmd.Parameters.AddWithValue("@id", DataGridView1.CurrentRow.Cells(0).Value)

                i = cmd.ExecuteNonQuery
                If i > 0 Then
                    MessageBox.Show("Data berhasil dihapus", "Hapus Data")
                Else
                    MessageBox.Show("Data gagal dihapus", "Hapus Data")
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

    '   UBAH
    Public Sub ubah()
        Try
            conn.Open()
            Dim cmd As New MySqlCommand("
                UPDATE users SET 
                    nama_lengkap=@nama_lengkap,
                    email=@email,
                    no_telepon=@no_telepon,
                    nama_pengguna=@nama_pengguna,
                    kata_sandi=@kata_sandi,
                    peran=@peran
                WHERE id=@id
            ", conn)

            cmd.Parameters.Clear()
            cmd.Parameters.AddWithValue("@id", DataGridView1.CurrentRow.Cells(0).Value)
            cmd.Parameters.AddWithValue("@nama_lengkap", TextBox7.Text)
            cmd.Parameters.AddWithValue("@email", TextBox3.Text)
            cmd.Parameters.AddWithValue("@no_telepon", TextBox4.Text)
            cmd.Parameters.AddWithValue("@nama_pengguna", TextBox1.Text)
            cmd.Parameters.AddWithValue("@kata_sandi", TextBox2.Text)
            cmd.Parameters.AddWithValue("@peran", ComboBox1.Text)

            i = cmd.ExecuteNonQuery
            If i > 0 Then
                MessageBox.Show("Data berhasil diubah", "Ubah Data")
            Else
                MessageBox.Show("Data gagal diubah", "Ubah Data")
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
        TextBox3.Clear()
        TextBox4.Clear()
        TextBox1.Clear()
        TextBox2.Clear()
        ComboBox1.SelectedIndex = -1

        Button1.Enabled = True
        TextBox7.Focus()
    End Sub

    '   LOAD FORM
    Private Sub _6daftaranggota_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        tampil()
        reset()
    End Sub

    '   TOMBOL TAMBAH
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        simpan()
        tampil()
        reset()
    End Sub

    '   PILIH ROW
    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        TextBox7.Text = DataGridView1.CurrentRow.Cells(1).Value
        TextBox3.Text = DataGridView1.CurrentRow.Cells(2).Value
        TextBox4.Text = DataGridView1.CurrentRow.Cells(3).Value
        TextBox1.Text = DataGridView1.CurrentRow.Cells(4).Value
        TextBox2.Text = DataGridView1.CurrentRow.Cells(5).Value
        ComboBox1.Text = DataGridView1.CurrentRow.Cells(6).Value

        Button1.Enabled = False
    End Sub

    '   TOMBOL UBAH
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        ubah()
        tampil()
        reset()
    End Sub

    '   TOMBOL HAPUS
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        hapus()
    End Sub

    '   SEARCH ALL COLUMN
    Private Sub TextBox6_TextChanged(sender As Object, e As EventArgs) Handles TextBox6.TextChanged
        DataGridView1.Rows.Clear()
        Try
            conn.Open()
            Dim cmd As New MySqlCommand("
                SELECT * FROM users 
                WHERE id LIKE '%" & TextBox6.Text & "%' 
                OR nama_lengkap LIKE '%" & TextBox6.Text & "%'
                OR email LIKE '%" & TextBox6.Text & "%'
                OR no_telepon LIKE '%" & TextBox6.Text & "%'
                OR nama_pengguna LIKE '%" & TextBox6.Text & "%'
                OR kata_sandi LIKE '%" & TextBox6.Text & "%'
                OR peran LIKE '%" & TextBox6.Text & "%'
            ", conn)

            dr = cmd.ExecuteReader
            While dr.Read
                DataGridView1.Rows.Add(
                    dr.Item("id"),
                    dr.Item("nama_lengkap"),
                    dr.Item("email"),
                    dr.Item("no_telepon"),
                    dr.Item("nama_pengguna"),
                    dr.Item("kata_sandi"),
                    dr.Item("peran")
                )
            End While

        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    '   KEMBALI
    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Form3.Show()
        Me.Hide()
    End Sub

End Class