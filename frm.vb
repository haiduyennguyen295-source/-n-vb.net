Imports QLNV.frm
Imports System.Data.SqlClient

Module Database
    Public connectionString As String = "Data Source=LAPTOP-JCJEPRQ1\NGUYENDUYEN2006;Initial Catalog=QLNVien;Integrated Security=True"

    Public Function GetConnection() As SqlConnection
        Return New SqlConnection(connectionString)
    End Function
End Module

Public Class frm
    Private Sub btnthongtinnhanvien_Click(sender As Object, e As EventArgs) Handles btnthongtinnhanvien.Click
        Dim f As New frmttnv
        f.Show()
    End Sub

    Private Sub btnPhongBan_Click(sender As Object, e As EventArgs) Handles btnphongban.Click
        Dim f As New frmpb
        f.Show()
    End Sub

    Private Sub btnCongViec_Click(sender As Object, e As EventArgs) Handles btncongviec.Click
        Dim f As New frmcv
        f.Show()
    End Sub

    Private Sub frm_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class
