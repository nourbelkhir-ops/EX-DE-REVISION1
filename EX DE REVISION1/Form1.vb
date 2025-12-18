Public Class Form1
    Private Sub btnAjouter_Click(sender As Object, e As EventArgs) Handles btnAjouter.Click
        Dim p As Patient
        Dim nom As String
        Dim prenom As String
        Dim age As Integer
        If String.IsNullOrWhiteSpace(txtNom.Text) Then
            ErrorProvider1.SetError(txtNom, "Nom invalide")
            Return
        End If
        If String.IsNullOrWhiteSpace(txtPrenom.Text) Then
            ErrorProvider1.SetError(txtPrenom, "Nom invalide")
            Return
        End If
        age = CInt(txtAge.Text)
        p.nom = txtNom.Text
        p.prenom = txtPrenom.Text
        p.age = txtAge.Text
        AjouterPatient(p)
        init()
        MAJ_DGV()
    End Sub
    Private Sub init()
        txtAge.ResetText()
        txtNom.Clear()
        txtPrenom.Clear()
    End Sub
    Private Sub MAJ_DGV()
        dgvlistepatients.Rows.Clear()
        For Each p As Patient In listePatients
            dgvlistepatients.Rows.Add(p.code, p.nom, p.prenom, p.age)
        Next
    End Sub

    Private Sub txtNom_Keypress(sender As Object, e As KeyPressEventArgs) Handles txtNom.KeyPress
        If Not Char.IsLetter(e.KeyChar) AndAlso e.KeyChar <> " " Then
            e.Handled = True
        End If
    End Sub
End Class
