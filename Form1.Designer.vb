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
		Button1 = New Button()
		SuspendLayout()
		' 
		' Button1
		' 
		Button1.BackColor = Color.Transparent
		Button1.BackgroundImage = My.Resources.Resources.Screenshot_2026_03_09_140933
		Button1.BackgroundImageLayout = ImageLayout.None
		Button1.Font = New Font("Verdana", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
		Button1.ForeColor = Color.WhiteSmoke
		Button1.Location = New Point(815, 735)
		Button1.Name = "Button1"
		Button1.Size = New Size(321, 48)
		Button1.TabIndex = 0
		Button1.Text = "ORDER NOW!"
		Button1.UseVisualStyleBackColor = False
		' 
		' Form1
		' 
		AutoScaleDimensions = New SizeF(8F, 20F)
		AutoScaleMode = AutoScaleMode.Font
		BackgroundImage = My.Resources.Resources.Screenshot_2026_03_09_134751
		BackgroundImageLayout = ImageLayout.Stretch
		ClientSize = New Size(1902, 1033)
		Controls.Add(Button1)
		DoubleBuffered = True
		Name = "Form1"
		Text = "Form1"
		ResumeLayout(False)
	End Sub

	Friend WithEvents Button1 As Button

End Class
