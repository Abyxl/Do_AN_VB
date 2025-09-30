Imports System.Data
Imports System.Data.SqlClient
Imports Microsoft.Data.SqlClient

Public Class F_DangNhap
    Private ReadOnly connString As String = "Data Source=Kev-PC\SQLEXPRESS;Initial Catalog=QuanLyBanHang;Integrated Security=True;Encrypt=False;Trust Server Certificate=True"

    Private Sub BtDangNhap_Click(sender As Object, e As EventArgs) Handles BtDangnhap.Click
        Dim ten = TxtTenDN.Text.Trim()
        Dim mk = TxtMatKhau.Text
        If ten = "" Then
            MessageBox.Show("Nhập tên đăng nhập.")
            TxtTenDN.Focus()
            Return
        End If
        If mk = "" Then
            MessageBox.Show("Nhập mật khẩu.")
            TxtMatKhau.Focus()
            Return
        End If

        Try
            Using cn As New SqlConnection(connString)
                cn.Open()
                Using cmd As New SqlCommand("SELECT COUNT(*) FROM TaiKhoan WHERE TenDN = @TenDN AND MatKhau = @MatKhau", cn)
                    cmd.Parameters.AddWithValue("@TenDN", ten)
                    cmd.Parameters.AddWithValue("@MatKhau", mk)
                    Dim c As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                    If c > 0 Then
                        ' đăng nhập thành công
                        Dim f As New F_Khachhang()
                        AddHandler f.FormClosed, Sub(s, ev) Me.Show() ' show lại form login khi đóng F_Khachhang
                        f.Show()
                        Me.Hide()
                    Else
                        MessageBox.Show("Tên đăng nhập hoặc mật khẩu sai.")
                        TxtMatKhau.Clear()
                        TxtMatKhau.Focus()
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi khi đăng nhập: " & ex.Message)
        End Try
    End Sub



    Private Sub BtDangky_Click(sender As Object, e As EventArgs) Handles BtDangky.Click
        F_DangKy.Show()

        Me.Hide()
    End Sub

    Private Sub F_Dangnhap_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class
