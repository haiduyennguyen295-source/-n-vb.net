<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmcv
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
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.lvcv = New System.Windows.Forms.ListView()
        Me.txtmacv = New System.Windows.Forms.TextBox()
        Me.txttencv = New System.Windows.Forms.TextBox()
        Me.btnthem = New System.Windows.Forms.Button()
        Me.btnsua = New System.Windows.Forms.Button()
        Me.btnxoa = New System.Windows.Forms.Button()
        Me.btnluu = New System.Windows.Forms.Button()
        Me.btnthoat = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 37.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(163, Byte))
        Me.Label1.Location = New System.Drawing.Point(365, 27)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(329, 72)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Công Việc"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(163, Byte))
        Me.Label2.Location = New System.Drawing.Point(72, 129)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(114, 32)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Mã CV :"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(163, Byte))
        Me.Label3.Location = New System.Drawing.Point(72, 191)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(124, 32)
        Me.Label3.TabIndex = 1
        Me.Label3.Text = "Tên CV :"
        '
        'lvcv
        '
        Me.lvcv.HideSelection = False
        Me.lvcv.Location = New System.Drawing.Point(697, 157)
        Me.lvcv.Name = "lvcv"
        Me.lvcv.Size = New System.Drawing.Size(338, 401)
        Me.lvcv.TabIndex = 2
        Me.lvcv.UseCompatibleStateImageBehavior = False
        '
        'txtmacv
        '
        Me.txtmacv.Location = New System.Drawing.Point(221, 129)
        Me.txtmacv.Name = "txtmacv"
        Me.txtmacv.Size = New System.Drawing.Size(246, 22)
        Me.txtmacv.TabIndex = 3
        '
        'txttencv
        '
        Me.txttencv.Location = New System.Drawing.Point(221, 191)
        Me.txttencv.Name = "txttencv"
        Me.txttencv.Size = New System.Drawing.Size(246, 22)
        Me.txttencv.TabIndex = 3
        '
        'btnthem
        '
        Me.btnthem.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(163, Byte))
        Me.btnthem.Location = New System.Drawing.Point(55, 300)
        Me.btnthem.Name = "btnthem"
        Me.btnthem.Size = New System.Drawing.Size(151, 70)
        Me.btnthem.TabIndex = 4
        Me.btnthem.Text = "Thêm "
        Me.btnthem.UseVisualStyleBackColor = True
        '
        'btnsua
        '
        Me.btnsua.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(163, Byte))
        Me.btnsua.Location = New System.Drawing.Point(251, 300)
        Me.btnsua.Name = "btnsua"
        Me.btnsua.Size = New System.Drawing.Size(151, 70)
        Me.btnsua.TabIndex = 4
        Me.btnsua.Text = "Sửa"
        Me.btnsua.UseVisualStyleBackColor = True
        '
        'btnxoa
        '
        Me.btnxoa.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(163, Byte))
        Me.btnxoa.Location = New System.Drawing.Point(55, 393)
        Me.btnxoa.Name = "btnxoa"
        Me.btnxoa.Size = New System.Drawing.Size(151, 70)
        Me.btnxoa.TabIndex = 4
        Me.btnxoa.Text = "Xóa"
        Me.btnxoa.UseVisualStyleBackColor = True
        '
        'btnluu
        '
        Me.btnluu.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(163, Byte))
        Me.btnluu.Location = New System.Drawing.Point(251, 393)
        Me.btnluu.Name = "btnluu"
        Me.btnluu.Size = New System.Drawing.Size(151, 70)
        Me.btnluu.TabIndex = 4
        Me.btnluu.Text = "Lưu"
        Me.btnluu.UseVisualStyleBackColor = True
        '
        'btnthoat
        '
        Me.btnthoat.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(163, Byte))
        Me.btnthoat.Location = New System.Drawing.Point(156, 488)
        Me.btnthoat.Name = "btnthoat"
        Me.btnthoat.Size = New System.Drawing.Size(151, 70)
        Me.btnthoat.TabIndex = 4
        Me.btnthoat.Text = "Thoát"
        Me.btnthoat.UseVisualStyleBackColor = True
        '
        'frmcv
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1062, 626)
        Me.Controls.Add(Me.btnsua)
        Me.Controls.Add(Me.btnthoat)
        Me.Controls.Add(Me.btnluu)
        Me.Controls.Add(Me.btnxoa)
        Me.Controls.Add(Me.btnthem)
        Me.Controls.Add(Me.txttencv)
        Me.Controls.Add(Me.txtmacv)
        Me.Controls.Add(Me.lvcv)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Name = "frmcv"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents lvcv As ListView
    Friend WithEvents txtmacv As TextBox
    Friend WithEvents txttencv As TextBox
    Friend WithEvents btnthem As Button
    Friend WithEvents btnsua As Button
    Friend WithEvents btnxoa As Button
    Friend WithEvents btnluu As Button
    Friend WithEvents btnthoat As Button
End Class
