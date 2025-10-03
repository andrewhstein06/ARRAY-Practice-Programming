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
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.FileToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ClearToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ReturnToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CloseToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.lblcloseinstructions = New System.Windows.Forms.Label()
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        Me.btnprevious = New System.Windows.Forms.Button()
        Me.btnnext = New System.Windows.Forms.Button()
        Me.txtMonth = New System.Windows.Forms.TextBox()
        Me.txtrainfallamount = New System.Windows.Forms.TextBox()
        Me.txttotalrainfall = New System.Windows.Forms.TextBox()
        Me.txtunit3 = New System.Windows.Forms.TextBox()
        Me.txtaveragerainfall = New System.Windows.Forms.TextBox()
        Me.lblMonth = New System.Windows.Forms.Label()
        Me.lblrainfallamount = New System.Windows.Forms.Label()
        Me.lbltotalrainfall = New System.Windows.Forms.Label()
        Me.lblaveragerainfall = New System.Windows.Forms.Label()
        Me.txtunit1 = New System.Windows.Forms.TextBox()
        Me.txtunit2 = New System.Windows.Forms.TextBox()
        Me.MenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'MenuStrip1
        '
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.FileToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(263, 24)
        Me.MenuStrip1.TabIndex = 1
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'FileToolStripMenuItem
        '
        Me.FileToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ClearToolStripMenuItem, Me.ReturnToolStripMenuItem, Me.CloseToolStripMenuItem})
        Me.FileToolStripMenuItem.Name = "FileToolStripMenuItem"
        Me.FileToolStripMenuItem.Size = New System.Drawing.Size(37, 20)
        Me.FileToolStripMenuItem.Text = "File"
        '
        'ClearToolStripMenuItem
        '
        Me.ClearToolStripMenuItem.Name = "ClearToolStripMenuItem"
        Me.ClearToolStripMenuItem.Size = New System.Drawing.Size(109, 22)
        Me.ClearToolStripMenuItem.Text = "Clear"
        '
        'ReturnToolStripMenuItem
        '
        Me.ReturnToolStripMenuItem.Name = "ReturnToolStripMenuItem"
        Me.ReturnToolStripMenuItem.Size = New System.Drawing.Size(109, 22)
        Me.ReturnToolStripMenuItem.Text = "Return"
        '
        'CloseToolStripMenuItem
        '
        Me.CloseToolStripMenuItem.Name = "CloseToolStripMenuItem"
        Me.CloseToolStripMenuItem.Size = New System.Drawing.Size(109, 22)
        Me.CloseToolStripMenuItem.Text = "Close"
        '
        'lblcloseinstructions
        '
        Me.lblcloseinstructions.AutoSize = True
        Me.lblcloseinstructions.Location = New System.Drawing.Point(5, 30)
        Me.lblcloseinstructions.Name = "lblcloseinstructions"
        Me.lblcloseinstructions.Size = New System.Drawing.Size(251, 13)
        Me.lblcloseinstructions.TabIndex = 2
        Me.lblcloseinstructions.Text = "Please use the File button to return to the input area"
        '
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "OpenFileDialog1"
        '
        'btnprevious
        '
        Me.btnprevious.BackColor = System.Drawing.Color.SkyBlue
        Me.btnprevious.Location = New System.Drawing.Point(8, 228)
        Me.btnprevious.Name = "btnprevious"
        Me.btnprevious.Size = New System.Drawing.Size(110, 31)
        Me.btnprevious.TabIndex = 4
        Me.btnprevious.Text = "<--- PREVIOUS"
        Me.btnprevious.UseVisualStyleBackColor = False
        '
        'btnnext
        '
        Me.btnnext.BackColor = System.Drawing.Color.SkyBlue
        Me.btnnext.Location = New System.Drawing.Point(124, 228)
        Me.btnnext.Name = "btnnext"
        Me.btnnext.Size = New System.Drawing.Size(109, 31)
        Me.btnnext.TabIndex = 5
        Me.btnnext.Text = "NEXT --->"
        Me.btnnext.UseVisualStyleBackColor = False
        '
        'txtMonth
        '
        Me.txtMonth.Location = New System.Drawing.Point(7, 69)
        Me.txtMonth.Name = "txtMonth"
        Me.txtMonth.ReadOnly = True
        Me.txtMonth.Size = New System.Drawing.Size(100, 20)
        Me.txtMonth.TabIndex = 6
        '
        'txtrainfallamount
        '
        Me.txtrainfallamount.Location = New System.Drawing.Point(7, 109)
        Me.txtrainfallamount.Name = "txtrainfallamount"
        Me.txtrainfallamount.ReadOnly = True
        Me.txtrainfallamount.Size = New System.Drawing.Size(100, 20)
        Me.txtrainfallamount.TabIndex = 7
        '
        'txttotalrainfall
        '
        Me.txttotalrainfall.Location = New System.Drawing.Point(8, 153)
        Me.txttotalrainfall.Name = "txttotalrainfall"
        Me.txttotalrainfall.ReadOnly = True
        Me.txttotalrainfall.Size = New System.Drawing.Size(100, 20)
        Me.txttotalrainfall.TabIndex = 8
        '
        'txtunit3
        '
        Me.txtunit3.Location = New System.Drawing.Point(112, 193)
        Me.txtunit3.Name = "txtunit3"
        Me.txtunit3.ReadOnly = True
        Me.txtunit3.Size = New System.Drawing.Size(60, 20)
        Me.txtunit3.TabIndex = 9
        '
        'txtaveragerainfall
        '
        Me.txtaveragerainfall.Location = New System.Drawing.Point(7, 193)
        Me.txtaveragerainfall.Name = "txtaveragerainfall"
        Me.txtaveragerainfall.ReadOnly = True
        Me.txtaveragerainfall.Size = New System.Drawing.Size(100, 20)
        Me.txtaveragerainfall.TabIndex = 10
        '
        'lblMonth
        '
        Me.lblMonth.AutoSize = True
        Me.lblMonth.Location = New System.Drawing.Point(4, 52)
        Me.lblMonth.Name = "lblMonth"
        Me.lblMonth.Size = New System.Drawing.Size(74, 13)
        Me.lblMonth.TabIndex = 11
        Me.lblMonth.Text = "Current Month"
        '
        'lblrainfallamount
        '
        Me.lblrainfallamount.AutoSize = True
        Me.lblrainfallamount.Location = New System.Drawing.Point(5, 92)
        Me.lblrainfallamount.Name = "lblrainfallamount"
        Me.lblrainfallamount.Size = New System.Drawing.Size(159, 13)
        Me.lblrainfallamount.TabIndex = 12
        Me.lblrainfallamount.Text = "Amount of Rainfall for the Month"
        '
        'lbltotalrainfall
        '
        Me.lbltotalrainfall.AutoSize = True
        Me.lbltotalrainfall.Location = New System.Drawing.Point(6, 135)
        Me.lbltotalrainfall.Name = "lbltotalrainfall"
        Me.lbltotalrainfall.Size = New System.Drawing.Size(69, 13)
        Me.lbltotalrainfall.TabIndex = 13
        Me.lbltotalrainfall.Text = "Total Rainfall"
        '
        'lblaveragerainfall
        '
        Me.lblaveragerainfall.AutoSize = True
        Me.lblaveragerainfall.Location = New System.Drawing.Point(6, 177)
        Me.lblaveragerainfall.Name = "lblaveragerainfall"
        Me.lblaveragerainfall.Size = New System.Drawing.Size(85, 13)
        Me.lblaveragerainfall.TabIndex = 14
        Me.lblaveragerainfall.Text = "Average Rainfall"
        '
        'txtunit1
        '
        Me.txtunit1.Location = New System.Drawing.Point(111, 109)
        Me.txtunit1.Name = "txtunit1"
        Me.txtunit1.ReadOnly = True
        Me.txtunit1.Size = New System.Drawing.Size(60, 20)
        Me.txtunit1.TabIndex = 15
        '
        'txtunit2
        '
        Me.txtunit2.Location = New System.Drawing.Point(112, 152)
        Me.txtunit2.Name = "txtunit2"
        Me.txtunit2.ReadOnly = True
        Me.txtunit2.Size = New System.Drawing.Size(60, 20)
        Me.txtunit2.TabIndex = 16
        '
        'Form2
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DarkGray
        Me.ClientSize = New System.Drawing.Size(263, 271)
        Me.Controls.Add(Me.txtunit2)
        Me.Controls.Add(Me.txtunit1)
        Me.Controls.Add(Me.lblaveragerainfall)
        Me.Controls.Add(Me.lbltotalrainfall)
        Me.Controls.Add(Me.lblrainfallamount)
        Me.Controls.Add(Me.lblMonth)
        Me.Controls.Add(Me.txtaveragerainfall)
        Me.Controls.Add(Me.txtunit3)
        Me.Controls.Add(Me.txttotalrainfall)
        Me.Controls.Add(Me.txtrainfallamount)
        Me.Controls.Add(Me.txtMonth)
        Me.Controls.Add(Me.btnnext)
        Me.Controls.Add(Me.btnprevious)
        Me.Controls.Add(Me.lblcloseinstructions)
        Me.Controls.Add(Me.MenuStrip1)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "Form2"
        Me.Text = "Saved Data "
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents FileToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CloseToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents lblcloseinstructions As Label
    Friend WithEvents ReturnToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents OpenFileDialog1 As OpenFileDialog
    Friend WithEvents ClearToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents btnprevious As Button
    Friend WithEvents btnnext As Button
    Friend WithEvents txtMonth As TextBox
    Friend WithEvents txtrainfallamount As TextBox
    Friend WithEvents txttotalrainfall As TextBox
    Friend WithEvents txtunit3 As TextBox
    Friend WithEvents txtaveragerainfall As TextBox
    Friend WithEvents lblMonth As Label
    Friend WithEvents lblrainfallamount As Label
    Friend WithEvents lbltotalrainfall As Label
    Friend WithEvents lblaveragerainfall As Label
    Friend WithEvents txtunit1 As TextBox
    Friend WithEvents txtunit2 As TextBox
End Class
