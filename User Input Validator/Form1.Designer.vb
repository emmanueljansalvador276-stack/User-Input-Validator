<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.btnSubmitAge = New System.Windows.Forms.Button()
        Me.lblAgeResult = New System.Windows.Forms.Label()
        Me.txtAge = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'btnSubmitAge
        '
        Me.btnSubmitAge.Location = New System.Drawing.Point(136, 90)
        Me.btnSubmitAge.Name = "btnSubmitAge"
        Me.btnSubmitAge.Size = New System.Drawing.Size(107, 69)
        Me.btnSubmitAge.TabIndex = 0
        Me.btnSubmitAge.Text = "Submit Age"
        Me.btnSubmitAge.UseVisualStyleBackColor = True
        '
        'lblAgeResult
        '
        Me.lblAgeResult.AutoSize = True
        Me.lblAgeResult.Location = New System.Drawing.Point(30, 204)
        Me.lblAgeResult.Name = "lblAgeResult"
        Me.lblAgeResult.Size = New System.Drawing.Size(26, 13)
        Me.lblAgeResult.TabIndex = 1
        Me.lblAgeResult.Text = "Age"
        '
        'txtAge
        '
        Me.txtAge.Location = New System.Drawing.Point(136, 35)
        Me.txtAge.Name = "txtAge"
        Me.txtAge.Size = New System.Drawing.Size(100, 20)
        Me.txtAge.TabIndex = 2
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(12, 42)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(79, 13)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "Enter your age:"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(271, 243)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtAge)
        Me.Controls.Add(Me.lblAgeResult)
        Me.Controls.Add(Me.btnSubmitAge)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnSubmitAge As Button
    Friend WithEvents lblAgeResult As Label
    Friend WithEvents txtAge As TextBox
    Friend WithEvents Label1 As Label
End Class
