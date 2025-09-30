<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class F_Khachhang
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
        Data_DS = New DataGridView()
        BtnFirst = New Button()
        BtnPrev = New Button()
        BtnNext = New Button()
        BtnLast = New Button()
        BtnSua = New Button()
        BtnThem = New Button()
        BtnXoa = New Button()
        BtnTim = New Button()
        BtnLuu = New Button()
        BtnThoat = New Button()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        TxtMaKh = New TextBox()
        TxtTenKH = New TextBox()
        TxtDC = New TextBox()
        TxtDT = New TextBox()
        CType(Data_DS, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Data_DS
        ' 
        Data_DS.BackgroundColor = Color.White
        Data_DS.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Data_DS.Location = New Point(48, 16)
        Data_DS.Name = "Data_DS"
        Data_DS.Size = New Size(689, 291)
        Data_DS.TabIndex = 0
        ' 
        ' BtnFirst
        ' 
        BtnFirst.Location = New Point(144, 333)
        BtnFirst.Name = "BtnFirst"
        BtnFirst.Size = New Size(75, 23)
        BtnFirst.TabIndex = 1
        BtnFirst.Text = "<<"
        BtnFirst.UseVisualStyleBackColor = True
        ' 
        ' BtnPrev
        ' 
        BtnPrev.Location = New Point(238, 333)
        BtnPrev.Name = "BtnPrev"
        BtnPrev.Size = New Size(75, 23)
        BtnPrev.TabIndex = 2
        BtnPrev.Text = "<"
        BtnPrev.UseVisualStyleBackColor = True
        ' 
        ' BtnNext
        ' 
        BtnNext.Location = New Point(450, 333)
        BtnNext.Name = "BtnNext"
        BtnNext.Size = New Size(75, 23)
        BtnNext.TabIndex = 4
        BtnNext.Text = ">"
        BtnNext.UseVisualStyleBackColor = True
        ' 
        ' BtnLast
        ' 
        BtnLast.Location = New Point(531, 333)
        BtnLast.Name = "BtnLast"
        BtnLast.Size = New Size(75, 23)
        BtnLast.TabIndex = 5
        BtnLast.Text = ">>"
        BtnLast.UseVisualStyleBackColor = True
        ' 
        ' BtnSua
        ' 
        BtnSua.Location = New Point(144, 376)
        BtnSua.Name = "BtnSua"
        BtnSua.Size = New Size(75, 23)
        BtnSua.TabIndex = 6
        BtnSua.Text = "Sửa"
        BtnSua.UseVisualStyleBackColor = True
        ' 
        ' BtnThem
        ' 
        BtnThem.Location = New Point(48, 376)
        BtnThem.Name = "BtnThem"
        BtnThem.Size = New Size(75, 23)
        BtnThem.TabIndex = 7
        BtnThem.Text = "Thêm"
        BtnThem.UseVisualStyleBackColor = True
        ' 
        ' BtnXoa
        ' 
        BtnXoa.Location = New Point(238, 376)
        BtnXoa.Name = "BtnXoa"
        BtnXoa.Size = New Size(75, 23)
        BtnXoa.TabIndex = 8
        BtnXoa.Text = "Xóa"
        BtnXoa.UseVisualStyleBackColor = True
        ' 
        ' BtnTim
        ' 
        BtnTim.Location = New Point(450, 376)
        BtnTim.Name = "BtnTim"
        BtnTim.Size = New Size(75, 23)
        BtnTim.TabIndex = 9
        BtnTim.Text = "Tìm kiếm"
        BtnTim.UseVisualStyleBackColor = True
        ' 
        ' BtnLuu
        ' 
        BtnLuu.Location = New Point(531, 376)
        BtnLuu.Name = "BtnLuu"
        BtnLuu.Size = New Size(75, 23)
        BtnLuu.TabIndex = 10
        BtnLuu.Text = "Lưu"
        BtnLuu.UseVisualStyleBackColor = True
        ' 
        ' BtnThoat
        ' 
        BtnThoat.Location = New Point(612, 376)
        BtnThoat.Name = "BtnThoat"
        BtnThoat.Size = New Size(75, 23)
        BtnThoat.TabIndex = 11
        BtnThoat.Text = "Thoát"
        BtnThoat.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(48, 423)
        Label1.Name = "Label1"
        Label1.Size = New Size(92, 15)
        Label1.TabIndex = 12
        Label1.Text = "Mã khách hàng:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(48, 462)
        Label2.Name = "Label2"
        Label2.Size = New Size(46, 15)
        Label2.TabIndex = 13
        Label2.Text = "Họ tên:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(450, 415)
        Label3.Name = "Label3"
        Label3.Size = New Size(46, 15)
        Label3.TabIndex = 14
        Label3.Text = "Địa chỉ:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(450, 457)
        Label4.Name = "Label4"
        Label4.Size = New Size(64, 15)
        Label4.TabIndex = 15
        Label4.Text = "Điện thoại:"
        ' 
        ' TxtMaKh
        ' 
        TxtMaKh.Location = New Point(179, 420)
        TxtMaKh.Name = "TxtMaKh"
        TxtMaKh.Size = New Size(134, 23)
        TxtMaKh.TabIndex = 16
        ' 
        ' TxtTenKH
        ' 
        TxtTenKH.Location = New Point(179, 457)
        TxtTenKH.Name = "TxtTenKH"
        TxtTenKH.Size = New Size(134, 23)
        TxtTenKH.TabIndex = 17
        ' 
        ' TxtDC
        ' 
        TxtDC.Location = New Point(531, 412)
        TxtDC.Name = "TxtDC"
        TxtDC.Size = New Size(154, 23)
        TxtDC.TabIndex = 18
        ' 
        ' TxtDT
        ' 
        TxtDT.Location = New Point(533, 454)
        TxtDT.Name = "TxtDT"
        TxtDT.Size = New Size(154, 23)
        TxtDT.TabIndex = 19
        ' 
        ' F_Khachhang
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 489)
        Controls.Add(TxtDT)
        Controls.Add(TxtDC)
        Controls.Add(TxtTenKH)
        Controls.Add(TxtMaKh)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(BtnThoat)
        Controls.Add(BtnLuu)
        Controls.Add(BtnTim)
        Controls.Add(BtnXoa)
        Controls.Add(BtnThem)
        Controls.Add(BtnSua)
        Controls.Add(BtnLast)
        Controls.Add(BtnNext)
        Controls.Add(BtnPrev)
        Controls.Add(BtnFirst)
        Controls.Add(Data_DS)
        Name = "F_Khachhang"
        Text = "F_Khachhang"
        CType(Data_DS, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Data_DS As DataGridView
    Friend WithEvents BtnFirst As Button
    Friend WithEvents BtnPrev As Button
    Friend WithEvents BtnNext As Button
    Friend WithEvents BtnLast As Button
    Friend WithEvents BtnSua As Button
    Friend WithEvents BtnThem As Button
    Friend WithEvents BtnXoa As Button
    Friend WithEvents BtnTim As Button
    Friend WithEvents BtnLuu As Button
    Friend WithEvents BtnThoat As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents TxtMaKh As TextBox
    Friend WithEvents TxtTenKH As TextBox
    Friend WithEvents TxtDC As TextBox
    Friend WithEvents TxtDT As TextBox
End Class
