<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Dashboard
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        btnHospital = New Button()
        btnStudentLoan = New Button()
        btnLogout = New Button()
        SuspendLayout()
        ' 
        ' btnHospital
        ' 
        btnHospital.BackColor = SystemColors.Info
        btnHospital.Location = New Point(150, 55)
        btnHospital.Margin = New Padding(4)
        btnHospital.Name = "btnHospital"
        btnHospital.Size = New Size(250, 50)
        btnHospital.TabIndex = 0
        btnHospital.Text = "Hospital Billing Module"
        btnHospital.UseVisualStyleBackColor = False
        ' 
        ' btnStudentLoan
        ' 
        btnStudentLoan.BackColor = SystemColors.Info
        btnStudentLoan.Location = New Point(150, 126)
        btnStudentLoan.Margin = New Padding(4)
        btnStudentLoan.Name = "btnStudentLoan"
        btnStudentLoan.Size = New Size(250, 50)
        btnStudentLoan.TabIndex = 1
        btnStudentLoan.Text = "Student Loan Module"
        btnStudentLoan.UseVisualStyleBackColor = False
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.Red
        btnLogout.Location = New Point(150, 286)
        btnLogout.Margin = New Padding(4)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(250, 50)
        btnLogout.TabIndex = 2
        btnLogout.Text = "Logout"
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' Dashboard
        ' 
        AutoScaleDimensions = New SizeF(10.0F, 25.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.HotTrack
        ClientSize = New Size(578, 389)
        Controls.Add(btnLogout)
        Controls.Add(btnStudentLoan)
        Controls.Add(btnHospital)
        Margin = New Padding(4)
        Name = "Dashboard"
        Text = "Dashboard"
        ResumeLayout(False)

    End Sub

    Friend WithEvents btnHospital As System.Windows.Forms.Button
    Friend WithEvents btnStudentLoan As System.Windows.Forms.Button
    Friend WithEvents btnLogout As System.Windows.Forms.Button
End Class
