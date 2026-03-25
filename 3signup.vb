Imports MySql.Data.MySqlClient

Public Class _2signup

    Dim conn As New MySqlConnection("server=localhost;port=3306;username=root;password=;database=pustakara")

    ' SET PASSWORD TERSSEMBUNYI
    Private Sub _2signup_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TextBox7.PasswordChar = "*"c   ' Kata Sandi
        TextBox8.PasswordChar = "*"c   ' Konfirmasi Kata Sandi
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click

        Dim email As String = TextBox3.Text.Trim()
        Dim notelp As String = TextBox4.Text.Trim()
        Dim nama_lengkap As String = TextBox5.Text.Trim()
        Dim username As String = TextBox6.Text.Trim()
        Dim password As String = TextBox7.Text.Trim()
        Dim konfpass As String = TextBox8.Text.Trim()

        ' ==== VALIDASI WAJIB ISI ====
        If email = "" Or notelp = "" Or nama_lengkap = "" Or username = "" Or password = "" Or konfpass = "" Then
            MessageBox.Show("Semua data harus diisi.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' ==== VALIDASI NO TELEPON HANYA ANGKA ====
        If Not IsNumeric(notelp) Then
            MessageBox.Show("Nomor telepon harus berupa angka.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' ==== VALIDASI PASSWORD ====
        If password <> konfpass Then
            MessageBox.Show("Kata sandi dan konfirmasi tidak sama!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' ====== INSERT KE DATABASE ======
        Try
            conn.Open()

            Dim cmd As New MySqlCommand(
                "INSERT INTO users (email, no_telepon, nama_lengkap, nama_pengguna, kata_sandi, peran) 
                 VALUES (@email, @nohp, @nama, @user, @pass, 'Pengunjung')", conn)

            cmd.Parameters.AddWithValue("@email", email)
            cmd.Parameters.AddWithValue("@nohp", notelp)
            cmd.Parameters.AddWithValue("@nama", nama_lengkap)
            cmd.Parameters.AddWithValue("@user", username)
            cmd.Parameters.AddWithValue("@pass", password)

            Dim hasil As Integer = cmd.ExecuteNonQuery()

            If hasil > 0 Then
                MessageBox.Show("Pendaftaran berhasil! Silakan login.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' Kembali otomatis ke login
                Dim f As New Form2()
                f.Show()
                Me.Hide()
            Else
                MessageBox.Show("Pendaftaran gagal.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message)

        Finally
            conn.Close()
        End Try

    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Dim f As New Form2()
        f.Show()
        Me.Hide()
    End Sub

End Class