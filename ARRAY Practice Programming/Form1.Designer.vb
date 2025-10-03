<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.radMonthlyRainfallAmounts = New System.Windows.Forms.RadioButton()
        Me.grbRainfallData = New System.Windows.Forms.GroupBox()
        Me.radLowestRainfallAmount = New System.Windows.Forms.RadioButton()
        Me.radHighestRainfallAmount = New System.Windows.Forms.RadioButton()
        Me.radAverageRainfallAmount = New System.Windows.Forms.RadioButton()
        Me.radTotalRainfallAmount = New System.Windows.Forms.RadioButton()
        Me.btnGO = New System.Windows.Forms.Button()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.FileToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ClearToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CloseToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.lstoutput = New System.Windows.Forms.ListBox()
        Me.btnSavedata = New System.Windows.Forms.Button()
        Me.SaveFileDialog1 = New System.Windows.Forms.SaveFileDialog()
        Me.btnRead = New System.Windows.Forms.Button()
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        Me.grbRainfallData.SuspendLayout()
        Me.MenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'radMonthlyRainfallAmounts
        '
        Me.radMonthlyRainfallAmounts.AutoSize = True
        Me.radMonthlyRainfallAmounts.Location = New System.Drawing.Point(6, 19)
        Me.radMonthlyRainfallAmounts.Name = "radMonthlyRainfallAmounts"
        Me.radMonthlyRainfallAmounts.Size = New System.Drawing.Size(144, 17)
        Me.radMonthlyRainfallAmounts.TabIndex = 0
        Me.radMonthlyRainfallAmounts.Text = "Monthly Rainfall Amounts"
        Me.radMonthlyRainfallAmounts.UseVisualStyleBackColor = True
        '
        'grbRainfallData
        '
        Me.grbRainfallData.Controls.Add(Me.radLowestRainfallAmount)
        Me.grbRainfallData.Controls.Add(Me.radHighestRainfallAmount)
        Me.grbRainfallData.Controls.Add(Me.radAverageRainfallAmount)
        Me.grbRainfallData.Controls.Add(Me.radTotalRainfallAmount)
        Me.grbRainfallData.Controls.Add(Me.radMonthlyRainfallAmounts)
        Me.grbRainfallData.Location = New System.Drawing.Point(9, 33)
        Me.grbRainfallData.Name = "grbRainfallData"
        Me.grbRainfallData.Size = New System.Drawing.Size(221, 127)
        Me.grbRainfallData.TabIndex = 1
        Me.grbRainfallData.TabStop = False
        Me.grbRainfallData.Text = "Choose how you want your data outputed"
        '
        'radLowestRainfallAmount
        '
        Me.radLowestRainfallAmount.AutoSize = True
        Me.radLowestRainfallAmount.Location = New System.Drawing.Point(6, 96)
        Me.radLowestRainfallAmount.Name = "radLowestRainfallAmount"
        Me.radLowestRainfallAmount.Size = New System.Drawing.Size(136, 17)
        Me.radLowestRainfallAmount.TabIndex = 4
        Me.radLowestRainfallAmount.Text = "Lowest Rainfall Amount"
        Me.radLowestRainfallAmount.UseVisualStyleBackColor = True
        '
        'radHighestRainfallAmount
        '
        Me.radHighestRainfallAmount.AutoSize = True
        Me.radHighestRainfallAmount.Location = New System.Drawing.Point(6, 77)
        Me.radHighestRainfallAmount.Name = "radHighestRainfallAmount"
        Me.radHighestRainfallAmount.Size = New System.Drawing.Size(138, 17)
        Me.radHighestRainfallAmount.TabIndex = 3
        Me.radHighestRainfallAmount.Text = "Highest Rainfall Amount"
        Me.radHighestRainfallAmount.UseVisualStyleBackColor = True
        '
        'radAverageRainfallAmount
        '
        Me.radAverageRainfallAmount.AutoSize = True
        Me.radAverageRainfallAmount.Location = New System.Drawing.Point(6, 58)
        Me.radAverageRainfallAmount.Name = "radAverageRainfallAmount"
        Me.radAverageRainfallAmount.Size = New System.Drawing.Size(142, 17)
        Me.radAverageRainfallAmount.TabIndex = 2
        Me.radAverageRainfallAmount.Text = "Average Rainfall Amount"
        Me.radAverageRainfallAmount.UseVisualStyleBackColor = True
        '
        'radTotalRainfallAmount
        '
        Me.radTotalRainfallAmount.AutoSize = True
        Me.radTotalRainfallAmount.Location = New System.Drawing.Point(6, 38)
        Me.radTotalRainfallAmount.Name = "radTotalRainfallAmount"
        Me.radTotalRainfallAmount.Size = New System.Drawing.Size(126, 17)
        Me.radTotalRainfallAmount.TabIndex = 1
        Me.radTotalRainfallAmount.Text = "Total Rainfall Amount"
        Me.radTotalRainfallAmount.UseVisualStyleBackColor = True
        '
        'btnGO
        '
        Me.btnGO.BackColor = System.Drawing.Color.LimeGreen
        Me.btnGO.Location = New System.Drawing.Point(9, 167)
        Me.btnGO.Name = "btnGO"
        Me.btnGO.Size = New System.Drawing.Size(68, 32)
        Me.btnGO.TabIndex = 2
        Me.btnGO.Text = "GO"
        Me.btnGO.UseVisualStyleBackColor = False
        '
        'MenuStrip1
        '
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.FileToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(414, 24)
        Me.MenuStrip1.TabIndex = 3
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'FileToolStripMenuItem
        '
        Me.FileToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ClearToolStripMenuItem, Me.CloseToolStripMenuItem})
        Me.FileToolStripMenuItem.Name = "FileToolStripMenuItem"
        Me.FileToolStripMenuItem.Size = New System.Drawing.Size(37, 20)
        Me.FileToolStripMenuItem.Text = "File"
        '
        'ClearToolStripMenuItem
        '
        Me.ClearToolStripMenuItem.Name = "ClearToolStripMenuItem"
        Me.ClearToolStripMenuItem.Size = New System.Drawing.Size(103, 22)
        Me.ClearToolStripMenuItem.Text = "Clear"
        '
        'CloseToolStripMenuItem
        '
        Me.CloseToolStripMenuItem.Name = "CloseToolStripMenuItem"
        Me.CloseToolStripMenuItem.Size = New System.Drawing.Size(103, 22)
        Me.CloseToolStripMenuItem.Text = "Close"
        '
        'lstoutput
        '
        Me.lstoutput.FormattingEnabled = True
        Me.lstoutput.Location = New System.Drawing.Point(236, 33)
        Me.lstoutput.Name = "lstoutput"
        Me.lstoutput.Size = New System.Drawing.Size(166, 173)
        Me.lstoutput.TabIndex = 5
        '
        'btnSavedata
        '
        Me.btnSavedata.BackColor = System.Drawing.Color.Orange
        Me.btnSavedata.Location = New System.Drawing.Point(85, 167)
        Me.btnSavedata.Name = "btnSavedata"
        Me.btnSavedata.Size = New System.Drawing.Size(68, 33)
        Me.btnSavedata.TabIndex = 6
        Me.btnSavedata.Text = "Save Data"
        Me.btnSavedata.UseVisualStyleBackColor = False
        '
        'btnRead
        '
        Me.btnRead.BackColor = System.Drawing.Color.Salmon
        Me.btnRead.Location = New System.Drawing.Point(162, 167)
        Me.btnRead.Name = "btnRead"
        Me.btnRead.Size = New System.Drawing.Size(68, 33)
        Me.btnRead.TabIndex = 7
        Me.btnRead.Text = "Read Data"
        Me.btnRead.UseVisualStyleBackColor = False
        '
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "OpenFileDialog1"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DarkGray
        Me.ClientSize = New System.Drawing.Size(414, 211)
        Me.Controls.Add(Me.btnRead)
        Me.Controls.Add(Me.btnSavedata)
        Me.Controls.Add(Me.lstoutput)
        Me.Controls.Add(Me.btnGO)
        Me.Controls.Add(Me.grbRainfallData)
        Me.Controls.Add(Me.MenuStrip1)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "Form1"
        Me.Text = "Rainfall"
        Me.grbRainfallData.ResumeLayout(False)
        Me.grbRainfallData.PerformLayout()
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents radMonthlyRainfallAmounts As RadioButton
    Friend WithEvents grbRainfallData As GroupBox
    Friend WithEvents radLowestRainfallAmount As RadioButton
    Friend WithEvents radHighestRainfallAmount As RadioButton
    Friend WithEvents radAverageRainfallAmount As RadioButton
    Friend WithEvents radTotalRainfallAmount As RadioButton
    Friend WithEvents btnGO As Button
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents FileToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ClearToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CloseToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents lstoutput As ListBox
    Friend WithEvents btnSavedata As Button
    Friend WithEvents SaveFileDialog1 As SaveFileDialog
    Friend WithEvents btnRead As Button
    Friend WithEvents OpenFileDialog1 As OpenFileDialog
End Class
