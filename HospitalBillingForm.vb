Public Class HospitalBillingForm

    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click
        Dim wardRate As Decimal = 0D
        Select Case cbWardType.SelectedItem
            Case "General Ward"
                wardRate = 200D
            Case "Semi-Private"
                wardRate = 350D
            Case "Private"
                wardRate = 500D
            Case Else
                MessageBox.Show("Please select a ward type")
                Return
        End Select

        Dim days As Integer
        If Not Integer.TryParse(txtDays.Text, days) OrElse days < 0 Then
            MessageBox.Show("Please enter a valid number of days")
            Return
        End If

        Dim wardCharges As Decimal = wardRate * days

        Dim treatmentCharges As Decimal = 0D
        If chkLab.Checked Then treatmentCharges += 150D
        If chkXray.Checked Then treatmentCharges += 100D
        If chkSurgery.Checked Then treatmentCharges += 1000D

        Dim subtotal As Decimal = wardCharges + treatmentCharges
        Dim vat As Decimal = subtotal * 0.12D
        Dim finalBill As Decimal = subtotal + vat

        txtWardCharges.Text = wardCharges.ToString("F2")
        txtTreatmentCharges.Text = treatmentCharges.ToString("F2")
        txtSubtotal.Text = subtotal.ToString("F2")
        txtVAT.Text = vat.ToString("F2")
        txtFinalBill.Text = finalBill.ToString("F2")

        If finalBill > 5000D Then
            lblCategory.Text = "Premium Billing Category"
        Else
            lblCategory.Text = ""
        End If
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Dashboard.Show()
        Me.Hide()
    End Sub

    Private Sub HospitalBillingForm_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Application.Exit()
    End Sub

    Private Sub txtTreatmentCharges_TextChanged(sender As Object, e As EventArgs) Handles txtTreatmentCharges.TextChanged

    End Sub

    Private Sub txtVAT_TextChanged(sender As Object, e As EventArgs) Handles txtVAT.TextChanged

    End Sub
End Class
