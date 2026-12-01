Namespace Views
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class PinjamanView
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
            lblAnggota = New Label()
            cmbAnggota = New ComboBox()
            lblPlafon = New Label()
            lblTenor = New Label()
            lblBunga = New Label()
            numTenor = New NumericUpDown()
            numBunga = New NumericUpDown()
            pnlSimulasi = New Panel()
            tlpSim = New TableLayoutPanel()
            lblSimTitle = New Label()
            lblRow1 = New Label()
            lblCalcBungaNominal = New Label()
            lblRow2 = New Label()
            lblCalcTotalKembali = New Label()
            lblRow3 = New Label()
            lblCalcAngsuranBulan = New Label()
            btnSubmitPinjaman = New Button()
            numPlafon = New TextBox()
            lblFormTitle = New Label()
            cardRight = New Panel()
            dgvPinjaman = New DataGridView()
            flpGridActions = New FlowLayoutPanel()
            btnApprove = New Button()
            btnTolak = New Button()
            flpFilter = New FlowLayoutPanel()
            lblFilterStatus = New Label()
            cmbFilterStatus = New ComboBox()
            lblSearch = New Label()
            txtSearch = New TextBox()
            pnlSummary = New Panel()
            tlpSummary = New TableLayoutPanel()
            pnlMetricDisalurkan = New Panel()
            lblValDisalurkan = New Label()
            lblHdrDisalurkan = New Label()
            pnlMetricPiutang = New Panel()
            lblValPiutang = New Label()
            lblHdrPiutang = New Label()
            pnlMetricFasilitas = New Panel()
            lblValFasilitas = New Label()
            lblHdrFasilitas = New Label()
            pnlHeader = New Panel()
            lblSubtitle = New Label()
            lblTitle = New Label()
            tlpContent.SuspendLayout()
            cardForm.SuspendLayout()
            pnlScroll.SuspendLayout()
            tlpForm.SuspendLayout()
            CType(numTenor, ComponentModel.ISupportInitialize).BeginInit()
            CType(numBunga, ComponentModel.ISupportInitialize).BeginInit()
            pnlSimulasi.SuspendLayout()
            tlpSim.SuspendLayout()
            cardRight.SuspendLayout()
            CType(dgvPinjaman, ComponentModel.ISupportInitialize).BeginInit()
            flpGridActions.SuspendLayout()
            flpFilter.SuspendLayout()
            pnlSummary.SuspendLayout()
            tlpSummary.SuspendLayout()
            pnlMetricDisalurkan.SuspendLayout()
            pnlMetricPiutang.SuspendLayout()
            pnlMetricFasilitas.SuspendLayout()
            pnlHeader.SuspendLayout()
            SuspendLayout()
            ' 
            ' tlpContent
            ' 
            tlpContent.ColumnCount = 2
            tlpContent.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 540F))
            tlpContent.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
            tlpContent.Controls.Add(cardForm, 0, 0)
            tlpContent.Controls.Add(cardRight, 1, 0)
            tlpContent.Dock = DockStyle.Fill
            tlpContent.Location = New Point(36, 269)
            tlpContent.Margin = New Padding(4)
            tlpContent.Name = "tlpContent"
            tlpContent.Padding = New Padding(0, 22, 0, 0)
            tlpContent.RowCount = 1
            tlpContent.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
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
            cardForm.Size = New Size(525, 720)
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
            pnlScroll.Size = New Size(463, 613)
            pnlScroll.TabIndex = 0
            ' 
            ' tlpForm
            ' 
            tlpForm.AutoSize = True
            tlpForm.AutoSizeMode = AutoSizeMode.GrowAndShrink
            tlpForm.ColumnCount = 2
            tlpForm.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
            tlpForm.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
            tlpForm.Controls.Add(lblAnggota, 0, 0)
            tlpForm.Controls.Add(cmbAnggota, 0, 1)
            tlpForm.Controls.Add(lblPlafon, 0, 3)
            tlpForm.Controls.Add(lblTenor, 0, 6)
            tlpForm.Controls.Add(lblBunga, 1, 6)
            tlpForm.Controls.Add(numTenor, 0, 7)
            tlpForm.Controls.Add(numBunga, 1, 7)
            tlpForm.Controls.Add(pnlSimulasi, 0, 8)
            tlpForm.Controls.Add(btnSubmitPinjaman, 0, 9)
            tlpForm.Controls.Add(numPlafon, 0, 5)
            tlpForm.Dock = DockStyle.Top
            tlpForm.Location = New Point(0, 0)
            tlpForm.Margin = New Padding(4)
            tlpForm.Name = "tlpForm"
            tlpForm.RowCount = 10
            tlpForm.RowStyles.Add(New RowStyle())
            tlpForm.RowStyles.Add(New RowStyle())
            tlpForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 20F))
            tlpForm.RowStyles.Add(New RowStyle())
            tlpForm.RowStyles.Add(New RowStyle())
            tlpForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 20F))
            tlpForm.RowStyles.Add(New RowStyle())
            tlpForm.RowStyles.Add(New RowStyle())
            tlpForm.RowStyles.Add(New RowStyle())
            tlpForm.RowStyles.Add(New RowStyle())
            tlpForm.Size = New Size(463, 567)
            tlpForm.TabIndex = 0
            ' 
            ' lblAnggota
            ' 
            lblAnggota.AutoSize = True
            tlpForm.SetColumnSpan(lblAnggota, 2)
            lblAnggota.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblAnggota.ForeColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
            lblAnggota.Location = New Point(0, 18)
            lblAnggota.Margin = New Padding(0, 18, 0, 4)
            lblAnggota.Name = "lblAnggota"
            lblAnggota.Size = New Size(239, 25)
            lblAnggota.TabIndex = 0
            lblAnggota.Text = "Pilih Anggota Peminjam *"
            lblAnggota.UseMnemonic = False
            ' 
            ' cmbAnggota
            ' 
            tlpForm.SetColumnSpan(cmbAnggota, 2)
            cmbAnggota.Dock = DockStyle.Fill
            cmbAnggota.DropDownStyle = ComboBoxStyle.DropDownList
            cmbAnggota.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
            cmbAnggota.FormattingEnabled = True
            cmbAnggota.Location = New Point(0, 47)
            cmbAnggota.Margin = New Padding(0)
            cmbAnggota.Name = "cmbAnggota"
            cmbAnggota.Size = New Size(463, 33)
            cmbAnggota.TabIndex = 1
            ' 
            ' lblPlafon
            ' 
            lblPlafon.AutoSize = True
            tlpForm.SetColumnSpan(lblPlafon, 2)
            lblPlafon.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblPlafon.ForeColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
            lblPlafon.Location = New Point(0, 118)
            lblPlafon.Margin = New Padding(0, 18, 0, 4)
            lblPlafon.Name = "lblPlafon"
            lblPlafon.Size = New Size(215, 25)
            lblPlafon.TabIndex = 2
            lblPlafon.Text = "Plafon Pinjaman (Rp) *"
            lblPlafon.UseMnemonic = False
            ' 
            ' lblTenor
            ' 
            lblTenor.AutoSize = True
            lblTenor.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblTenor.ForeColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
            lblTenor.Location = New Point(0, 185)
            lblTenor.Margin = New Padding(0, 18, 0, 4)
            lblTenor.Name = "lblTenor"
            lblTenor.Size = New Size(133, 25)
            lblTenor.TabIndex = 4
            lblTenor.Text = "Tenor (Bulan)"
            lblTenor.UseMnemonic = False
            ' 
            ' lblBunga
            ' 
            lblBunga.AutoSize = True
            lblBunga.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblBunga.ForeColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
            lblBunga.Location = New Point(240, 185)
            lblBunga.Margin = New Padding(9, 18, 0, 4)
            lblBunga.Name = "lblBunga"
            lblBunga.Size = New Size(189, 25)
            lblBunga.TabIndex = 5
            lblBunga.Text = "Bunga Flat / Bln (%)"
            lblBunga.UseMnemonic = False
            ' 
            ' numTenor
            ' 
            numTenor.Dock = DockStyle.Fill
            numTenor.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
            numTenor.Location = New Point(0, 214)
            numTenor.Margin = New Padding(0, 0, 9, 0)
            numTenor.Maximum = New Decimal(New Integer() {60, 0, 0, 0})
            numTenor.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
            numTenor.Name = "numTenor"
            numTenor.Size = New Size(222, 33)
            numTenor.TabIndex = 6
            numTenor.Value = New Decimal(New Integer() {12, 0, 0, 0})
            ' 
            ' numBunga
            ' 
            numBunga.DecimalPlaces = 1
            numBunga.Dock = DockStyle.Fill
            numBunga.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
            numBunga.Increment = New Decimal(New Integer() {1, 0, 0, 65536})
            numBunga.Location = New Point(240, 214)
            numBunga.Margin = New Padding(9, 0, 0, 0)
            numBunga.Maximum = New Decimal(New Integer() {100, 0, 0, 65536})
            numBunga.Minimum = New Decimal(New Integer() {5, 0, 0, 65536})
            numBunga.Name = "numBunga"
            numBunga.Size = New Size(223, 33)
            numBunga.TabIndex = 7
            numBunga.Value = New Decimal(New Integer() {10, 0, 0, 65536})
            ' 
            ' pnlSimulasi
            ' 
            pnlSimulasi.BackColor = Color.FromArgb(CByte(255), CByte(235), CByte(238))
            pnlSimulasi.BorderStyle = BorderStyle.FixedSingle
            tlpForm.SetColumnSpan(pnlSimulasi, 2)
            pnlSimulasi.Controls.Add(tlpSim)
            pnlSimulasi.Dock = DockStyle.Fill
            pnlSimulasi.Location = New Point(0, 271)
            pnlSimulasi.Margin = New Padding(0, 24, 0, 0)
            pnlSimulasi.MinimumSize = New Size(2, 209)
            pnlSimulasi.Name = "pnlSimulasi"
            pnlSimulasi.Padding = New Padding(18)
            pnlSimulasi.Size = New Size(463, 209)
            pnlSimulasi.TabIndex = 8
            ' 
            ' tlpSim
            ' 
            tlpSim.ColumnCount = 2
            tlpSim.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 55F))
            tlpSim.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 45F))
            tlpSim.Controls.Add(lblSimTitle, 0, 0)
            tlpSim.Controls.Add(lblRow1, 0, 1)
            tlpSim.Controls.Add(lblCalcBungaNominal, 1, 1)
            tlpSim.Controls.Add(lblRow2, 0, 2)
            tlpSim.Controls.Add(lblCalcTotalKembali, 1, 2)
            tlpSim.Controls.Add(lblRow3, 0, 3)
            tlpSim.Controls.Add(lblCalcAngsuranBulan, 1, 3)
            tlpSim.Dock = DockStyle.Fill
            tlpSim.Location = New Point(18, 18)
            tlpSim.Margin = New Padding(4)
            tlpSim.Name = "tlpSim"
            tlpSim.RowCount = 4
            tlpSim.RowStyles.Add(New RowStyle())
            tlpSim.RowStyles.Add(New RowStyle())
            tlpSim.RowStyles.Add(New RowStyle())
            tlpSim.RowStyles.Add(New RowStyle())
            tlpSim.Size = New Size(425, 171)
            tlpSim.TabIndex = 0
            ' 
            ' lblSimTitle
            ' 
            lblSimTitle.AutoSize = True
            tlpSim.SetColumnSpan(lblSimTitle, 2)
            lblSimTitle.Font = New Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblSimTitle.ForeColor = Color.FromArgb(CByte(183), CByte(28), CByte(28))
            lblSimTitle.Location = New Point(0, 4)
            lblSimTitle.Margin = New Padding(0, 4, 0, 4)
            lblSimTitle.Name = "lblSimTitle"
            lblSimTitle.Size = New Size(267, 21)
            lblSimTitle.TabIndex = 0
            lblSimTitle.Text = "SIMULASI ANGSURAN PINJAMAN"
            lblSimTitle.UseMnemonic = False
            ' 
            ' lblRow1
            ' 
            lblRow1.AutoSize = True
            lblRow1.Font = New Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
            lblRow1.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
            lblRow1.Location = New Point(0, 33)
            lblRow1.Margin = New Padding(0, 4, 0, 4)
            lblRow1.Name = "lblRow1"
            lblRow1.Size = New Size(104, 23)
            lblRow1.TabIndex = 1
            lblRow1.Text = "Bunga Total:"
            lblRow1.UseMnemonic = False
            ' 
            ' lblCalcBungaNominal
            ' 
            lblCalcBungaNominal.AutoSize = True
            lblCalcBungaNominal.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblCalcBungaNominal.ForeColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
            lblCalcBungaNominal.Location = New Point(233, 33)
            lblCalcBungaNominal.Margin = New Padding(0, 4, 0, 4)
            lblCalcBungaNominal.Name = "lblCalcBungaNominal"
            lblCalcBungaNominal.Size = New Size(52, 25)
            lblCalcBungaNominal.TabIndex = 2
            lblCalcBungaNominal.Text = "Rp 0"
            lblCalcBungaNominal.UseMnemonic = False
            ' 
            ' lblRow2
            ' 
            lblRow2.AutoSize = True
            lblRow2.Font = New Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
            lblRow2.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
            lblRow2.Location = New Point(0, 66)
            lblRow2.Margin = New Padding(0, 4, 0, 4)
            lblRow2.Name = "lblRow2"
            lblRow2.Size = New Size(163, 23)
            lblRow2.TabIndex = 3
            lblRow2.Text = "Total Pengembalian:"
            lblRow2.UseMnemonic = False
            ' 
            ' lblCalcTotalKembali
            ' 
            lblCalcTotalKembali.AutoSize = True
            lblCalcTotalKembali.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblCalcTotalKembali.ForeColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
            lblCalcTotalKembali.Location = New Point(233, 66)
            lblCalcTotalKembali.Margin = New Padding(0, 4, 0, 4)
            lblCalcTotalKembali.Name = "lblCalcTotalKembali"
            lblCalcTotalKembali.Size = New Size(52, 25)
            lblCalcTotalKembali.TabIndex = 4
            lblCalcTotalKembali.Text = "Rp 0"
            lblCalcTotalKembali.UseMnemonic = False
            ' 
            ' lblRow3
            ' 
            lblRow3.AutoSize = True
            lblRow3.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblRow3.ForeColor = Color.FromArgb(CByte(183), CByte(28), CByte(28))
            lblRow3.Location = New Point(0, 99)
            lblRow3.Margin = New Padding(0, 4, 0, 4)
            lblRow3.Name = "lblRow3"
            lblRow3.Size = New Size(173, 25)
            lblRow3.TabIndex = 5
            lblRow3.Text = "Angsuran / Bulan:"
            lblRow3.UseMnemonic = False
            ' 
            ' lblCalcAngsuranBulan
            ' 
            lblCalcAngsuranBulan.AutoSize = True
            lblCalcAngsuranBulan.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblCalcAngsuranBulan.ForeColor = Color.FromArgb(CByte(183), CByte(28), CByte(28))
            lblCalcAngsuranBulan.Location = New Point(233, 99)
            lblCalcAngsuranBulan.Margin = New Padding(0, 4, 0, 4)
            lblCalcAngsuranBulan.Name = "lblCalcAngsuranBulan"
            lblCalcAngsuranBulan.Size = New Size(66, 32)
            lblCalcAngsuranBulan.TabIndex = 6
            lblCalcAngsuranBulan.Text = "Rp 0"
            lblCalcAngsuranBulan.UseMnemonic = False
            ' 
            ' btnSubmitPinjaman
            ' 
            btnSubmitPinjaman.AutoSizeMode = AutoSizeMode.GrowAndShrink
            btnSubmitPinjaman.BackColor = Color.FromArgb(CByte(183), CByte(28), CByte(28))
            tlpForm.SetColumnSpan(btnSubmitPinjaman, 2)
            btnSubmitPinjaman.Cursor = Cursors.Hand
            btnSubmitPinjaman.Dock = DockStyle.Fill
            btnSubmitPinjaman.FlatAppearance.BorderSize = 0
            btnSubmitPinjaman.FlatStyle = FlatStyle.Flat
            btnSubmitPinjaman.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            btnSubmitPinjaman.ForeColor = Color.White
            btnSubmitPinjaman.Location = New Point(0, 504)
            btnSubmitPinjaman.Margin = New Padding(0, 24, 0, 0)
            btnSubmitPinjaman.MinimumSize = New Size(0, 63)
            btnSubmitPinjaman.Name = "btnSubmitPinjaman"
            btnSubmitPinjaman.Padding = New Padding(18, 9, 18, 9)
            btnSubmitPinjaman.Size = New Size(463, 63)
            btnSubmitPinjaman.TabIndex = 9
            btnSubmitPinjaman.Text = "📝 Ajukan Pinjaman"
            btnSubmitPinjaman.UseVisualStyleBackColor = False
            ' 
            ' numPlafon
            ' 
            tlpForm.SetColumnSpan(numPlafon, 2)
            numPlafon.Dock = DockStyle.Fill
            numPlafon.Location = New Point(3, 150)
            numPlafon.Name = "numPlafon"
            numPlafon.Size = New Size(457, 31)
            numPlafon.TabIndex = 3
            ' 
            ' lblFormTitle
            ' 
            lblFormTitle.Dock = DockStyle.Top
            lblFormTitle.Font = New Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblFormTitle.ForeColor = Color.FromArgb(CByte(183), CByte(28), CByte(28))
            lblFormTitle.Location = New Point(30, 30)
            lblFormTitle.Margin = New Padding(4, 0, 4, 0)
            lblFormTitle.Name = "lblFormTitle"
            lblFormTitle.Size = New Size(463, 45)
            lblFormTitle.TabIndex = 1
            lblFormTitle.Text = "Form Pengajuan Pinjaman"
            lblFormTitle.TextAlign = ContentAlignment.MiddleLeft
            lblFormTitle.UseMnemonic = False
            ' 
            ' cardRight
            ' 
            cardRight.BackColor = Color.White
            cardRight.BorderStyle = BorderStyle.FixedSingle
            cardRight.Controls.Add(dgvPinjaman)
            cardRight.Controls.Add(flpGridActions)
            cardRight.Controls.Add(flpFilter)
            cardRight.Dock = DockStyle.Fill
            cardRight.Location = New Point(555, 22)
            cardRight.Margin = New Padding(15, 0, 0, 0)
            cardRight.Name = "cardRight"
            cardRight.Padding = New Padding(24)
            cardRight.Size = New Size(948, 720)
            cardRight.TabIndex = 1
            ' 
            ' dgvPinjaman
            ' 
            dgvPinjaman.AllowUserToAddRows = False
            dgvPinjaman.AllowUserToDeleteRows = False
            dgvPinjaman.BackgroundColor = Color.White
            dgvPinjaman.BorderStyle = BorderStyle.None
            dgvPinjaman.ColumnHeadersHeight = 34
            dgvPinjaman.Dock = DockStyle.Fill
            dgvPinjaman.Location = New Point(24, 93)
            dgvPinjaman.Margin = New Padding(4)
            dgvPinjaman.MultiSelect = False
            dgvPinjaman.Name = "dgvPinjaman"
            dgvPinjaman.ReadOnly = True
            dgvPinjaman.RowHeadersVisible = False
            dgvPinjaman.RowHeadersWidth = 62
            dgvPinjaman.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            dgvPinjaman.Size = New Size(898, 526)
            dgvPinjaman.TabIndex = 0
            ' 
            ' flpGridActions
            ' 
            flpGridActions.Controls.Add(btnApprove)
            flpGridActions.Controls.Add(btnTolak)
            flpGridActions.Dock = DockStyle.Bottom
            flpGridActions.Location = New Point(24, 619)
            flpGridActions.Margin = New Padding(4)
            flpGridActions.Name = "flpGridActions"
            flpGridActions.Padding = New Padding(0, 12, 0, 0)
            flpGridActions.Size = New Size(898, 75)
            flpGridActions.TabIndex = 1
            flpGridActions.WrapContents = False
            ' 
            ' btnApprove
            ' 
            btnApprove.AutoSize = True
            btnApprove.AutoSizeMode = AutoSizeMode.GrowAndShrink
            btnApprove.BackColor = Color.FromArgb(CByte(183), CByte(28), CByte(28))
            btnApprove.Cursor = Cursors.Hand
            btnApprove.FlatAppearance.BorderSize = 0
            btnApprove.FlatStyle = FlatStyle.Flat
            btnApprove.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            btnApprove.ForeColor = Color.White
            btnApprove.Location = New Point(0, 12)
            btnApprove.Margin = New Padding(0, 0, 15, 0)
            btnApprove.MinimumSize = New Size(0, 57)
            btnApprove.Name = "btnApprove"
            btnApprove.Padding = New Padding(18, 9, 18, 9)
            btnApprove.Size = New Size(147, 57)
            btnApprove.TabIndex = 0
            btnApprove.Text = "✅ Setujui"
            btnApprove.UseVisualStyleBackColor = False
            ' 
            ' btnTolak
            ' 
            btnTolak.AutoSize = True
            btnTolak.AutoSizeMode = AutoSizeMode.GrowAndShrink
            btnTolak.BackColor = Color.FromArgb(CByte(183), CByte(28), CByte(28))
            btnTolak.Cursor = Cursors.Hand
            btnTolak.FlatAppearance.BorderColor = Color.FromArgb(CByte(226), CByte(232), CByte(240))
            btnTolak.FlatStyle = FlatStyle.Flat
            btnTolak.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            btnTolak.ForeColor = Color.White
            btnTolak.Location = New Point(162, 12)
            btnTolak.Margin = New Padding(0, 0, 15, 0)
            btnTolak.MinimumSize = New Size(0, 57)
            btnTolak.Name = "btnTolak"
            btnTolak.Padding = New Padding(18, 9, 18, 9)
            btnTolak.Size = New Size(248, 58)
            btnTolak.TabIndex = 1
            btnTolak.Text = "❌ Tolak Pengajuan"
            btnTolak.UseVisualStyleBackColor = False
            ' 
            ' flpFilter
            ' 
            flpFilter.Controls.Add(lblFilterStatus)
            flpFilter.Controls.Add(cmbFilterStatus)
            flpFilter.Controls.Add(lblSearch)
            flpFilter.Controls.Add(txtSearch)
            flpFilter.Dock = DockStyle.Top
            flpFilter.Location = New Point(24, 24)
            flpFilter.Margin = New Padding(4)
            flpFilter.Name = "flpFilter"
            flpFilter.Padding = New Padding(0, 6, 0, 6)
            flpFilter.Size = New Size(898, 69)
            flpFilter.TabIndex = 2
            flpFilter.WrapContents = False
            ' 
            ' lblFilterStatus
            ' 
            lblFilterStatus.Anchor = AnchorStyles.Left
            lblFilterStatus.AutoSize = True
            lblFilterStatus.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblFilterStatus.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
            lblFilterStatus.Location = New Point(0, 10)
            lblFilterStatus.Margin = New Padding(0, 0, 9, 0)
            lblFilterStatus.Name = "lblFilterStatus"
            lblFilterStatus.Size = New Size(72, 25)
            lblFilterStatus.TabIndex = 0
            lblFilterStatus.Text = "Status:"
            lblFilterStatus.UseMnemonic = False
            ' 
            ' cmbFilterStatus
            ' 
            cmbFilterStatus.Anchor = AnchorStyles.Left
            cmbFilterStatus.DropDownStyle = ComboBoxStyle.DropDownList
            cmbFilterStatus.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
            cmbFilterStatus.FormattingEnabled = True
            cmbFilterStatus.Items.AddRange(New Object() {"Semua", "Berjalan", "Menunggu Persetujuan", "Lunas", "Ditolak"})
            cmbFilterStatus.Location = New Point(81, 6)
            cmbFilterStatus.Margin = New Padding(0, 0, 24, 0)
            cmbFilterStatus.Name = "cmbFilterStatus"
            cmbFilterStatus.Size = New Size(268, 33)
            cmbFilterStatus.TabIndex = 1
            ' 
            ' lblSearch
            ' 
            lblSearch.Anchor = AnchorStyles.Left
            lblSearch.AutoSize = True
            lblSearch.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblSearch.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
            lblSearch.Location = New Point(373, 10)
            lblSearch.Margin = New Padding(0, 0, 9, 0)
            lblSearch.Name = "lblSearch"
            lblSearch.Size = New Size(79, 25)
            lblSearch.TabIndex = 2
            lblSearch.Text = "🔍 Cari:"
            lblSearch.UseMnemonic = False
            ' 
            ' txtSearch
            ' 
            txtSearch.Anchor = AnchorStyles.Left
            txtSearch.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
            txtSearch.Location = New Point(461, 6)
            txtSearch.Margin = New Padding(0)
            txtSearch.Name = "txtSearch"
            txtSearch.Size = New Size(298, 33)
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
            tlpSummary.ColumnCount = 3
            tlpSummary.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 35F))
            tlpSummary.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 35F))
            tlpSummary.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 30F))
            tlpSummary.Controls.Add(pnlMetricDisalurkan, 0, 0)
            tlpSummary.Controls.Add(pnlMetricPiutang, 1, 0)
            tlpSummary.Controls.Add(pnlMetricFasilitas, 2, 0)
            tlpSummary.Dock = DockStyle.Fill
            tlpSummary.Location = New Point(22, 15)
            tlpSummary.Margin = New Padding(4)
            tlpSummary.Name = "tlpSummary"
            tlpSummary.RowCount = 1
            tlpSummary.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
            tlpSummary.Size = New Size(1457, 93)
            tlpSummary.TabIndex = 0
            ' 
            ' pnlMetricDisalurkan
            ' 
            pnlMetricDisalurkan.Controls.Add(lblValDisalurkan)
            pnlMetricDisalurkan.Controls.Add(lblHdrDisalurkan)
            pnlMetricDisalurkan.Dock = DockStyle.Fill
            pnlMetricDisalurkan.Location = New Point(8, 8)
            pnlMetricDisalurkan.Margin = New Padding(8)
            pnlMetricDisalurkan.Name = "pnlMetricDisalurkan"
            pnlMetricDisalurkan.Size = New Size(493, 77)
            pnlMetricDisalurkan.TabIndex = 0
            ' 
            ' lblValDisalurkan
            ' 
            lblValDisalurkan.Dock = DockStyle.Fill
            lblValDisalurkan.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblValDisalurkan.ForeColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
            lblValDisalurkan.Location = New Point(0, 30)
            lblValDisalurkan.Margin = New Padding(4, 0, 4, 0)
            lblValDisalurkan.Name = "lblValDisalurkan"
            lblValDisalurkan.Size = New Size(493, 47)
            lblValDisalurkan.TabIndex = 0
            lblValDisalurkan.Text = "Rp 0"
            lblValDisalurkan.UseMnemonic = False
            ' 
            ' lblHdrDisalurkan
            ' 
            lblHdrDisalurkan.Dock = DockStyle.Top
            lblHdrDisalurkan.Font = New Font("Segoe UI", 7.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblHdrDisalurkan.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
            lblHdrDisalurkan.Location = New Point(0, 0)
            lblHdrDisalurkan.Margin = New Padding(4, 0, 4, 0)
            lblHdrDisalurkan.Name = "lblHdrDisalurkan"
            lblHdrDisalurkan.Size = New Size(493, 30)
            lblHdrDisalurkan.TabIndex = 1
            lblHdrDisalurkan.Text = "TOTAL PLAFON DISALURKAN"
            lblHdrDisalurkan.TextAlign = ContentAlignment.BottomLeft
            lblHdrDisalurkan.UseMnemonic = False
            ' 
            ' pnlMetricPiutang
            ' 
            pnlMetricPiutang.Controls.Add(lblValPiutang)
            pnlMetricPiutang.Controls.Add(lblHdrPiutang)
            pnlMetricPiutang.Dock = DockStyle.Fill
            pnlMetricPiutang.Location = New Point(517, 8)
            pnlMetricPiutang.Margin = New Padding(8)
            pnlMetricPiutang.Name = "pnlMetricPiutang"
            pnlMetricPiutang.Size = New Size(493, 77)
            pnlMetricPiutang.TabIndex = 1
            ' 
            ' lblValPiutang
            ' 
            lblValPiutang.Dock = DockStyle.Fill
            lblValPiutang.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblValPiutang.ForeColor = Color.FromArgb(CByte(183), CByte(28), CByte(28))
            lblValPiutang.Location = New Point(0, 30)
            lblValPiutang.Margin = New Padding(4, 0, 4, 0)
            lblValPiutang.Name = "lblValPiutang"
            lblValPiutang.Size = New Size(493, 47)
            lblValPiutang.TabIndex = 0
            lblValPiutang.Text = "Rp 0"
            lblValPiutang.UseMnemonic = False
            ' 
            ' lblHdrPiutang
            ' 
            lblHdrPiutang.Dock = DockStyle.Top
            lblHdrPiutang.Font = New Font("Segoe UI", 7.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblHdrPiutang.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
            lblHdrPiutang.Location = New Point(0, 0)
            lblHdrPiutang.Margin = New Padding(4, 0, 4, 0)
            lblHdrPiutang.Name = "lblHdrPiutang"
            lblHdrPiutang.Size = New Size(493, 30)
            lblHdrPiutang.TabIndex = 1
            lblHdrPiutang.Text = "SISA PIUTANG BERJALAN"
            lblHdrPiutang.TextAlign = ContentAlignment.BottomLeft
            lblHdrPiutang.UseMnemonic = False
            ' 
            ' pnlMetricFasilitas
            ' 
            pnlMetricFasilitas.Controls.Add(lblValFasilitas)
            pnlMetricFasilitas.Controls.Add(lblHdrFasilitas)
            pnlMetricFasilitas.Dock = DockStyle.Fill
            pnlMetricFasilitas.Location = New Point(1026, 8)
            pnlMetricFasilitas.Margin = New Padding(8)
            pnlMetricFasilitas.Name = "pnlMetricFasilitas"
            pnlMetricFasilitas.Size = New Size(423, 77)
            pnlMetricFasilitas.TabIndex = 2
            ' 
            ' lblValFasilitas
            ' 
            lblValFasilitas.Dock = DockStyle.Fill
            lblValFasilitas.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblValFasilitas.ForeColor = Color.FromArgb(CByte(245), CByte(158), CByte(11))
            lblValFasilitas.Location = New Point(0, 30)
            lblValFasilitas.Margin = New Padding(4, 0, 4, 0)
            lblValFasilitas.Name = "lblValFasilitas"
            lblValFasilitas.Size = New Size(423, 47)
            lblValFasilitas.TabIndex = 0
            lblValFasilitas.Text = "0 Pinjaman"
            lblValFasilitas.UseMnemonic = False
            ' 
            ' lblHdrFasilitas
            ' 
            lblHdrFasilitas.Dock = DockStyle.Top
            lblHdrFasilitas.Font = New Font("Segoe UI", 7.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblHdrFasilitas.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
            lblHdrFasilitas.Location = New Point(0, 0)
            lblHdrFasilitas.Margin = New Padding(4, 0, 4, 0)
            lblHdrFasilitas.Name = "lblHdrFasilitas"
            lblHdrFasilitas.Size = New Size(423, 30)
            lblHdrFasilitas.TabIndex = 1
            lblHdrFasilitas.Text = "STATUS PINJAMAN"
            lblHdrFasilitas.TextAlign = ContentAlignment.BottomLeft
            lblHdrFasilitas.UseMnemonic = False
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
            lblSubtitle.Text = "Simulasi pinjaman flat, analisis kelayakan pembiayaan anggota, dan monitoring piutang."
            lblSubtitle.UseMnemonic = False
            ' 
            ' lblTitle
            ' 
            lblTitle.Dock = DockStyle.Top
            lblTitle.Font = New Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblTitle.ForeColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
            lblTitle.Location = New Point(0, 0)
            lblTitle.Margin = New Padding(4, 0, 4, 0)
            lblTitle.Name = "lblTitle"
            lblTitle.Size = New Size(1503, 60)
            lblTitle.TabIndex = 1
            lblTitle.Text = "Pengajuan & Manajemen Pinjaman"
            lblTitle.TextAlign = ContentAlignment.MiddleLeft
            lblTitle.UseMnemonic = False
            ' 
            ' PinjamanView
            ' 
            AutoScaleDimensions = New SizeF(144F, 144F)
            AutoScaleMode = AutoScaleMode.Dpi
            BackColor = Color.FromArgb(CByte(248), CByte(249), CByte(250))
            Controls.Add(tlpContent)
            Controls.Add(pnlSummary)
            Controls.Add(pnlHeader)
            Margin = New Padding(4)
            Name = "PinjamanView"
            Padding = New Padding(36)
            Size = New Size(1575, 1047)
            tlpContent.ResumeLayout(False)
            cardForm.ResumeLayout(False)
            pnlScroll.ResumeLayout(False)
            pnlScroll.PerformLayout()
            tlpForm.ResumeLayout(False)
            tlpForm.PerformLayout()
            CType(numTenor, ComponentModel.ISupportInitialize).EndInit()
            CType(numBunga, ComponentModel.ISupportInitialize).EndInit()
            pnlSimulasi.ResumeLayout(False)
            tlpSim.ResumeLayout(False)
            tlpSim.PerformLayout()
            cardRight.ResumeLayout(False)
            CType(dgvPinjaman, ComponentModel.ISupportInitialize).EndInit()
            flpGridActions.ResumeLayout(False)
            flpGridActions.PerformLayout()
            flpFilter.ResumeLayout(False)
            flpFilter.PerformLayout()
            pnlSummary.ResumeLayout(False)
            tlpSummary.ResumeLayout(False)
            pnlMetricDisalurkan.ResumeLayout(False)
            pnlMetricPiutang.ResumeLayout(False)
            pnlMetricFasilitas.ResumeLayout(False)
            pnlHeader.ResumeLayout(False)
            ResumeLayout(False)

        End Sub

        Friend WithEvents tlpContent As System.Windows.Forms.TableLayoutPanel
        Friend WithEvents cardForm As System.Windows.Forms.Panel
        Friend WithEvents pnlScroll As System.Windows.Forms.Panel
        Friend WithEvents tlpForm As System.Windows.Forms.TableLayoutPanel
        Friend WithEvents lblAnggota As System.Windows.Forms.Label
        Friend WithEvents cmbAnggota As System.Windows.Forms.ComboBox
        Friend WithEvents lblPlafon As System.Windows.Forms.Label
        Friend WithEvents lblTenor As System.Windows.Forms.Label
        Friend WithEvents lblBunga As System.Windows.Forms.Label
        Friend WithEvents numTenor As System.Windows.Forms.NumericUpDown
        Friend WithEvents numBunga As System.Windows.Forms.NumericUpDown
        Friend WithEvents pnlSimulasi As System.Windows.Forms.Panel
        Friend WithEvents tlpSim As System.Windows.Forms.TableLayoutPanel
        Friend WithEvents lblSimTitle As System.Windows.Forms.Label
        Friend WithEvents lblRow1 As System.Windows.Forms.Label
        Friend WithEvents lblCalcBungaNominal As System.Windows.Forms.Label
        Friend WithEvents lblRow2 As System.Windows.Forms.Label
        Friend WithEvents lblCalcTotalKembali As System.Windows.Forms.Label
        Friend WithEvents lblRow3 As System.Windows.Forms.Label
        Friend WithEvents lblCalcAngsuranBulan As System.Windows.Forms.Label
        Friend WithEvents btnSubmitPinjaman As System.Windows.Forms.Button
        Friend WithEvents lblFormTitle As System.Windows.Forms.Label
        Friend WithEvents cardRight As System.Windows.Forms.Panel
        Friend WithEvents dgvPinjaman As System.Windows.Forms.DataGridView
        Friend WithEvents flpGridActions As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents btnApprove As System.Windows.Forms.Button
        Friend WithEvents btnTolak As System.Windows.Forms.Button
        Friend WithEvents flpFilter As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents lblFilterStatus As System.Windows.Forms.Label
        Friend WithEvents cmbFilterStatus As System.Windows.Forms.ComboBox
        Friend WithEvents lblSearch As System.Windows.Forms.Label
        Friend WithEvents txtSearch As System.Windows.Forms.TextBox
        Friend WithEvents pnlSummary As System.Windows.Forms.Panel
        Friend WithEvents tlpSummary As System.Windows.Forms.TableLayoutPanel
        Friend WithEvents pnlMetricDisalurkan As System.Windows.Forms.Panel
        Friend WithEvents lblValDisalurkan As System.Windows.Forms.Label
        Friend WithEvents lblHdrDisalurkan As System.Windows.Forms.Label
        Friend WithEvents pnlMetricPiutang As System.Windows.Forms.Panel
        Friend WithEvents lblValPiutang As System.Windows.Forms.Label
        Friend WithEvents lblHdrPiutang As System.Windows.Forms.Label
        Friend WithEvents pnlMetricFasilitas As System.Windows.Forms.Panel
        Friend WithEvents lblValFasilitas As System.Windows.Forms.Label
        Friend WithEvents lblHdrFasilitas As System.Windows.Forms.Label
        Friend WithEvents pnlHeader As System.Windows.Forms.Panel
        Friend WithEvents lblSubtitle As System.Windows.Forms.Label
        Friend WithEvents lblTitle As System.Windows.Forms.Label
        Friend WithEvents numPlafon As TextBox

    End Class
End Namespace
