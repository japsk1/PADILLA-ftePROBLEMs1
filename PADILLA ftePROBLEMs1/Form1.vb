Public Class Form1

    Dim price As Integer
    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        Select Case ComboBox1.Text
            Case "Expresso"
                price = 120

            Case "latte"
                price = 150

            Case "Cappuccino"
                price = 160

            Case "Amrericano"
                price = 130
            Case "Mocha"
                price = 170
        End Select
    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If CheckBox1.Checked Then price = price - (price * 0.1) Else



        Dim nagan As String = TextBox1.Text
        Label1.Text = "Hello " & nagan & " Total price: " & price.ToString()
    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged

    End Sub
End Class
