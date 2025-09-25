<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.btnthongtinnhanvien = New System.Windows.Forms.Button()
        Me.btnphongban = New System.Windows.Forms.Button()
        Me.btncongviec = New System.Windows.Forms.Button()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 37.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(163, Byte))
        Me.Label1.Location = New System.Drawing.Point(223, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(554, 72)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Quản lý nhân viên"
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.QLNV.My.Resources.Resources.hinh_anh_van_phong_cong_ty_carbonleo_2
        Me.PictureBox1.Location = New System.Drawing.Point(23, 154)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(646, 386)
        Me.PictureBox1.TabIndex = 1
        Me.PictureBox1.TabStop = False
        '
        'btnthongtinnhanvien
        '
        Me.btnthongtinnhanvien.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(163, Byte))
        Me.btnthongtinnhanvien.Location = New System.Drawing.Point(697, 211)
        Me.btnthongtinnhanvien.Name = "btnthongtinnhanvien"
        Me.btnthongtinnhanvien.Size = New System.Drawing.Size(299, 61)
        Me.btnthongtinnhanvien.TabIndex = 2
        Me.btnthongtinnhanvien.Text = "Thông Tin Nhân Viên"
        Me.btnthongtinnhanvien.UseVisualStyleBackColor = True
        '
        'btnphongban
        '
        Me.btnphongban.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(163, Byte))
        Me.btnphongban.Location = New System.Drawing.Point(697, 306)
        Me.btnphongban.Name = "btnphongban"
        Me.btnphongban.Size = New System.Drawing.Size(299, 61)
        Me.btnphongban.TabIndex = 2
        Me.btnphongban.Text = "Phòng Ban"
        Me.btnphongban.UseVisualStyleBackColor = True
        '
        'btncongviec
        '
        Me.btncongviec.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(163, Byte))
        Me.btncongviec.Location = New System.Drawing.Point(697, 401)
        Me.btncongviec.Name = "btncongviec"
        Me.btncongviec.Size = New System.Drawing.Size(299, 61)
        Me.btncongviec.TabIndex = 2
        Me.btncongviec.Text = "Công Việc"
        Me.btncongviec.UseVisualStyleBackColor = True
        '
        'frm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 18.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1029, 556)
        Me.Controls.Add(Me.btncongviec)
        Me.Controls.Add(Me.btnphongban)
        Me.Controls.Add(Me.btnthongtinnhanvien)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.Label1)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(163, Byte))
        Me.Name = "frm"
        Me.Text = "QUAN LY NHAN VIEN"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents btnthongtinnhanvien As Button
    Friend WithEvents btnphongban As Button
    Friend WithEvents btncongviec As Button
End Class
