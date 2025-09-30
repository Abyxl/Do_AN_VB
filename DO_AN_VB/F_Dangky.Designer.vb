<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class F_Dangky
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
        Label1 = New Label()
        Label2 = New Label()
        TxtTenDN = New TextBox()
        TxtMatKhau = New TextBox()
        BtDangky = New Button()
        BtThoat = New Button()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(87, 79)
        Label1.Name = "Label1"
        Label1.Size = New Size(89, 15)
        Label1.TabIndex = 1
        Label1.Text = "Tên đăng nhập:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(87, 165)
        Label2.Name = "Label2"
        Label2.Size = New Size(60, 15)
        Label2.TabIndex = 2
        Label2.Text = "Mật khẩu:"
        ' 
        ' TxtTenDN
        ' 
        TxtTenDN.Location = New Point(214, 79)
        TxtTenDN.Name = "TxtTenDN"
        TxtTenDN.Size = New Size(196, 23)
        TxtTenDN.TabIndex = 3
        ' 
        ' TxtMatKhau
        ' 
        TxtMatKhau.Location = New Point(214, 165)
        TxtMatKhau.Name = "TxtMatKhau"
        TxtMatKhau.Size = New Size(196, 23)
        TxtMatKhau.TabIndex = 4
        ' 
        ' BtDangky
        ' 
        BtDangky.Location = New Point(214, 238)
        BtDangky.Name = "BtDangky"
        BtDangky.Size = New Size(75, 23)
        BtDangky.TabIndex = 6
        BtDangky.Text = "Dang ky"
        BtDangky.UseVisualStyleBackColor = True
        ' 
        ' BtThoat
        ' 
        BtThoat.Location = New Point(335, 238)
        BtThoat.Name = "BtThoat"
        BtThoat.Size = New Size(75, 23)
        BtThoat.TabIndex = 7
        BtThoat.Text = "Thoat"
        BtThoat.UseVisualStyleBackColor = True
        ' 
        ' F_DangKy
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(513, 335)
        Controls.Add(BtThoat)
        Controls.Add(BtDangky)
        Controls.Add(TxtMatKhau)
        Controls.Add(TxtTenDN)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "F_DangKy"
        Text = "F_Dangky"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents TxtTenDN As TextBox
    Friend WithEvents TxtMatKhau As TextBox
    Friend WithEvents BtDangky As Button
    Friend WithEvents BtThoat As Button
End Class
