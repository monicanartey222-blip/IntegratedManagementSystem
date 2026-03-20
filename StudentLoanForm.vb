Public Class StudentLoanForm

    Private Sub btnCheckEligibility_Click(sender As Object, e As EventArgs) Handles btnCheckEligibility.Click
        Dim gpa As Decimal
        Dim income As Decimal
        If Not Decimal.TryParse(txtGPA.Text, gpa) Then
            MessageBox.Show("Please enter a valid GPA")
            Return
        End If
        If Not Decimal.TryParse(txtIncome.Text, income) Then
            MessageBox.Show("Please enter a valid annual income")
            Return
        End If

        If gpa >= 2.5D AndAlso income < 40000D Then
            lblStatus.Text = "Eligible"
            btnRepay.Enabled = True
        Else
            lblStatus.Text = "Loan Application Rejected"
            btnRepay.Enabled = False
        End If
    End Sub

    Private Sub btnRepay_Click(sender As Object, e As EventArgs) Handles btnRepay.Click
        Dim P As Decimal
        If Not Decimal.TryParse(txtLoanAmount.Text, P) Then
            MessageBox.Show("Please enter a valid loan amount")
            Return
        End If
        Dim r As Decimal = 0.08D / 12D
        Dim n As Integer = 60

        Dim numerator As Decimal = P * r * CDec((1 + r) ^ n)
        Dim denominator As Decimal = CDec((1 + r) ^ n) - 1D
        Dim M As Decimal = 0D
        If denominator <> 0D Then
            M = numerator / denominator
        End If

        Dim total As Decimal = M * n
        txtMonthlyRepayment.Text = M.ToString("F2")
        txtTotalRepayment.Text = total.ToString("F2")
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Dashboard.Show()
        Me.Hide()
    End Sub

    Private Sub StudentLoanForm_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Application.Exit()
    End Sub

End Class
