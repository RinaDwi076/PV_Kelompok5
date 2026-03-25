Imports MySql.Data.MySqlClient

Public Class Form2

    Dim conn As New MySqlConnection("server=localhost;port=3306;username=root;password=;database=pustakara")
    Dim dr As MySqlDataReader

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TextBox2.PasswordChar = "*"c
    End Sub

    ' BUTTON MASUK (LOGIN)
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Dim username As String = TextBox1.Text.Trim()
        Dim password As String = TextBox2.Text.Trim()
        Dim role As String = ComboBox1.Text.Trim()

        ' VALIDASI INPUT
        If username = "" Then
            MessageBox.Show("Nama pengguna harus diisi", "Peringatan")
            Exit Sub
        End If

        If password = "" Then
            MessageBox.Show("Kata sandi harus diisi", "Peringatan")
            Exit Sub
        End If

        If role = "" Then
            MessageBox.Show("Silakan pilih peran", "Peringatan")
            Exit Sub
        End If

        ' CEK LOGIN KE DATABASE
        Try
            conn.Open()

            Dim cmd As New MySqlCommand(
                "SELECT * FROM users WHERE nama_pengguna=@user AND kata_sandi=@pass AND peran=@role", conn)

            cmd.Parameters.AddWithValue("@user", username)
            cmd.Parameters.AddWithValue("@pass", password)
            cmd.Parameters.AddWithValue("@role", role)

            dr = cmd.ExecuteReader()

            If dr.Read() Then

                MessageBox.Show("Login berhasil!", "Informasi")

                If role = "Admin" Then
                    Dim f As New Form3()
                    f.Show()

                ElseIf role = "Pengunjung" Then
                    Dim f As New _4visitor()
                    f.Show()
                End If

                Me.Hide()

            Else
                MessageBox.Show("Nama pengguna, kata sandi, atau peran salah!", "Gagal Masuk")
            End If

        Catch ex As Exception
            MsgBox(ex.Message)

        Finally
            conn.Close()
        End Try

    End Sub

    ' BUTTON DAFTAR
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim f As New _2signup()
        f.Show()
        Me.Hide()
    End Sub

    ' BUTTON KEMBALI
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Form1.Show()
        Me.Hide()
    End Sub

End Class