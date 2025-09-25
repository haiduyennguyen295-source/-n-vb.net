Imports System.Data.SqlClient

Public Class frmttnv

    ' Load form
    Private Sub frmttnv_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Cấu hình ListView
        lvttnv.View = View.Details
        lvttnv.FullRowSelect = True
        lvttnv.Columns.Add("Mã NV", 80)
        lvttnv.Columns.Add("Họ Tên", 150)
        lvttnv.Columns.Add("SĐT", 100)
        lvttnv.Columns.Add("Địa chỉ", 150)
        lvttnv.Columns.Add("Mã PB", 80)
        LoadNhanVien()
    End Sub

    ' Hàm load dữ liệu từ SQL vào ListView
    Private Sub LoadNhanVien()
        lvttnv.Items.Clear()
        Using conn As SqlConnection = GetConnection()
            conn.Open()
            Dim cmd As New SqlCommand("SELECT * FROM NhanVien", conn)
            Dim reader As SqlDataReader = cmd.ExecuteReader()
            While reader.Read()
                Dim item As New ListViewItem(reader("MaNV").ToString())
                item.SubItems.Add(reader("HoTen").ToString())
                item.SubItems.Add(reader("SDT").ToString())
                item.SubItems.Add(reader("DiaChi").ToString())
                item.SubItems.Add(reader("MaPB").ToString())
                lvttnv.Items.Add(item)
            End While
        End Using
    End Sub

    ' ================= NÚT THÊM =================
    Private Sub btnthem_Click(sender As Object, e As EventArgs) Handles btnthem.Click
        Using conn As SqlConnection = GetConnection()
            conn.Open()
            Dim sql As String = "INSERT INTO NhanVien(MaNV, HoTen, SDT, DiaChi) 
                                 VALUES (@MaNV, @HoTen, @SDT, @DiaChi)"
            Dim cmd As New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@MaNV", txtmanv.Text)
            cmd.Parameters.AddWithValue("@HoTen", txthotennv.Text)
            cmd.Parameters.AddWithValue("@SDT", txtsdt.Text)
            cmd.Parameters.AddWithValue("@DiaChi", txtdiachi.Text)
            cmd.ExecuteNonQuery()
        End Using
        MessageBox.Show("Đã thêm nhân viên!")
        LoadNhanVien()
    End Sub

    ' ================= NÚT SỬA =================
    Private Sub btnsua_Click(sender As Object, e As EventArgs) Handles btnsua.Click
        If lvttnv.SelectedItems.Count = 0 Then
            MessageBox.Show("Vui lòng chọn nhân viên để sửa")
            Return
        End If
        Using conn As SqlConnection = GetConnection()
            conn.Open()
            Dim sql As String = "UPDATE NhanVien SET HoTen=@HoTen, SDT=@SDT, DiaChi=@DiaChi WHERE MaNV=@MaNV"
            Dim cmd As New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@MaNV", txtmanv.Text)
            cmd.Parameters.AddWithValue("@HoTen", txthotennv.Text)
            cmd.Parameters.AddWithValue("@SDT", txtsdt.Text)
            cmd.Parameters.AddWithValue("@DiaChi", txtdiachi.Text)
            cmd.ExecuteNonQuery()
        End Using
        MessageBox.Show("Đã sửa thông tin nhân viên!")
        LoadNhanVien()
    End Sub

    ' ================= NÚT XÓA =================
    Private Sub btnxoa_Click(sender As Object, e As EventArgs) Handles btnxoa.Click
        If lvttnv.SelectedItems.Count = 0 Then
            MessageBox.Show("Vui lòng chọn nhân viên để xóa")
            Return
        End If
        Dim manv As String = lvttnv.SelectedItems(0).Text
        Using conn As SqlConnection = GetConnection()
            conn.Open()
            Dim sql As String = "DELETE FROM NhanVien WHERE MaNV=@MaNV"
            Dim cmd As New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@MaNV", manv)
            cmd.ExecuteNonQuery()
        End Using
        MessageBox.Show("Đã xóa nhân viên!")
        LoadNhanVien()
    End Sub

    ' ================= NÚT LƯU (giống thêm mới) =================
    Private Sub btnluu_Click(sender As Object, e As EventArgs) Handles btnluu.Click
        btnthem.PerformClick()
    End Sub

    ' ================= NÚT THOÁT =================
    Private Sub btnthoat_Click(sender As Object, e As EventArgs) Handles btnthoat.Click
        Me.Close()
    End Sub

End Class
