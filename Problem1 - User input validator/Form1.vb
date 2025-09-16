Public Class Form1
    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles txtAge.TextChanged

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        Dim age As Integer

        If Integer.TryParse(txtAge.Text, age) Then
            If age >= 0 And age <= 120 Then
                lblResult.Text = "Valid age."
            Else
                lblResult.Text = "Invalid age. Must be between 0 and 120."
            End If
        Else
            lblResult.Text = "Please enter a valid number."
        End If
    End Sub
End Class
