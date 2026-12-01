Namespace Views
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class DashboardView
        Inherits System.Windows.Forms.UserControl

        'UserControl overrides dispose to clean up the component list.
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
            Me.tlpTables = New System.Windows.Forms.TableLayoutPanel()
            Me.cardMutasi = New System.Windows.Forms.Panel()
            Me.dgvRecentTransactions = New System.Windows.Forms.DataGridView()
            Me.lblMutasiTitle = New System.Windows.Forms.Label()
            Me.cardPinjamanAktif = New System.Windows.Forms.Panel()
            Me.dgvActiveLoans = New System.Windows.Forms.DataGridView()
            Me.lblPinjamanAktifTitle = New System.Windows.Forms.Label()
            Me.flpQuickActions = New System.Windows.Forms.FlowLayoutPanel()
            Me.lblActionTitle = New System.Windows.Forms.Label()
            Me.btnAddMember = New System.Windows.Forms.Button()
            Me.btnAddSimpanan = New System.Windows.Forms.Button()
            Me.btnAddPinjaman = New System.Windows.Forms.Button()
            Me.btnPayAngsuran = New System.Windows.Forms.Button()
            Me.tlpCards = New System.Windows.Forms.TableLayoutPanel()
            Me.cardAnggota = New System.Windows.Forms.Panel()
            Me.lblAnggotaSub = New System.Windows.Forms.Label()
            Me.lblAnggotaValue = New System.Windows.Forms.Label()
            Me.lblAnggotaTitle = New System.Windows.Forms.Label()
            Me.lblAnggotaIcon = New System.Windows.Forms.Label()
            Me.cardSimpanan = New System.Windows.Forms.Panel()
            Me.lblSimpananSub = New System.Windows.Forms.Label()
            Me.lblSimpananValue = New System.Windows.Forms.Label()
            Me.lblSimpananTitle = New System.Windows.Forms.Label()
            Me.lblSimpananIcon = New System.Windows.Forms.Label()
            Me.cardPinjaman = New System.Windows.Forms.Panel()
            Me.lblPinjamanSub = New System.Windows.Forms.Label()
            Me.lblPinjamanValue = New System.Windows.Forms.Label()
            Me.lblPinjamanTitle = New System.Windows.Forms.Label()
            Me.lblPinjamanIcon = New System.Windows.Forms.Label()
            Me.cardSHU = New System.Windows.Forms.Panel()
            Me.lblSHUSub = New System.Windows.Forms.Label()
            Me.lblSHUValue = New System.Windows.Forms.Label()
            Me.lblSHUTitle = New System.Windows.Forms.Label()
            Me.lblSHUIcon = New System.Windows.Forms.Label()
            Me.pnlHeader = New System.Windows.Forms.Panel()
            Me.btnQuickRefresh = New System.Windows.Forms.Button()
            Me.lblSubtitle = New System.Windows.Forms.Label()
            Me.lblTitle = New System.Windows.Forms.Label()
            CType(Me.dgvRecentTransactions, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.dgvActiveLoans, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tlpTables.SuspendLayout()
            Me.cardMutasi.SuspendLayout()
            Me.cardPinjamanAktif.SuspendLayout()
            Me.flpQuickActions.SuspendLayout()
            Me.tlpCards.SuspendLayout()
            Me.cardAnggota.SuspendLayout()
            Me.cardSimpanan.SuspendLayout()
            Me.cardPinjaman.SuspendLayout()
            Me.cardSHU.SuspendLayout()
            Me.pnlHeader.SuspendLayout()
            Me.SuspendLayout()
            '
            'tlpTables
            '
            Me.tlpTables.ColumnCount = 2
            Me.tlpTables.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55.0!))
            Me.tlpTables.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45.0!))
            Me.tlpTables.Controls.Add(Me.cardMutasi, 0, 0)
            Me.tlpTables.Controls.Add(Me.cardPinjamanAktif, 1, 0)
            Me.tlpTables.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tlpTables.Name = "tlpTables"
            Me.tlpTables.Padding = New System.Windows.Forms.Padding(0, 6, 0, 0)
            Me.tlpTables.RowCount = 1
            Me.tlpTables.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
            Me.tlpTables.TabIndex = 0
            '
            'cardMutasi
            '
            Me.cardMutasi.BackColor = System.Drawing.Color.White
            Me.cardMutasi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.cardMutasi.Controls.Add(Me.dgvRecentTransactions)
            Me.cardMutasi.Controls.Add(Me.lblMutasiTitle)
            Me.cardMutasi.Dock = System.Windows.Forms.DockStyle.Fill
            Me.cardMutasi.Margin = New System.Windows.Forms.Padding(0, 0, 10, 0)
            Me.cardMutasi.Name = "cardMutasi"
            Me.cardMutasi.Padding = New System.Windows.Forms.Padding(16)
            Me.cardMutasi.TabIndex = 0
            '
            'dgvRecentTransactions
            '
            Me.dgvRecentTransactions.AllowUserToAddRows = False
            Me.dgvRecentTransactions.AllowUserToDeleteRows = False
            Me.dgvRecentTransactions.BackgroundColor = System.Drawing.Color.White
            Me.dgvRecentTransactions.BorderStyle = System.Windows.Forms.BorderStyle.None
            Me.dgvRecentTransactions.Dock = System.Windows.Forms.DockStyle.Fill
            Me.dgvRecentTransactions.MultiSelect = False
            Me.dgvRecentTransactions.Name = "dgvRecentTransactions"
            Me.dgvRecentTransactions.ReadOnly = True
            Me.dgvRecentTransactions.RowHeadersVisible = False
            Me.dgvRecentTransactions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
            Me.dgvRecentTransactions.TabIndex = 0
            '
            'lblMutasiTitle
            '
            Me.lblMutasiTitle.AutoSize = False
            Me.lblMutasiTitle.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblMutasiTitle.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblMutasiTitle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59)
            Me.lblMutasiTitle.Name = "lblMutasiTitle"
            Me.lblMutasiTitle.Size = New System.Drawing.Size(300, 30)
            Me.lblMutasiTitle.TabIndex = 1
            Me.lblMutasiTitle.Text = "Mutasi Simpanan Terakhir"
            Me.lblMutasiTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            Me.lblMutasiTitle.UseMnemonic = False
            '
            'cardPinjamanAktif
            '
            Me.cardPinjamanAktif.BackColor = System.Drawing.Color.White
            Me.cardPinjamanAktif.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.cardPinjamanAktif.Controls.Add(Me.dgvActiveLoans)
            Me.cardPinjamanAktif.Controls.Add(Me.lblPinjamanAktifTitle)
            Me.cardPinjamanAktif.Dock = System.Windows.Forms.DockStyle.Fill
            Me.cardPinjamanAktif.Margin = New System.Windows.Forms.Padding(10, 0, 0, 0)
            Me.cardPinjamanAktif.Name = "cardPinjamanAktif"
            Me.cardPinjamanAktif.Padding = New System.Windows.Forms.Padding(16)
            Me.cardPinjamanAktif.TabIndex = 1
            '
            'dgvActiveLoans
            '
            Me.dgvActiveLoans.AllowUserToAddRows = False
            Me.dgvActiveLoans.AllowUserToDeleteRows = False
            Me.dgvActiveLoans.BackgroundColor = System.Drawing.Color.White
            Me.dgvActiveLoans.BorderStyle = System.Windows.Forms.BorderStyle.None
            Me.dgvActiveLoans.Dock = System.Windows.Forms.DockStyle.Fill
            Me.dgvActiveLoans.MultiSelect = False
            Me.dgvActiveLoans.Name = "dgvActiveLoans"
            Me.dgvActiveLoans.ReadOnly = True
            Me.dgvActiveLoans.RowHeadersVisible = False
            Me.dgvActiveLoans.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
            Me.dgvActiveLoans.TabIndex = 0
            '
            'lblPinjamanAktifTitle
            '
            Me.lblPinjamanAktifTitle.AutoSize = False
            Me.lblPinjamanAktifTitle.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblPinjamanAktifTitle.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblPinjamanAktifTitle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59)
            Me.lblPinjamanAktifTitle.Name = "lblPinjamanAktifTitle"
            Me.lblPinjamanAktifTitle.Size = New System.Drawing.Size(300, 30)
            Me.lblPinjamanAktifTitle.TabIndex = 1
            Me.lblPinjamanAktifTitle.Text = "Pinjaman Berjalan & Sisa Pokok"
            Me.lblPinjamanAktifTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            Me.lblPinjamanAktifTitle.UseMnemonic = False
            '
            'flpQuickActions
            '
            Me.flpQuickActions.Controls.Add(Me.lblActionTitle)
            Me.flpQuickActions.Controls.Add(Me.btnAddMember)
            Me.flpQuickActions.Controls.Add(Me.btnAddSimpanan)
            Me.flpQuickActions.Controls.Add(Me.btnAddPinjaman)
            Me.flpQuickActions.Controls.Add(Me.btnPayAngsuran)
            Me.flpQuickActions.Dock = System.Windows.Forms.DockStyle.Top
            Me.flpQuickActions.Name = "flpQuickActions"
            Me.flpQuickActions.Padding = New System.Windows.Forms.Padding(0, 10, 0, 10)
            Me.flpQuickActions.Size = New System.Drawing.Size(300, 64)
            Me.flpQuickActions.TabIndex = 1
            Me.flpQuickActions.WrapContents = False
            '
            'lblActionTitle
            '
            Me.lblActionTitle.Anchor = CType((System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.lblActionTitle.AutoSize = True
            Me.lblActionTitle.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblActionTitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
            Me.lblActionTitle.Margin = New System.Windows.Forms.Padding(0, 0, 14, 0)
            Me.lblActionTitle.Name = "lblActionTitle"
            Me.lblActionTitle.TabIndex = 0
            Me.lblActionTitle.Text = "AKSI CEPAT :"
            Me.lblActionTitle.UseMnemonic = False
            '
            'btnAddMember
            '
            Me.btnAddMember.Anchor = CType((System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.btnAddMember.AutoSize = True
            Me.btnAddMember.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
            Me.btnAddMember.BackColor = System.Drawing.Color.FromArgb(183, 28, 28)
            Me.btnAddMember.Cursor = System.Windows.Forms.Cursors.Hand
            Me.btnAddMember.FlatAppearance.BorderSize = 0
            Me.btnAddMember.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.btnAddMember.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnAddMember.ForeColor = System.Drawing.Color.White
            Me.btnAddMember.Margin = New System.Windows.Forms.Padding(0, 0, 10, 0)
            Me.btnAddMember.MinimumSize = New System.Drawing.Size(0, 38)
            Me.btnAddMember.Name = "btnAddMember"
            Me.btnAddMember.Padding = New System.Windows.Forms.Padding(12, 6, 12, 6)
            Me.btnAddMember.TabIndex = 1
            Me.btnAddMember.Text = "➕ Anggota Baru"
            Me.btnAddMember.UseVisualStyleBackColor = False
            '
            'btnAddSimpanan
            '
            Me.btnAddSimpanan.Anchor = CType((System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.btnAddSimpanan.AutoSize = True
            Me.btnAddSimpanan.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
            Me.btnAddSimpanan.BackColor = System.Drawing.Color.FromArgb(183, 28, 28)
            Me.btnAddSimpanan.Cursor = System.Windows.Forms.Cursors.Hand
            Me.btnAddSimpanan.FlatAppearance.BorderSize = 0
            Me.btnAddSimpanan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.btnAddSimpanan.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnAddSimpanan.ForeColor = System.Drawing.Color.White
            Me.btnAddSimpanan.Margin = New System.Windows.Forms.Padding(0, 0, 10, 0)
            Me.btnAddSimpanan.MinimumSize = New System.Drawing.Size(0, 38)
            Me.btnAddSimpanan.Name = "btnAddSimpanan"
            Me.btnAddSimpanan.Padding = New System.Windows.Forms.Padding(12, 6, 12, 6)
            Me.btnAddSimpanan.TabIndex = 2
            Me.btnAddSimpanan.Text = "💰 Setor Simpanan"
            Me.btnAddSimpanan.UseVisualStyleBackColor = False
            '
            'btnAddPinjaman
            '
            Me.btnAddPinjaman.Anchor = CType((System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.btnAddPinjaman.AutoSize = True
            Me.btnAddPinjaman.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
            Me.btnAddPinjaman.BackColor = System.Drawing.Color.White
            Me.btnAddPinjaman.Cursor = System.Windows.Forms.Cursors.Hand
            Me.btnAddPinjaman.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(183, 28, 28)
            Me.btnAddPinjaman.FlatAppearance.BorderSize = 1
            Me.btnAddPinjaman.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.btnAddPinjaman.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnAddPinjaman.ForeColor = System.Drawing.Color.FromArgb(183, 28, 28)
            Me.btnAddPinjaman.Margin = New System.Windows.Forms.Padding(0, 0, 10, 0)
            Me.btnAddPinjaman.MinimumSize = New System.Drawing.Size(0, 38)
            Me.btnAddPinjaman.Name = "btnAddPinjaman"
            Me.btnAddPinjaman.Padding = New System.Windows.Forms.Padding(12, 6, 12, 6)
            Me.btnAddPinjaman.TabIndex = 3
            Me.btnAddPinjaman.Text = "💳 Ajukan Pinjaman"
            Me.btnAddPinjaman.UseVisualStyleBackColor = False
            '
            'btnPayAngsuran
            '
            Me.btnPayAngsuran.Anchor = CType((System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.btnPayAngsuran.AutoSize = True
            Me.btnPayAngsuran.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
            Me.btnPayAngsuran.BackColor = System.Drawing.Color.White
            Me.btnPayAngsuran.Cursor = System.Windows.Forms.Cursors.Hand
            Me.btnPayAngsuran.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(183, 28, 28)
            Me.btnPayAngsuran.FlatAppearance.BorderSize = 1
            Me.btnPayAngsuran.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.btnPayAngsuran.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnPayAngsuran.ForeColor = System.Drawing.Color.FromArgb(183, 28, 28)
            Me.btnPayAngsuran.Margin = New System.Windows.Forms.Padding(0, 0, 10, 0)
            Me.btnPayAngsuran.MinimumSize = New System.Drawing.Size(0, 38)
            Me.btnPayAngsuran.Name = "btnPayAngsuran"
            Me.btnPayAngsuran.Padding = New System.Windows.Forms.Padding(12, 6, 12, 6)
            Me.btnPayAngsuran.TabIndex = 4
            Me.btnPayAngsuran.Text = "📝 Bayar Angsuran"
            Me.btnPayAngsuran.UseVisualStyleBackColor = False
            '
            'tlpCards
            '
            Me.tlpCards.ColumnCount = 4
            Me.tlpCards.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
            Me.tlpCards.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
            Me.tlpCards.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
            Me.tlpCards.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
            Me.tlpCards.Controls.Add(Me.cardAnggota, 0, 0)
            Me.tlpCards.Controls.Add(Me.cardSimpanan, 1, 0)
            Me.tlpCards.Controls.Add(Me.cardPinjaman, 2, 0)
            Me.tlpCards.Controls.Add(Me.cardSHU, 3, 0)
            Me.tlpCards.Dock = System.Windows.Forms.DockStyle.Top
            Me.tlpCards.Name = "tlpCards"
            Me.tlpCards.RowCount = 1
            Me.tlpCards.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
            Me.tlpCards.Size = New System.Drawing.Size(1002, 122)
            Me.tlpCards.TabIndex = 2
            '
            'cardAnggota
            '
            Me.cardAnggota.BackColor = System.Drawing.Color.White
            Me.cardAnggota.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.cardAnggota.Controls.Add(Me.lblAnggotaSub)
            Me.cardAnggota.Controls.Add(Me.lblAnggotaValue)
            Me.cardAnggota.Controls.Add(Me.lblAnggotaTitle)
            Me.cardAnggota.Controls.Add(Me.lblAnggotaIcon)
            Me.cardAnggota.Dock = System.Windows.Forms.DockStyle.Fill
            Me.cardAnggota.Margin = New System.Windows.Forms.Padding(0, 0, 12, 0)
            Me.cardAnggota.Name = "cardAnggota"
            Me.cardAnggota.Padding = New System.Windows.Forms.Padding(12, 10, 12, 8)
            Me.cardAnggota.TabIndex = 0
            '
            'lblAnggotaSub
            '
            Me.lblAnggotaSub.AutoSize = False
            Me.lblAnggotaSub.Dock = System.Windows.Forms.DockStyle.Fill
            Me.lblAnggotaSub.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblAnggotaSub.ForeColor = System.Drawing.Color.FromArgb(183, 28, 28)
            Me.lblAnggotaSub.Name = "lblAnggotaSub"
            Me.lblAnggotaSub.TabIndex = 0
            Me.lblAnggotaSub.Text = "Status: 100% Aktif"
            Me.lblAnggotaSub.TextAlign = System.Drawing.ContentAlignment.TopLeft
            Me.lblAnggotaSub.UseMnemonic = False
            '
            'lblAnggotaValue
            '
            Me.lblAnggotaValue.AutoSize = False
            Me.lblAnggotaValue.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblAnggotaValue.Font = New System.Drawing.Font("Segoe UI", 16!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblAnggotaValue.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59)
            Me.lblAnggotaValue.Name = "lblAnggotaValue"
            Me.lblAnggotaValue.Size = New System.Drawing.Size(150, 36)
            Me.lblAnggotaValue.TabIndex = 1
            Me.lblAnggotaValue.Text = "0 Orang"
            Me.lblAnggotaValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            Me.lblAnggotaValue.UseMnemonic = False
            '
            'lblAnggotaTitle
            '
            Me.lblAnggotaTitle.AutoSize = False
            Me.lblAnggotaTitle.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblAnggotaTitle.Font = New System.Drawing.Font("Segoe UI", 8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblAnggotaTitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
            Me.lblAnggotaTitle.Name = "lblAnggotaTitle"
            Me.lblAnggotaTitle.Size = New System.Drawing.Size(150, 22)
            Me.lblAnggotaTitle.TabIndex = 2
            Me.lblAnggotaTitle.Text = "TOTAL ANGGOTA"
            Me.lblAnggotaTitle.TextAlign = System.Drawing.ContentAlignment.BottomLeft
            Me.lblAnggotaTitle.UseMnemonic = False
            '
            'lblAnggotaIcon
            '
            Me.lblAnggotaIcon.AutoSize = False
            Me.lblAnggotaIcon.Dock = System.Windows.Forms.DockStyle.Left
            Me.lblAnggotaIcon.Font = New System.Drawing.Font("Segoe UI Emoji", 20!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblAnggotaIcon.ForeColor = System.Drawing.Color.FromArgb(183, 28, 28)
            Me.lblAnggotaIcon.Name = "lblAnggotaIcon"
            Me.lblAnggotaIcon.Size = New System.Drawing.Size(52, 80)
            Me.lblAnggotaIcon.TabIndex = 3
            Me.lblAnggotaIcon.Text = "👥"
            Me.lblAnggotaIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            Me.lblAnggotaIcon.UseMnemonic = False
            '
            'cardSimpanan
            '
            Me.cardSimpanan.BackColor = System.Drawing.Color.White
            Me.cardSimpanan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.cardSimpanan.Controls.Add(Me.lblSimpananSub)
            Me.cardSimpanan.Controls.Add(Me.lblSimpananValue)
            Me.cardSimpanan.Controls.Add(Me.lblSimpananTitle)
            Me.cardSimpanan.Controls.Add(Me.lblSimpananIcon)
            Me.cardSimpanan.Dock = System.Windows.Forms.DockStyle.Fill
            Me.cardSimpanan.Margin = New System.Windows.Forms.Padding(0, 0, 12, 0)
            Me.cardSimpanan.Name = "cardSimpanan"
            Me.cardSimpanan.Padding = New System.Windows.Forms.Padding(12, 10, 12, 8)
            Me.cardSimpanan.TabIndex = 1
            '
            'lblSimpananSub
            '
            Me.lblSimpananSub.AutoSize = False
            Me.lblSimpananSub.Dock = System.Windows.Forms.DockStyle.Fill
            Me.lblSimpananSub.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblSimpananSub.ForeColor = System.Drawing.Color.FromArgb(16, 185, 129)
            Me.lblSimpananSub.Name = "lblSimpananSub"
            Me.lblSimpananSub.TabIndex = 0
            Me.lblSimpananSub.Text = "Pokok, Wajib & Sukarela"
            Me.lblSimpananSub.TextAlign = System.Drawing.ContentAlignment.TopLeft
            Me.lblSimpananSub.UseMnemonic = False
            '
            'lblSimpananValue
            '
            Me.lblSimpananValue.AutoSize = False
            Me.lblSimpananValue.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblSimpananValue.Font = New System.Drawing.Font("Segoe UI", 16!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblSimpananValue.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59)
            Me.lblSimpananValue.Name = "lblSimpananValue"
            Me.lblSimpananValue.Size = New System.Drawing.Size(150, 36)
            Me.lblSimpananValue.TabIndex = 1
            Me.lblSimpananValue.Text = "Rp 0"
            Me.lblSimpananValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            Me.lblSimpananValue.UseMnemonic = False
            '
            'lblSimpananTitle
            '
            Me.lblSimpananTitle.AutoSize = False
            Me.lblSimpananTitle.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblSimpananTitle.Font = New System.Drawing.Font("Segoe UI", 8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblSimpananTitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
            Me.lblSimpananTitle.Name = "lblSimpananTitle"
            Me.lblSimpananTitle.Size = New System.Drawing.Size(150, 22)
            Me.lblSimpananTitle.TabIndex = 2
            Me.lblSimpananTitle.Text = "KAS & SIMPANAN"
            Me.lblSimpananTitle.TextAlign = System.Drawing.ContentAlignment.BottomLeft
            Me.lblSimpananTitle.UseMnemonic = False
            '
            'lblSimpananIcon
            '
            Me.lblSimpananIcon.AutoSize = False
            Me.lblSimpananIcon.Dock = System.Windows.Forms.DockStyle.Left
            Me.lblSimpananIcon.Font = New System.Drawing.Font("Segoe UI Emoji", 20!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblSimpananIcon.ForeColor = System.Drawing.Color.FromArgb(16, 185, 129)
            Me.lblSimpananIcon.Name = "lblSimpananIcon"
            Me.lblSimpananIcon.Size = New System.Drawing.Size(52, 80)
            Me.lblSimpananIcon.TabIndex = 3
            Me.lblSimpananIcon.Text = "💰"
            Me.lblSimpananIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            Me.lblSimpananIcon.UseMnemonic = False
            '
            'cardPinjaman
            '
            Me.cardPinjaman.BackColor = System.Drawing.Color.White
            Me.cardPinjaman.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.cardPinjaman.Controls.Add(Me.lblPinjamanSub)
            Me.cardPinjaman.Controls.Add(Me.lblPinjamanValue)
            Me.cardPinjaman.Controls.Add(Me.lblPinjamanTitle)
            Me.cardPinjaman.Controls.Add(Me.lblPinjamanIcon)
            Me.cardPinjaman.Dock = System.Windows.Forms.DockStyle.Fill
            Me.cardPinjaman.Margin = New System.Windows.Forms.Padding(0, 0, 12, 0)
            Me.cardPinjaman.Name = "cardPinjaman"
            Me.cardPinjaman.Padding = New System.Windows.Forms.Padding(12, 10, 12, 8)
            Me.cardPinjaman.TabIndex = 2
            '
            'lblPinjamanSub
            '
            Me.lblPinjamanSub.AutoSize = False
            Me.lblPinjamanSub.Dock = System.Windows.Forms.DockStyle.Fill
            Me.lblPinjamanSub.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblPinjamanSub.ForeColor = System.Drawing.Color.FromArgb(245, 158, 11)
            Me.lblPinjamanSub.Name = "lblPinjamanSub"
            Me.lblPinjamanSub.TabIndex = 0
            Me.lblPinjamanSub.Text = "0 Anggota Berjalan"
            Me.lblPinjamanSub.TextAlign = System.Drawing.ContentAlignment.TopLeft
            Me.lblPinjamanSub.UseMnemonic = False
            '
            'lblPinjamanValue
            '
            Me.lblPinjamanValue.AutoSize = False
            Me.lblPinjamanValue.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblPinjamanValue.Font = New System.Drawing.Font("Segoe UI", 16!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblPinjamanValue.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59)
            Me.lblPinjamanValue.Name = "lblPinjamanValue"
            Me.lblPinjamanValue.Size = New System.Drawing.Size(150, 36)
            Me.lblPinjamanValue.TabIndex = 1
            Me.lblPinjamanValue.Text = "Rp 0"
            Me.lblPinjamanValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            Me.lblPinjamanValue.UseMnemonic = False
            '
            'lblPinjamanTitle
            '
            Me.lblPinjamanTitle.AutoSize = False
            Me.lblPinjamanTitle.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblPinjamanTitle.Font = New System.Drawing.Font("Segoe UI", 8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblPinjamanTitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
            Me.lblPinjamanTitle.Name = "lblPinjamanTitle"
            Me.lblPinjamanTitle.Size = New System.Drawing.Size(150, 22)
            Me.lblPinjamanTitle.TabIndex = 2
            Me.lblPinjamanTitle.Text = "PINJAMAN BERJALAN"
            Me.lblPinjamanTitle.TextAlign = System.Drawing.ContentAlignment.BottomLeft
            Me.lblPinjamanTitle.UseMnemonic = False
            '
            'lblPinjamanIcon
            '
            Me.lblPinjamanIcon.AutoSize = False
            Me.lblPinjamanIcon.Dock = System.Windows.Forms.DockStyle.Left
            Me.lblPinjamanIcon.Font = New System.Drawing.Font("Segoe UI Emoji", 20!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblPinjamanIcon.ForeColor = System.Drawing.Color.FromArgb(245, 158, 11)
            Me.lblPinjamanIcon.Name = "lblPinjamanIcon"
            Me.lblPinjamanIcon.Size = New System.Drawing.Size(52, 80)
            Me.lblPinjamanIcon.TabIndex = 3
            Me.lblPinjamanIcon.Text = "💳"
            Me.lblPinjamanIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            Me.lblPinjamanIcon.UseMnemonic = False
            '
            'cardSHU
            '
            Me.cardSHU.BackColor = System.Drawing.Color.White
            Me.cardSHU.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.cardSHU.Controls.Add(Me.lblSHUSub)
            Me.cardSHU.Controls.Add(Me.lblSHUValue)
            Me.cardSHU.Controls.Add(Me.lblSHUTitle)
            Me.cardSHU.Controls.Add(Me.lblSHUIcon)
            Me.cardSHU.Dock = System.Windows.Forms.DockStyle.Fill
            Me.cardSHU.Margin = New System.Windows.Forms.Padding(0, 0, 0, 0)
            Me.cardSHU.Name = "cardSHU"
            Me.cardSHU.Padding = New System.Windows.Forms.Padding(12, 10, 12, 8)
            Me.cardSHU.TabIndex = 3
            '
            'lblSHUSub
            '
            Me.lblSHUSub.AutoSize = False
            Me.lblSHUSub.Dock = System.Windows.Forms.DockStyle.Fill
            Me.lblSHUSub.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblSHUSub.ForeColor = System.Drawing.Color.FromArgb(183, 28, 28)
            Me.lblSHUSub.Name = "lblSHUSub"
            Me.lblSHUSub.TabIndex = 0
            Me.lblSHUSub.Text = "Tahun Berjalan 2026"
            Me.lblSHUSub.TextAlign = System.Drawing.ContentAlignment.TopLeft
            Me.lblSHUSub.UseMnemonic = False
            '
            'lblSHUValue
            '
            Me.lblSHUValue.AutoSize = False
            Me.lblSHUValue.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblSHUValue.Font = New System.Drawing.Font("Segoe UI", 16!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblSHUValue.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59)
            Me.lblSHUValue.Name = "lblSHUValue"
            Me.lblSHUValue.Size = New System.Drawing.Size(150, 36)
            Me.lblSHUValue.TabIndex = 1
            Me.lblSHUValue.Text = "Rp 0"
            Me.lblSHUValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            Me.lblSHUValue.UseMnemonic = False
            '
            'lblSHUTitle
            '
            Me.lblSHUTitle.AutoSize = False
            Me.lblSHUTitle.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblSHUTitle.Font = New System.Drawing.Font("Segoe UI", 8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblSHUTitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
            Me.lblSHUTitle.Name = "lblSHUTitle"
            Me.lblSHUTitle.Size = New System.Drawing.Size(150, 22)
            Me.lblSHUTitle.TabIndex = 2
            Me.lblSHUTitle.Text = "ESTIMASI SHU"
            Me.lblSHUTitle.TextAlign = System.Drawing.ContentAlignment.BottomLeft
            Me.lblSHUTitle.UseMnemonic = False
            '
            'lblSHUIcon
            '
            Me.lblSHUIcon.AutoSize = False
            Me.lblSHUIcon.Dock = System.Windows.Forms.DockStyle.Left
            Me.lblSHUIcon.Font = New System.Drawing.Font("Segoe UI Emoji", 20!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblSHUIcon.ForeColor = System.Drawing.Color.FromArgb(183, 28, 28)
            Me.lblSHUIcon.Name = "lblSHUIcon"
            Me.lblSHUIcon.Size = New System.Drawing.Size(52, 80)
            Me.lblSHUIcon.TabIndex = 3
            Me.lblSHUIcon.Text = "📈"
            Me.lblSHUIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            Me.lblSHUIcon.UseMnemonic = False
            '
            'pnlHeader
            '
            Me.pnlHeader.BackColor = System.Drawing.Color.Transparent
            Me.pnlHeader.Controls.Add(Me.btnQuickRefresh)
            Me.pnlHeader.Controls.Add(Me.lblSubtitle)
            Me.pnlHeader.Controls.Add(Me.lblTitle)
            Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
            Me.pnlHeader.Name = "pnlHeader"
            Me.pnlHeader.Size = New System.Drawing.Size(1002, 72)
            Me.pnlHeader.TabIndex = 3
            '
            'btnQuickRefresh
            '
            Me.btnQuickRefresh.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.btnQuickRefresh.AutoSize = False
            Me.btnQuickRefresh.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
            Me.btnQuickRefresh.BackColor = System.Drawing.Color.White
            Me.btnQuickRefresh.Cursor = System.Windows.Forms.Cursors.Hand
            Me.btnQuickRefresh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(183, 28, 28)
            Me.btnQuickRefresh.FlatAppearance.BorderSize = 1
            Me.btnQuickRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.btnQuickRefresh.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnQuickRefresh.ForeColor = System.Drawing.Color.FromArgb(183, 28, 28)
            Me.btnQuickRefresh.Location = New System.Drawing.Point(852, 12)
            Me.btnQuickRefresh.Margin = New System.Windows.Forms.Padding(0)
            Me.btnQuickRefresh.MinimumSize = New System.Drawing.Size(0, 38)
            Me.btnQuickRefresh.Name = "btnQuickRefresh"
            Me.btnQuickRefresh.Padding = New System.Windows.Forms.Padding(12, 6, 12, 6)
            Me.btnQuickRefresh.Size = New System.Drawing.Size(150, 38)
            Me.btnQuickRefresh.TabIndex = 0
            Me.btnQuickRefresh.Text = "🔄 Refresh Data"
            Me.btnQuickRefresh.UseVisualStyleBackColor = False
            '
            'lblSubtitle
            '
            Me.lblSubtitle.AutoSize = False
            Me.lblSubtitle.Dock = System.Windows.Forms.DockStyle.Fill
            Me.lblSubtitle.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
            Me.lblSubtitle.Name = "lblSubtitle"
            Me.lblSubtitle.TabIndex = 1
            Me.lblSubtitle.Text = "Ikhtisar permodalan, perputaran simpan pinjam, dan kesehatan kas koperasi hari ini."
            Me.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.TopLeft
            Me.lblSubtitle.UseMnemonic = False
            '
            'lblTitle
            '
            Me.lblTitle.AutoSize = False
            Me.lblTitle.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 16!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblTitle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59)
            Me.lblTitle.Name = "lblTitle"
            Me.lblTitle.Size = New System.Drawing.Size(1002, 40)
            Me.lblTitle.TabIndex = 2
            Me.lblTitle.Text = "Dashboard Koperasi"
            Me.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            Me.lblTitle.UseMnemonic = False
            '
            'DashboardView
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.BackColor = System.Drawing.Color.FromArgb(248, 249, 250)
            Me.Padding = New System.Windows.Forms.Padding(24)
            Me.Size = New System.Drawing.Size(1050, 698)
            Me.Controls.Add(Me.tlpTables)
            Me.Controls.Add(Me.flpQuickActions)
            Me.Controls.Add(Me.tlpCards)
            Me.Controls.Add(Me.pnlHeader)
            Me.Name = "DashboardView"
            Me.pnlHeader.ResumeLayout(False)
            Me.cardSHU.ResumeLayout(False)
            Me.cardPinjaman.ResumeLayout(False)
            Me.cardSimpanan.ResumeLayout(False)
            Me.cardAnggota.ResumeLayout(False)
            Me.tlpCards.ResumeLayout(False)
            Me.tlpCards.PerformLayout()
            Me.flpQuickActions.ResumeLayout(False)
            Me.flpQuickActions.PerformLayout()
            Me.cardPinjamanAktif.ResumeLayout(False)
            Me.cardMutasi.ResumeLayout(False)
            Me.tlpTables.ResumeLayout(False)
            Me.tlpTables.PerformLayout()
            CType(Me.dgvRecentTransactions, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.dgvActiveLoans, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)

        End Sub

        Friend WithEvents tlpTables As System.Windows.Forms.TableLayoutPanel
        Friend WithEvents cardMutasi As System.Windows.Forms.Panel
        Friend WithEvents dgvRecentTransactions As System.Windows.Forms.DataGridView
        Friend WithEvents lblMutasiTitle As System.Windows.Forms.Label
        Friend WithEvents cardPinjamanAktif As System.Windows.Forms.Panel
        Friend WithEvents dgvActiveLoans As System.Windows.Forms.DataGridView
        Friend WithEvents lblPinjamanAktifTitle As System.Windows.Forms.Label
        Friend WithEvents flpQuickActions As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents lblActionTitle As System.Windows.Forms.Label
        Friend WithEvents btnAddMember As System.Windows.Forms.Button
        Friend WithEvents btnAddSimpanan As System.Windows.Forms.Button
        Friend WithEvents btnAddPinjaman As System.Windows.Forms.Button
        Friend WithEvents btnPayAngsuran As System.Windows.Forms.Button
        Friend WithEvents tlpCards As System.Windows.Forms.TableLayoutPanel
        Friend WithEvents cardAnggota As System.Windows.Forms.Panel
        Friend WithEvents lblAnggotaSub As System.Windows.Forms.Label
        Friend WithEvents lblAnggotaValue As System.Windows.Forms.Label
        Friend WithEvents lblAnggotaTitle As System.Windows.Forms.Label
        Friend WithEvents lblAnggotaIcon As System.Windows.Forms.Label
        Friend WithEvents cardSimpanan As System.Windows.Forms.Panel
        Friend WithEvents lblSimpananSub As System.Windows.Forms.Label
        Friend WithEvents lblSimpananValue As System.Windows.Forms.Label
        Friend WithEvents lblSimpananTitle As System.Windows.Forms.Label
        Friend WithEvents lblSimpananIcon As System.Windows.Forms.Label
        Friend WithEvents cardPinjaman As System.Windows.Forms.Panel
        Friend WithEvents lblPinjamanSub As System.Windows.Forms.Label
        Friend WithEvents lblPinjamanValue As System.Windows.Forms.Label
        Friend WithEvents lblPinjamanTitle As System.Windows.Forms.Label
        Friend WithEvents lblPinjamanIcon As System.Windows.Forms.Label
        Friend WithEvents cardSHU As System.Windows.Forms.Panel
        Friend WithEvents lblSHUSub As System.Windows.Forms.Label
        Friend WithEvents lblSHUValue As System.Windows.Forms.Label
        Friend WithEvents lblSHUTitle As System.Windows.Forms.Label
        Friend WithEvents lblSHUIcon As System.Windows.Forms.Label
        Friend WithEvents pnlHeader As System.Windows.Forms.Panel
        Friend WithEvents btnQuickRefresh As System.Windows.Forms.Button
        Friend WithEvents lblSubtitle As System.Windows.Forms.Label
        Friend WithEvents lblTitle As System.Windows.Forms.Label

    End Class
End Namespace
