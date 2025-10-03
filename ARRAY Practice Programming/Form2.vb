Option Strict On
'Andrew Stein
'11/15/2022
'This form displays the contents of the saved data
Public Class Form2
    Dim intscrollcounter As Integer = 0

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtMonth.Clear()
        txtrainfallamount.Clear()
        txttotalrainfall.Clear()
        txtaveragerainfall.Clear()
        txtunit1.Clear()
        txtunit2.Clear()
        txtunit3.Clear()

        txtMonth.Text = Form1.rainfalldatavariable(intscrollcounter).strcurrentmonth
        txtrainfallamount.Text = Convert.ToString(Form1.rainfalldatavariable(intscrollcounter).dblrainfallamounts)
        txttotalrainfall.Text = Convert.ToString(Form1.rainfalldatavariable(intscrollcounter).dbltotalrainfallamount)
        txtaveragerainfall.Text = Convert.ToString(Form1.rainfalldatavariable(intscrollcounter).dblaverage)
        txtunit1.Text = Form1.rainfalldatavariable(intscrollcounter).strunit
        txtunit2.Text = Form1.rainfalldatavariable(intscrollcounter).strunit
        txtunit3.Text = Form1.rainfalldatavariable(intscrollcounter).strunit
    End Sub
    Private Sub btnprevious_Click(sender As Object, e As EventArgs) Handles btnprevious.Click
        If intscrollcounter = 0 Then
            MsgBox("This is the first record")
        Else
            intscrollcounter -= 1
            'display the previous record
            txtMonth.Text = Form1.rainfalldatavariable(intscrollcounter).strcurrentmonth
            txtrainfallamount.Text = Convert.ToString(Form1.rainfalldatavariable(intscrollcounter).dblrainfallamounts)
            txttotalrainfall.Text = Convert.ToString(Form1.rainfalldatavariable(intscrollcounter).dbltotalrainfallamount)
            txtaveragerainfall.Text = Convert.ToString(Form1.rainfalldatavariable(intscrollcounter).dblaverage)
            txtunit1.Text = Form1.rainfalldatavariable(intscrollcounter).strunit
            txtunit2.Text = Form1.rainfalldatavariable(intscrollcounter).strunit
            txtunit3.Text = Form1.rainfalldatavariable(intscrollcounter).strunit

        End If
    End Sub
    Private Sub btnnext_Click(sender As Object, e As EventArgs) Handles btnnext.Click
        If intscrollcounter = 11 Then
            MsgBox("This is the last record")
        Else
            intscrollcounter += 1
            'display the next record
            txtMonth.Text = Form1.rainfalldatavariable(intscrollcounter).strcurrentmonth
            txtrainfallamount.Text = Convert.ToString(Form1.rainfalldatavariable(intscrollcounter).dblrainfallamounts)
            txttotalrainfall.Text = Convert.ToString(Form1.rainfalldatavariable(intscrollcounter).dbltotalrainfallamount)
            txtaveragerainfall.Text = Convert.ToString(Form1.rainfalldatavariable(intscrollcounter).dblaverage)
            txtunit1.Text = Form1.rainfalldatavariable(intscrollcounter).strunit
            txtunit2.Text = Form1.rainfalldatavariable(intscrollcounter).strunit
            txtunit3.Text = Form1.rainfalldatavariable(intscrollcounter).strunit

        End If
    End Sub
    Private Sub ClearToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ClearToolStripMenuItem.Click
        txtMonth.Clear()
        txtrainfallamount.Clear()
        txttotalrainfall.Clear()
        txtaveragerainfall.Clear()
        txtunit1.Clear()
        txtunit2.Clear()
        txtunit3.Clear()
    End Sub
    Private Sub ReturnToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ReturnToolStripMenuItem.Click
        Me.Hide()
        Form1.Show()
    End Sub
    Private Sub CloseToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CloseToolStripMenuItem.Click
        Form1.Close()
        Me.Close()
    End Sub
End Class