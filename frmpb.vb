Imports System.Data.SqlClient

Public Class frmpb

    ' ================= LOAD FORM =================
    Private Sub frmpb_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Cấu hình ListView
        lvpb.View = View.Details
        lvpb.FullRowSelect = True
        lvpb.Columns.Add("Mã PB", 80)
        lvpb.Columns.Add("Tên PB", 150)
        lvpb.Columns.Add("SĐT", 100)
        lvpb.Columns.Add("Địa chỉ", 150)
        LoadPhongBan()
    End Sub

    ' ================= HÀM LOAD DỮ LIỆU =================
    Private Sub LoadPhongBan()
        lvpb.Items.Clear()
        Using conn As SqlConnection = GetConnection()
            conn.Open()
            Dim cmd As New SqlCommand("SELECT * FROM PhongBan", conn)
            Dim reader As SqlDataReader = cmd.ExecuteReader()
            While reader.Read()
                Dim item As New ListViewItem(reader("MaPB").ToString())
                item.SubItems.Add(reader("TenPB").ToString())
                item.SubItems.Add(reader("SDT").ToString())
                item.SubItems.Add(reader("DiaChi").ToString())
                lvpb.Items.Add(item)
            End While
        End Using
    End Sub

    ' ================= NÚT THÊM =================
    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnthem.Click
        Using conn As SqlConnection = GetConnection()
            conn.Open()
            Dim sql As String = "INSERT INTO PhongBan(MaPB, TenPB, SDT, DiaChi) 
                                 VALUES (@MaPB, @TenPB, @SDT, @DiaChi)"
            Dim cmd As New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@MaPB", txtmapb.Text)
            cmd.Parameters.AddWithValue("@TenPB", txttenpb.Text)
            cmd.Parameters.AddWithValue("@SDT", txtsdt.Text)
            cmd.Parameters.AddWithValue("@DiaChi", txtdiachi.Text)
            cmd.ExecuteNonQuery()
        End Using
        MessageBox.Show("Đã thêm phòng ban!")
        LoadPhongBan()
    End Sub

    ' ================= NÚT SỬA =================
    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnsua.Click
        If lvpb.SelectedItems.Count = 0 Then
            MessageBox.Show("Vui lòng chọn phòng ban để sửa")
            Return
        End If
        Using conn As SqlConnection = GetConnection()
            conn.Open()
            Dim sql As String = "UPDATE PhongBan SET TenPB=@TenPB, SDT=@SDT, DiaChi=@DiaChi WHERE MaPB=@MaPB"
            Dim cmd As New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@MaPB", txtmapb.Text)
            cmd.Parameters.AddWithValue("@TenPB", txttenpb.Text)
            cmd.Parameters.AddWithValue("@SDT", txtsdt.Text)
            cmd.Parameters.AddWithValue("@DiaChi", txtdiachi.Text)
            cmd.ExecuteNonQuery()
        End Using
        MessageBox.Show("Đã sửa thông tin phòng ban!")
        LoadPhongBan()
    End Sub

    ' ================= NÚT XÓA =================
    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnxoa.Click
        If lvpb.SelectedItems.Count = 0 Then
            MessageBox.Show("Vui lòng chọn phòng ban để xóa")
            Return
        End If
        Dim maPB As String = lvpb.SelectedItems(0).Text
        Using conn As SqlConnection = GetConnection()
            conn.Open()
            Dim sql As String = "DELETE FROM PhongBan WHERE MaPB=@MaPB"
            Dim cmd As New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@MaPB", maPB)
            cmd.ExecuteNonQuery()
        End Using
        MessageBox.Show("Đã xóa phòng ban!")
        LoadPhongBan()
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
