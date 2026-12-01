Namespace Views
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class SHUView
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
            tlpContent = New TableLayoutPanel()
            cardForm = New Panel()
            pnlScroll = New Panel()
            tlpForm = New TableLayoutPanel()
            lblTahun = New Label()
            cmbTahunBuku = New ComboBox()
            lblTotalSHU = New Label()
            numTotalSHU = New NumericUpDown()
            lblJasaModal = New Label()
            numJasaModal = New NumericUpDown()
            lblJasaAnggota = New Label()
            numJasaAnggota = New NumericUpDown()
            lblDanaCadangan = New Label()
            numDanaCadangan = New NumericUpDown()
            lblDanaSosial = New Label()
            numDanaSosial = New NumericUpDown()
            btnHitung = New Button()
            btnCetakRekap = New Button()
            lblFormTitle = New Label()
            cardRight = New Panel()
            dgvSHU = New DataGridView()
            lblTableTitle = New Label()
            pnlSummary = New Panel()
            tlpSummary = New TableLayoutPanel()
            pnlMetricJasaModal = New Panel()
            lblValJasaModal = New Label()
            lblHdrJasaModal = New Label()
            pnlMetricJasaAnggota = New Panel()
            lblValJasaAnggota = New Label()
            lblHdrJasaAnggota = New Label()
            pnlMetricCadangan = New Panel()
            lblValCadangan = New Label()
            lblHdrCadangan = New Label()
            pnlMetricTotal = New Panel()
            lblValTotal = New Label()
            lblHdrTotal = New Label()
            pnlHeader = New Panel()
            lblSubtitle = New Label()
            lblTitle = New Label()
            AnggotaView1 = New AnggotaView()
            tlpContent.SuspendLayout()
            cardForm.SuspendLayout()
            pnlScroll.SuspendLayout()
            tlpForm.SuspendLayout()
            CType(numTotalSHU, ComponentModel.ISupportInitialize).BeginInit()
            CType(numJasaModal, ComponentModel.ISupportInitialize).BeginInit()
            CType(numJasaAnggota, ComponentModel.ISupportInitialize).BeginInit()
            CType(numDanaCadangan, ComponentModel.ISupportInitialize).BeginInit()
            CType(numDanaSosial, ComponentModel.ISupportInitialize).BeginInit()
            cardRight.SuspendLayout()
            CType(dgvSHU, ComponentModel.ISupportInitialize).BeginInit()
            pnlSummary.SuspendLayout()
            tlpSummary.SuspendLayout()
            pnlMetricJasaModal.SuspendLayout()
            pnlMetricJasaAnggota.SuspendLayout()
            pnlMetricCadangan.SuspendLayout()
            pnlMetricTotal.SuspendLayout()
            pnlHeader.SuspendLayout()
            SuspendLayout()
            ' 
            ' tlpContent
            ' 
            tlpContent.ColumnCount = 2
            tlpContent.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 510F))
            tlpContent.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
            tlpContent.Controls.Add(cardForm, 0, 0)
            tlpContent.Controls.Add(cardRight, 1, 0)
            tlpContent.Dock = DockStyle.Fill
            tlpContent.Location = New Point(36, 269)
            tlpContent.Margin = New Padding(4)
            tlpContent.Name = "tlpContent"
            tlpContent.Padding = New Padding(0, 22, 0, 0)
            tlpContent.RowCount = 1
            tlpContent.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
            tlpContent.Size = New Size(1503, 742)
            tlpContent.TabIndex = 0
            ' 
            ' cardForm
            ' 
            cardForm.BackColor = Color.White
            cardForm.BorderStyle = BorderStyle.FixedSingle
            cardForm.Controls.Add(pnlScroll)
            cardForm.Controls.Add(lblFormTitle)
            cardForm.Dock = DockStyle.Fill
            cardForm.Location = New Point(0, 22)
            cardForm.Margin = New Padding(0, 0, 15, 0)
            cardForm.Name = "cardForm"
            cardForm.Padding = New Padding(30)
            cardForm.Size = New Size(495, 720)
            cardForm.TabIndex = 0
            ' 
            ' pnlScroll
            ' 
            pnlScroll.AutoScroll = True
            pnlScroll.Controls.Add(tlpForm)
            pnlScroll.Dock = DockStyle.Fill
            pnlScroll.Location = New Point(30, 75)
            pnlScroll.Margin = New Padding(4)
            pnlScroll.Name = "pnlScroll"
            pnlScroll.Size = New Size(433, 613)
            pnlScroll.TabIndex = 0
            ' 
            ' tlpForm
            ' 
            tlpForm.AutoSize = True
            tlpForm.AutoSizeMode = AutoSizeMode.GrowAndShrink
            tlpForm.ColumnCount = 1
            tlpForm.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            tlpForm.Controls.Add(lblTahun, 0, 0)
            tlpForm.Controls.Add(cmbTahunBuku, 0, 1)
            tlpForm.Controls.Add(lblTotalSHU, 0, 2)
            tlpForm.Controls.Add(numTotalSHU, 0, 3)
            tlpForm.Controls.Add(lblJasaModal, 0, 4)
            tlpForm.Controls.Add(numJasaModal, 0, 5)
            tlpForm.Controls.Add(lblJasaAnggota, 0, 6)
            tlpForm.Controls.Add(numJasaAnggota, 0, 7)
            tlpForm.Controls.Add(lblDanaCadangan, 0, 8)
            tlpForm.Controls.Add(numDanaCadangan, 0, 9)
            tlpForm.Controls.Add(lblDanaSosial, 0, 10)
            tlpForm.Controls.Add(numDanaSosial, 0, 11)
            tlpForm.Controls.Add(btnHitung, 0, 12)
            tlpForm.Controls.Add(btnCetakRekap, 0, 13)
            tlpForm.Dock = DockStyle.Top
            tlpForm.Location = New Point(0, 0)
            tlpForm.Margin = New Padding(4)
            tlpForm.Name = "tlpForm"
            tlpForm.RowCount = 14
            tlpForm.RowStyles.Add(New RowStyle())
            tlpForm.RowStyles.Add(New RowStyle())
            tlpForm.RowStyles.Add(New RowStyle())
            tlpForm.RowStyles.Add(New RowStyle())
            tlpForm.RowStyles.Add(New RowStyle())
            tlpForm.RowStyles.Add(New RowStyle())
            tlpForm.RowStyles.Add(New RowStyle())
            tlpForm.RowStyles.Add(New RowStyle())
            tlpForm.RowStyles.Add(New RowStyle())
            tlpForm.RowStyles.Add(New RowStyle())
            tlpForm.RowStyles.Add(New RowStyle())
            tlpForm.RowStyles.Add(New RowStyle())
            tlpForm.RowStyles.Add(New RowStyle())
            tlpForm.RowStyles.Add(New RowStyle())
            tlpForm.Size = New Size(407, 644)
            tlpForm.TabIndex = 0
            ' 
            ' lblTahun
            ' 
            lblTahun.AutoSize = True
            lblTahun.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblTahun.ForeColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
            lblTahun.Location = New Point(0, 18)
            lblTahun.Margin = New Padding(0, 18, 0, 4)
            lblTahun.Name = "lblTahun"
            lblTahun.Size = New Size(158, 25)
            lblTahun.TabIndex = 0
            lblTahun.Text = "Tahun Buku RAT"
            lblTahun.UseMnemonic = False
            ' 
            ' cmbTahunBuku
            ' 
            cmbTahunBuku.Dock = DockStyle.Fill
            cmbTahunBuku.DropDownStyle = ComboBoxStyle.DropDownList
            cmbTahunBuku.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
            cmbTahunBuku.FormattingEnabled = True
            cmbTahunBuku.Items.AddRange(New Object() {"Tahun 2026 (Berjalan)", "Tahun 2025 (Tutup Buku)", "Tahun 2024"})
            cmbTahunBuku.Location = New Point(0, 47)
            cmbTahunBuku.Margin = New Padding(0)
            cmbTahunBuku.Name = "cmbTahunBuku"
            cmbTahunBuku.Size = New Size(407, 33)
            cmbTahunBuku.TabIndex = 1
            ' 
            ' lblTotalSHU
            ' 
            lblTotalSHU.AutoSize = True
            lblTotalSHU.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblTotalSHU.ForeColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
            lblTotalSHU.Location = New Point(0, 98)
            lblTotalSHU.Margin = New Padding(0, 18, 0, 4)
            lblTotalSHU.Name = "lblTotalSHU"
            lblTotalSHU.Size = New Size(298, 25)
            lblTotalSHU.TabIndex = 2
            lblTotalSHU.Text = "Total SHU Bersih Koperasi (Rp) *"
            lblTotalSHU.UseMnemonic = False
            ' 
            ' numTotalSHU
            ' 
            numTotalSHU.Dock = DockStyle.Fill
            numTotalSHU.Font = New Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            numTotalSHU.Increment = New Decimal(New Integer() {5000000, 0, 0, 0})
            numTotalSHU.Location = New Point(0, 127)
            numTotalSHU.Margin = New Padding(0)
            numTotalSHU.Maximum = New Decimal(New Integer() {1410065408, 2, 0, 0})
            numTotalSHU.Minimum = New Decimal(New Integer() {1000000, 0, 0, 0})
            numTotalSHU.Name = "numTotalSHU"
            numTotalSHU.Size = New Size(407, 35)
            numTotalSHU.TabIndex = 3
            numTotalSHU.ThousandsSeparator = True
            numTotalSHU.Value = New Decimal(New Integer() {120000000, 0, 0, 0})
            ' 
            ' lblJasaModal
            ' 
            lblJasaModal.AutoSize = True
            lblJasaModal.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblJasaModal.ForeColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
            lblJasaModal.Location = New Point(0, 180)
            lblJasaModal.Margin = New Padding(0, 18, 0, 4)
            lblJasaModal.Name = "lblJasaModal"
            lblJasaModal.Size = New Size(321, 25)
            lblJasaModal.TabIndex = 4
            lblJasaModal.Text = "Alokasi Jasa Modal / Simpanan (%)"
            lblJasaModal.UseMnemonic = False
            ' 
            ' numJasaModal
            ' 
            numJasaModal.Dock = DockStyle.Fill
            numJasaModal.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
            numJasaModal.Location = New Point(0, 209)
            numJasaModal.Margin = New Padding(0)
            numJasaModal.Name = "numJasaModal"
            numJasaModal.Size = New Size(407, 33)
            numJasaModal.TabIndex = 5
            numJasaModal.Value = New Decimal(New Integer() {40, 0, 0, 0})
            ' 
            ' lblJasaAnggota
            ' 
            lblJasaAnggota.AutoSize = True
            lblJasaAnggota.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblJasaAnggota.ForeColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
            lblJasaAnggota.Location = New Point(0, 260)
            lblJasaAnggota.Margin = New Padding(0, 18, 0, 4)
            lblJasaAnggota.Name = "lblJasaAnggota"
            lblJasaAnggota.Size = New Size(336, 25)
            lblJasaAnggota.TabIndex = 6
            lblJasaAnggota.Text = "Alokasi Jasa Anggota / Pinjaman (%)"
            lblJasaAnggota.UseMnemonic = False
            ' 
            ' numJasaAnggota
            ' 
            numJasaAnggota.Dock = DockStyle.Fill
            numJasaAnggota.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
            numJasaAnggota.Location = New Point(0, 289)
            numJasaAnggota.Margin = New Padding(0)
            numJasaAnggota.Name = "numJasaAnggota"
            numJasaAnggota.Size = New Size(407, 33)
            numJasaAnggota.TabIndex = 7
            numJasaAnggota.Value = New Decimal(New Integer() {20, 0, 0, 0})
            ' 
            ' lblDanaCadangan
            ' 
            lblDanaCadangan.AutoSize = True
            lblDanaCadangan.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblDanaCadangan.ForeColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
            lblDanaCadangan.Location = New Point(0, 340)
            lblDanaCadangan.Margin = New Padding(0, 18, 0, 4)
            lblDanaCadangan.Name = "lblDanaCadangan"
            lblDanaCadangan.Size = New Size(257, 25)
            lblDanaCadangan.TabIndex = 8
            lblDanaCadangan.Text = "Alokasi Dana Cadangan (%)"
            lblDanaCadangan.UseMnemonic = False
            ' 
            ' numDanaCadangan
            ' 
            numDanaCadangan.Dock = DockStyle.Fill
            numDanaCadangan.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
            numDanaCadangan.Location = New Point(0, 369)
            numDanaCadangan.Margin = New Padding(0)
            numDanaCadangan.Name = "numDanaCadangan"
            numDanaCadangan.Size = New Size(407, 33)
            numDanaCadangan.TabIndex = 9
            numDanaCadangan.Value = New Decimal(New Integer() {30, 0, 0, 0})
            ' 
            ' lblDanaSosial
            ' 
            lblDanaSosial.AutoSize = True
            lblDanaSosial.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblDanaSosial.ForeColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
            lblDanaSosial.Location = New Point(0, 420)
            lblDanaSosial.Margin = New Padding(0, 18, 0, 4)
            lblDanaSosial.Name = "lblDanaSosial"
            lblDanaSosial.Size = New Size(344, 25)
            lblDanaSosial.TabIndex = 10
            lblDanaSosial.Text = "Alokasi Dana Sosial & Pendidikan (%)"
            lblDanaSosial.UseMnemonic = False
            ' 
            ' numDanaSosial
            ' 
            numDanaSosial.Dock = DockStyle.Fill
            numDanaSosial.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
            numDanaSosial.Location = New Point(0, 449)
            numDanaSosial.Margin = New Padding(0)
            numDanaSosial.Name = "numDanaSosial"
            numDanaSosial.Size = New Size(407, 33)
            numDanaSosial.TabIndex = 11
            numDanaSosial.Value = New Decimal(New Integer() {10, 0, 0, 0})
            ' 
            ' btnHitung
            ' 
            btnHitung.AutoSizeMode = AutoSizeMode.GrowAndShrink
            btnHitung.BackColor = Color.FromArgb(CByte(183), CByte(28), CByte(28))
            btnHitung.Cursor = Cursors.Hand
            btnHitung.Dock = DockStyle.Fill
            btnHitung.FlatAppearance.BorderSize = 0
            btnHitung.FlatStyle = FlatStyle.Flat
            btnHitung.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            btnHitung.ForeColor = Color.White
            btnHitung.Location = New Point(0, 509)
            btnHitung.Margin = New Padding(0, 27, 0, 0)
            btnHitung.MinimumSize = New Size(0, 63)
            btnHitung.Name = "btnHitung"
            btnHitung.Padding = New Padding(18, 9, 18, 9)
            btnHitung.Size = New Size(407, 63)
            btnHitung.TabIndex = 12
            btnHitung.Text = "⚙️ Hitung Pembagian SHU"
            btnHitung.UseVisualStyleBackColor = False
            ' 
            ' btnCetakRekap
            ' 
            btnCetakRekap.AutoSizeMode = AutoSizeMode.GrowAndShrink
            btnCetakRekap.BackColor = Color.White
            btnCetakRekap.Cursor = Cursors.Hand
            btnCetakRekap.Dock = DockStyle.Fill
            btnCetakRekap.FlatAppearance.BorderColor = Color.FromArgb(CByte(183), CByte(28), CByte(28))
            btnCetakRekap.FlatStyle = FlatStyle.Flat
            btnCetakRekap.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            btnCetakRekap.ForeColor = Color.FromArgb(CByte(183), CByte(28), CByte(28))
            btnCetakRekap.Location = New Point(0, 584)
            btnCetakRekap.Margin = New Padding(0, 12, 0, 0)
            btnCetakRekap.MinimumSize = New Size(0, 60)
            btnCetakRekap.Name = "btnCetakRekap"
            btnCetakRekap.Padding = New Padding(18, 9, 18, 9)
            btnCetakRekap.Size = New Size(407, 60)
            btnCetakRekap.TabIndex = 13
            btnCetakRekap.Text = "🖨️ Cetak Berita Acara SHU"
            btnCetakRekap.UseVisualStyleBackColor = False
            ' 
            ' lblFormTitle
            ' 
            lblFormTitle.Dock = DockStyle.Top
            lblFormTitle.Font = New Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblFormTitle.ForeColor = Color.FromArgb(CByte(183), CByte(28), CByte(28))
            lblFormTitle.Location = New Point(30, 30)
            lblFormTitle.Margin = New Padding(4, 0, 4, 0)
            lblFormTitle.Name = "lblFormTitle"
            lblFormTitle.Size = New Size(433, 45)
            lblFormTitle.TabIndex = 1
            lblFormTitle.Text = "Parameter Perhitungan SHU"
            lblFormTitle.TextAlign = ContentAlignment.MiddleLeft
            lblFormTitle.UseMnemonic = False
            ' 
            ' cardRight
            ' 
            cardRight.BackColor = Color.White
            cardRight.BorderStyle = BorderStyle.FixedSingle
            cardRight.Controls.Add(dgvSHU)
            cardRight.Controls.Add(lblTableTitle)
            cardRight.Dock = DockStyle.Fill
            cardRight.Location = New Point(525, 22)
            cardRight.Margin = New Padding(15, 0, 0, 0)
            cardRight.Name = "cardRight"
            cardRight.Padding = New Padding(24)
            cardRight.Size = New Size(978, 720)
            cardRight.TabIndex = 1
            ' 
            ' dgvSHU
            ' 
            dgvSHU.AllowUserToAddRows = False
            dgvSHU.AllowUserToDeleteRows = False
            dgvSHU.BackgroundColor = Color.White
            dgvSHU.BorderStyle = BorderStyle.None
            dgvSHU.ColumnHeadersHeight = 34
            dgvSHU.Dock = DockStyle.Fill
            dgvSHU.Location = New Point(24, 69)
            dgvSHU.Margin = New Padding(4)
            dgvSHU.MultiSelect = False
            dgvSHU.Name = "dgvSHU"
            dgvSHU.ReadOnly = True
            dgvSHU.RowHeadersVisible = False
            dgvSHU.RowHeadersWidth = 62
            dgvSHU.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            dgvSHU.Size = New Size(928, 625)
            dgvSHU.TabIndex = 0
            ' 
            ' lblTableTitle
            ' 
            lblTableTitle.Dock = DockStyle.Top
            lblTableTitle.Font = New Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblTableTitle.ForeColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
            lblTableTitle.Location = New Point(24, 24)
            lblTableTitle.Margin = New Padding(4, 0, 4, 0)
            lblTableTitle.Name = "lblTableTitle"
            lblTableTitle.Size = New Size(928, 45)
            lblTableTitle.TabIndex = 1
            lblTableTitle.Text = "Daftar Rincian Hak SHU Per Anggota"
            lblTableTitle.TextAlign = ContentAlignment.MiddleLeft
            lblTableTitle.UseMnemonic = False
            ' 
            ' pnlSummary
            ' 
            pnlSummary.BackColor = Color.White
            pnlSummary.BorderStyle = BorderStyle.FixedSingle
            pnlSummary.Controls.Add(tlpSummary)
            pnlSummary.Dock = DockStyle.Top
            pnlSummary.Location = New Point(36, 144)
            pnlSummary.Margin = New Padding(4)
            pnlSummary.Name = "pnlSummary"
            pnlSummary.Padding = New Padding(22, 15, 22, 15)
            pnlSummary.Size = New Size(1503, 125)
            pnlSummary.TabIndex = 1
            ' 
            ' tlpSummary
            ' 
            tlpSummary.ColumnCount = 4
            tlpSummary.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
            tlpSummary.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
            tlpSummary.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
            tlpSummary.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
            tlpSummary.Controls.Add(pnlMetricJasaModal, 0, 0)
            tlpSummary.Controls.Add(pnlMetricJasaAnggota, 1, 0)
            tlpSummary.Controls.Add(pnlMetricCadangan, 2, 0)
            tlpSummary.Controls.Add(pnlMetricTotal, 3, 0)
            tlpSummary.Dock = DockStyle.Fill
            tlpSummary.Location = New Point(22, 15)
            tlpSummary.Margin = New Padding(4)
            tlpSummary.Name = "tlpSummary"
            tlpSummary.RowCount = 1
            tlpSummary.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
            tlpSummary.Size = New Size(1457, 93)
            tlpSummary.TabIndex = 0
            ' 
            ' pnlMetricJasaModal
            ' 
            pnlMetricJasaModal.Controls.Add(lblValJasaModal)
            pnlMetricJasaModal.Controls.Add(lblHdrJasaModal)
            pnlMetricJasaModal.Dock = DockStyle.Fill
            pnlMetricJasaModal.Location = New Point(8, 8)
            pnlMetricJasaModal.Margin = New Padding(8)
            pnlMetricJasaModal.Name = "pnlMetricJasaModal"
            pnlMetricJasaModal.Size = New Size(348, 77)
            pnlMetricJasaModal.TabIndex = 0
            ' 
            ' lblValJasaModal
            ' 
            lblValJasaModal.Dock = DockStyle.Fill
            lblValJasaModal.Font = New Font("Segoe UI", 12.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblValJasaModal.ForeColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
            lblValJasaModal.Location = New Point(0, 30)
            lblValJasaModal.Margin = New Padding(4, 0, 4, 0)
            lblValJasaModal.Name = "lblValJasaModal"
            lblValJasaModal.Size = New Size(348, 47)
            lblValJasaModal.TabIndex = 0
            lblValJasaModal.Text = "Rp 0"
            lblValJasaModal.UseMnemonic = False
            ' 
            ' lblHdrJasaModal
            ' 
            lblHdrJasaModal.Dock = DockStyle.Top
            lblHdrJasaModal.Font = New Font("Segoe UI", 7.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblHdrJasaModal.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
            lblHdrJasaModal.Location = New Point(0, 0)
            lblHdrJasaModal.Margin = New Padding(4, 0, 4, 0)
            lblHdrJasaModal.Name = "lblHdrJasaModal"
            lblHdrJasaModal.Size = New Size(348, 30)
            lblHdrJasaModal.TabIndex = 1
            lblHdrJasaModal.Text = "DANA JASA MODAL (40%)"
            lblHdrJasaModal.TextAlign = ContentAlignment.BottomLeft
            lblHdrJasaModal.UseMnemonic = False
            ' 
            ' pnlMetricJasaAnggota
            ' 
            pnlMetricJasaAnggota.Controls.Add(lblValJasaAnggota)
            pnlMetricJasaAnggota.Controls.Add(lblHdrJasaAnggota)
            pnlMetricJasaAnggota.Dock = DockStyle.Fill
            pnlMetricJasaAnggota.Location = New Point(372, 8)
            pnlMetricJasaAnggota.Margin = New Padding(8)
            pnlMetricJasaAnggota.Name = "pnlMetricJasaAnggota"
            pnlMetricJasaAnggota.Size = New Size(348, 77)
            pnlMetricJasaAnggota.TabIndex = 1
            ' 
            ' lblValJasaAnggota
            ' 
            lblValJasaAnggota.Dock = DockStyle.Fill
            lblValJasaAnggota.Font = New Font("Segoe UI", 12.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblValJasaAnggota.ForeColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
            lblValJasaAnggota.Location = New Point(0, 30)
            lblValJasaAnggota.Margin = New Padding(4, 0, 4, 0)
            lblValJasaAnggota.Name = "lblValJasaAnggota"
            lblValJasaAnggota.Size = New Size(348, 47)
            lblValJasaAnggota.TabIndex = 0
            lblValJasaAnggota.Text = "Rp 0"
            lblValJasaAnggota.UseMnemonic = False
            ' 
            ' lblHdrJasaAnggota
            ' 
            lblHdrJasaAnggota.Dock = DockStyle.Top
            lblHdrJasaAnggota.Font = New Font("Segoe UI", 7.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblHdrJasaAnggota.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
            lblHdrJasaAnggota.Location = New Point(0, 0)
            lblHdrJasaAnggota.Margin = New Padding(4, 0, 4, 0)
            lblHdrJasaAnggota.Name = "lblHdrJasaAnggota"
            lblHdrJasaAnggota.Size = New Size(348, 30)
            lblHdrJasaAnggota.TabIndex = 1
            lblHdrJasaAnggota.Text = "DANA JASA ANGGOTA (20%)"
            lblHdrJasaAnggota.TextAlign = ContentAlignment.BottomLeft
            lblHdrJasaAnggota.UseMnemonic = False
            ' 
            ' pnlMetricCadangan
            ' 
            pnlMetricCadangan.Controls.Add(lblValCadangan)
            pnlMetricCadangan.Controls.Add(lblHdrCadangan)
            pnlMetricCadangan.Dock = DockStyle.Fill
            pnlMetricCadangan.Location = New Point(736, 8)
            pnlMetricCadangan.Margin = New Padding(8)
            pnlMetricCadangan.Name = "pnlMetricCadangan"
            pnlMetricCadangan.Size = New Size(348, 77)
            pnlMetricCadangan.TabIndex = 2
            ' 
            ' lblValCadangan
            ' 
            lblValCadangan.Dock = DockStyle.Fill
            lblValCadangan.Font = New Font("Segoe UI", 12.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblValCadangan.ForeColor = Color.FromArgb(CByte(245), CByte(158), CByte(11))
            lblValCadangan.Location = New Point(0, 30)
            lblValCadangan.Margin = New Padding(4, 0, 4, 0)
            lblValCadangan.Name = "lblValCadangan"
            lblValCadangan.Size = New Size(348, 47)
            lblValCadangan.TabIndex = 0
            lblValCadangan.Text = "Rp 0"
            lblValCadangan.UseMnemonic = False
            ' 
            ' lblHdrCadangan
            ' 
            lblHdrCadangan.Dock = DockStyle.Top
            lblHdrCadangan.Font = New Font("Segoe UI", 7.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblHdrCadangan.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
            lblHdrCadangan.Location = New Point(0, 0)
            lblHdrCadangan.Margin = New Padding(4, 0, 4, 0)
            lblHdrCadangan.Name = "lblHdrCadangan"
            lblHdrCadangan.Size = New Size(348, 30)
            lblHdrCadangan.TabIndex = 1
            lblHdrCadangan.Text = "DANA CADANGAN (30%)"
            lblHdrCadangan.TextAlign = ContentAlignment.BottomLeft
            lblHdrCadangan.UseMnemonic = False
            ' 
            ' pnlMetricTotal
            ' 
            pnlMetricTotal.Controls.Add(lblValTotal)
            pnlMetricTotal.Controls.Add(lblHdrTotal)
            pnlMetricTotal.Dock = DockStyle.Fill
            pnlMetricTotal.Location = New Point(1100, 8)
            pnlMetricTotal.Margin = New Padding(8)
            pnlMetricTotal.Name = "pnlMetricTotal"
            pnlMetricTotal.Size = New Size(349, 77)
            pnlMetricTotal.TabIndex = 3
            ' 
            ' lblValTotal
            ' 
            lblValTotal.Dock = DockStyle.Fill
            lblValTotal.Font = New Font("Segoe UI", 12.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblValTotal.ForeColor = Color.FromArgb(CByte(183), CByte(28), CByte(28))
            lblValTotal.Location = New Point(0, 30)
            lblValTotal.Margin = New Padding(4, 0, 4, 0)
            lblValTotal.Name = "lblValTotal"
            lblValTotal.Size = New Size(349, 47)
            lblValTotal.TabIndex = 0
            lblValTotal.Text = "Rp 0"
            lblValTotal.UseMnemonic = False
            ' 
            ' lblHdrTotal
            ' 
            lblHdrTotal.Dock = DockStyle.Top
            lblHdrTotal.Font = New Font("Segoe UI", 7.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblHdrTotal.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
            lblHdrTotal.Location = New Point(0, 0)
            lblHdrTotal.Margin = New Padding(4, 0, 4, 0)
            lblHdrTotal.Name = "lblHdrTotal"
            lblHdrTotal.Size = New Size(349, 30)
            lblHdrTotal.TabIndex = 1
            lblHdrTotal.Text = "TOTAL SHU ANGGOTA"
            lblHdrTotal.TextAlign = ContentAlignment.BottomLeft
            lblHdrTotal.UseMnemonic = False
            ' 
            ' pnlHeader
            ' 
            pnlHeader.BackColor = Color.Transparent
            pnlHeader.Controls.Add(lblSubtitle)
            pnlHeader.Controls.Add(lblTitle)
            pnlHeader.Dock = DockStyle.Top
            pnlHeader.Location = New Point(36, 36)
            pnlHeader.Margin = New Padding(4)
            pnlHeader.Name = "pnlHeader"
            pnlHeader.Size = New Size(1503, 108)
            pnlHeader.TabIndex = 2
            ' 
            ' lblSubtitle
            ' 
            lblSubtitle.Dock = DockStyle.Fill
            lblSubtitle.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
            lblSubtitle.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
            lblSubtitle.Location = New Point(0, 60)
            lblSubtitle.Margin = New Padding(4, 0, 4, 0)
            lblSubtitle.Name = "lblSubtitle"
            lblSubtitle.Size = New Size(1503, 48)
            lblSubtitle.TabIndex = 0
            lblSubtitle.Text = "Distribusi pembagian keuntungan koperasi secara adil berdasarkan Jasa Modal dan Jasa Anggota."
            lblSubtitle.UseMnemonic = False
            ' 
            ' lblTitle
            ' 
            lblTitle.Dock = DockStyle.Top
            lblTitle.Font = New Font("Segoe UI", 16.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblTitle.ForeColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
            lblTitle.Location = New Point(0, 0)
            lblTitle.Margin = New Padding(4, 0, 4, 0)
            lblTitle.Name = "lblTitle"
            lblTitle.Size = New Size(1503, 60)
            lblTitle.TabIndex = 1
            lblTitle.Text = "Kalkulator & Pembagian Sisa Hasil Usaha (SHU)"
            lblTitle.TextAlign = ContentAlignment.MiddleLeft
            lblTitle.UseMnemonic = False
            ' 
            ' AnggotaView1
            ' 
            AnggotaView1.BackColor = Color.FromArgb(CByte(248), CByte(249), CByte(250))
            AnggotaView1.Location = New Point(0, 0)
            AnggotaView1.Margin = New Padding(4, 4, 4, 4)
            AnggotaView1.Name = "AnggotaView1"
            AnggotaView1.Padding = New Padding(36, 36, 36, 36)
            AnggotaView1.Size = New Size(2362, 1570)
            AnggotaView1.TabIndex = 3
            ' 
            ' SHUView
            ' 
            AutoScaleDimensions = New SizeF(144.0F, 144.0F)
            AutoScaleMode = AutoScaleMode.Dpi
            BackColor = Color.FromArgb(CByte(248), CByte(249), CByte(250))
            Controls.Add(AnggotaView1)
            Controls.Add(tlpContent)
            Controls.Add(pnlSummary)
            Controls.Add(pnlHeader)
            Margin = New Padding(4)
            Name = "SHUView"
            Padding = New Padding(36)
            Size = New Size(1575, 1047)
            tlpContent.ResumeLayout(False)
            cardForm.ResumeLayout(False)
            pnlScroll.ResumeLayout(False)
            pnlScroll.PerformLayout()
            tlpForm.ResumeLayout(False)
            tlpForm.PerformLayout()
            CType(numTotalSHU, ComponentModel.ISupportInitialize).EndInit()
            CType(numJasaModal, ComponentModel.ISupportInitialize).EndInit()
            CType(numJasaAnggota, ComponentModel.ISupportInitialize).EndInit()
            CType(numDanaCadangan, ComponentModel.ISupportInitialize).EndInit()
            CType(numDanaSosial, ComponentModel.ISupportInitialize).EndInit()
            cardRight.ResumeLayout(False)
            CType(dgvSHU, ComponentModel.ISupportInitialize).EndInit()
            pnlSummary.ResumeLayout(False)
            tlpSummary.ResumeLayout(False)
            pnlMetricJasaModal.ResumeLayout(False)
            pnlMetricJasaAnggota.ResumeLayout(False)
            pnlMetricCadangan.ResumeLayout(False)
            pnlMetricTotal.ResumeLayout(False)
            pnlHeader.ResumeLayout(False)
            ResumeLayout(False)

        End Sub

        Friend WithEvents tlpContent As System.Windows.Forms.TableLayoutPanel
        Friend WithEvents cardForm As System.Windows.Forms.Panel
        Friend WithEvents pnlScroll As System.Windows.Forms.Panel
        Friend WithEvents tlpForm As System.Windows.Forms.TableLayoutPanel
        Friend WithEvents lblTahun As System.Windows.Forms.Label
        Friend WithEvents cmbTahunBuku As System.Windows.Forms.ComboBox
        Friend WithEvents lblTotalSHU As System.Windows.Forms.Label
        Friend WithEvents numTotalSHU As System.Windows.Forms.NumericUpDown
        Friend WithEvents lblJasaModal As System.Windows.Forms.Label
        Friend WithEvents numJasaModal As System.Windows.Forms.NumericUpDown
        Friend WithEvents lblJasaAnggota As System.Windows.Forms.Label
        Friend WithEvents numJasaAnggota As System.Windows.Forms.NumericUpDown
        Friend WithEvents lblDanaCadangan As System.Windows.Forms.Label
        Friend WithEvents numDanaCadangan As System.Windows.Forms.NumericUpDown
        Friend WithEvents lblDanaSosial As System.Windows.Forms.Label
        Friend WithEvents numDanaSosial As System.Windows.Forms.NumericUpDown
        Friend WithEvents btnHitung As System.Windows.Forms.Button
        Friend WithEvents btnCetakRekap As System.Windows.Forms.Button
        Friend WithEvents lblFormTitle As System.Windows.Forms.Label
        Friend WithEvents cardRight As System.Windows.Forms.Panel
        Friend WithEvents dgvSHU As System.Windows.Forms.DataGridView
        Friend WithEvents lblTableTitle As System.Windows.Forms.Label
        Friend WithEvents pnlSummary As System.Windows.Forms.Panel
        Friend WithEvents tlpSummary As System.Windows.Forms.TableLayoutPanel
        Friend WithEvents pnlMetricJasaModal As System.Windows.Forms.Panel
        Friend WithEvents lblValJasaModal As System.Windows.Forms.Label
        Friend WithEvents lblHdrJasaModal As System.Windows.Forms.Label
        Friend WithEvents pnlMetricJasaAnggota As System.Windows.Forms.Panel
        Friend WithEvents lblValJasaAnggota As System.Windows.Forms.Label
        Friend WithEvents lblHdrJasaAnggota As System.Windows.Forms.Label
        Friend WithEvents pnlMetricCadangan As System.Windows.Forms.Panel
        Friend WithEvents lblValCadangan As System.Windows.Forms.Label
        Friend WithEvents lblHdrCadangan As System.Windows.Forms.Label
        Friend WithEvents pnlMetricTotal As System.Windows.Forms.Panel
        Friend WithEvents lblValTotal As System.Windows.Forms.Label
        Friend WithEvents lblHdrTotal As System.Windows.Forms.Label
        Friend WithEvents pnlHeader As System.Windows.Forms.Panel
        Friend WithEvents lblSubtitle As System.Windows.Forms.Label
        Friend WithEvents lblTitle As System.Windows.Forms.Label
        Friend WithEvents AnggotaView1 As AnggotaView

    End Class
End Namespace
