Imports MySql.Data.MySqlClient

Public Class _8peminjaman

    ' koneksi database
    Dim conn As New MySqlConnection("server=localhost;port=3306;username=root;password=;database=pustakara")
    Dim da As MySqlDataAdapter
    Dim dt As DataTable
    Dim cmd As MySqlCommand
    Public Source As String ' menentukan asal (Admin atau Pengunjung)

    ' FORM LOAD
    Private Sub _8peminjaman_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            conn.Open()
            LoadDataBuku()
            UpdateStatus()
            LoadDataPeminjaman()

            ' batasi date picker agar tidak bisa pilih tanggal kembali < tanggal pinjam
            DateTimePicker1.Value = Date.Now
            DateTimePicker2.MinDate = Date.Now
            AddHandler DateTimePicker1.ValueChanged, AddressOf DateTimePicker1_ValueChanged

        Catch ex As Exception
            MessageBox.Show("Gagal koneksi ke database: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    ' Saat tanggal pinjam berubah, ubah batas minimal tanggal kembali
    Private Sub DateTimePicker1_ValueChanged(sender As Object, e As EventArgs)
        DateTimePicker2.MinDate = DateTimePicker1.Value
    End Sub

    ' LOAD DATA BUKU
    Private Sub LoadDataBuku()
        da = New MySqlDataAdapter("SELECT * FROM buku WHERE stok > 0", conn)
        dt = New DataTable()
        da.Fill(dt)
        DataGridView2.DataSource = dt

        ComboBox1.DataSource = dt
        ComboBox1.DisplayMember = "judul"
        ComboBox1.ValueMember = "id_buku"
        ComboBox1.SelectedIndex = -1

        ' Atur lebar kolom DataGridView2
        For Each col As DataGridViewColumn In DataGridView2.Columns
            If col.Name = "judul" OrElse col.Name = "pengarang" OrElse col.Name = "penerbit" Then
                col.Width = 150
            Else
                col.Width = 100
            End If
        Next

        ' Styling DataGridView2
        DataGridView2.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
        DataGridView2.DefaultCellStyle.WrapMode = DataGridViewTriState.True
        DataGridView2.ColumnHeadersDefaultCellStyle.Font = New Font("Nirmala UI", 9, FontStyle.Bold)
    End Sub

    ' LOAD DATA PEMINJAMAN
    Private Sub LoadDataPeminjaman()
        da = New MySqlDataAdapter("SELECT * FROM peminjaman", conn)
        dt = New DataTable()
        da.Fill(dt)
        DataGridView1.DataSource = dt

        ' Atur semua kolom DataGridView1 jadi width 150
        For Each col As DataGridViewColumn In DataGridView1.Columns
            col.Width = 150
        Next

        ' Warna merah untuk status "Terlambat"
        For Each row As DataGridViewRow In DataGridView1.Rows
            If row.Cells("status").Value IsNot Nothing AndAlso row.Cells("status").Value.ToString() = "Terlambat" Then
                row.DefaultCellStyle.BackColor = Color.LightCoral
            End If
        Next

        ' Styling DataGridView1
        DataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
        DataGridView1.DefaultCellStyle.WrapMode = DataGridViewTriState.True
        DataGridView1.ColumnHeadersDefaultCellStyle.Font = New Font("Nirmala UI", 9, FontStyle.Bold)
    End Sub

    ' CARI BUKU
    Private Sub TextBox6_TextChanged(sender As Object, e As EventArgs) Handles TextBox6.TextChanged
        Dim keyword As String = TextBox6.Text.Trim()
        da = New MySqlDataAdapter("SELECT * FROM buku WHERE (judul LIKE @kw OR pengarang LIKE @kw) AND stok > 0", conn)
        da.SelectCommand.Parameters.AddWithValue("@kw", "%" & keyword & "%")
        dt = New DataTable()
        da.Fill(dt)
        DataGridView2.DataSource = dt

        ' Atur ulang lebar kolom setelah search
        For Each col As DataGridViewColumn In DataGridView2.Columns
            If col.Name = "judul" OrElse col.Name = "pengarang" OrElse col.Name = "penerbit" Then
                col.Width = 150
            Else
                col.Width = 100
            End If
        Next
    End Sub

    ' PILIH BUKU DARI GRID
    Private Sub DataGridView2_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView2.CellClick
        If e.RowIndex >= 0 Then
            ComboBox1.Text = DataGridView2.Rows(e.RowIndex).Cells("judul").Value.ToString()
        End If
    End Sub

    ' VALIDASI INPUT
    Private Function ValidasiInput() As Boolean
        If TextBox1.Text.Trim() = "" OrElse
           TextBox4.Text.Trim() = "" OrElse
           TextBox2.Text.Trim() = "" OrElse
           TextBox3.Text.Trim() = "" OrElse
           TextBox7.Text.Trim() = "" OrElse
           ComboBox1.SelectedIndex = -1 Then
            MessageBox.Show("Harap lengkapi semua data terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        ' validasi tanggal (tidak boleh kembali sebelum pinjam)
        If DateTimePicker2.Value.Date < DateTimePicker1.Value.Date Then
            MessageBox.Show("Tanggal kembali tidak boleh lebih awal dari tanggal pinjam!", "Kesalahan Tanggal", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End If

        Return True
    End Function

    ' SIMPAN DATA
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If Not ValidasiInput() Then Exit Sub

        Dim judul As String = ComboBox1.Text
        Dim jumlah As Integer = Convert.ToInt32(TextBox7.Text)
        Dim tglPinjam As Date = DateTimePicker1.Value
        Dim tglKembali As Date = DateTimePicker2.Value

        Try
            conn.Open()

            ' cek stok buku
            Dim queryStok As String = "SELECT stok FROM buku WHERE judul = @judul"
            cmd = New MySqlCommand(queryStok, conn)
            cmd.Parameters.AddWithValue("@judul", judul)
            Dim stok As Integer = Convert.ToInt32(cmd.ExecuteScalar())

            If stok < jumlah Then
                MessageBox.Show("Stok buku tidak mencukupi!", "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            ' konfirmasi
            Dim konfirmasi As DialogResult = MessageBox.Show(
                $"Apakah Anda yakin ingin meminjam buku '{judul}' sebanyak {jumlah}?" & vbCrLf &
                $"Tanggal pengembalian: {tglKembali:dd MMMM yyyy}.",
                "Konfirmasi Peminjaman", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            If konfirmasi = DialogResult.Yes Then
                ' Masukkan ke tabel peminjaman
                Dim queryInsert As String =
                    "INSERT INTO peminjaman (nama_lengkap, alamat, no_telepon, email, judul_buku, tanggal_pinjam, tanggal_kembali, jumlah_buku, status) 
                     VALUES (@nama, @alamat, @telp, @email, @judul, @tglPinjam, @tglKembali, @jumlah, 'Sedang Dipinjam')"
                cmd = New MySqlCommand(queryInsert, conn)
                cmd.Parameters.AddWithValue("@nama", TextBox1.Text)
                cmd.Parameters.AddWithValue("@alamat", TextBox4.Text)
                cmd.Parameters.AddWithValue("@telp", TextBox2.Text)
                cmd.Parameters.AddWithValue("@email", TextBox3.Text)
                cmd.Parameters.AddWithValue("@judul", judul)
                cmd.Parameters.AddWithValue("@tglPinjam", tglPinjam)
                cmd.Parameters.AddWithValue("@tglKembali", tglKembali)
                cmd.Parameters.AddWithValue("@jumlah", jumlah)
                cmd.ExecuteNonQuery()

                ' Kurangi stok buku
                Dim queryUpdate As String = "UPDATE buku SET stok = stok - @jumlah WHERE judul = @judul"
                cmd = New MySqlCommand(queryUpdate, conn)
                cmd.Parameters.AddWithValue("@jumlah", jumlah)
                cmd.Parameters.AddWithValue("@judul", judul)
                cmd.ExecuteNonQuery()

                MessageBox.Show($"Buku '{judul}' berhasil dipinjam!" & vbCrLf &
                                $"Harap kembalikan sebelum {tglKembali:dd MMMM yyyy}.",
                                "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)

                UpdateStatus()
                LoadDataPeminjaman()
                LoadDataBuku()
            End If

        Catch ex As Exception
            MessageBox.Show("Terjadi kesalahan: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    ' UPDATE STATUS
    Private Sub UpdateStatus()
        Try
            Dim query As String =
                "UPDATE peminjaman 
                 SET status = CASE 
                                WHEN CURDATE() > tanggal_kembali THEN 'Terlambat'
                                ELSE 'Sedang Dipinjam'
                             END"
            cmd = New MySqlCommand(query, conn)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            MessageBox.Show("Gagal memperbarui status: " & ex.Message)
        End Try
    End Sub

    ' RESET FORM
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        TextBox1.Clear()
        TextBox4.Clear()
        TextBox2.Clear()
        TextBox3.Clear()
        TextBox7.Clear()
        TextBox6.Clear()
        ComboBox1.SelectedIndex = -1
        DateTimePicker1.Value = Date.Now
        DateTimePicker2.MinDate = Date.Now
        DateTimePicker2.Value = Date.Now
    End Sub

    ' TOMBOL KEMBALI
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If Source = "Admin" Then
            Form3.Show()
        ElseIf Source = "Pengunjung" Then
            _4visitor.Show()
        End If
        Me.Hide()
    End Sub

    ' TOMBOL HAPUS
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        ' pastikan user pilih data
        If DataGridView1.CurrentRow Is Nothing Then
            MessageBox.Show("Pilih data peminjaman yang ingin dihapus!", "Peringatan",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim idPeminjaman As Integer = Convert.ToInt32(DataGridView1.CurrentRow.Cells("id_peminjaman").Value)
        Dim judulBuku As String = DataGridView1.CurrentRow.Cells("judul_buku").Value.ToString()
        Dim jumlahBuku As Integer = 1 ' default 1 karena sistem kamu pakai 1 buku per peminjaman

        ' konfirmasi
        Dim tanya = MessageBox.Show(
        $"Apakah Anda yakin ingin menghapus data peminjaman '{judulBuku}'?",
        "Konfirmasi Hapus",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question
    )

        If tanya = DialogResult.No Then Exit Sub

        Try
            conn.Open()

            ' kembalikan stok buku
            Dim queryStok As String = "UPDATE buku SET stok = stok + @jumlah WHERE judul = @judul"
            cmd = New MySqlCommand(queryStok, conn)
            cmd.Parameters.AddWithValue("@jumlah", jumlahBuku)
            cmd.Parameters.AddWithValue("@judul", judulBuku)
            cmd.ExecuteNonQuery()

            ' hapus peminjaman
            Dim queryDelete As String = "DELETE FROM peminjaman WHERE id_peminjaman = @id"
            cmd = New MySqlCommand(queryDelete, conn)
            cmd.Parameters.AddWithValue("@id", idPeminjaman)
            cmd.ExecuteNonQuery()

            MessageBox.Show("Data peminjaman berhasil dihapus.", "Berhasil",
                        MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' refresh data
            LoadDataPeminjaman()
            LoadDataBuku()

        Catch ex As Exception
            MessageBox.Show("Gagal menghapus data: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

End Class