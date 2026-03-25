<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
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
		Button2 = New Button()
		CheckedListBox1 = New CheckedListBox()
		CheckedListBox2 = New CheckedListBox()
		ListBox1 = New ListBox()
		Button1 = New Button()
		Button3 = New Button()
		Label1 = New Label()
		Label2 = New Label()
		Label3 = New Label()
		TextBox1 = New TextBox()
		TextBox2 = New TextBox()
		TextBox3 = New TextBox()
		Button4 = New Button()
		SuspendLayout()
		' 
		' Button2
		' 
		Button2.BackColor = Color.Transparent
		Button2.BackgroundImage = My.Resources.Resources.Screenshot_2026_03_09_140933
		Button2.Font = New Font("Verdana", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
		Button2.ForeColor = Color.Black
		Button2.Location = New Point(159, 917)
		Button2.Name = "Button2"
		Button2.Size = New Size(204, 48)
		Button2.TabIndex = 1
		Button2.Text = "REMOVE"
		Button2.UseVisualStyleBackColor = False
		' 
		' CheckedListBox1
		' 
		CheckedListBox1.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(128))
		CheckedListBox1.Font = New Font("Verdana", 16.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
		CheckedListBox1.FormattingEnabled = True
		CheckedListBox1.Items.AddRange(New Object() {"1. tteokbokki (1 serving) - P90", "2. fishcake (1 serving) - P80", "3. spicy cheesy buldak (1 serving) - P120", "4. kimchijigae (2 servings) - P180", "5. bibimbap (2 servings) - P200", "6. japchae (2 servings) - P175", "7. bulgogi with rice (1 serving) - P180", "8. kimbap (2-3 servings) - P220", "9. jajangmeyon (2 servings) - P190", "10. korean pancakes (1 serving) - P80"})
		CheckedListBox1.Location = New Point(25, 122)
		CheckedListBox1.Name = "CheckedListBox1"
		CheckedListBox1.Size = New Size(775, 354)
		CheckedListBox1.TabIndex = 2
		' 
		' CheckedListBox2
		' 
		CheckedListBox2.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(128))
		CheckedListBox2.Font = New Font("Verdana", 16.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
		CheckedListBox2.FormattingEnabled = True
		CheckedListBox2.Items.AddRange(New Object() {"1. coke - P45", "2. sprite - P45", "3. mountain dew - P45", "4. iced tea - P40", "5. iced water - P20"})
		CheckedListBox2.Location = New Point(1028, 166)
		CheckedListBox2.Name = "CheckedListBox2"
		CheckedListBox2.Size = New Size(455, 179)
		CheckedListBox2.TabIndex = 3
		' 
		' ListBox1
		' 
		ListBox1.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(128))
		ListBox1.Font = New Font("Verdana", 13.8F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
		ListBox1.FormattingEnabled = True
		ListBox1.Location = New Point(25, 567)
		ListBox1.Name = "ListBox1"
		ListBox1.Size = New Size(775, 312)
		ListBox1.TabIndex = 4
		' 
		' Button1
		' 
		Button1.BackColor = Color.Transparent
		Button1.BackgroundImage = My.Resources.Resources.Screenshot_2026_03_09_140933
		Button1.Font = New Font("Verdana", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
		Button1.ForeColor = Color.Black
		Button1.Location = New Point(479, 496)
		Button1.Name = "Button1"
		Button1.Size = New Size(321, 48)
		Button1.TabIndex = 5
		Button1.Text = "ADD TO CART"
		Button1.UseVisualStyleBackColor = False
		' 
		' Button3
		' 
		Button3.BackColor = Color.Transparent
		Button3.BackgroundImage = My.Resources.Resources.Screenshot_2026_03_09_140933
		Button3.Font = New Font("Verdana", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
		Button3.ForeColor = Color.Black
		Button3.Location = New Point(422, 917)
		Button3.Name = "Button3"
		Button3.Size = New Size(225, 48)
		Button3.TabIndex = 6
		Button3.Text = "PROCEED"
		Button3.UseVisualStyleBackColor = False
		' 
		' Label1
		' 
		Label1.AutoSize = True
		Label1.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(128))
		Label1.Font = New Font("Verdana", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
		Label1.Location = New Point(1063, 503)
		Label1.Name = "Label1"
		Label1.Size = New Size(117, 34)
		Label1.TabIndex = 7
		Label1.Text = "TOTAL"
		' 
		' Label2
		' 
		Label2.AutoSize = True
		Label2.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(128))
		Label2.Font = New Font("Verdana", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
		Label2.Location = New Point(1071, 569)
		Label2.Name = "Label2"
		Label2.Size = New Size(100, 34)
		Label2.TabIndex = 8
		Label2.Text = "CASH"
		' 
		' Label3
		' 
		Label3.AutoSize = True
		Label3.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(128))
		Label3.Font = New Font("Verdana", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
		Label3.Location = New Point(1025, 733)
		Label3.Name = "Label3"
		Label3.Size = New Size(146, 34)
		Label3.TabIndex = 9
		Label3.Text = "CHANGE"
		' 
		' TextBox1
		' 
		TextBox1.Font = New Font("Verdana", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
		TextBox1.Location = New Point(1201, 503)
		TextBox1.Name = "TextBox1"
		TextBox1.Size = New Size(125, 40)
		TextBox1.TabIndex = 10
		' 
		' TextBox2
		' 
		TextBox2.Font = New Font("Verdana", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
		TextBox2.Location = New Point(1201, 569)
		TextBox2.Name = "TextBox2"
		TextBox2.Size = New Size(125, 40)
		TextBox2.TabIndex = 11
		' 
		' TextBox3
		' 
		TextBox3.Font = New Font("Verdana", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
		TextBox3.Location = New Point(1201, 730)
		TextBox3.Name = "TextBox3"
		TextBox3.Size = New Size(125, 40)
		TextBox3.TabIndex = 12
		' 
		' Button4
		' 
		Button4.BackColor = Color.Transparent
		Button4.BackgroundImage = My.Resources.Resources.Screenshot_2026_03_09_134045
		Button4.Font = New Font("Verdana", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
		Button4.ForeColor = Color.WhiteSmoke
		Button4.Location = New Point(1152, 644)
		Button4.Name = "Button4"
		Button4.Size = New Size(212, 48)
		Button4.TabIndex = 13
		Button4.Text = "Pay Now!"
		Button4.UseVisualStyleBackColor = False
		' 
		' Form2
		' 
		AutoScaleDimensions = New SizeF(8F, 20F)
		AutoScaleMode = AutoScaleMode.Font
		BackgroundImage = My.Resources.Resources.Screenshot_2026_03_09_141109
		BackgroundImageLayout = ImageLayout.Stretch
		ClientSize = New Size(1902, 1033)
		Controls.Add(Button4)
		Controls.Add(TextBox3)
		Controls.Add(TextBox2)
		Controls.Add(TextBox1)
		Controls.Add(Label3)
		Controls.Add(Label2)
		Controls.Add(Label1)
		Controls.Add(Button3)
		Controls.Add(Button1)
		Controls.Add(ListBox1)
		Controls.Add(CheckedListBox2)
		Controls.Add(CheckedListBox1)
		Controls.Add(Button2)
		DoubleBuffered = True
		Name = "Form2"
		Text = "Form2"
		ResumeLayout(False)
		PerformLayout()
	End Sub

	Friend WithEvents Button2 As Button
	Friend WithEvents CheckedListBox1 As CheckedListBox
	Friend WithEvents CheckedListBox2 As CheckedListBox
	Friend WithEvents ListBox1 As ListBox
	Friend WithEvents Button1 As Button
	Friend WithEvents Button3 As Button
	Friend WithEvents Label1 As Label
	Friend WithEvents Label2 As Label
	Friend WithEvents Label3 As Label
	Friend WithEvents TextBox1 As TextBox
	Friend WithEvents TextBox2 As TextBox
	Friend WithEvents TextBox3 As TextBox
	Friend WithEvents Button4 As Button
End Class
