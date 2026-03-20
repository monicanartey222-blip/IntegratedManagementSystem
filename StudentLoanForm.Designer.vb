<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class StudentLoanForm
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtStudentName = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtGPA = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtIncome = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtLoanAmount = New System.Windows.Forms.TextBox()
        Me.btnCheckEligibility = New System.Windows.Forms.Button()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.btnRepay = New System.Windows.Forms.Button()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtMonthlyRepayment = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtTotalRepayment = New System.Windows.Forms.TextBox()
        Me.btnBack = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(20, 20)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(80, 15)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Student Name"
        '
        'txtStudentName
        '
        Me.txtStudentName.Location = New System.Drawing.Point(140, 17)
        Me.txtStudentName.Name = "txtStudentName"
        Me.txtStudentName.Size = New System.Drawing.Size(200, 23)
        Me.txtStudentName.TabIndex = 1
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(20, 55)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(32, 15)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "GPA"
        '
        'txtGPA
        '
        Me.txtGPA.Location = New System.Drawing.Point(140, 52)
        Me.txtGPA.Name = "txtGPA"
        Me.txtGPA.Size = New System.Drawing.Size(100, 23)
        Me.txtGPA.TabIndex = 3
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(20, 90)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(106, 15)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "Family Annual Income"
        '
        'txtIncome
        '
        Me.txtIncome.Location = New System.Drawing.Point(140, 87)
        Me.txtIncome.Name = "txtIncome"
        Me.txtIncome.Size = New System.Drawing.Size(120, 23)
        Me.txtIncome.TabIndex = 5
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(20, 125)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(99, 15)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "Loan Amount Req."
        '
        'txtLoanAmount
        '
        Me.txtLoanAmount.Location = New System.Drawing.Point(140, 122)
        Me.txtLoanAmount.Name = "txtLoanAmount"
        Me.txtLoanAmount.Size = New System.Drawing.Size(120, 23)
        Me.txtLoanAmount.TabIndex = 7
        '
        'btnCheckEligibility
        '
        Me.btnCheckEligibility.Location = New System.Drawing.Point(20, 165)
        Me.btnCheckEligibility.Name = "btnCheckEligibility"
        Me.btnCheckEligibility.Size = New System.Drawing.Size(120, 30)
        Me.btnCheckEligibility.TabIndex = 8
        Me.btnCheckEligibility.Text = "Check Eligibility"
        Me.btnCheckEligibility.UseVisualStyleBackColor = True
        '
        'lblStatus
        '
        Me.lblStatus.AutoSize = True
        Me.lblStatus.Location = New System.Drawing.Point(160, 172)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(0, 15)
        Me.lblStatus.TabIndex = 9
        '
        'btnRepay
        '
        Me.btnRepay.Location = New System.Drawing.Point(20, 210)
        Me.btnRepay.Name = "btnRepay"
        Me.btnRepay.Size = New System.Drawing.Size(120, 30)
        Me.btnRepay.TabIndex = 10
        Me.btnRepay.Text = "Calculate Repayment"
        Me.btnRepay.UseVisualStyleBackColor = True
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(20, 260)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(106, 15)
        Me.Label5.TabIndex = 11
        Me.Label5.Text = "Monthly Repayment"
        '
        'txtMonthlyRepayment
        '
        Me.txtMonthlyRepayment.Location = New System.Drawing.Point(140, 257)
        Me.txtMonthlyRepayment.Name = "txtMonthlyRepayment"
        Me.txtMonthlyRepayment.ReadOnly = True
        Me.txtMonthlyRepayment.Size = New System.Drawing.Size(120, 23)
        Me.txtMonthlyRepayment.TabIndex = 12
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(20, 295)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(88, 15)
        Me.Label6.TabIndex = 13
        Me.Label6.Text = "Total Repayment"
        '
        'txtTotalRepayment
        '
        Me.txtTotalRepayment.Location = New System.Drawing.Point(140, 292)
        Me.txtTotalRepayment.Name = "txtTotalRepayment"
        Me.txtTotalRepayment.ReadOnly = True
        Me.txtTotalRepayment.Size = New System.Drawing.Size(120, 23)
        Me.txtTotalRepayment.TabIndex = 14
        '
        'btnBack
        '
        Me.btnBack.Location = New System.Drawing.Point(280, 330)
        Me.btnBack.Name = "btnBack"
        Me.btnBack.Size = New System.Drawing.Size(90, 30)
        Me.btnBack.TabIndex = 15
        Me.btnBack.Text = "Back"
        Me.btnBack.UseVisualStyleBackColor = True
        '
        'StudentLoanForm
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(400, 380)
        Me.Controls.Add(Me.btnBack)
        Me.Controls.Add(Me.txtTotalRepayment)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.txtMonthlyRepayment)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.btnRepay)
        Me.Controls.Add(Me.lblStatus)
        Me.Controls.Add(Me.btnCheckEligibility)
        Me.Controls.Add(Me.txtLoanAmount)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.txtIncome)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.txtGPA)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txtStudentName)
        Me.Controls.Add(Me.Label1)
        Me.Name = "StudentLoanForm"
        Me.Text = "Student Loan Management"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtStudentName As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtGPA As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtIncome As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtLoanAmount As System.Windows.Forms.TextBox
    Friend WithEvents btnCheckEligibility As System.Windows.Forms.Button
    Friend WithEvents lblStatus As System.Windows.Forms.Label
    Friend WithEvents btnRepay As System.Windows.Forms.Button
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtMonthlyRepayment As System.Windows.Forms.TextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents txtTotalRepayment As System.Windows.Forms.TextBox
    Friend WithEvents btnBack As System.Windows.Forms.Button
End Class
