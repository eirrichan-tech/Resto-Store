Imports System.IO

Public Class Form2
	Dim mealPrices As Integer() = {90, 80, 120, 180, 200, 175, 180, 220, 190, 80}
	Dim drinkPrices As Integer() = {45, 45, 45, 40, 20}
	Dim runningTotal As Double = 0


	Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
		' Check if counts match
		If CheckedListBox1.CheckedItems.Count <> CheckedListBox2.CheckedItems.Count Or CheckedListBox1.CheckedItems.Count = 0 Then
			MessageBox.Show("Please pair 1 meal with 1 drink!")
			Exit Sub
		End If

		' Loop through and add them up
		For i As Integer = 0 To CheckedListBox1.CheckedIndices.Count - 1
			Dim mIdx As Integer = CheckedListBox1.CheckedIndices(i)
			Dim dIdx As Integer = CheckedListBox2.CheckedIndices(i)

			' THE MATH HAPPENS HERE
			Dim priceForThisPair As Integer = mealPrices(mIdx) + drinkPrices(dIdx)

			' Add to the Global Variable
			runningTotal += priceForThisPair

			' Display in the ListBox
			Dim entry As String = CheckedListBox1.CheckedItems(i).ToString() & " + " &
								 CheckedListBox2.CheckedItems(i).ToString() & " = P" & priceForThisPair
			ListBox1.Items.Add(entry)
		Next

		' Clear checks so user can pick new ones
		For j As Integer = 0 To CheckedListBox1.Items.Count - 1
			CheckedListBox1.SetItemChecked(j, False)
			If j < CheckedListBox2.Items.Count Then CheckedListBox2.SetItemChecked(j, False)
		Next
	End Sub


	Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
		If ListBox1.SelectedIndex <> -1 Then
			ListBox1.Items.RemoveAt(ListBox1.SelectedIndex)
		End If
	End Sub

	Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
		' Just display the running total we've been calculating
		TextBox1.Text = runningTotal.ToString()
	End Sub


	Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
		Dim payment As Double = Val(TextBox2.Text)
		Dim total As Double = Val(TextBox1.Text)

		If total <= 0 Then
			MessageBox.Show("Cart is empty!")
			Exit Sub
		End If

		If payment < total Then
			MessageBox.Show("Payment not enough!")
		Else
			' 1. Calculate Change
			Dim change As Double = payment - total
			TextBox3.Text = change.ToString()

			' 2. Prepare Receipt String
			Dim receipt As String = "========== Jabilee Restaurant ==========" & vbCrLf
			receipt &= "Date: " & DateTime.Now.ToString() & vbCrLf
			For Each itm In ListBox1.Items
				receipt &= itm.ToString() & vbCrLf
			Next
			receipt &= "Total: P" & total & vbCrLf
			receipt &= "Cash: P" & payment & vbCrLf
			receipt &= "Change: P" & change & vbCrLf
			receipt &= "================================"

			' 3. Show Receipt in MessageBox
			MessageBox.Show(receipt, "Transaction Successful")

			' 4. Automatically Save to File
			Try
				File.AppendAllText("mgaResibo.txt", receipt & vbCrLf & vbCrLf)
				MessageBox.Show("Receipt saved to mgaResibo.txt")
			Catch ex As Exception
				MessageBox.Show("File Error: " & ex.Message)
			End Try
		End If

	End Sub
End Class