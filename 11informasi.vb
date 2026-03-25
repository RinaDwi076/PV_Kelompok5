Public Class _11informasi

    Public Source As String

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        If Source = "Admin" Then
            Form3.Show()
        ElseIf Source = "Pengunjung" Then
            _4visitor.Show()
        Else
            Form1.Show()
        End If
        Me.Hide()
    End Sub

End Class