Option Strict On
Imports System.IO
Imports System.Security.Cryptography.X509Certificates
'Andrew Stein
'10/4/2022
'This program will take inputs from the user and display it back to them in a format that they choose
Public Class Form1
    Dim dbllowest As Double
    Dim dblhighest As Double
    Dim dblrainfallamounts(11) As Double

    Friend rainfalldatavariable(11) As rainfalldata
    Friend strrainfalldata(11) As String

    Dim strmonthsintheyear() As String = {"January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"}
    Dim stroutput As String = ""
    Dim dbloutput As Double
    Function findtotalrainfallamount(dbloutput As Double, dblrainfallamounts As Double()) As Double
        For intcounter = 0 To 11
            dbloutput += Convert.ToDecimal(dblrainfallamounts(intcounter))
        Next
        Return (dbloutput)
    End Function
    Private Sub btnGO_Click(sender As Object, e As EventArgs) Handles btnGO.Click
        Dim result As MsgBoxResult = Nothing
        Dim bolloopcondition As Boolean = True
        Dim struserinput As String
        Dim intaccumulator As Integer
        'Gets 12 inputs from the user and puts it in an array
        Try
            Do While bolloopcondition = True
                struserinput = InputBox("Please enter the the monthly rainfall; 12 inputs will be requested", "Rainfall", "ex. 1, 2, 3, 4, 5")
                If struserinput = "" Then
                    result = MsgBox("Did you mean to hit cancel?", MsgBoxStyle.YesNo, "Cancel")
                    If result = MsgBoxResult.No Then
                        bolloopcondition = True
                    ElseIf result = MsgBoxResult.Yes Then
                        bolloopcondition = False
                    End If
                Else

                    If IsNumeric(struserinput) Then
                        dblrainfallamounts(intaccumulator) = Convert.ToDouble(struserinput)
                    Else
                        MsgBox("Please enter your value again, make sure it is valid")
                        intaccumulator -= 1
                    End If

                    If intaccumulator = 11 Then
                        bolloopcondition = False
                    Else
                        intaccumulator += 1
                    End If
                End If
            Loop
        Catch execption As FormatException
            MsgBox("Numeric Error, please enter a nonnumeric value")
            lstoutput.Items.Add("Numeric Error")
            bolloopcondition = False
        Catch execption As OverflowException
            MsgBox("Overflow Error, please enter a smaller value")
            lstoutput.Items.Add("Overflow Error")
            bolloopcondition = False
        Catch execption As SystemException
            MsgBox("Unknown Error, if issues continue please contact support")
            lstoutput.Items.Add("Unknown Error")
            bolloopcondition = False
        End Try
    End Sub
    Private Sub radMonthlyRainfallAmounts_CheckedChanged(sender As Object, e As EventArgs) Handles radMonthlyRainfallAmounts.CheckedChanged
        lstoutput.Items.Clear()
        lstoutput.Items.Add("Output Monthly Rainfall Amounts: ")
        For intcounter = 0 To 11
            lstoutput.Items.Add(strmonthsintheyear(intcounter) + "; " + Convert.ToString(dblrainfallamounts(intcounter)))
        Next
        stroutput = ""
    End Sub
    Private Sub radTotalRainfallAmount_CheckedChanged(sender As Object, e As EventArgs) Handles radTotalRainfallAmount.CheckedChanged
        dbloutput = findtotalrainfallamount(dbloutput, dblrainfallamounts)
        lstoutput.Items.Clear()
        lstoutput.Items.Add("Output Total Rainfall: " & dbloutput.ToString("N"))
        dbloutput = 0
    End Sub
    Private Sub radAverageRainfallAmount_CheckedChanged(sender As Object, e As EventArgs) Handles radAverageRainfallAmount.CheckedChanged
        For intcounter = 0 To 11
            dbloutput = Convert.ToDouble(dblrainfallamounts.Average())
        Next
        lstoutput.Items.Clear()
        lstoutput.Items.Add("Output Average Rainfall: " & dbloutput.ToString("N"))
        dbloutput = 0
    End Sub
    Private Sub radHighestRainfallAmount_CheckedChanged(sender As Object, e As EventArgs) Handles radHighestRainfallAmount.CheckedChanged
        dblhighest = Convert.ToDouble(dblrainfallamounts.Max())
        lstoutput.Items.Clear()
        lstoutput.Items.Add("Output Highest Rainfall: " & dblhighest.ToString("N"))
    End Sub
    Private Sub radLowestRainfallAmount_CheckedChanged(sender As Object, e As EventArgs) Handles radLowestRainfallAmount.CheckedChanged
        dbllowest = Convert.ToDouble(dblrainfallamounts.Min())
        lstoutput.Items.Clear()
        lstoutput.Items.Add("Output Lowest Rainfall: " & dbllowest.ToString("N"))
    End Sub
    Private Sub ClearToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ClearToolStripMenuItem.Click
        lstoutput.Items.Clear()
    End Sub
    Private Sub CloseToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CloseToolStripMenuItem.Click
        Form2.Close()
        Me.Close()
    End Sub
    Private Sub btnSavedata_Click(sender As Object, e As EventArgs) Handles btnSavedata.Click
        'saves the file name the user enters and opens the file
        SaveFileDialog1.ShowDialog()
        Dim currentwritter As New System.IO.StreamWriter(SaveFileDialog1.FileName)
        Dim dbltotalrainfallamount As Double
        'finds total
        dbltotalrainfallamount = findtotalrainfallamount(dbloutput, dblrainfallamounts)

        For intcounter = 0 To 11
            currentwritter.WriteLine(strmonthsintheyear(intcounter) + "," + Convert.ToString(dblrainfallamounts(intcounter)) + ",inches," + dbltotalrainfallamount.ToString("N") + "," + dblrainfallamounts.Average.ToString("N"))
        Next

        currentwritter.Close()
        dbltotalrainfallamount = 0
    End Sub
    Private Sub btnRead_Click(sender As Object, e As EventArgs) Handles btnRead.Click

        'opens the file and runs the constructer
        MsgBox("Please choose the rainfall text file you had saved")
        OpenFileDialog1.ShowDialog()
        Dim currentreader As New System.IO.StreamReader(OpenFileDialog1.FileName)
        Dim strcurrentrecord As String
        Dim intaccumulator As Integer


        'reads the data from the file into the structure
        strcurrentrecord = currentreader.ReadLine
        Do Until strcurrentrecord = Nothing
            Dim strrainfalldata() = Split(strcurrentrecord, ",")

            rainfalldatavariable(intaccumulator).strcurrentmonth = strrainfalldata(0)
            rainfalldatavariable(intaccumulator).dblrainfallamounts = Convert.ToDouble(strrainfalldata(1))
            rainfalldatavariable(intaccumulator).strunit = strrainfalldata(2)
            rainfalldatavariable(intaccumulator).dbltotalrainfallamount = Convert.ToDouble(strrainfalldata(3))
            rainfalldatavariable(intaccumulator).dblaverage = Convert.ToDouble(strrainfalldata(4))

            intaccumulator += 1
            strcurrentrecord = currentreader.ReadLine
        Loop
        currentreader.Close()
        Me.Hide()
        Form2.Show()
    End Sub
End Class


'Input
'2,6,2,5,8,3,6,9,17,3,5,4
'Monthly Amounts
'Total 
'Average
'Highest
'Lowest

'Output:
'2,6,2,5,8,3,6,9,17,3,5,4
'70.00
'5.83
'17.00
'2.00

'Saved data:
'January, 2, inches, 70, 5.83
'February, 6, inches, 70, 5.83
'March, 2, inches, 70, 5.83
'April, 5, inches, 70, 5.83
'May, 8, inches, 70, 5.83
'June, 3, inches, 70, 5.83
'July, 6, inches, 70, 5.83
'August, 9, inches, 70, 5.83
'September, 17, inches, 70, 5.83
'October, 3, inches, 70, 5.83
'November, 5, inches, 70, 5.83
'December, 4, inches, 70, 5.83
