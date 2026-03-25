Imports MySql.Data.MySqlClient

Public Class _9pengembalian
    Dim conn As New MySqlConnection("server=localhost;port=3306;username=root;password=;database=pustakara")
    Dim cmd As MySqlCommand
    Dim da As MySqlDataAdapter
    Dim dt As DataTable

    ' FORM LOAD
    Private Sub _9pengembalian_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            LoadComboBoxPeminjaman()
            LoadDataPengembalian()
            StyleDataGridView()
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data awal: " & ex.Message)
        End Try
    End Sub

    ' LOAD DATA COMBOBOX ID PEMINJAMAN
    Private Sub LoadComboBoxPeminjaman()
        Try
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()

            Dim query As String =
                "SELECT id_peminjaman 
                 FROM peminjaman 
                 WHERE status IN ('Sedang Dipinjam', 'Terlambat')
                   AND jumlah_buku > 0"
            da = New MySqlDataAdapter(query, conn)
            dt = New DataTable()
            da.Fill(dt)

            ComboBox2.DataSource = dt
            ComboBox2.DisplayMember = "id_peminjaman"
            ComboBox2.ValueMember = "id_peminjaman"
            ComboBox2.SelectedIndex = -1
        Catch ex As Exception
            MessageBox.Show("Gagal memuat ID peminjaman: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    ' SAAT ID DIPILIH (ISI OTOMATIS FIELD)
    Private Sub ComboBox2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox2.SelectedIndexChanged
        If ComboBox2.SelectedIndex = -1 Then Exit Sub
        Try
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()

            Dim query As String =
                "SELECT nama_lengkap, judul_buku, jumlah_buku, tanggal_kembali, tanggal_pinjam 
                 FROM peminjaman WHERE id_peminjaman=@id"
            cmd = New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@id", ComboBox2.Text)
            Dim reader As MySqlDataReader = cmd.ExecuteReader()
            If reader.Read() Then
                TextBox2.Text = reader("nama_lengkap").ToString()
                TextBox1.Text = reader("judul_buku").ToString()
                TextBox4.Text = reader("jumlah_buku").ToString()
                TextBox6.Text = CDate(reader("tanggal_kembali")).ToString("yyyy-MM-dd")
            End If
            reader.Close()
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data peminjaman: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    ' VALIDASI INPUT
    Private Function ValidasiInput() As Boolean
        If ComboBox2.SelectedIndex = -1 OrElse
           TextBox2.Text.Trim() = "" OrElse
           TextBox4.Text.Trim() = "" OrElse
           TextBox3.Text.Trim() = "" OrElse
           TextBox6.Text.Trim() = "" OrElse
           TextBox1.Text.Trim() = "" OrElse
           ComboBox3.SelectedIndex = -1 Then
            MessageBox.Show("Harap lengkapi semua data terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        If Val(TextBox3.Text) > Val(TextBox4.Text) Then
            MessageBox.Show("Jumlah buku yang dikembalikan melebihi jumlah yang dipinjam!", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End If
        Return True
    End Function

    ' TOMBOL SIMPAN
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If Not ValidasiInput() Then Exit Sub

        Dim idPeminjaman As Integer = Convert.ToInt32(ComboBox2.Text)
        Dim nama As String = TextBox2.Text
        Dim judul As String = TextBox1.Text
        Dim jumlahPinjam As Integer = Convert.ToInt32(TextBox4.Text)
        Dim jumlahKembali As Integer = Convert.ToInt32(TextBox3.Text)
        Dim tglPengembalian As Date = DateTimePicker1.Value
        Dim tglKembali As Date = CDate(TextBox6.Text)
        Dim kondisi As String = ComboBox3.Text

        ' Ambil tanggal pinjam dari database
        Dim tglPinjam As Date
        Try
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()
            Dim q As String = "SELECT tanggal_pinjam FROM peminjaman WHERE id_peminjaman=@id"
            cmd = New MySqlCommand(q, conn)
            cmd.Parameters.AddWithValue("@id", idPeminjaman)
            tglPinjam = CDate(cmd.ExecuteScalar())
        Finally
            conn.Close()
        End Try

        ' Hitung lama pinjam & keterlambatan
        Dim lamaPinjam As Integer = (tglPengembalian - tglPinjam).Days
        If lamaPinjam = 0 Then lamaPinjam = 1
        Dim keterlambatan As Integer = (tglPengembalian - tglKembali).Days
        If keterlambatan < 0 Then keterlambatan = 0

        Dim statusBuku As String = If(keterlambatan > 0, "Terlambat", "Tepat Waktu")
        Dim statusPengembalian As String = "Sudah Dikembalikan"

        ' konfirmasi
        Dim konfirmasi As DialogResult = MessageBox.Show(
        $"Apakah Anda yakin ingin mengembalikan buku '{judul}' sebanyak {jumlahKembali}?" & vbCrLf &
        $"Tanggal pengembalian: {tglPengembalian:dd MMMM yyyy}.",
        "Konfirmasi Pengembalian", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If konfirmasi = DialogResult.No Then
            Exit Sub
        End If

        Try
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()
            Dim trans As MySqlTransaction = conn.BeginTransaction()

            ' Insert ke tabel pengembalian
            Dim insertQ As String =
                "INSERT INTO pengembalian 
                 (id_peminjaman, nama_lengkap, judul_buku, jumlah_dipinjam, jumlah_dikembalikan, 
                  tanggal_pinjam, tanggal_kembali, tanggal_pengembalian, kondisi_buku, 
                  lama_peminjaman, lama_keterlambatan, status, status_pengembalian)
                 VALUES (@id, @nama, @judul, @jmlPinjam, @jmlKembali, @tglPinjam, @tglKembali, 
                         @tglPengembalian, @kondisi, @lama, @telat, @status, @statusKembali)"
            cmd = New MySqlCommand(insertQ, conn, trans)
            cmd.Parameters.AddWithValue("@id", idPeminjaman)
            cmd.Parameters.AddWithValue("@nama", nama)
            cmd.Parameters.AddWithValue("@judul", judul)
            cmd.Parameters.AddWithValue("@jmlPinjam", jumlahPinjam)
            cmd.Parameters.AddWithValue("@jmlKembali", jumlahKembali)
            cmd.Parameters.AddWithValue("@tglPinjam", tglPinjam)
            cmd.Parameters.AddWithValue("@tglKembali", tglKembali)
            cmd.Parameters.AddWithValue("@tglPengembalian", tglPengembalian)
            cmd.Parameters.AddWithValue("@kondisi", kondisi)
            cmd.Parameters.AddWithValue("@lama", lamaPinjam)
            cmd.Parameters.AddWithValue("@telat", keterlambatan)
            cmd.Parameters.AddWithValue("@status", statusBuku)
            cmd.Parameters.AddWithValue("@statusKembali", statusPengembalian)
            cmd.ExecuteNonQuery()

            ' Update jumlah buku dan status di peminjaman
            Dim sisaPinjam As Integer = jumlahPinjam - jumlahKembali
            Dim newStatus As String = If(sisaPinjam > 0, "Sedang Dipinjam", "Sudah Kembali")

            Dim updatePinjamQ As String =
                "UPDATE peminjaman 
                 SET jumlah_buku = @sisa, 
                     status = @newStatus
                 WHERE id_peminjaman = @id"
            cmd = New MySqlCommand(updatePinjamQ, conn, trans)
            cmd.Parameters.AddWithValue("@sisa", sisaPinjam)
            cmd.Parameters.AddWithValue("@newStatus", newStatus)
            cmd.Parameters.AddWithValue("@id", idPeminjaman)
            cmd.ExecuteNonQuery()

            ' Update stok buku di tabel buku
            Dim updateBukuQ As String =
                "UPDATE buku SET stok = stok + @jumlah WHERE judul = @judul"
            cmd = New MySqlCommand(updateBukuQ, conn, trans)
            cmd.Parameters.AddWithValue("@jumlah", jumlahKembali)
            cmd.Parameters.AddWithValue("@judul", judul)
            cmd.ExecuteNonQuery()

            trans.Commit()
            MessageBox.Show("Data pengembalian berhasil disimpan!", "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Terjadi kesalahan: " & ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
            LoadDataPengembalian()
            LoadComboBoxPeminjaman()
            ResetForm()
        End Try
    End Sub

    ' LOAD DATA PENGEMBALIAN KE GRID
    Private Sub LoadDataPengembalian()
        Try
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()

            Dim query As String = "SELECT * FROM pengembalian ORDER BY id_pengembalian DESC"
            da = New MySqlDataAdapter(query, conn)
            dt = New DataTable()
            da.Fill(dt)
            DataGridView1.DataSource = dt

            ' Pewarnaan baris status
            For Each row As DataGridViewRow In DataGridView1.Rows
                If row.Cells("status").Value IsNot Nothing AndAlso row.Cells("status").Value.ToString() = "Terlambat" Then
                    row.DefaultCellStyle.BackColor = Color.LightCoral
                End If
            Next
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data pengembalian: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    ' STYLE DATAGRIDVIEW
    Private Sub StyleDataGridView()
        DataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
        DataGridView1.DefaultCellStyle.WrapMode = DataGridViewTriState.True
        DataGridView1.ColumnHeadersDefaultCellStyle.Font = New Font("Nirmala UI", 9, FontStyle.Bold)
        For Each col As DataGridViewColumn In DataGridView1.Columns
            col.Width = 150
        Next
    End Sub

    ' RESET FORM
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        ResetForm()
    End Sub

    Private Sub ResetForm()
        ComboBox2.SelectedIndex = -1
        ComboBox3.SelectedIndex = -1
        TextBox1.Clear()
        TextBox2.Clear()
        TextBox3.Clear()
        TextBox4.Clear()
        TextBox6.Clear()
        DateTimePicker1.Value = Date.Now
    End Sub

    ' KEMBALI KE FORM ADMIN
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Form3.Show()
        Me.Hide()
    End Sub

    ' TOMBOL HAPUS PENGEMBALIAN
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        ' pastikan user pilih data
        If DataGridView1.CurrentRow Is Nothing Then
            MessageBox.Show("Pilih data pengembalian yang ingin dihapus!", "Peringatan",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim idPengembalian As Integer = Convert.ToInt32(DataGridView1.CurrentRow.Cells("id_pengembalian").Value)
        Dim idPeminjaman As Integer = Convert.ToInt32(DataGridView1.CurrentRow.Cells("id_peminjaman").Value)
        Dim judulBuku As String = DataGridView1.CurrentRow.Cells("judul_buku").Value.ToString()
        Dim jumlahKembali As Integer = Convert.ToInt32(DataGridView1.CurrentRow.Cells("jumlah_dikembalikan").Value)

        ' konfirmasi hapus
        Dim tanya = MessageBox.Show(
            $"Apakah Anda yakin ingin menghapus data pengembalian buku '{judulBuku}'?",
            "Konfirmasi Hapus",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        )

        If tanya = DialogResult.No Then Exit Sub

        Try
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()
            Dim trans = conn.BeginTransaction()

            ' 1. Kurangi status di tabel peminjaman (karena pengembalian dibatalkan)
            Dim restorePinjamQ As String =
                "UPDATE peminjaman 
             SET jumlah_buku = jumlah_buku + @jml, 
                 status = 'Sedang Dipinjam'
             WHERE id_peminjaman = @id"

            cmd = New MySqlCommand(restorePinjamQ, conn, trans)
            cmd.Parameters.AddWithValue("@jml", jumlahKembali)
            cmd.Parameters.AddWithValue("@id", idPeminjaman)
            cmd.ExecuteNonQuery()

            ' 2. Kurangi stok buku (karena pengembalian dibatalkan, berarti stoknya sebenarnya belum kembali)
            Dim restoreStokQ As String =
                "UPDATE buku SET stok = stok - @jumlah WHERE judul = @judul"

            cmd = New MySqlCommand(restoreStokQ, conn, trans)
            cmd.Parameters.AddWithValue("@jumlah", jumlahKembali)
            cmd.Parameters.AddWithValue("@judul", judulBuku)
            cmd.ExecuteNonQuery()

            ' 3. Hapus dari tabel pengembalian
            Dim deleteQ As String =
                "DELETE FROM pengembalian WHERE id_pengembalian = @id"

            cmd = New MySqlCommand(deleteQ, conn, trans)
            cmd.Parameters.AddWithValue("@id", idPengembalian)
            cmd.ExecuteNonQuery()

            trans.Commit()

            MessageBox.Show("Data pengembalian berhasil dihapus.", "Berhasil",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)

            LoadDataPengembalian()
            LoadComboBoxPeminjaman()
            ResetForm()

        Catch ex As Exception
            MessageBox.Show("Gagal menghapus data: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

End Class