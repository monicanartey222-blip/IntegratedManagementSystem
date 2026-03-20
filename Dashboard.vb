Public Class Dashboard

    Private Sub btnHospital_Click(sender As Object, e As EventArgs) Handles btnHospital.Click
        HospitalBillingForm.Show()
        Me.Hide()
    End Sub

    Private Sub btnStudentLoan_Click(sender As Object, e As EventArgs) Handles btnStudentLoan.Click
        StudentLoanForm.Show()
        Me.Hide()
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Form1.Show()
        Me.Hide()
    End Sub

    Private Sub Dashboard_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Application.Exit()
    End Sub

    Private Sub Dashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        
    End Sub
End Class
