Namespace Views
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class SimpananView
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
            pnlFormScroll = New Panel()
            tlpForm = New TableLayoutPanel()
            lblAnggota = New Label()
            cmbAnggota = New ComboBox()
            lblJenis = New Label()
            cmbJenisSimpanan = New ComboBox()
            lblTipe = New Label()
            cmbTipeTransaksi = New ComboBox()
            lblNominal = New Label()
            lblKeterangan = New Label()
            txtKeterangan = New TextBox()
            flpFormButtons = New FlowLayoutPanel()
            btnSubmit = New Button()
            numJumlah = New TextBox()
            lblFormTitle = New Label()
            cardRight = New Panel()
            dgvSimpanan = New DataGridView()
            flpFilter = New FlowLayoutPanel()
            lblFilterJenis = New Label()
            cmbFilterJenis = New ComboBox()
            lblSearchTrx = New Label()
            txtSearch = New TextBox()
            pnlSummary = New Panel()
            tlpSummary = New TableLayoutPanel()
            pnlMetricPokok = New Panel()
            lblValPokok = New Label()
            lblHdrPokok = New Label()
            pnlMetricWajib = New Panel()
            lblValWajib = New Label()
            lblHdrWajib = New Label()
            pnlMetricSukarela = New Panel()
            lblValSukarela = New Label()
            lblHdrSukarela = New Label()
            pnlMetricTotal = New Panel()
            lblValTotal = New Label()
            lblHdrTotal = New Label()
            pnlHeader = New Panel()
            lblSubtitle = New Label()
            lblTitle = New Label()
            tlpContent.SuspendLayout()
            cardForm.SuspendLayout()
            pnlFormScroll.SuspendLayout()
            tlpForm.SuspendLayout()
            flpFormButtons.SuspendLayout()
            cardRight.SuspendLayout()
            CType(dgvSimpanan, ComponentModel.ISupportInitialize).BeginInit()
            flpFilter.SuspendLayout()
            pnlSummary.SuspendLayout()
            tlpSummary.SuspendLayout()
            pnlMetricPokok.SuspendLayout()
            pnlMetricWajib.SuspendLayout()
            pnlMetricSukarela.SuspendLayout()
            pnlMetricTotal.SuspendLayout()
            pnlHeader.SuspendLayout()
            SuspendLayout()
            ' 
            ' tlpContent
            ' 
            tlpContent.ColumnCount = 2
            tlpContent.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 510.0F))
            tlpContent.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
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
            cardForm.Controls.Add(pnlFormScroll)
            cardForm.Controls.Add(lblFormTitle)
            cardForm.Dock = DockStyle.Fill
            cardForm.Location = New Point(0, 22)
            cardForm.Margin = New Padding(0, 0, 15, 0)
            cardForm.Name = "cardForm"
            cardForm.Padding = New Padding(30)
            cardForm.Size = New Size(495, 720)
            cardForm.TabIndex = 0
            ' 
            ' pnlFormScroll
            ' 
            pnlFormScroll.AutoScroll = True
            pnlFormScroll.Controls.Add(tlpForm)
            pnlFormScroll.Dock = DockStyle.Fill
            pnlFormScroll.Location = New Point(30, 75)
            pnlFormScroll.Margin = New Padding(4)
            pnlFormScroll.Name = "pnlFormScroll"
            pnlFormScroll.Size = New Size(433, 613)
            pnlFormScroll.TabIndex = 0
            ' 
            ' tlpForm
            ' 
            tlpForm.AutoSize = True
            tlpForm.AutoSizeMode = AutoSizeMode.GrowAndShrink
            tlpForm.ColumnCount = 1
            tlpForm.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            tlpForm.Controls.Add(lblAnggota, 0, 0)
            tlpForm.Controls.Add(cmbAnggota, 0, 1)
            tlpForm.Controls.Add(lblJenis, 0, 2)
            tlpForm.Controls.Add(cmbJenisSimpanan, 0, 3)
            tlpForm.Controls.Add(lblTipe, 0, 4)
            tlpForm.Controls.Add(cmbTipeTransaksi, 0, 5)
            tlpForm.Controls.Add(lblNominal, 0, 7)
            tlpForm.Controls.Add(lblKeterangan, 0, 10)
            tlpForm.Controls.Add(txtKeterangan, 0, 11)
            tlpForm.Controls.Add(flpFormButtons, 0, 12)
            tlpForm.Controls.Add(numJumlah, 0, 9)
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
            tlpForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 20.0F))
            tlpForm.RowStyles.Add(New RowStyle())
            tlpForm.RowStyles.Add(New RowStyle())
            tlpForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 20.0F))
            tlpForm.RowStyles.Add(New RowStyle())
            tlpForm.RowStyles.Add(New RowStyle())
            tlpForm.RowStyles.Add(New RowStyle())
            tlpForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 20.0F))
            tlpForm.Size = New Size(433, 508)
            tlpForm.TabIndex = 0
            ' 
            ' lblAnggota
            ' 
            lblAnggota.AutoSize = True
            lblAnggota.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblAnggota.ForeColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
            lblAnggota.Location = New Point(0, 18)
            lblAnggota.Margin = New Padding(0, 18, 0, 4)
            lblAnggota.Name = "lblAnggota"
            lblAnggota.Size = New Size(147, 25)
            lblAnggota.TabIndex = 0
            lblAnggota.Text = "Pilih Anggota *"
            lblAnggota.UseMnemonic = False
            ' 
            ' cmbAnggota
            ' 
            cmbAnggota.Dock = DockStyle.Fill
            cmbAnggota.DropDownStyle = ComboBoxStyle.DropDownList
            cmbAnggota.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
            cmbAnggota.FormattingEnabled = True
            cmbAnggota.Location = New Point(0, 47)
            cmbAnggota.Margin = New Padding(0)
            cmbAnggota.Name = "cmbAnggota"
            cmbAnggota.Size = New Size(433, 33)
            cmbAnggota.TabIndex = 1
            ' 
            ' lblJenis
            ' 
            lblJenis.AutoSize = True
            lblJenis.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblJenis.ForeColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
            lblJenis.Location = New Point(0, 98)
            lblJenis.Margin = New Padding(0, 18, 0, 4)
            lblJenis.Name = "lblJenis"
            lblJenis.Size = New Size(163, 25)
            lblJenis.TabIndex = 2
            lblJenis.Text = "Jenis Simpanan *"
            lblJenis.UseMnemonic = False
            ' 
            ' cmbJenisSimpanan
            ' 
            cmbJenisSimpanan.Dock = DockStyle.Fill
            cmbJenisSimpanan.DropDownStyle = ComboBoxStyle.DropDownList
            cmbJenisSimpanan.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
            cmbJenisSimpanan.FormattingEnabled = True
            cmbJenisSimpanan.Items.AddRange(New Object() {"Wajib", "Sukarela", "Pokok"})
            cmbJenisSimpanan.Location = New Point(0, 127)
            cmbJenisSimpanan.Margin = New Padding(0)
            cmbJenisSimpanan.Name = "cmbJenisSimpanan"
            cmbJenisSimpanan.Size = New Size(433, 33)
            cmbJenisSimpanan.TabIndex = 3
            ' 
            ' lblTipe
            ' 
            lblTipe.AutoSize = True
            lblTipe.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblTipe.ForeColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
            lblTipe.Location = New Point(0, 178)
            lblTipe.Margin = New Padding(0, 18, 0, 4)
            lblTipe.Name = "lblTipe"
            lblTipe.Size = New Size(151, 25)
            lblTipe.TabIndex = 4
            lblTipe.Text = "Tipe Transaksi *"
            lblTipe.UseMnemonic = False
            ' 
            ' cmbTipeTransaksi
            ' 
            cmbTipeTransaksi.Dock = DockStyle.Fill
            cmbTipeTransaksi.DropDownStyle = ComboBoxStyle.DropDownList
            cmbTipeTransaksi.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
            cmbTipeTransaksi.FormattingEnabled = True
            cmbTipeTransaksi.Items.AddRange(New Object() {"Setor (Menabung)", "Tarik (Penarikan)"})
            cmbTipeTransaksi.Location = New Point(0, 207)
            cmbTipeTransaksi.Margin = New Padding(0)
            cmbTipeTransaksi.Name = "cmbTipeTransaksi"
            cmbTipeTransaksi.Size = New Size(433, 33)
            cmbTipeTransaksi.TabIndex = 5
            ' 
            ' lblNominal
            ' 
            lblNominal.AutoSize = True
            lblNominal.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblNominal.ForeColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
            lblNominal.Location = New Point(0, 278)
            lblNominal.Margin = New Padding(0, 18, 0, 4)
            lblNominal.Name = "lblNominal"
            lblNominal.Size = New Size(232, 25)
            lblNominal.TabIndex = 6
            lblNominal.Text = "Nominal Transaksi (Rp) *"
            lblNominal.UseMnemonic = False
            ' 
            ' lblKeterangan
            ' 
            lblKeterangan.AutoSize = True
            lblKeterangan.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblKeterangan.ForeColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
            lblKeterangan.Location = New Point(0, 345)
            lblKeterangan.Margin = New Padding(0, 18, 0, 4)
            lblKeterangan.Name = "lblKeterangan"
            lblKeterangan.Size = New Size(201, 25)
            lblKeterangan.TabIndex = 8
            lblKeterangan.Text = "Keterangan / Catatan"
            lblKeterangan.UseMnemonic = False
            ' 
            ' txtKeterangan
            ' 
            txtKeterangan.Dock = DockStyle.Fill
            txtKeterangan.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
            txtKeterangan.Location = New Point(0, 374)
            txtKeterangan.Margin = New Padding(0)
            txtKeterangan.Name = "txtKeterangan"
            txtKeterangan.Size = New Size(433, 33)
            txtKeterangan.TabIndex = 9
            txtKeterangan.Text = "Setoran Simpanan Wajib Bulanan"
            ' 
            ' flpFormButtons
            ' 
            flpFormButtons.AutoSize = True
            flpFormButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink
            flpFormButtons.Controls.Add(btnSubmit)
            flpFormButtons.Dock = DockStyle.Fill
            flpFormButtons.Location = New Point(0, 431)
            flpFormButtons.Margin = New Padding(0, 24, 0, 0)
            flpFormButtons.Name = "flpFormButtons"
            flpFormButtons.Size = New Size(433, 57)
            flpFormButtons.TabIndex = 10
            ' 
            ' btnSubmit
            ' 
            btnSubmit.AutoSize = True
            btnSubmit.AutoSizeMode = AutoSizeMode.GrowAndShrink
            btnSubmit.BackColor = Color.FromArgb(CByte(183), CByte(28), CByte(28))
            btnSubmit.Cursor = Cursors.Hand
            btnSubmit.FlatAppearance.BorderSize = 0
            btnSubmit.FlatStyle = FlatStyle.Flat
            btnSubmit.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            btnSubmit.ForeColor = Color.White
            btnSubmit.Location = New Point(0, 0)
            btnSubmit.Margin = New Padding(0, 0, 15, 0)
            btnSubmit.MinimumSize = New Size(0, 57)
            btnSubmit.Name = "btnSubmit"
            btnSubmit.Padding = New Padding(18, 9, 18, 9)
            btnSubmit.Size = New Size(230, 57)
            btnSubmit.TabIndex = 0
            btnSubmit.Text = "💳 Proses Transaksi"
            btnSubmit.UseVisualStyleBackColor = False
            ' 
            ' numJumlah
            ' 
            tlpForm.SetColumnSpan(numJumlah, 2)
            numJumlah.Dock = DockStyle.Fill
            numJumlah.Location = New Point(3, 310)
            numJumlah.Name = "numJumlah"
            numJumlah.Size = New Size(427, 31)
            numJumlah.TabIndex = 11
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
            lblFormTitle.Text = "Form Transaksi Simpanan"
            lblFormTitle.TextAlign = ContentAlignment.MiddleLeft
            lblFormTitle.UseMnemonic = False
            ' 
            ' cardRight
            ' 
            cardRight.BackColor = Color.White
            cardRight.BorderStyle = BorderStyle.FixedSingle
            cardRight.Controls.Add(dgvSimpanan)
            cardRight.Controls.Add(flpFilter)
            cardRight.Dock = DockStyle.Fill
            cardRight.Location = New Point(525, 22)
            cardRight.Margin = New Padding(15, 0, 0, 0)
            cardRight.Name = "cardRight"
            cardRight.Padding = New Padding(24)
            cardRight.Size = New Size(978, 720)
            cardRight.TabIndex = 1
            ' 
            ' dgvSimpanan
            ' 
            dgvSimpanan.AllowUserToAddRows = False
            dgvSimpanan.AllowUserToDeleteRows = False
            dgvSimpanan.BackgroundColor = Color.White
            dgvSimpanan.BorderStyle = BorderStyle.None
            dgvSimpanan.ColumnHeadersHeight = 34
            dgvSimpanan.Dock = DockStyle.Fill
            dgvSimpanan.Location = New Point(24, 93)
            dgvSimpanan.Margin = New Padding(4)
            dgvSimpanan.MultiSelect = False
            dgvSimpanan.Name = "dgvSimpanan"
            dgvSimpanan.ReadOnly = True
            dgvSimpanan.RowHeadersVisible = False
            dgvSimpanan.RowHeadersWidth = 62
            dgvSimpanan.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            dgvSimpanan.Size = New Size(928, 601)
            dgvSimpanan.TabIndex = 0
            ' 
            ' flpFilter
            ' 
            flpFilter.Controls.Add(lblFilterJenis)
            flpFilter.Controls.Add(cmbFilterJenis)
            flpFilter.Controls.Add(lblSearchTrx)
            flpFilter.Controls.Add(txtSearch)
            flpFilter.Dock = DockStyle.Top
            flpFilter.Location = New Point(24, 24)
            flpFilter.Margin = New Padding(4)
            flpFilter.Name = "flpFilter"
            flpFilter.Padding = New Padding(0, 6, 0, 6)
            flpFilter.Size = New Size(928, 69)
            flpFilter.TabIndex = 1
            flpFilter.WrapContents = False
            ' 
            ' lblFilterJenis
            ' 
            lblFilterJenis.Anchor = AnchorStyles.Left
            lblFilterJenis.AutoSize = True
            lblFilterJenis.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblFilterJenis.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
            lblFilterJenis.Location = New Point(0, 10)
            lblFilterJenis.Margin = New Padding(0, 0, 9, 0)
            lblFilterJenis.Name = "lblFilterJenis"
            lblFilterJenis.Size = New Size(110, 25)
            lblFilterJenis.TabIndex = 0
            lblFilterJenis.Text = "Filter Jenis:"
            lblFilterJenis.UseMnemonic = False
            ' 
            ' cmbFilterJenis
            ' 
            cmbFilterJenis.Anchor = AnchorStyles.Left
            cmbFilterJenis.DropDownStyle = ComboBoxStyle.DropDownList
            cmbFilterJenis.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
            cmbFilterJenis.FormattingEnabled = True
            cmbFilterJenis.Items.AddRange(New Object() {"Semua Jenis", "Pokok", "Wajib", "Sukarela"})
            cmbFilterJenis.Location = New Point(119, 6)
            cmbFilterJenis.Margin = New Padding(0, 0, 24, 0)
            cmbFilterJenis.Name = "cmbFilterJenis"
            cmbFilterJenis.Size = New Size(208, 33)
            cmbFilterJenis.TabIndex = 1
            ' 
            ' lblSearchTrx
            ' 
            lblSearchTrx.Anchor = AnchorStyles.Left
            lblSearchTrx.AutoSize = True
            lblSearchTrx.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblSearchTrx.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
            lblSearchTrx.Location = New Point(351, 10)
            lblSearchTrx.Margin = New Padding(0, 0, 9, 0)
            lblSearchTrx.Name = "lblSearchTrx"
            lblSearchTrx.Size = New Size(79, 25)
            lblSearchTrx.TabIndex = 2
            lblSearchTrx.Text = "🔍 Cari:"
            lblSearchTrx.UseMnemonic = False
            ' 
            ' txtSearch
            ' 
            txtSearch.Anchor = AnchorStyles.Left
            txtSearch.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
            txtSearch.Location = New Point(439, 6)
            txtSearch.Margin = New Padding(0)
            txtSearch.Name = "txtSearch"
            txtSearch.Size = New Size(328, 33)
            txtSearch.TabIndex = 3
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
            tlpSummary.Controls.Add(pnlMetricPokok, 0, 0)
            tlpSummary.Controls.Add(pnlMetricWajib, 1, 0)
            tlpSummary.Controls.Add(pnlMetricSukarela, 2, 0)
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
            ' pnlMetricPokok
            ' 
            pnlMetricPokok.Controls.Add(lblValPokok)
            pnlMetricPokok.Controls.Add(lblHdrPokok)
            pnlMetricPokok.Dock = DockStyle.Fill
            pnlMetricPokok.Location = New Point(8, 8)
            pnlMetricPokok.Margin = New Padding(8)
            pnlMetricPokok.Name = "pnlMetricPokok"
            pnlMetricPokok.Size = New Size(348, 77)
            pnlMetricPokok.TabIndex = 0
            ' 
            ' lblValPokok
            ' 
            lblValPokok.Dock = DockStyle.Fill
            lblValPokok.Font = New Font("Segoe UI", 12.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblValPokok.ForeColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
            lblValPokok.Location = New Point(0, 30)
            lblValPokok.Margin = New Padding(4, 0, 4, 0)
            lblValPokok.Name = "lblValPokok"
            lblValPokok.Size = New Size(348, 47)
            lblValPokok.TabIndex = 0
            lblValPokok.Text = "Rp 0"
            lblValPokok.UseMnemonic = False
            ' 
            ' lblHdrPokok
            ' 
            lblHdrPokok.Dock = DockStyle.Top
            lblHdrPokok.Font = New Font("Segoe UI", 7.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblHdrPokok.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
            lblHdrPokok.Location = New Point(0, 0)
            lblHdrPokok.Margin = New Padding(4, 0, 4, 0)
            lblHdrPokok.Name = "lblHdrPokok"
            lblHdrPokok.Size = New Size(348, 30)
            lblHdrPokok.TabIndex = 1
            lblHdrPokok.Text = "SIMPANAN POKOK"
            lblHdrPokok.TextAlign = ContentAlignment.BottomLeft
            lblHdrPokok.UseMnemonic = False
            ' 
            ' pnlMetricWajib
            ' 
            pnlMetricWajib.Controls.Add(lblValWajib)
            pnlMetricWajib.Controls.Add(lblHdrWajib)
            pnlMetricWajib.Dock = DockStyle.Fill
            pnlMetricWajib.Location = New Point(372, 8)
            pnlMetricWajib.Margin = New Padding(8)
            pnlMetricWajib.Name = "pnlMetricWajib"
            pnlMetricWajib.Size = New Size(348, 77)
            pnlMetricWajib.TabIndex = 1
            ' 
            ' lblValWajib
            ' 
            lblValWajib.Dock = DockStyle.Fill
            lblValWajib.Font = New Font("Segoe UI", 12.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblValWajib.ForeColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
            lblValWajib.Location = New Point(0, 30)
            lblValWajib.Margin = New Padding(4, 0, 4, 0)
            lblValWajib.Name = "lblValWajib"
            lblValWajib.Size = New Size(348, 47)
            lblValWajib.TabIndex = 0
            lblValWajib.Text = "Rp 0"
            lblValWajib.UseMnemonic = False
            ' 
            ' lblHdrWajib
            ' 
            lblHdrWajib.Dock = DockStyle.Top
            lblHdrWajib.Font = New Font("Segoe UI", 7.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblHdrWajib.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
            lblHdrWajib.Location = New Point(0, 0)
            lblHdrWajib.Margin = New Padding(4, 0, 4, 0)
            lblHdrWajib.Name = "lblHdrWajib"
            lblHdrWajib.Size = New Size(348, 30)
            lblHdrWajib.TabIndex = 1
            lblHdrWajib.Text = "SIMPANAN WAJIB"
            lblHdrWajib.TextAlign = ContentAlignment.BottomLeft
            lblHdrWajib.UseMnemonic = False
            ' 
            ' pnlMetricSukarela
            ' 
            pnlMetricSukarela.Controls.Add(lblValSukarela)
            pnlMetricSukarela.Controls.Add(lblHdrSukarela)
            pnlMetricSukarela.Dock = DockStyle.Fill
            pnlMetricSukarela.Location = New Point(736, 8)
            pnlMetricSukarela.Margin = New Padding(8)
            pnlMetricSukarela.Name = "pnlMetricSukarela"
            pnlMetricSukarela.Size = New Size(348, 77)
            pnlMetricSukarela.TabIndex = 2
            ' 
            ' lblValSukarela
            ' 
            lblValSukarela.Dock = DockStyle.Fill
            lblValSukarela.Font = New Font("Segoe UI", 12.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblValSukarela.ForeColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
            lblValSukarela.Location = New Point(0, 30)
            lblValSukarela.Margin = New Padding(4, 0, 4, 0)
            lblValSukarela.Name = "lblValSukarela"
            lblValSukarela.Size = New Size(348, 47)
            lblValSukarela.TabIndex = 0
            lblValSukarela.Text = "Rp 0"
            lblValSukarela.UseMnemonic = False
            ' 
            ' lblHdrSukarela
            ' 
            lblHdrSukarela.Dock = DockStyle.Top
            lblHdrSukarela.Font = New Font("Segoe UI", 7.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblHdrSukarela.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
            lblHdrSukarela.Location = New Point(0, 0)
            lblHdrSukarela.Margin = New Padding(4, 0, 4, 0)
            lblHdrSukarela.Name = "lblHdrSukarela"
            lblHdrSukarela.Size = New Size(348, 30)
            lblHdrSukarela.TabIndex = 1
            lblHdrSukarela.Text = "SIMPANAN SUKARELA"
            lblHdrSukarela.TextAlign = ContentAlignment.BottomLeft
            lblHdrSukarela.UseMnemonic = False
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
            lblHdrTotal.Text = "TOTAL KAS SIMPANAN"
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
            lblSubtitle.Text = "Pencatatan setoran & penarikan Simpanan Pokok, Wajib, dan Sukarela secara akurat."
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
            lblTitle.Text = "Pengelolaan Simpanan Anggota"
            lblTitle.TextAlign = ContentAlignment.MiddleLeft
            lblTitle.UseMnemonic = False
            ' 
            ' SimpananView
            ' 
            AutoScaleDimensions = New SizeF(144.0F, 144.0F)
            AutoScaleMode = AutoScaleMode.Dpi
            BackColor = Color.FromArgb(CByte(248), CByte(249), CByte(250))
            Controls.Add(tlpContent)
            Controls.Add(pnlSummary)
            Controls.Add(pnlHeader)
            Margin = New Padding(4)
            Name = "SimpananView"
            Padding = New Padding(36)
            Size = New Size(1575, 1047)
            tlpContent.ResumeLayout(False)
            cardForm.ResumeLayout(False)
            pnlFormScroll.ResumeLayout(False)
            pnlFormScroll.PerformLayout()
            tlpForm.ResumeLayout(False)
            tlpForm.PerformLayout()
            flpFormButtons.ResumeLayout(False)
            flpFormButtons.PerformLayout()
            cardRight.ResumeLayout(False)
            CType(dgvSimpanan, ComponentModel.ISupportInitialize).EndInit()
            flpFilter.ResumeLayout(False)
            flpFilter.PerformLayout()
            pnlSummary.ResumeLayout(False)
            tlpSummary.ResumeLayout(False)
            pnlMetricPokok.ResumeLayout(False)
            pnlMetricWajib.ResumeLayout(False)
            pnlMetricSukarela.ResumeLayout(False)
            pnlMetricTotal.ResumeLayout(False)
            pnlHeader.ResumeLayout(False)
            ResumeLayout(False)

        End Sub

        Friend WithEvents tlpContent As System.Windows.Forms.TableLayoutPanel
        Friend WithEvents cardForm As System.Windows.Forms.Panel
        Friend WithEvents pnlFormScroll As System.Windows.Forms.Panel
        Friend WithEvents tlpForm As System.Windows.Forms.TableLayoutPanel
        Friend WithEvents lblAnggota As System.Windows.Forms.Label
        Friend WithEvents cmbAnggota As System.Windows.Forms.ComboBox
        Friend WithEvents lblJenis As System.Windows.Forms.Label
        Friend WithEvents cmbJenisSimpanan As System.Windows.Forms.ComboBox
        Friend WithEvents lblTipe As System.Windows.Forms.Label
        Friend WithEvents cmbTipeTransaksi As System.Windows.Forms.ComboBox
        Friend WithEvents lblNominal As System.Windows.Forms.Label
        Friend WithEvents lblKeterangan As System.Windows.Forms.Label
        Friend WithEvents txtKeterangan As System.Windows.Forms.TextBox
        Friend WithEvents flpFormButtons As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents btnSubmit As System.Windows.Forms.Button
        Friend WithEvents lblFormTitle As System.Windows.Forms.Label
        Friend WithEvents cardRight As System.Windows.Forms.Panel
        Friend WithEvents dgvSimpanan As System.Windows.Forms.DataGridView
        Friend WithEvents flpFilter As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents lblFilterJenis As System.Windows.Forms.Label
        Friend WithEvents cmbFilterJenis As System.Windows.Forms.ComboBox
        Friend WithEvents lblSearchTrx As System.Windows.Forms.Label
        Friend WithEvents txtSearch As System.Windows.Forms.TextBox
        Friend WithEvents pnlSummary As System.Windows.Forms.Panel
        Friend WithEvents tlpSummary As System.Windows.Forms.TableLayoutPanel
        Friend WithEvents pnlMetricPokok As System.Windows.Forms.Panel
        Friend WithEvents lblValPokok As System.Windows.Forms.Label
        Friend WithEvents lblHdrPokok As System.Windows.Forms.Label
        Friend WithEvents pnlMetricWajib As System.Windows.Forms.Panel
        Friend WithEvents lblValWajib As System.Windows.Forms.Label
        Friend WithEvents lblHdrWajib As System.Windows.Forms.Label
        Friend WithEvents pnlMetricSukarela As System.Windows.Forms.Panel
        Friend WithEvents lblValSukarela As System.Windows.Forms.Label
        Friend WithEvents lblHdrSukarela As System.Windows.Forms.Label
        Friend WithEvents pnlMetricTotal As System.Windows.Forms.Panel
        Friend WithEvents lblValTotal As System.Windows.Forms.Label
        Friend WithEvents lblHdrTotal As System.Windows.Forms.Label
        Friend WithEvents pnlHeader As System.Windows.Forms.Panel
        Friend WithEvents lblSubtitle As System.Windows.Forms.Label
        Friend WithEvents lblTitle As System.Windows.Forms.Label
        Friend WithEvents numJumlah As TextBox

    End Class
End Namespace
