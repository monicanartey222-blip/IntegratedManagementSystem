<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class HospitalBillingForm
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Label1 = New Label()
        txtPatientName = New TextBox()
        Label2 = New Label()
        cbWardType = New ComboBox()
        Label3 = New Label()
        txtDays = New TextBox()
        GroupBox1 = New GroupBox()
        chkSurgery = New CheckBox()
        chkXray = New CheckBox()
        chkLab = New CheckBox()
        btnCalculate = New Button()
        btnBack = New Button()
        Label4 = New Label()
        txtWardCharges = New TextBox()
        Label5 = New Label()
        txtTreatmentCharges = New TextBox()
        Label6 = New Label()
        txtSubtotal = New TextBox()
        Label7 = New Label()
        txtVAT = New TextBox()
        Label8 = New Label()
        txtFinalBill = New TextBox()
        lblCategory = New Label()
        GroupBox1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(25, 25)
        Label1.Margin = New Padding(4, 0, 4, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(117, 25)
        Label1.TabIndex = 0
        Label1.Text = "Patient Name"
        ' 
        ' txtPatientName
        ' 
        txtPatientName.Location = New Point(150, 21)
        txtPatientName.Margin = New Padding(4, 4, 4, 4)
        txtPatientName.Name = "txtPatientName"
        txtPatientName.Size = New Size(249, 31)
        txtPatientName.TabIndex = 1
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(25, 69)
        Label2.Margin = New Padding(4, 0, 4, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(96, 25)
        Label2.TabIndex = 2
        Label2.Text = "Ward Type"
        ' 
        ' cbWardType
        ' 
        cbWardType.DropDownStyle = ComboBoxStyle.DropDownList
        cbWardType.Items.AddRange(New Object() {"General Ward", "Semi-Private", "Private"})
        cbWardType.Location = New Point(150, 65)
        cbWardType.Margin = New Padding(4, 4, 4, 4)
        cbWardType.Name = "cbWardType"
        cbWardType.Size = New Size(249, 33)
        cbWardType.TabIndex = 3
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(25, 112)
        Label3.Margin = New Padding(4, 0, 4, 0)
        Label3.Name = "Label3"
        Label3.Size = New Size(143, 25)
        Label3.TabIndex = 4
        Label3.Text = "Number of Days"
        ' 
        ' txtDays
        ' 
        txtDays.Location = New Point(175, 109)
        txtDays.Margin = New Padding(4, 4, 4, 4)
        txtDays.Name = "txtDays"
        txtDays.Size = New Size(224, 31)
        txtDays.TabIndex = 5
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(chkSurgery)
        GroupBox1.Controls.Add(chkXray)
        GroupBox1.Controls.Add(chkLab)
        GroupBox1.Location = New Point(25, 180)
        GroupBox1.Margin = New Padding(4, 4, 4, 4)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Padding = New Padding(4, 4, 4, 4)
        GroupBox1.Size = New Size(375, 155)
        GroupBox1.TabIndex = 6
        GroupBox1.TabStop = False
        GroupBox1.Text = "Optional Services"
        ' 
        ' chkSurgery
        ' 
        chkSurgery.AutoSize = True
        chkSurgery.Location = New Point(161, 44)
        chkSurgery.Margin = New Padding(4, 4, 4, 4)
        chkSurgery.Name = "chkSurgery"
        chkSurgery.Size = New Size(99, 29)
        chkSurgery.TabIndex = 2
        chkSurgery.Text = "Surgery"
        chkSurgery.UseVisualStyleBackColor = True
        ' 
        ' chkXray
        ' 
        chkXray.AutoSize = True
        chkXray.Location = New Point(26, 44)
        chkXray.Margin = New Padding(4, 4, 4, 4)
        chkXray.Name = "chkXray"
        chkXray.Size = New Size(85, 29)
        chkXray.TabIndex = 1
        chkXray.Text = "X-Ray"
        chkXray.UseVisualStyleBackColor = True
        ' 
        ' chkLab
        ' 
        chkLab.AutoSize = True
        chkLab.Location = New Point(26, 106)
        chkLab.Margin = New Padding(4, 4, 4, 4)
        chkLab.Name = "chkLab"
        chkLab.Size = New Size(167, 29)
        chkLab.TabIndex = 0
        chkLab.Text = "Laboratory Tests"
        chkLab.UseVisualStyleBackColor = True
        ' 
        ' btnCalculate
        ' 
        btnCalculate.Location = New Point(22, 360)
        btnCalculate.Margin = New Padding(4, 4, 4, 4)
        btnCalculate.Name = "btnCalculate"
        btnCalculate.Size = New Size(125, 38)
        btnCalculate.TabIndex = 7
        btnCalculate.Text = "Calculate"
        btnCalculate.UseVisualStyleBackColor = True
        ' 
        ' btnBack
        ' 
        btnBack.Location = New Point(175, 360)
        btnBack.Margin = New Padding(4, 4, 4, 4)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(125, 38)
        btnBack.TabIndex = 8
        btnBack.Text = "Back"
        btnBack.UseVisualStyleBackColor = True
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(438, 25)
        Label4.Margin = New Padding(4, 0, 4, 0)
        Label4.Name = "Label4"
        Label4.Size = New Size(123, 25)
        Label4.TabIndex = 9
        Label4.Text = "Ward Charges"
        ' 
        ' txtWardCharges
        ' 
        txtWardCharges.Location = New Point(611, 21)
        txtWardCharges.Margin = New Padding(4, 4, 4, 4)
        txtWardCharges.Name = "txtWardCharges"
        txtWardCharges.ReadOnly = True
        txtWardCharges.Size = New Size(226, 31)
        txtWardCharges.TabIndex = 10
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(438, 69)
        Label5.Margin = New Padding(4, 0, 4, 0)
        Label5.Name = "Label5"
        Label5.Size = New Size(159, 25)
        Label5.TabIndex = 11
        Label5.Text = "Treatment Charges"
        ' 
        ' txtTreatmentCharges
        ' 
        txtTreatmentCharges.Location = New Point(611, 65)
        txtTreatmentCharges.Margin = New Padding(4, 4, 4, 4)
        txtTreatmentCharges.Name = "txtTreatmentCharges"
        txtTreatmentCharges.ReadOnly = True
        txtTreatmentCharges.Size = New Size(226, 31)
        txtTreatmentCharges.TabIndex = 12
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(438, 112)
        Label6.Margin = New Padding(4, 0, 4, 0)
        Label6.Name = "Label6"
        Label6.Size = New Size(79, 25)
        Label6.TabIndex = 13
        Label6.Text = "Subtotal"
        ' 
        ' txtSubtotal
        ' 
        txtSubtotal.Location = New Point(611, 109)
        txtSubtotal.Margin = New Padding(4, 4, 4, 4)
        txtSubtotal.Name = "txtSubtotal"
        txtSubtotal.ReadOnly = True
        txtSubtotal.Size = New Size(226, 31)
        txtSubtotal.TabIndex = 14
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(438, 156)
        Label7.Margin = New Padding(4, 0, 4, 0)
        Label7.Name = "Label7"
        Label7.Size = New Size(42, 25)
        Label7.TabIndex = 15
        Label7.Text = "VAT"
        ' 
        ' txtVAT
        ' 
        txtVAT.Location = New Point(611, 150)
        txtVAT.Margin = New Padding(4, 4, 4, 4)
        txtVAT.Multiline = True
        txtVAT.Name = "txtVAT"
        txtVAT.ReadOnly = True
        txtVAT.Size = New Size(226, 28)
        txtVAT.TabIndex = 16
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(438, 200)
        Label8.Margin = New Padding(4, 0, 4, 0)
        Label8.Name = "Label8"
        Label8.Size = New Size(75, 25)
        Label8.TabIndex = 17
        Label8.Text = "Final Bill"
        ' 
        ' txtFinalBill
        ' 
        txtFinalBill.Location = New Point(611, 198)
        txtFinalBill.Margin = New Padding(4, 4, 4, 4)
        txtFinalBill.Multiline = True
        txtFinalBill.Name = "txtFinalBill"
        txtFinalBill.ReadOnly = True
        txtFinalBill.Size = New Size(226, 28)
        txtFinalBill.TabIndex = 18
        ' 
        ' lblCategory
        ' 
        lblCategory.AutoSize = True
        lblCategory.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblCategory.ForeColor = Color.Maroon
        lblCategory.Location = New Point(438, 250)
        lblCategory.Margin = New Padding(4, 0, 4, 0)
        lblCategory.Name = "lblCategory"
        lblCategory.Size = New Size(0, 25)
        lblCategory.TabIndex = 19
        ' 
        ' HospitalBillingForm
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.GradientActiveCaption
        ClientSize = New Size(980, 454)
        Controls.Add(lblCategory)
        Controls.Add(txtFinalBill)
        Controls.Add(Label8)
        Controls.Add(txtVAT)
        Controls.Add(Label7)
        Controls.Add(txtSubtotal)
        Controls.Add(Label6)
        Controls.Add(txtTreatmentCharges)
        Controls.Add(Label5)
        Controls.Add(txtWardCharges)
        Controls.Add(Label4)
        Controls.Add(btnBack)
        Controls.Add(btnCalculate)
        Controls.Add(GroupBox1)
        Controls.Add(txtDays)
        Controls.Add(Label3)
        Controls.Add(cbWardType)
        Controls.Add(Label2)
        Controls.Add(txtPatientName)
        Controls.Add(Label1)
        Margin = New Padding(4, 4, 4, 4)
        Name = "HospitalBillingForm"
        Text = "Hospital Billing"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtPatientName As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents cbWardType As System.Windows.Forms.ComboBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtDays As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents chkSurgery As System.Windows.Forms.CheckBox
    Friend WithEvents chkXray As System.Windows.Forms.CheckBox
    Friend WithEvents chkLab As System.Windows.Forms.CheckBox
    Friend WithEvents btnCalculate As System.Windows.Forms.Button
    Friend WithEvents btnBack As System.Windows.Forms.Button
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtWardCharges As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtTreatmentCharges As System.Windows.Forms.TextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents txtSubtotal As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents txtVAT As System.Windows.Forms.TextBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents txtFinalBill As System.Windows.Forms.TextBox
    Friend WithEvents lblCategory As System.Windows.Forms.Label
End Class
