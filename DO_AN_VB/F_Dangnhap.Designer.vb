<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class F_Dangnhap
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
        BtDangnhap = New Button()
        BtDangky = New Button()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(109, 82)
        Label1.Name = "Label1"
        Label1.Size = New Size(89, 15)
        Label1.TabIndex = 0
        Label1.Text = "Tên đăng nhập:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(109, 150)
        Label2.Name = "Label2"
        Label2.Size = New Size(60, 15)
        Label2.TabIndex = 1
        Label2.Text = "Mật khẩu:"
        ' 
        ' TxtTenDN
        ' 
        TxtTenDN.Location = New Point(238, 79)
        TxtTenDN.Name = "TxtTenDN"
        TxtTenDN.Size = New Size(196, 23)
        TxtTenDN.TabIndex = 2
        ' 
        ' TxtMatKhau
        ' 
        TxtMatKhau.Location = New Point(238, 147)
        TxtMatKhau.Name = "TxtMatKhau"
        TxtMatKhau.Size = New Size(196, 23)
        TxtMatKhau.TabIndex = 3
        ' 
        ' BtDangnhap
        ' 
        BtDangnhap.Location = New Point(238, 205)
        BtDangnhap.Name = "BtDangnhap"
        BtDangnhap.Size = New Size(75, 23)
        BtDangnhap.TabIndex = 4
        BtDangnhap.Text = "Dang nhap"
        BtDangnhap.UseVisualStyleBackColor = True
        ' 
        ' BtDangky
        ' 
        BtDangky.Location = New Point(359, 205)
        BtDangky.Name = "BtDangky"
        BtDangky.Size = New Size(75, 23)
        BtDangky.TabIndex = 5
        BtDangky.Text = "Dang ky"
        BtDangky.UseVisualStyleBackColor = True
        ' 
        ' F_Dangnhap
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(579, 316)
        Controls.Add(BtDangky)
        Controls.Add(BtDangnhap)
        Controls.Add(TxtMatKhau)
        Controls.Add(TxtTenDN)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "F_Dangnhap"
        Text = "Dang nhap he thong"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents TxtTenDN As TextBox
    Friend WithEvents TxtMatKhau As TextBox
    Friend WithEvents BtDangnhap As Button
    Friend WithEvents BtDangky As Button
End Class
