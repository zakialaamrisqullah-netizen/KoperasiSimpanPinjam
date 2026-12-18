<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class LoginForm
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

    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        pnlBrand = New Panel()
        lblBrandTitle = New Label()
        lblBrandSub = New Label()
        lblFeatures = New Label()
        lblVersion = New Label()
        pnlForm = New Panel()
        btnClose = New Button()
        lblLoginTitle = New Label()
        lblLoginSub = New Label()
        lblUsername = New Label()
        txtUsername = New TextBox()
        lblPassword = New Label()
        txtPassword = New TextBox()
        lblRole = New Label()
        cmbRole = New ComboBox()
        btnLogin = New Button()
        pnlDemo = New Panel()
        lblDemo = New Label()
        picLogo = New PictureBox()
        pnlBrand.SuspendLayout()
        pnlForm.SuspendLayout()
        pnlDemo.SuspendLayout()
        CType(picLogo, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' pnlBrand
        ' 
        pnlBrand.BackColor = Color.FromArgb(CByte(183), CByte(28), CByte(28))
        pnlBrand.Controls.Add(picLogo)
        pnlBrand.Controls.Add(lblBrandTitle)
        pnlBrand.Controls.Add(lblBrandSub)
        pnlBrand.Controls.Add(lblFeatures)
        pnlBrand.Controls.Add(lblVersion)
        pnlBrand.Dock = DockStyle.Left
        pnlBrand.Location = New Point(0, 0)
        pnlBrand.Margin = New Padding(4, 4, 4, 4)
        pnlBrand.Name = "pnlBrand"
        pnlBrand.Padding = New Padding(54, 54, 54, 54)
        pnlBrand.Size = New Size(540, 780)
        pnlBrand.TabIndex = 1
        ' 
        ' lblBrandTitle
        ' 
        lblBrandTitle.Font = New Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblBrandTitle.ForeColor = Color.White
        lblBrandTitle.Location = New Point(48, 195)
        lblBrandTitle.Margin = New Padding(4, 0, 4, 0)
        lblBrandTitle.Name = "lblBrandTitle"
        lblBrandTitle.Size = New Size(465, 54)
        lblBrandTitle.TabIndex = 1
        lblBrandTitle.Text = "KSP PEMUDA"
        lblBrandTitle.UseMnemonic = False
        ' 
        ' lblBrandSub
        ' 
        lblBrandSub.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblBrandSub.ForeColor = Color.FromArgb(CByte(255), CByte(230), CByte(230))
        lblBrandSub.Location = New Point(51, 255)
        lblBrandSub.Margin = New Padding(4, 0, 4, 0)
        lblBrandSub.Name = "lblBrandSub"
        lblBrandSub.Size = New Size(435, 84)
        lblBrandSub.TabIndex = 2
        lblBrandSub.Text = "Sistem Informasi Terpadu Koperasi Simpan Pinjam Indonesia."
        lblBrandSub.UseMnemonic = False
        ' 
        ' lblFeatures
        ' 
        lblFeatures.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblFeatures.ForeColor = Color.FromArgb(CByte(255), CByte(220), CByte(220))
        lblFeatures.Location = New Point(51, 360)
        lblFeatures.Margin = New Padding(4, 0, 4, 0)
        lblFeatures.Name = "lblFeatures"
        lblFeatures.Size = New Size(435, 165)
        lblFeatures.TabIndex = 3
        lblFeatures.Text = "✓  Manajemen Keanggotaan Terpadu" & vbCrLf & "✓  Simpanan Pokok, Wajib & Sukarela" & vbCrLf & "✓  Simulasi & Penyaluran Pinjaman" & vbCrLf & "✓  Kasir Pembayaran Angsuran" & vbCrLf & "✓  Kalkulasi Otomatis Pembagian SHU"
        lblFeatures.UseMnemonic = False
        ' 
        ' lblVersion
        ' 
        lblVersion.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblVersion.ForeColor = Color.FromArgb(CByte(255), CByte(200), CByte(200))
        lblVersion.Location = New Point(51, 705)
        lblVersion.Margin = New Padding(4, 0, 4, 0)
        lblVersion.Name = "lblVersion"
        lblVersion.Size = New Size(435, 30)
        lblVersion.TabIndex = 4
        lblVersion.Text = "Versi 2.5 Modern Edition • 2026"
        lblVersion.UseMnemonic = False
        ' 
        ' pnlForm
        ' 
        pnlForm.BackColor = Color.White
        pnlForm.Controls.Add(btnClose)
        pnlForm.Controls.Add(lblLoginTitle)
        pnlForm.Controls.Add(lblLoginSub)
        pnlForm.Controls.Add(lblUsername)
        pnlForm.Controls.Add(txtUsername)
        pnlForm.Controls.Add(lblPassword)
        pnlForm.Controls.Add(txtPassword)
        pnlForm.Controls.Add(lblRole)
        pnlForm.Controls.Add(cmbRole)
        pnlForm.Controls.Add(btnLogin)
        pnlForm.Controls.Add(pnlDemo)
        pnlForm.Dock = DockStyle.Fill
        pnlForm.Location = New Point(540, 0)
        pnlForm.Margin = New Padding(4, 4, 4, 4)
        pnlForm.Name = "pnlForm"
        pnlForm.Padding = New Padding(72, 54, 72, 54)
        pnlForm.Size = New Size(735, 780)
        pnlForm.TabIndex = 0
        ' 
        ' btnClose
        ' 
        btnClose.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnClose.BackColor = Color.White
        btnClose.Cursor = Cursors.Hand
        btnClose.FlatAppearance.BorderSize = 0
        btnClose.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(245), CByte(245), CByte(245))
        btnClose.FlatAppearance.MouseOverBackColor = Color.White
        btnClose.FlatStyle = FlatStyle.Flat
        btnClose.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnClose.ForeColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        btnClose.Location = New Point(668, 18)
        btnClose.Margin = New Padding(4, 4, 4, 4)
        btnClose.Name = "btnClose"
        btnClose.Size = New Size(54, 54)
        btnClose.TabIndex = 10
        btnClose.TabStop = False
        btnClose.Text = "✕"
        btnClose.UseVisualStyleBackColor = False
        ' 
        ' lblLoginTitle
        ' 
        lblLoginTitle.Font = New Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblLoginTitle.ForeColor = Color.FromArgb(CByte(31), CByte(41), CByte(55))
        lblLoginTitle.Location = New Point(66, 68)
        lblLoginTitle.Margin = New Padding(4, 0, 4, 0)
        lblLoginTitle.Name = "lblLoginTitle"
        lblLoginTitle.Size = New Size(570, 54)
        lblLoginTitle.TabIndex = 9
        lblLoginTitle.Text = "Masuk ke Akun Anda"
        lblLoginTitle.UseMnemonic = False
        ' 
        ' lblLoginSub
        ' 
        lblLoginSub.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblLoginSub.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblLoginSub.Location = New Point(69, 126)
        lblLoginSub.Margin = New Padding(4, 0, 4, 0)
        lblLoginSub.Name = "lblLoginSub"
        lblLoginSub.Size = New Size(525, 60)
        lblLoginSub.TabIndex = 8
        lblLoginSub.Text = "Gunakan kredensial pengurus atau staf koperasi untuk login."
        lblLoginSub.UseMnemonic = False
        ' 
        ' lblUsername
        ' 
        lblUsername.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblUsername.ForeColor = Color.FromArgb(CByte(31), CByte(41), CByte(55))
        lblUsername.Location = New Point(69, 201)
        lblUsername.Margin = New Padding(4, 0, 4, 0)
        lblUsername.Name = "lblUsername"
        lblUsername.Size = New Size(525, 30)
        lblUsername.TabIndex = 7
        lblUsername.Text = "Username / ID Pengguna"
        lblUsername.UseMnemonic = False
        ' 
        ' txtUsername
        ' 
        txtUsername.Font = New Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtUsername.Location = New Point(69, 237)
        txtUsername.Margin = New Padding(4, 4, 4, 4)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(523, 37)
        txtUsername.TabIndex = 0
        txtUsername.Text = "admin1"
        ' 
        ' lblPassword
        ' 
        lblPassword.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblPassword.ForeColor = Color.FromArgb(CByte(31), CByte(41), CByte(55))
        lblPassword.Location = New Point(69, 300)
        lblPassword.Margin = New Padding(4, 0, 4, 0)
        lblPassword.Name = "lblPassword"
        lblPassword.Size = New Size(525, 30)
        lblPassword.TabIndex = 6
        lblPassword.Text = "Kata Sandi (Password)"
        lblPassword.UseMnemonic = False
        ' 
        ' txtPassword
        ' 
        txtPassword.Font = New Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtPassword.Location = New Point(69, 336)
        txtPassword.Margin = New Padding(4, 4, 4, 4)
        txtPassword.Name = "txtPassword"
        txtPassword.PasswordChar = "●"c
        txtPassword.Size = New Size(523, 37)
        txtPassword.TabIndex = 1
        txtPassword.Text = "admin123"
        ' 
        ' lblRole
        ' 
        lblRole.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblRole.ForeColor = Color.FromArgb(CByte(31), CByte(41), CByte(55))
        lblRole.Location = New Point(69, 399)
        lblRole.Margin = New Padding(4, 0, 4, 0)
        lblRole.Name = "lblRole"
        lblRole.Size = New Size(525, 30)
        lblRole.TabIndex = 5
        lblRole.Text = "Hak Akses / Peran"
        lblRole.UseMnemonic = False
        ' 
        ' cmbRole
        ' 
        cmbRole.DropDownStyle = ComboBoxStyle.DropDownList
        cmbRole.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cmbRole.FormattingEnabled = True
        cmbRole.Items.AddRange(New Object() {"Administrator & Pengurus", "Teller / Kasir Simpan Pinjam", "Manajer Kredit & Verifikasi"})
        cmbRole.Location = New Point(69, 435)
        cmbRole.Margin = New Padding(4, 4, 4, 4)
        cmbRole.Name = "cmbRole"
        cmbRole.Size = New Size(523, 36)
        cmbRole.TabIndex = 2
        ' 
        ' btnLogin
        ' 
        btnLogin.BackColor = Color.FromArgb(CByte(183), CByte(28), CByte(28))
        btnLogin.Cursor = Cursors.Hand
        btnLogin.FlatAppearance.BorderSize = 0
        btnLogin.FlatStyle = FlatStyle.Flat
        btnLogin.Font = New Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnLogin.ForeColor = Color.White
        btnLogin.Location = New Point(69, 504)
        btnLogin.Margin = New Padding(4, 4, 4, 4)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(525, 63)
        btnLogin.TabIndex = 3
        btnLogin.Text = "MASUK KE SISTEM"
        btnLogin.UseVisualStyleBackColor = False
        ' 
        ' pnlDemo
        ' 
        pnlDemo.BackColor = Color.FromArgb(CByte(253), CByte(236), CByte(236))
        pnlDemo.BorderStyle = BorderStyle.FixedSingle
        pnlDemo.Controls.Add(lblDemo)
        pnlDemo.Location = New Point(69, 588)
        pnlDemo.Margin = New Padding(4, 4, 4, 4)
        pnlDemo.Name = "pnlDemo"
        pnlDemo.Size = New Size(524, 68)
        pnlDemo.TabIndex = 4
        ' 
        ' lblDemo
        ' 
        lblDemo.Dock = DockStyle.Fill
        lblDemo.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblDemo.ForeColor = Color.FromArgb(CByte(183), CByte(28), CByte(28))
        lblDemo.Location = New Point(0, 0)
        lblDemo.Margin = New Padding(4, 0, 4, 0)
        lblDemo.Name = "lblDemo"
        lblDemo.Size = New Size(522, 66)
        lblDemo.TabIndex = 0
        lblDemo.Text = "💡 Demo: admin1/admin123 | izzi/teller123 | rafif/manager123"
        lblDemo.TextAlign = ContentAlignment.MiddleCenter
        lblDemo.UseMnemonic = False
        ' 
        ' picLogo
        ' 
        picLogo.BackColor = Color.Transparent
        picLogo.Image = My.Resources.Resources.logo_koperasi_130992
        picLogo.Location = New Point(48, 60)
        picLogo.Margin = New Padding(3, 0, 4, 0)
        picLogo.Name = "picLogo"
        picLogo.Size = New Size(120, 120)
        picLogo.SizeMode = PictureBoxSizeMode.Zoom
        picLogo.TabIndex = 5
        picLogo.TabStop = False
        ' 
        ' LoginForm
        ' 
        AcceptButton = btnLogin
        AutoScaleDimensions = New SizeF(144F, 144F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.White
        ClientSize = New Size(1275, 780)
        Controls.Add(pnlForm)
        Controls.Add(pnlBrand)
        FormBorderStyle = FormBorderStyle.None
        Margin = New Padding(4, 4, 4, 4)
        Name = "LoginForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Login - Koperasi Simpan Pinjam Merah Putih"
        pnlBrand.ResumeLayout(False)
        pnlForm.ResumeLayout(False)
        pnlForm.PerformLayout()
        pnlDemo.ResumeLayout(False)
        CType(picLogo, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)

    End Sub

    Friend WithEvents pnlBrand As System.Windows.Forms.Panel
    Friend WithEvents lblBrandTitle As System.Windows.Forms.Label
    Friend WithEvents lblBrandSub As System.Windows.Forms.Label
    Friend WithEvents lblFeatures As System.Windows.Forms.Label
    Friend WithEvents lblVersion As System.Windows.Forms.Label
    Friend WithEvents pnlForm As System.Windows.Forms.Panel
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents lblLoginTitle As System.Windows.Forms.Label
    Friend WithEvents lblLoginSub As System.Windows.Forms.Label
    Friend WithEvents lblUsername As System.Windows.Forms.Label
    Friend WithEvents txtUsername As System.Windows.Forms.TextBox
    Friend WithEvents lblPassword As System.Windows.Forms.Label
    Friend WithEvents txtPassword As System.Windows.Forms.TextBox
    Friend WithEvents lblRole As System.Windows.Forms.Label
    Friend WithEvents cmbRole As System.Windows.Forms.ComboBox
    Friend WithEvents btnLogin As System.Windows.Forms.Button
    Friend WithEvents pnlDemo As System.Windows.Forms.Panel
    Friend WithEvents lblDemo As System.Windows.Forms.Label
    Friend WithEvents picLogo As PictureBox

End Class
