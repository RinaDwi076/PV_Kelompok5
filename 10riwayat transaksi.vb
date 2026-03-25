Imports MySql.Data.MySqlClient

Public Class _10riwayat_transaksi
    Dim conn As New MySqlConnection("server=localhost;port=3306;username=root;password=;database=pustakara")
    Public Source As String

    ' === LOAD DATA ===
    Private Sub TampilData(Optional ByVal filterStatus As String = "")
        Try
            conn.Open()
            Dim query As String = "SELECT * FROM vw_history"
            If filterStatus <> "" Then
                ' Kalau filter “Sudah Kembali”, tampilkan yang status_transaksi = 'Sudah Kembali' ATAU status_pengembalian = 'Sudah Dikembalikan'
                If filterStatus = "Sudah Kembali" Then
                    query &= " WHERE status_transaksi = 'Sudah Kembali' OR status_pengembalian = 'Sudah Dikembalikan'"
                Else
                    query &= " WHERE status_transaksi = @status"
                End If
            End If

            Dim cmd As New MySqlCommand(query, conn)
            If filterStatus <> "" AndAlso filterStatus <> "Sudah Kembali" Then
                cmd.Parameters.AddWithValue("@status", filterStatus)
            End If

            Dim adapter As New MySqlDataAdapter(cmd)
            Dim dt As New DataTable
            adapter.Fill(dt)
            DataGridView1.DataSource = dt

            HitungTotal(dt)
            StyleDataGridView()

        Catch ex As Exception
            MessageBox.Show("Gagal memuat data history: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    ' === HITUNG JUMLAH ===
    Private Sub HitungTotal(dt As DataTable)
        Dim total As Integer = dt.Rows.Count
        Dim sudahKembali As Integer = dt.Select("status_transaksi = 'Sudah Kembali' OR status_pengembalian = 'Sudah Dikembalikan'").Length
        Dim sedangDipinjam As Integer = dt.Select("status_transaksi = 'Sedang Dipinjam'").Length
        Dim terlambat As Integer = dt.Select("status_transaksi = 'Terlambat'").Length

        Label7.Text = total.ToString()
        Label8.Text = sudahKembali.ToString()
        Label9.Text = sedangDipinjam.ToString()
        Label10.Text = terlambat.ToString()
    End Sub

    ' === STYLING DATAGRIDVIEW ===
    Private Sub StyleDataGridView()
        With DataGridView1
            .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
            .DefaultCellStyle.WrapMode = DataGridViewTriState.True
            .ColumnHeadersDefaultCellStyle.Font = New Font("Nirmala UI", 9, FontStyle.Bold)
            .DefaultCellStyle.Font = New Font("Nirmala UI", 9)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.BackColor = Color.White
            .DefaultCellStyle.SelectionBackColor = Color.Gainsboro
            .DefaultCellStyle.SelectionForeColor = Color.Black
            .EnableHeadersVisualStyles = False
            .ColumnHeadersDefaultCellStyle.BackColor = Color.Maroon
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None

            For Each col As DataGridViewColumn In DataGridView1.Columns
                col.Width = 140
            Next
        End With
    End Sub

    ' === SEARCH ===
    Private Sub TextBox6_TextChanged(sender As Object, e As EventArgs) Handles TextBox6.TextChanged
        Try
            conn.Open()
            Dim query As String = "SELECT * FROM vw_history WHERE nama_lengkap LIKE @search OR judul_buku LIKE @search OR status_transaksi LIKE @search OR status_pengembalian LIKE @search"
            Dim cmd As New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@search", "%" & TextBox6.Text & "%")

            Dim adapter As New MySqlDataAdapter(cmd)
            Dim dt As New DataTable
            adapter.Fill(dt)
            DataGridView1.DataSource = dt
            HitungTotal(dt)
            StyleDataGridView()
        Catch ex As Exception
            MessageBox.Show("Gagal mencari data: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    ' === FILTER MENU ===
    Private Sub AdminToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AdminToolStripMenuItem.Click
        TampilData("Sudah Kembali")
    End Sub

    Private Sub PengunjungToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PengunjungToolStripMenuItem.Click
        TampilData("Sedang Dipinjam")
    End Sub

    Private Sub SedangDipinjamToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SedangDipinjamToolStripMenuItem.Click
        TampilData("Terlambat")
    End Sub

    Private Sub SemuaToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SemuaToolStripMenuItem.Click
        TampilData()
    End Sub

    ' === BACK BUTTON ===
    Private Sub KembaliToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles KembaliToolStripMenuItem.Click
        If Source = "Admin" Then
            Form3.Show()
        ElseIf Source = "Pengunjung" Then
            _4visitor.Show()
        End If
        Me.Hide()
    End Sub

    ' === LOAD FORM ===
    Private Sub _10riwayat_transaksi_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TampilData()
    End Sub
End Class
