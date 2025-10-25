Public Class Form1
    Dim prixBurger As Double = 5.0
    Dim prixFrites As Double = 2.0
    Dim prixBoisson As Double = 1.5
    Dim prixDessert As Double = 3.0
    Private Sub button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim total As Double = 0

        If chkBurger.Checked Then total += prixBurger
        If chkFrites.Checked Then total += prixFrites
        If chkBoisson.Checked Then total += prixBoisson
        If chkDessert.Checked Then total += prixDessert

        lblTotal.Text = "Total : " & total.ToString("0.00") & " dt"
    End Sub
    Private Sub button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        chkBurger.Checked = False
        chkFrites.Checked = False
        chkBoisson.Checked = False
        chkDessert.Checked = False
        lblTotal.Text = ""
    End Sub

End Class
