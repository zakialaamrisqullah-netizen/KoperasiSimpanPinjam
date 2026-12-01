<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MainForm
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
        components = New ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(MainForm))
        pnlTopHeader = New Panel()
        tlpHeader = New TableLayoutPanel()
        pnlBrandHeader = New Panel()
        lblAppName = New Label()
        lblBadgeEdition = New Label()
        lblClock = New Label()
        pnlUserPill = New Panel()
        lblUser = New Label()
        btnLogout = New Button()
        pnlHeaderLine = New Panel()
        pnlSidebar = New Panel()
        pnlNavItems = New Panel()
        btnNavSHU = New Button()
        btnNavAngsuran = New Button()
        btnNavPinjaman = New Button()
        btnNavSimpanan = New Button()
        btnNavAnggota = New Button()
        btnNavDashboard = New Button()
        pnlSideFooter = New Panel()
        lblConnStatus = New Label()
        lblCopyright = New Label()
        lblMenuCategory = New Label()
        pnlMainContainer = New Panel()
        timerClock = New Timer(components)
        PictureBox1 = New PictureBox()
        pnlTopHeader.SuspendLayout()
        tlpHeader.SuspendLayout()
        pnlBrandHeader.SuspendLayout()
        pnlUserPill.SuspendLayout()
        pnlSidebar.SuspendLayout()
        pnlNavItems.SuspendLayout()
        pnlSideFooter.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' pnlTopHeader
        ' 
        pnlTopHeader.BackColor = Color.White
        pnlTopHeader.Controls.Add(tlpHeader)
        pnlTopHeader.Controls.Add(pnlHeaderLine)
        pnlTopHeader.Dock = DockStyle.Top
        pnlTopHeader.Location = New Point(0, 0)
        pnlTopHeader.Name = "pnlTopHeader"
        pnlTopHeader.Size = New Size(1280, 62)
        pnlTopHeader.TabIndex = 2
        ' 
        ' tlpHeader
        ' 
        tlpHeader.ColumnCount = 4
        tlpHeader.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 300F))
        tlpHeader.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tlpHeader.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 150F))
        tlpHeader.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 100F))
        tlpHeader.Controls.Add(pnlBrandHeader, 0, 0)
        tlpHeader.Controls.Add(lblClock, 1, 0)
        tlpHeader.Controls.Add(pnlUserPill, 2, 0)
        tlpHeader.Controls.Add(btnLogout, 3, 0)
        tlpHeader.Dock = DockStyle.Fill
        tlpHeader.Location = New Point(0, 0)
        tlpHeader.Margin = New Padding(0)
        tlpHeader.Name = "tlpHeader"
        tlpHeader.RowCount = 1
        tlpHeader.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlpHeader.Size = New Size(1280, 61)
        tlpHeader.TabIndex = 0
        ' 
        ' pnlBrandHeader
        ' 
        pnlBrandHeader.Controls.Add(PictureBox1)
        pnlBrandHeader.Controls.Add(lblAppName)
        pnlBrandHeader.Controls.Add(lblBadgeEdition)
        pnlBrandHeader.Dock = DockStyle.Fill
        pnlBrandHeader.Location = New Point(0, 0)
        pnlBrandHeader.Margin = New Padding(0)
        pnlBrandHeader.Name = "pnlBrandHeader"
        pnlBrandHeader.Size = New Size(300, 61)
        pnlBrandHeader.TabIndex = 0
        ' 
        ' lblAppName
        ' 
        lblAppName.Font = New Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblAppName.ForeColor = Color.FromArgb(CByte(183), CByte(28), CByte(28))
        lblAppName.Location = New Point(60, 6)
        lblAppName.Name = "lblAppName"
        lblAppName.Size = New Size(230, 28)
        lblAppName.TabIndex = 1
        lblAppName.Text = "KSP PEMUDA"
        lblAppName.TextAlign = ContentAlignment.MiddleLeft
        lblAppName.UseMnemonic = False
        ' 
        ' lblBadgeEdition
        ' 
        lblBadgeEdition.BackColor = Color.FromArgb(CByte(255), CByte(235), CByte(238))
        lblBadgeEdition.Font = New Font("Segoe UI", 7.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblBadgeEdition.ForeColor = Color.FromArgb(CByte(183), CByte(28), CByte(28))
        lblBadgeEdition.Location = New Point(62, 36)
        lblBadgeEdition.Name = "lblBadgeEdition"
        lblBadgeEdition.Size = New Size(100, 18)
        lblBadgeEdition.TabIndex = 2
        lblBadgeEdition.Text = "FINTECH V2.5"
        lblBadgeEdition.TextAlign = ContentAlignment.MiddleCenter
        lblBadgeEdition.UseMnemonic = False
        ' 
        ' lblClock
        ' 
        lblClock.Dock = DockStyle.Fill
        lblClock.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblClock.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblClock.Location = New Point(300, 0)
        lblClock.Margin = New Padding(0, 0, 8, 0)
        lblClock.Name = "lblClock"
        lblClock.Size = New Size(722, 61)
        lblClock.TabIndex = 1
        lblClock.Text = "📅 Sabtu, 07 November 2026 | 10:24:00 WIB"
        lblClock.TextAlign = ContentAlignment.MiddleRight
        lblClock.UseMnemonic = False
        ' 
        ' pnlUserPill
        ' 
        pnlUserPill.BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        pnlUserPill.BorderStyle = BorderStyle.FixedSingle
        pnlUserPill.Controls.Add(lblUser)
        pnlUserPill.Dock = DockStyle.Fill
        pnlUserPill.Location = New Point(1038, 11)
        pnlUserPill.Margin = New Padding(8, 11, 8, 11)
        pnlUserPill.Name = "pnlUserPill"
        pnlUserPill.Size = New Size(134, 39)
        pnlUserPill.TabIndex = 2
        ' 
        ' lblUser
        ' 
        lblUser.Dock = DockStyle.Fill
        lblUser.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblUser.ForeColor = Color.FromArgb(CByte(31), CByte(41), CByte(55))
        lblUser.Location = New Point(0, 0)
        lblUser.Name = "lblUser"
        lblUser.Size = New Size(132, 37)
        lblUser.TabIndex = 0
        lblUser.Text = "👤 ADMIN"
        lblUser.TextAlign = ContentAlignment.MiddleCenter
        lblUser.UseMnemonic = False
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.White
        btnLogout.Cursor = Cursors.Hand
        btnLogout.Dock = DockStyle.Fill
        btnLogout.FlatAppearance.BorderColor = Color.FromArgb(CByte(183), CByte(28), CByte(28))
        btnLogout.FlatStyle = FlatStyle.Flat
        btnLogout.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnLogout.ForeColor = Color.FromArgb(CByte(183), CByte(28), CByte(28))
        btnLogout.Location = New Point(1182, 11)
        btnLogout.Margin = New Padding(2, 11, 18, 11)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(80, 39)
        btnLogout.TabIndex = 3
        btnLogout.Text = "Keluar"
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' pnlHeaderLine
        ' 
        pnlHeaderLine.BackColor = Color.FromArgb(CByte(226), CByte(232), CByte(240))
        pnlHeaderLine.Dock = DockStyle.Bottom
        pnlHeaderLine.Location = New Point(0, 61)
        pnlHeaderLine.Name = "pnlHeaderLine"
        pnlHeaderLine.Size = New Size(1280, 1)
        pnlHeaderLine.TabIndex = 1
        ' 
        ' pnlSidebar
        ' 
        pnlSidebar.BackColor = Color.FromArgb(CByte(25), CByte(28), CByte(36))
        pnlSidebar.Controls.Add(pnlNavItems)
        pnlSidebar.Controls.Add(pnlSideFooter)
        pnlSidebar.Controls.Add(lblMenuCategory)
        pnlSidebar.Dock = DockStyle.Left
        pnlSidebar.Location = New Point(0, 62)
        pnlSidebar.Name = "pnlSidebar"
        pnlSidebar.Size = New Size(230, 698)
        pnlSidebar.TabIndex = 1
        ' 
        ' pnlNavItems
        ' 
        pnlNavItems.BackColor = Color.FromArgb(CByte(25), CByte(28), CByte(36))
        pnlNavItems.Controls.Add(btnNavSHU)
        pnlNavItems.Controls.Add(btnNavAngsuran)
        pnlNavItems.Controls.Add(btnNavPinjaman)
        pnlNavItems.Controls.Add(btnNavSimpanan)
        pnlNavItems.Controls.Add(btnNavAnggota)
        pnlNavItems.Controls.Add(btnNavDashboard)
        pnlNavItems.Dock = DockStyle.Fill
        pnlNavItems.Location = New Point(0, 38)
        pnlNavItems.Name = "pnlNavItems"
        pnlNavItems.Size = New Size(230, 595)
        pnlNavItems.TabIndex = 0
        ' 
        ' btnNavSHU
        ' 
        btnNavSHU.BackColor = Color.FromArgb(CByte(25), CByte(28), CByte(36))
        btnNavSHU.Cursor = Cursors.Hand
        btnNavSHU.Dock = DockStyle.Top
        btnNavSHU.FlatAppearance.BorderSize = 0
        btnNavSHU.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(40), CByte(44), CByte(56))
        btnNavSHU.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(40), CByte(44), CByte(56))
        btnNavSHU.FlatStyle = FlatStyle.Flat
        btnNavSHU.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnNavSHU.ForeColor = Color.FromArgb(CByte(226), CByte(232), CByte(240))
        btnNavSHU.Location = New Point(0, 230)
        btnNavSHU.Name = "btnNavSHU"
        btnNavSHU.Padding = New Padding(16, 0, 0, 0)
        btnNavSHU.Size = New Size(230, 46)
        btnNavSHU.TabIndex = 5
        btnNavSHU.Tag = "SHU"
        btnNavSHU.Text = "📈  Pembagian SHU"
        btnNavSHU.TextAlign = ContentAlignment.MiddleLeft
        btnNavSHU.UseVisualStyleBackColor = False
        ' 
        ' btnNavAngsuran
        ' 
        btnNavAngsuran.BackColor = Color.FromArgb(CByte(25), CByte(28), CByte(36))
        btnNavAngsuran.Cursor = Cursors.Hand
        btnNavAngsuran.Dock = DockStyle.Top
        btnNavAngsuran.FlatAppearance.BorderSize = 0
        btnNavAngsuran.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(40), CByte(44), CByte(56))
        btnNavAngsuran.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(40), CByte(44), CByte(56))
        btnNavAngsuran.FlatStyle = FlatStyle.Flat
        btnNavAngsuran.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnNavAngsuran.ForeColor = Color.FromArgb(CByte(226), CByte(232), CByte(240))
        btnNavAngsuran.Location = New Point(0, 184)
        btnNavAngsuran.Name = "btnNavAngsuran"
        btnNavAngsuran.Padding = New Padding(16, 0, 0, 0)
        btnNavAngsuran.Size = New Size(230, 46)
        btnNavAngsuran.TabIndex = 4
        btnNavAngsuran.Tag = "Angsuran"
        btnNavAngsuran.Text = "📝  Angsuran"
        btnNavAngsuran.TextAlign = ContentAlignment.MiddleLeft
        btnNavAngsuran.UseVisualStyleBackColor = False
        ' 
        ' btnNavPinjaman
        ' 
        btnNavPinjaman.BackColor = Color.FromArgb(CByte(25), CByte(28), CByte(36))
        btnNavPinjaman.Cursor = Cursors.Hand
        btnNavPinjaman.Dock = DockStyle.Top
        btnNavPinjaman.FlatAppearance.BorderSize = 0
        btnNavPinjaman.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(40), CByte(44), CByte(56))
        btnNavPinjaman.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(40), CByte(44), CByte(56))
        btnNavPinjaman.FlatStyle = FlatStyle.Flat
        btnNavPinjaman.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnNavPinjaman.ForeColor = Color.FromArgb(CByte(226), CByte(232), CByte(240))
        btnNavPinjaman.Location = New Point(0, 138)
        btnNavPinjaman.Name = "btnNavPinjaman"
        btnNavPinjaman.Padding = New Padding(16, 0, 0, 0)
        btnNavPinjaman.Size = New Size(230, 46)
        btnNavPinjaman.TabIndex = 3
        btnNavPinjaman.Tag = "Pinjaman"
        btnNavPinjaman.Text = "💳  Pinjaman"
        btnNavPinjaman.TextAlign = ContentAlignment.MiddleLeft
        btnNavPinjaman.UseVisualStyleBackColor = False
        ' 
        ' btnNavSimpanan
        ' 
        btnNavSimpanan.BackColor = Color.FromArgb(CByte(25), CByte(28), CByte(36))
        btnNavSimpanan.Cursor = Cursors.Hand
        btnNavSimpanan.Dock = DockStyle.Top
        btnNavSimpanan.FlatAppearance.BorderSize = 0
        btnNavSimpanan.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(40), CByte(44), CByte(56))
        btnNavSimpanan.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(40), CByte(44), CByte(56))
        btnNavSimpanan.FlatStyle = FlatStyle.Flat
        btnNavSimpanan.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnNavSimpanan.ForeColor = Color.FromArgb(CByte(226), CByte(232), CByte(240))
        btnNavSimpanan.Location = New Point(0, 92)
        btnNavSimpanan.Name = "btnNavSimpanan"
        btnNavSimpanan.Padding = New Padding(16, 0, 0, 0)
        btnNavSimpanan.Size = New Size(230, 46)
        btnNavSimpanan.TabIndex = 2
        btnNavSimpanan.Tag = "Simpanan"
        btnNavSimpanan.Text = "💰  Simpanan"
        btnNavSimpanan.TextAlign = ContentAlignment.MiddleLeft
        btnNavSimpanan.UseVisualStyleBackColor = False
        ' 
        ' btnNavAnggota
        ' 
        btnNavAnggota.BackColor = Color.FromArgb(CByte(25), CByte(28), CByte(36))
        btnNavAnggota.Cursor = Cursors.Hand
        btnNavAnggota.Dock = DockStyle.Top
        btnNavAnggota.FlatAppearance.BorderSize = 0
        btnNavAnggota.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(40), CByte(44), CByte(56))
        btnNavAnggota.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(40), CByte(44), CByte(56))
        btnNavAnggota.FlatStyle = FlatStyle.Flat
        btnNavAnggota.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnNavAnggota.ForeColor = Color.FromArgb(CByte(226), CByte(232), CByte(240))
        btnNavAnggota.Location = New Point(0, 46)
        btnNavAnggota.Name = "btnNavAnggota"
        btnNavAnggota.Padding = New Padding(16, 0, 0, 0)
        btnNavAnggota.Size = New Size(230, 46)
        btnNavAnggota.TabIndex = 1
        btnNavAnggota.Tag = "Anggota"
        btnNavAnggota.Text = "👥  Data Anggota"
        btnNavAnggota.TextAlign = ContentAlignment.MiddleLeft
        btnNavAnggota.UseVisualStyleBackColor = False
        ' 
        ' btnNavDashboard
        ' 
        btnNavDashboard.BackColor = Color.FromArgb(CByte(25), CByte(28), CByte(36))
        btnNavDashboard.Cursor = Cursors.Hand
        btnNavDashboard.Dock = DockStyle.Top
        btnNavDashboard.FlatAppearance.BorderSize = 0
        btnNavDashboard.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(40), CByte(44), CByte(56))
        btnNavDashboard.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(40), CByte(44), CByte(56))
        btnNavDashboard.FlatStyle = FlatStyle.Flat
        btnNavDashboard.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnNavDashboard.ForeColor = Color.FromArgb(CByte(226), CByte(232), CByte(240))
        btnNavDashboard.Location = New Point(0, 0)
        btnNavDashboard.Name = "btnNavDashboard"
        btnNavDashboard.Padding = New Padding(16, 0, 0, 0)
        btnNavDashboard.Size = New Size(230, 46)
        btnNavDashboard.TabIndex = 0
        btnNavDashboard.Tag = "Dashboard"
        btnNavDashboard.Text = "📊  Dashboard"
        btnNavDashboard.TextAlign = ContentAlignment.MiddleLeft
        btnNavDashboard.UseVisualStyleBackColor = False
        ' 
        ' pnlSideFooter
        ' 
        pnlSideFooter.BackColor = Color.FromArgb(CByte(20), CByte(22), CByte(28))
        pnlSideFooter.Controls.Add(lblConnStatus)
        pnlSideFooter.Controls.Add(lblCopyright)
        pnlSideFooter.Dock = DockStyle.Bottom
        pnlSideFooter.Location = New Point(0, 633)
        pnlSideFooter.Name = "pnlSideFooter"
        pnlSideFooter.Padding = New Padding(16, 10, 16, 10)
        pnlSideFooter.Size = New Size(230, 65)
        pnlSideFooter.TabIndex = 1
        ' 
        ' lblConnStatus
        ' 
        lblConnStatus.Dock = DockStyle.Top
        lblConnStatus.Font = New Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblConnStatus.ForeColor = Color.FromArgb(CByte(16), CByte(185), CByte(129))
        lblConnStatus.Location = New Point(16, 10)
        lblConnStatus.Name = "lblConnStatus"
        lblConnStatus.Size = New Size(198, 22)
        lblConnStatus.TabIndex = 0
        lblConnStatus.Text = "● Sistem Siap Pakai"
        lblConnStatus.UseMnemonic = False
        ' 
        ' lblCopyright
        ' 
        lblCopyright.Dock = DockStyle.Bottom
        lblCopyright.Font = New Font("Segoe UI", 7.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblCopyright.ForeColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        lblCopyright.Location = New Point(16, 35)
        lblCopyright.Name = "lblCopyright"
        lblCopyright.Size = New Size(198, 20)
        lblCopyright.TabIndex = 1
        lblCopyright.Text = "© 2026 KSP Merah Putih"
        lblCopyright.UseMnemonic = False
        ' 
        ' lblMenuCategory
        ' 
        lblMenuCategory.Dock = DockStyle.Top
        lblMenuCategory.Font = New Font("Segoe UI", 7.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblMenuCategory.ForeColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        lblMenuCategory.Location = New Point(0, 0)
        lblMenuCategory.Name = "lblMenuCategory"
        lblMenuCategory.Padding = New Padding(20, 14, 0, 0)
        lblMenuCategory.Size = New Size(230, 38)
        lblMenuCategory.TabIndex = 2
        lblMenuCategory.Text = "MENU UTAMA"
        lblMenuCategory.UseMnemonic = False
        ' 
        ' pnlMainContainer
        ' 
        pnlMainContainer.BackColor = Color.FromArgb(CByte(248), CByte(249), CByte(250))
        pnlMainContainer.Dock = DockStyle.Fill
        pnlMainContainer.Location = New Point(230, 62)
        pnlMainContainer.Name = "pnlMainContainer"
        pnlMainContainer.Size = New Size(1050, 698)
        pnlMainContainer.TabIndex = 0
        ' 
        ' timerClock
        ' 
        timerClock.Enabled = True
        timerClock.Interval = 1000
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackColor = Color.Transparent
        PictureBox1.ErrorImage = CType(resources.GetObject("PictureBox1.ErrorImage"), Image)
        PictureBox1.Image = My.Resources.Resources.logo_koperasi_130991
        PictureBox1.InitialImage = CType(resources.GetObject("PictureBox1.InitialImage"), Image)
        PictureBox1.Location = New Point(12, 6)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(46, 46)
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.TabIndex = 3
        PictureBox1.TabStop = False
        ' 
        ' MainForm
        ' 
        AutoScaleDimensions = New SizeF(144F, 144F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.FromArgb(CByte(248), CByte(249), CByte(250))
        ClientSize = New Size(1280, 760)
        Controls.Add(pnlMainContainer)
        Controls.Add(pnlSidebar)
        Controls.Add(pnlTopHeader)
        Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        MinimumSize = New Size(1024, 680)
        Name = "MainForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "KSP MERAH PUTIH - Sistem Informasi Simpan Pinjam Terpadu"
        pnlTopHeader.ResumeLayout(False)
        tlpHeader.ResumeLayout(False)
        pnlBrandHeader.ResumeLayout(False)
        pnlUserPill.ResumeLayout(False)
        pnlSidebar.ResumeLayout(False)
        pnlNavItems.ResumeLayout(False)
        pnlSideFooter.ResumeLayout(False)
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)

    End Sub

    Friend WithEvents pnlTopHeader As System.Windows.Forms.Panel
    Friend WithEvents pnlHeaderLine As System.Windows.Forms.Panel
    Friend WithEvents tlpHeader As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents pnlBrandHeader As System.Windows.Forms.Panel
    Friend WithEvents lblAppName As System.Windows.Forms.Label
    Friend WithEvents lblBadgeEdition As System.Windows.Forms.Label
    Friend WithEvents lblClock As System.Windows.Forms.Label
    Friend WithEvents pnlUserPill As System.Windows.Forms.Panel
    Friend WithEvents lblUser As System.Windows.Forms.Label
    Friend WithEvents btnLogout As System.Windows.Forms.Button
    Friend WithEvents pnlSidebar As System.Windows.Forms.Panel
    Friend WithEvents lblMenuCategory As System.Windows.Forms.Label
    Friend WithEvents pnlNavItems As System.Windows.Forms.Panel
    Friend WithEvents btnNavDashboard As System.Windows.Forms.Button
    Friend WithEvents btnNavAnggota As System.Windows.Forms.Button
    Friend WithEvents btnNavSimpanan As System.Windows.Forms.Button
    Friend WithEvents btnNavPinjaman As System.Windows.Forms.Button
    Friend WithEvents btnNavAngsuran As System.Windows.Forms.Button
    Friend WithEvents btnNavSHU As System.Windows.Forms.Button
    Friend WithEvents pnlSideFooter As System.Windows.Forms.Panel
    Friend WithEvents lblConnStatus As System.Windows.Forms.Label
    Friend WithEvents lblCopyright As System.Windows.Forms.Label
    Friend WithEvents pnlMainContainer As System.Windows.Forms.Panel
    Friend WithEvents timerClock As System.Windows.Forms.Timer
    Friend WithEvents PictureBox1 As PictureBox

End Class
