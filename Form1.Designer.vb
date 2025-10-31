<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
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
        btnClose = New Button()
        lblFirstName = New Label()
        txtLastname = New TextBox()
        txtFirstName = New TextBox()
        txtFullName = New TextBox()
        btnProcess = New Button()
        lblLastName = New Label()
        lblFullName = New Label()
        SuspendLayout()
        ' 
        ' btnClose
        ' 
        btnClose.Location = New Point(778, 225)
        btnClose.Name = "btnClose"
        btnClose.Size = New Size(94, 29)
        btnClose.TabIndex = 0
        btnClose.Text = "Close"
        btnClose.UseVisualStyleBackColor = True
        ' 
        ' lblFirstName
        ' 
        lblFirstName.AutoSize = True
        lblFirstName.Location = New Point(345, 30)
        lblFirstName.Name = "lblFirstName"
        lblFirstName.Size = New Size(80, 20)
        lblFirstName.TabIndex = 1
        lblFirstName.Text = "First Name"
        ' 
        ' txtLastname
        ' 
        txtLastname.Location = New Point(484, 97)
        txtLastname.Name = "txtLastname"
        txtLastname.Size = New Size(388, 27)
        txtLastname.TabIndex = 2
        ' 
        ' txtFirstName
        ' 
        txtFirstName.Location = New Point(484, 30)
        txtFirstName.Name = "txtFirstName"
        txtFirstName.Size = New Size(388, 27)
        txtFirstName.TabIndex = 3
        ' 
        ' txtFullName
        ' 
        txtFullName.Location = New Point(484, 157)
        txtFullName.Name = "txtFullName"
        txtFullName.Size = New Size(388, 27)
        txtFullName.TabIndex = 4
        ' 
        ' btnProcess
        ' 
        btnProcess.Location = New Point(622, 225)
        btnProcess.Name = "btnProcess"
        btnProcess.Size = New Size(94, 29)
        btnProcess.TabIndex = 5
        btnProcess.Text = "Process"
        btnProcess.UseVisualStyleBackColor = True
        ' 
        ' lblLastName
        ' 
        lblLastName.AutoSize = True
        lblLastName.Location = New Point(345, 97)
        lblLastName.Name = "lblLastName"
        lblLastName.Size = New Size(79, 20)
        lblLastName.TabIndex = 6
        lblLastName.Text = "Last Name"
        ' 
        ' lblFullName
        ' 
        lblFullName.AutoSize = True
        lblFullName.Location = New Point(345, 164)
        lblFullName.Name = "lblFullName"
        lblFullName.Size = New Size(76, 20)
        lblFullName.TabIndex = 7
        lblFullName.Text = "Full Name"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(999, 350)
        Controls.Add(lblFullName)
        Controls.Add(lblLastName)
        Controls.Add(btnProcess)
        Controls.Add(txtFullName)
        Controls.Add(txtFirstName)
        Controls.Add(txtLastname)
        Controls.Add(lblFirstName)
        Controls.Add(btnClose)
        Name = "Form1"
        Text = "Names App"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnClose As Button
    Friend WithEvents lblFirstName As Label
    Friend WithEvents txtLastname As TextBox
    Friend WithEvents txtFirstName As TextBox
    Friend WithEvents txtFullName As TextBox
    Friend WithEvents btnProcess As Button
    Friend WithEvents lblLastName As Label
    Friend WithEvents lblFullName As Label

End Class
