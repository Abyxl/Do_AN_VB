Imports System.Data
Imports System.Data.SqlClient
Imports Microsoft.Data.SqlClient

Public Class F_DangKy
    Private ReadOnly connString As String = "Data Source=KEV-PC\SQLEXPRESS;Initial Catalog=QuanLyBanHang;Integrated Security=True;Encrypt=True;TrustServerCertificate=True"

    Private Sub BtDangKy_Click(sender As Object, e As EventArgs) Handles BtDangky.Click
        ' Kiểm tra tên control: TxtTenDN, TxtMatKhau
        If String.IsNullOrWhiteSpace(TxtTenDN.Text) Then
            MessageBox.Show("Tên đăng nhập không được để trống!")
            TxtTenDN.Focus()
            Return
        End If
        If String.IsNullOrWhiteSpace(TxtMatKhau.Text) Then
            MessageBox.Show("Mật khẩu không được để trống!")
            TxtMatKhau.Focus()
            Return
        End If
        If TxtMatKhau.Text.Length < 6 Then
            MessageBox.Show("Mật khẩu phải có ít nhất 6 ký tự!")
            TxtMatKhau.Focus()
            Return
        End If

        Try
            Using cn As New SqlConnection(connString)
                cn.Open()
                ' Kiểm tra trùng tên
                Using cmdCheck As New SqlCommand("SELECT COUNT(*) FROM TaiKhoan WHERE TenDN = @TenDN", cn)
                    cmdCheck.Parameters.AddWithValue("@TenDN", TxtTenDN.Text.Trim())
                    Dim existsCount As Integer = Convert.ToInt32(cmdCheck.ExecuteScalar())
                    If existsCount > 0 Then
                        MessageBox.Show("Tên đăng nhập đã tồn tại, vui lòng chọn tên khác!")
                        TxtTenDN.Focus()
                        Return
                    End If
                End Using

                ' Chèn tài khoản mới
                Using cmdInsert As New SqlCommand("INSERT INTO TaiKhoan (TenDN, MatKhau) VALUES (@TenDN, @MatKhau)", cn)
                    cmdInsert.Parameters.AddWithValue("@TenDN", TxtTenDN.Text.Trim())
                    cmdInsert.Parameters.AddWithValue("@MatKhau", TxtMatKhau.Text)
                    Dim rows As Integer = cmdInsert.ExecuteNonQuery()
                    If rows > 0 Then
                        MessageBox.Show("Đăng ký thành công!")

                        ' Sau khi đăng ký thành công → mở form đăng nhập
                        Dim frmDN As New F_Dangnhap()
                        frmDN.Show()
                        Me.Hide() ' Ẩn form đăng ký, hoặc dùng Me.Close() nếu muốn đóng hẳn
                    Else
                        MessageBox.Show("Đăng ký không thành công. Thử lại.")
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi khi đăng ký: " & ex.Message)
        End Try
    End Sub

    Private Sub BtThoat_Click(sender As Object, e As EventArgs) Handles BtThoat.Click
        Me.Close()
    End Sub

    Private Sub F_DangKy_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class
