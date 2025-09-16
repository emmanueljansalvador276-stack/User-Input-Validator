Public Class Form1
    Private Sub btnSubmitAge_Click(sender As Object, e As EventArgs) Handles btnSubmitAge.Click
        Try
            Dim age As Integer = Integer.Parse(txtAge.Text)

            If age < 0 Then

            End If

            lblAgeResult.Text = "Your age is: " & age.ToString()

        Catch ex As FormatException
            lblAgeResult.Text = "Please enter a valid number."

            lblAgeResult.Text = ex.Message
        Catch ex As Exception
            lblAgeResult.Text = "Unexpected error: " & ex.Message
        End Try
    End Sub
End Class
