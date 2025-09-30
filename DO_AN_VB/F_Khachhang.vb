Imports System.Data
Imports System.Data.SqlClient
Imports Microsoft.Data.SqlClient

Partial Public Class F_Khachhang
    Inherits Form

    Private ReadOnly connString As String = "Data Source=KEV-PC\SQLEXPRESS;Initial Catalog=QuanLyBanHang;Integrated Security=True;Encrypt=True;TrustServerCertificate=True"
    Private dt As DataTable
    Private bs As BindingSource

    Private Sub F_Khachhang_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
        SetEditingMode(False)
    End Sub

    Private Sub LoadData()
        Try
            Using cn As New SqlConnection(connString)
                Using da As New SqlDataAdapter("SELECT MaKH, TenKH, DiaChi, SoDienThoai FROM dbo.tblKhachHang", cn)
                    dt = New DataTable()
                    da.Fill(dt)

                    bs = New BindingSource()
                    bs.DataSource = dt
                    Data_DS.DataSource = bs

                    ' Bind TextBox với đúng tên cột trong DB
                    TxtMaKh.DataBindings.Clear()
                    TxtTenKH.DataBindings.Clear()
                    TxtDC.DataBindings.Clear()
                    TxtDT.DataBindings.Clear()

                    TxtMaKh.DataBindings.Add("Text", bs, "MaKH", True, DataSourceUpdateMode.OnPropertyChanged)
                    TxtTenKH.DataBindings.Add("Text", bs, "TenKH", True, DataSourceUpdateMode.OnPropertyChanged)
                    TxtDC.DataBindings.Add("Text", bs, "DiaChi", True, DataSourceUpdateMode.OnPropertyChanged)
                    TxtDT.DataBindings.Add("Text", bs, "SoDienThoai", True, DataSourceUpdateMode.OnPropertyChanged)
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi khi load dữ liệu: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SetEditingMode(isEditing As Boolean)
        TxtMaKh.ReadOnly = Not isEditing
        TxtTenKH.ReadOnly = Not isEditing
        TxtDC.ReadOnly = Not isEditing
        TxtDT.ReadOnly = Not isEditing

        BtnLuu.Enabled = isEditing
        BtnThem.Enabled = Not isEditing
        BtnSua.Enabled = Not isEditing
        BtnXoa.Enabled = Not isEditing
        BtnTim.Enabled = Not isEditing
        BtnFirst.Enabled = Not isEditing
        BtnPrev.Enabled = Not isEditing
        BtnNext.Enabled = Not isEditing
        BtnLast.Enabled = Not isEditing
        Data_DS.Enabled = Not isEditing
    End Sub

    Private Sub BtnThem_Click(sender As Object, e As EventArgs) Handles BtnThem.Click
        bs.AddNew()
        TxtMaKh.Text = ""
        TxtTenKH.Text = ""
        TxtDC.Text = ""
        TxtDT.Text = ""
        SetEditingMode(True)
        TxtMaKh.Focus()
    End Sub

    Private Sub BtnSua_Click(sender As Object, e As EventArgs) Handles BtnSua.Click
        If bs.Current Is Nothing Then
            MessageBox.Show("Không có bản ghi để sửa.")
            Return
        End If
        SetEditingMode(True)
        TxtMaKh.ReadOnly = True
    End Sub

    Private Sub BtnLuu_Click(sender As Object, e As EventArgs) Handles BtnLuu.Click
        Dim makh = TxtMaKh.Text.Trim()
        Dim ten = TxtTenKH.Text.Trim()
        Dim dc = TxtDC.Text.Trim()
        Dim dtel = TxtDT.Text.Trim()

        If makh = "" Then
            MessageBox.Show("Mã khách hàng không được để trống.")
            TxtMaKh.Focus()
            Return
        End If
        If ten = "" Then
            MessageBox.Show("Họ tên không được để trống.")
            TxtTenKH.Focus()
            Return
        End If

        Try
            Using cn As New SqlConnection(connString)
                cn.Open()
                ' Kiểm tra tồn tại
                Using cmdCheck As New SqlCommand("SELECT COUNT(*) FROM dbo.tblKhachHang WHERE MaKH = @MaKH", cn)
                    cmdCheck.Parameters.AddWithValue("@MaKH", makh)
                    Dim existsCount As Integer = Convert.ToInt32(cmdCheck.ExecuteScalar())

                    If existsCount > 0 Then
                        ' update
                        Using cmdUpd As New SqlCommand("UPDATE dbo.tblKhachHang SET TenKH=@TenKH, DiaChi=@DiaChi, SoDienThoai=@SoDienThoai WHERE MaKH=@MaKH", cn)
                            cmdUpd.Parameters.AddWithValue("@TenKH", ten)
                            cmdUpd.Parameters.AddWithValue("@DiaChi", dc)
                            cmdUpd.Parameters.AddWithValue("@SoDienThoai", dtel)
                            cmdUpd.Parameters.AddWithValue("@MaKH", makh)
                            cmdUpd.ExecuteNonQuery()
                        End Using
                    Else
                        ' insert
                        Using cmdIns As New SqlCommand("INSERT INTO dbo.tblKhachHang (MaKH, TenKH, DiaChi, SoDienThoai) VALUES (@MaKH, @TenKH, @DiaChi, @SoDienThoai)", cn)
                            cmdIns.Parameters.AddWithValue("@MaKH", makh)
                            cmdIns.Parameters.AddWithValue("@TenKH", ten)
                            cmdIns.Parameters.AddWithValue("@DiaChi", dc)
                            cmdIns.Parameters.AddWithValue("@SoDienThoai", dtel)
                            cmdIns.ExecuteNonQuery()
                        End Using
                    End If
                End Using
            End Using

            MessageBox.Show("Lưu thành công.")
            LoadData()
            SetEditingMode(False)
        Catch ex As Exception
            MessageBox.Show("Lỗi khi lưu: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnXoa_Click(sender As Object, e As EventArgs) Handles BtnXoa.Click
        If bs.Current Is Nothing Then
            MessageBox.Show("Không có bản ghi để xóa.")
            Return
        End If
        Dim drv As DataRowView = TryCast(bs.Current, DataRowView)
        If drv Is Nothing Then Return
        If MessageBox.Show("Xóa MaKH = " & drv("MaKH").ToString() & " ?", "Xác nhận", MessageBoxButtons.YesNo) = DialogResult.Yes Then
            Try
                Using cn As New SqlConnection(connString)
                    cn.Open()
                    Using cmd As New SqlCommand("DELETE FROM dbo.tblKhachHang WHERE MaKH=@MaKH", cn)
                        cmd.Parameters.AddWithValue("@MaKH", drv("MaKH").ToString())
                        cmd.ExecuteNonQuery()
                    End Using
                End Using
                MessageBox.Show("Xóa thành công.")
                LoadData()
            Catch ex As Exception
                MessageBox.Show("Lỗi khi xóa: " & ex.Message)
            End Try
        End If
    End Sub

    Private Sub BtnTim_Click(sender As Object, e As EventArgs) Handles BtnTim.Click
        Dim ma As String = InputBox("Nhập MaKH:")
        If String.IsNullOrWhiteSpace(ma) Then Return
        Dim idx = bs.Find("MaKH", ma)
        If idx >= 0 Then bs.Position = idx Else MessageBox.Show("Không tìm thấy.")
    End Sub

    Private Sub BtnFirst_Click(sender As Object, e As EventArgs) Handles BtnFirst.Click
        If bs IsNot Nothing Then bs.MoveFirst()
    End Sub
    Private Sub BtnPrev_Click(sender As Object, e As EventArgs) Handles BtnPrev.Click
        If bs IsNot Nothing Then bs.MovePrevious()
    End Sub
    Private Sub BtnNext_Click(sender As Object, e As EventArgs) Handles BtnNext.Click
        If bs IsNot Nothing Then bs.MoveNext()
    End Sub
    Private Sub BtnLast_Click(sender As Object, e As EventArgs) Handles BtnLast.Click
        If bs IsNot Nothing Then bs.MoveLast()
    End Sub

    Private Sub BtnThoat_Click(sender As Object, e As EventArgs) Handles BtnThoat.Click
        Me.Close()
    End Sub
End Class
