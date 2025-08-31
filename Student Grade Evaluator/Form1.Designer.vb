<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Label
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Label1 = New System.Windows.Forms.Label()
        lblSN = New System.Windows.Forms.Label()
        lblQ1 = New System.Windows.Forms.Label()
        lblQ2 = New System.Windows.Forms.Label()
        lblQ3 = New System.Windows.Forms.Label()
        lblME = New System.Windows.Forms.Label()
        lblFE = New System.Windows.Forms.Label()
        txt1 = New TextBox()
        txt2 = New TextBox()
        txt3 = New TextBox()
        txt4 = New TextBox()
        txt5 = New TextBox()
        txt6 = New TextBox()
        btnCompute = New Button()
        btnClear = New Button()
        btnExit = New Button()
        Label2 = New System.Windows.Forms.Label()
        lblResult = New System.Windows.Forms.Label()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Stencil", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(249, 24)
        Label1.Margin = New Padding(4, 0, 4, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(429, 27)
        Label1.TabIndex = 0
        Label1.Text = "Student Grade Evaluation System "
        ' 
        ' lblSN
        ' 
        lblSN.AutoSize = True
        lblSN.Font = New Font("Arial Rounded MT Bold", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblSN.Location = New Point(132, 126)
        lblSN.Margin = New Padding(4, 0, 4, 0)
        lblSN.Name = "lblSN"
        lblSN.Size = New Size(129, 20)
        lblSN.TabIndex = 1
        lblSN.Text = "Student  Name"
        ' 
        ' lblQ1
        ' 
        lblQ1.AutoSize = True
        lblQ1.Font = New Font("Arial Rounded MT Bold", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblQ1.Location = New Point(132, 200)
        lblQ1.Margin = New Padding(4, 0, 4, 0)
        lblQ1.Name = "lblQ1"
        lblQ1.Size = New Size(56, 20)
        lblQ1.TabIndex = 2
        lblQ1.Text = "Quiz1"
        ' 
        ' lblQ2
        ' 
        lblQ2.AutoSize = True
        lblQ2.Font = New Font("Arial Rounded MT Bold", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblQ2.Location = New Point(132, 257)
        lblQ2.Margin = New Padding(4, 0, 4, 0)
        lblQ2.Name = "lblQ2"
        lblQ2.Size = New Size(56, 20)
        lblQ2.TabIndex = 3
        lblQ2.Text = "Quiz2"
        ' 
        ' lblQ3
        ' 
        lblQ3.AutoSize = True
        lblQ3.Font = New Font("Arial Rounded MT Bold", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblQ3.Location = New Point(132, 323)
        lblQ3.Margin = New Padding(4, 0, 4, 0)
        lblQ3.Name = "lblQ3"
        lblQ3.Size = New Size(56, 20)
        lblQ3.TabIndex = 4
        lblQ3.Text = "Quiz3"
        ' 
        ' lblME
        ' 
        lblME.AutoSize = True
        lblME.Font = New Font("Arial Rounded MT Bold", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblME.Location = New Point(132, 412)
        lblME.Margin = New Padding(4, 0, 4, 0)
        lblME.Name = "lblME"
        lblME.Size = New Size(126, 20)
        lblME.TabIndex = 5
        lblME.Text = "Midterm Exam"
        ' 
        ' lblFE
        ' 
        lblFE.AutoSize = True
        lblFE.Font = New Font("Arial Rounded MT Bold", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblFE.Location = New Point(132, 462)
        lblFE.Margin = New Padding(4, 0, 4, 0)
        lblFE.Name = "lblFE"
        lblFE.Size = New Size(98, 20)
        lblFE.TabIndex = 6
        lblFE.Text = "Final Exam"
        ' 
        ' txt1
        ' 
        txt1.BackColor = Color.LightGray
        txt1.Location = New Point(336, 125)
        txt1.Margin = New Padding(4)
        txt1.Name = "txt1"
        txt1.Size = New Size(240, 30)
        txt1.TabIndex = 7
        ' 
        ' txt2
        ' 
        txt2.BackColor = Color.LightGray
        txt2.Location = New Point(336, 192)
        txt2.Margin = New Padding(4)
        txt2.Name = "txt2"
        txt2.Size = New Size(240, 30)
        txt2.TabIndex = 8
        ' 
        ' txt3
        ' 
        txt3.BackColor = Color.LightGray
        txt3.Location = New Point(336, 254)
        txt3.Margin = New Padding(4)
        txt3.Name = "txt3"
        txt3.Size = New Size(240, 30)
        txt3.TabIndex = 9
        ' 
        ' txt4
        ' 
        txt4.BackColor = Color.LightGray
        txt4.Location = New Point(336, 315)
        txt4.Margin = New Padding(4)
        txt4.Name = "txt4"
        txt4.Size = New Size(240, 30)
        txt4.TabIndex = 10
        ' 
        ' txt5
        ' 
        txt5.Location = New Point(380, 404)
        txt5.Margin = New Padding(4)
        txt5.Name = "txt5"
        txt5.Size = New Size(240, 30)
        txt5.TabIndex = 11
        ' 
        ' txt6
        ' 
        txt6.Location = New Point(380, 454)
        txt6.Margin = New Padding(4)
        txt6.Name = "txt6"
        txt6.Size = New Size(240, 30)
        txt6.TabIndex = 12
        ' 
        ' btnCompute
        ' 
        btnCompute.Font = New Font("Arial Rounded MT Bold", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnCompute.Location = New Point(139, 514)
        btnCompute.Margin = New Padding(4)
        btnCompute.Name = "btnCompute"
        btnCompute.Size = New Size(118, 33)
        btnCompute.TabIndex = 13
        btnCompute.Text = "Compute"
        btnCompute.UseVisualStyleBackColor = True
        ' 
        ' btnClear
        ' 
        btnClear.Font = New Font("Arial Rounded MT Bold", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnClear.Location = New Point(359, 514)
        btnClear.Margin = New Padding(4)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(118, 33)
        btnClear.TabIndex = 14
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' btnExit
        ' 
        btnExit.Font = New Font("Arial Rounded MT Bold", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnExit.Location = New Point(579, 514)
        btnExit.Margin = New Padding(4)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(118, 33)
        btnExit.TabIndex = 15
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = SystemColors.ActiveCaption
        Label2.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(300, 605)
        Label2.Name = "Label2"
        Label2.Size = New Size(0, 31)
        Label2.TabIndex = 17
        ' 
        ' lblResult
        ' 
        lblResult.AutoSize = True
        lblResult.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblResult.Location = New Point(139, 596)
        lblResult.Margin = New Padding(4, 0, 4, 0)
        lblResult.Name = "lblResult"
        lblResult.Size = New Size(71, 28)
        lblResult.TabIndex = 16
        lblResult.Text = "Result"
        ' 
        ' Label
        ' 
        AutoScaleDimensions = New SizeF(10F, 23F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1000, 724)
        Controls.Add(Label2)
        Controls.Add(lblResult)
        Controls.Add(btnExit)
        Controls.Add(btnClear)
        Controls.Add(btnCompute)
        Controls.Add(txt6)
        Controls.Add(txt5)
        Controls.Add(txt4)
        Controls.Add(txt3)
        Controls.Add(txt2)
        Controls.Add(txt1)
        Controls.Add(lblFE)
        Controls.Add(lblME)
        Controls.Add(lblQ3)
        Controls.Add(lblQ2)
        Controls.Add(lblQ1)
        Controls.Add(lblSN)
        Controls.Add(Label1)
        Font = New Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Margin = New Padding(4)
        Name = "Label"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents lblSN As System.Windows.Forms.Label
    Friend WithEvents lblQ1 As System.Windows.Forms.Label
    Friend WithEvents lblQ2 As System.Windows.Forms.Label
    Friend WithEvents lblQ3 As System.Windows.Forms.Label
    Friend WithEvents lblME As System.Windows.Forms.Label
    Friend WithEvents lblFE As System.Windows.Forms.Label
    Friend WithEvents txt1 As TextBox
    Friend WithEvents txt2 As TextBox
    Friend WithEvents txt3 As TextBox
    Friend WithEvents txt4 As TextBox
    Friend WithEvents txt5 As TextBox
    Friend WithEvents txt6 As TextBox
    Friend WithEvents btnCompute As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnExit As Button
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents lblResult As System.Windows.Forms.Label

End Class
