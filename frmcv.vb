Imports System.Data.SqlClient

Public Class frmcv

    ' ================= LOAD FORM =================
    Private Sub frmcv_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Cấu hình ListView
        lvcv.View = View.Details
        lvcv.FullRowSelect = True
        lvcv.Columns.Add("Mã CV", 80)
        lvcv.Columns.Add("Tên CV", 150)
        LoadCongViec()
    End Sub

    ' ================= HÀM LOAD DỮ LIỆU =================
    Private Sub LoadCongViec()
        lvcv.Items.Clear()
        Using conn As SqlConnection = GetConnection()
            conn.Open()
            Dim cmd As New SqlCommand("SELECT * FROM CongViec", conn)
            Dim reader As SqlDataReader = cmd.ExecuteReader()
            While reader.Read()
                Dim item As New ListViewItem(reader("MaCV").ToString())
                item.SubItems.Add(reader("TenCV").ToString())
                lvcv.Items.Add(item)
            End While
        End Using
    End Sub

    ' ================= NÚT THÊM =================
    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnthem.Click
        Using conn As SqlConnection = GetConnection()
            conn.Open()
            Dim sql As String = "INSERT INTO CongViec(MaCV, TenCV) 
                                 VALUES (@MaCV, @TenCV)"
            Dim cmd As New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@MaCV", txtmacv.Text)
            cmd.Parameters.AddWithValue("@TenCV", txttencv.Text)
            cmd.ExecuteNonQuery()
        End Using
        MessageBox.Show("Đã thêm công việc!")
        LoadCongViec()
    End Sub

    ' ================= NÚT SỬA =================
    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnsua.Click
        If lvcv.SelectedItems.Count = 0 Then
            MessageBox.Show("Vui lòng chọn công việc để sửa")
            Return
        End If
        Using conn As SqlConnection = GetConnection()
            conn.Open()
            Dim sql As String = "UPDATE CongViec SET TenCV=@TenCV WHERE MaCV=@MaCV"
            Dim cmd As New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@MaCV", txtmacv.Text)
            cmd.Parameters.AddWithValue("@TenCV", txttencv.Text)
            cmd.ExecuteNonQuery()
        End Using
        MessageBox.Show("Đã sửa thông tin công việc!")
        LoadCongViec()
    End Sub

    ' ================= NÚT XÓA =================
    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnxoa.Click
        If lvcv.SelectedItems.Count = 0 Then
            MessageBox.Show("Vui lòng chọn công việc để xóa")
            Return
        End If
        Dim maCV As String = lvcv.SelectedItems(0).Text
        Using conn As SqlConnection = GetConnection()
            conn.Open()
            Dim sql As String = "DELETE FROM CongViec WHERE MaCV=@MaCV"
            Dim cmd As New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@MaCV", maCV)
            cmd.ExecuteNonQuery()
        End Using
        MessageBox.Show("Đã xóa công việc!")
        LoadCongViec()
    End Sub

    ' ================= NÚT LƯU =================
    Private Sub btnLuu_Click(sender As Object, e As EventArgs) Handles btnluu.Click
        btnthem.PerformClick()
    End Sub

    ' ================= NÚT THOÁT =================
    Private Sub btnThoat_Click(sender As Object, e As EventArgs) Handles btnthoat.Click
        Me.Close()
    End Sub

End Class
