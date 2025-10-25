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
        Button2 = New Button()
        Label1 = New Label()
        lblTotal = New Label()
        chkBurger = New CheckBox()
        chkFrites = New CheckBox()
        chkBoisson = New CheckBox()
        chkDessert = New CheckBox()
        SuspendLayout()
        ' 
        ' Button1
        ' 
        Button1.Font = New Font("Sitka Subheading", 18F, FontStyle.Bold)
        Button1.ForeColor = Color.FromArgb(CByte(192), CByte(64), CByte(0))
        Button1.Location = New Point(541, 117)
        Button1.Name = "Button1"
        Button1.Size = New Size(123, 53)
        Button1.TabIndex = 0
        Button1.Text = "Calculer"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Button2
        ' 
        Button2.Font = New Font("Sitka Subheading", 18F, FontStyle.Bold)
        Button2.ForeColor = Color.FromArgb(CByte(192), CByte(64), CByte(0))
        Button2.Location = New Point(541, 231)
        Button2.Name = "Button2"
        Button2.Size = New Size(123, 53)
        Button2.TabIndex = 1
        Button2.Text = "Effacer"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Sitka Subheading", 27.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.CornflowerBlue
        Label1.Location = New Point(62, 26)
        Label1.Name = "Label1"
        Label1.Size = New Size(704, 53)
        Label1.TabIndex = 2
        Label1.Text = "Choisissez les éléments de votre menu :"
        ' 
        ' lblTotal
        ' 
        lblTotal.AutoSize = True
        lblTotal.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTotal.Location = New Point(332, 192)
        lblTotal.Name = "lblTotal"
        lblTotal.Size = New Size(0, 25)
        lblTotal.TabIndex = 4
        ' 
        ' chkBurger
        ' 
        chkBurger.AutoSize = True
        chkBurger.Font = New Font("Sitka Small", 14.25F, FontStyle.Bold)
        chkBurger.Location = New Point(111, 117)
        chkBurger.Name = "chkBurger"
        chkBurger.Size = New Size(107, 32)
        chkBurger.TabIndex = 5
        chkBurger.Text = "Burger "
        chkBurger.UseVisualStyleBackColor = True
        ' 
        ' chkFrites
        ' 
        chkFrites.AutoSize = True
        chkFrites.Font = New Font("Sitka Small", 14.25F, FontStyle.Bold)
        chkFrites.Location = New Point(109, 168)
        chkFrites.Name = "chkFrites"
        chkFrites.Size = New Size(91, 32)
        chkFrites.TabIndex = 6
        chkFrites.Text = "Frites"
        chkFrites.UseVisualStyleBackColor = True
        ' 
        ' chkBoisson
        ' 
        chkBoisson.AutoSize = True
        chkBoisson.Font = New Font("Sitka Small", 14.25F, FontStyle.Bold)
        chkBoisson.Location = New Point(109, 220)
        chkBoisson.Name = "chkBoisson"
        chkBoisson.Size = New Size(109, 32)
        chkBoisson.TabIndex = 7
        chkBoisson.Text = "Boisson"
        chkBoisson.UseVisualStyleBackColor = True
        ' 
        ' chkDessert
        ' 
        chkDessert.AutoSize = True
        chkDessert.Font = New Font("Sitka Small", 14.25F, FontStyle.Bold)
        chkDessert.Location = New Point(108, 272)
        chkDessert.Name = "chkDessert"
        chkDessert.Size = New Size(107, 32)
        chkDessert.TabIndex = 8
        chkDessert.Text = "Dessert"
        chkDessert.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(chkDessert)
        Controls.Add(chkBoisson)
        Controls.Add(chkFrites)
        Controls.Add(chkBurger)
        Controls.Add(lblTotal)
        Controls.Add(Label1)
        Controls.Add(Button2)
        Controls.Add(Button1)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents lblTotal As Label
    Friend WithEvents chkBurger As CheckBox
    Friend WithEvents chkFrites As CheckBox
    Friend WithEvents chkBoisson As CheckBox
    Friend WithEvents chkDessert As CheckBox

End Class
