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
        components = New ComponentModel.Container()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        txtNom = New TextBox()
        txtPrenom = New TextBox()
        txtAge = New NumericUpDown()
        btnAnnuler = New Button()
        btnAjouter = New Button()
        ErrorProvider1 = New ErrorProvider(components)
        dgvlistepatients = New DataGridView()
        Column1 = New DataGridViewTextBoxColumn()
        Column2 = New DataGridViewTextBoxColumn()
        Column3 = New DataGridViewTextBoxColumn()
        Column4 = New DataGridViewTextBoxColumn()
        CType(txtAge, ComponentModel.ISupportInitialize).BeginInit()
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvlistepatients, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 12F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(23, 28)
        Label1.Name = "Label1"
        Label1.Size = New Size(58, 28)
        Label1.TabIndex = 0
        Label1.Text = "Nom"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 12F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(23, 194)
        Label2.Name = "Label2"
        Label2.Size = New Size(85, 28)
        Label2.TabIndex = 1
        Label2.Text = "Prenom"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 12F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(23, 352)
        Label3.Name = "Label3"
        Label3.Size = New Size(48, 28)
        Label3.TabIndex = 2
        Label3.Text = "Age"
        ' 
        ' txtNom
        ' 
        txtNom.Location = New Point(144, 32)
        txtNom.Name = "txtNom"
        txtNom.Size = New Size(129, 27)
        txtNom.TabIndex = 3
        ' 
        ' txtPrenom
        ' 
        txtPrenom.Location = New Point(144, 194)
        txtPrenom.Name = "txtPrenom"
        txtPrenom.Size = New Size(129, 27)
        txtPrenom.TabIndex = 4
        ' 
        ' txtAge
        ' 
        txtAge.Location = New Point(145, 352)
        txtAge.Name = "txtAge"
        txtAge.Size = New Size(128, 27)
        txtAge.TabIndex = 5
        ' 
        ' btnAnnuler
        ' 
        btnAnnuler.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnAnnuler.Location = New Point(701, 362)
        btnAnnuler.Name = "btnAnnuler"
        btnAnnuler.Size = New Size(102, 44)
        btnAnnuler.TabIndex = 6
        btnAnnuler.Text = "Annuler"
        btnAnnuler.UseVisualStyleBackColor = True
        ' 
        ' btnAjouter
        ' 
        btnAjouter.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnAjouter.Location = New Point(458, 362)
        btnAjouter.Name = "btnAjouter"
        btnAjouter.Size = New Size(118, 48)
        btnAjouter.TabIndex = 7
        btnAjouter.Text = "Ajouter"
        btnAjouter.UseVisualStyleBackColor = True
        ' 
        ' ErrorProvider1
        ' 
        ErrorProvider1.ContainerControl = Me
        ' 
        ' dgvlistepatients
        ' 
        dgvlistepatients.AllowUserToOrderColumns = True
        dgvlistepatients.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvlistepatients.Columns.AddRange(New DataGridViewColumn() {Column1, Column2, Column3, Column4})
        dgvlistepatients.GridColor = Color.Moccasin
        dgvlistepatients.Location = New Point(424, 26)
        dgvlistepatients.Name = "dgvlistepatients"
        dgvlistepatients.RowHeadersWidth = 51
        dgvlistepatients.Size = New Size(505, 280)
        dgvlistepatients.TabIndex = 8
        ' 
        ' Column1
        ' 
        Column1.HeaderText = "Code"
        Column1.MinimumWidth = 6
        Column1.Name = "Column1"
        Column1.Width = 125
        ' 
        ' Column2
        ' 
        Column2.HeaderText = "Nom"
        Column2.MinimumWidth = 6
        Column2.Name = "Column2"
        Column2.Width = 125
        ' 
        ' Column3
        ' 
        Column3.HeaderText = "Prenom"
        Column3.MinimumWidth = 6
        Column3.Name = "Column3"
        Column3.Width = 125
        ' 
        ' Column4
        ' 
        Column4.HeaderText = "Age"
        Column4.MinimumWidth = 6
        Column4.Name = "Column4"
        Column4.Width = 125
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Orange
        ClientSize = New Size(979, 450)
        Controls.Add(dgvlistepatients)
        Controls.Add(btnAjouter)
        Controls.Add(btnAnnuler)
        Controls.Add(txtAge)
        Controls.Add(txtPrenom)
        Controls.Add(txtNom)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "Form1"
        Text = "Form1"
        CType(txtAge, ComponentModel.ISupportInitialize).EndInit()
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).EndInit()
        CType(dgvlistepatients, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtNom As TextBox
    Friend WithEvents txtPrenom As TextBox
    Friend WithEvents txtAge As NumericUpDown
    Friend WithEvents btnAnnuler As Button
    Friend WithEvents btnAjouter As Button
    Friend WithEvents ErrorProvider1 As ErrorProvider
    Friend WithEvents dgvlistepatients As DataGridView
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn

End Class
