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
            Me.tlpContent = New System.Windows.Forms.TableLayoutPanel()
            Me.cardForm = New System.Windows.Forms.Panel()
            Me.pnlScroll = New System.Windows.Forms.Panel()
            Me.tlpForm = New System.Windows.Forms.TableLayoutPanel()
            Me.lblAnggota = New System.Windows.Forms.Label()
            Me.cmbAnggota = New System.Windows.Forms.ComboBox()
            Me.lblPlafon = New System.Windows.Forms.Label()
            Me.lblTenor = New System.Windows.Forms.Label()
            Me.lblBunga = New System.Windows.Forms.Label()
            Me.numTenor = New System.Windows.Forms.NumericUpDown()
            Me.numBunga = New System.Windows.Forms.NumericUpDown()
            Me.pnlSimulasi = New System.Windows.Forms.Panel()
            Me.tlpSim = New System.Windows.Forms.TableLayoutPanel()
            Me.lblSimTitle = New System.Windows.Forms.Label()
            Me.lblRow1 = New System.Windows.Forms.Label()
            Me.lblCalcBungaNominal = New System.Windows.Forms.Label()
            Me.lblRow2 = New System.Windows.Forms.Label()
            Me.lblCalcTotalKembali = New System.Windows.Forms.Label()
            Me.lblRow3 = New System.Windows.Forms.Label()
            Me.lblCalcAngsuranBulan = New System.Windows.Forms.Label()
            Me.btnSubmitPinjaman = New System.Windows.Forms.Button()
            Me.numPlafon = New System.Windows.Forms.TextBox()
            Me.lblFormTitle = New System.Windows.Forms.Label()
            Me.cardRight = New System.Windows.Forms.Panel()
            Me.dgvPinjaman = New System.Windows.Forms.DataGridView()
            Me.flpGridActions = New System.Windows.Forms.FlowLayoutPanel()
            Me.btnApprove = New System.Windows.Forms.Button()
            Me.btnTolak = New System.Windows.Forms.Button()
            Me.flpFilter = New System.Windows.Forms.FlowLayoutPanel()
            Me.lblFilterStatus = New System.Windows.Forms.Label()
            Me.cmbFilterStatus = New System.Windows.Forms.ComboBox()
            Me.lblSearch = New System.Windows.Forms.Label()
            Me.txtSearch = New System.Windows.Forms.TextBox()
            Me.pnlSummary = New System.Windows.Forms.Panel()
            Me.tlpSummary = New System.Windows.Forms.TableLayoutPanel()
            Me.pnlMetricDisalurkan = New System.Windows.Forms.Panel()
            Me.lblValDisalurkan = New System.Windows.Forms.Label()
            Me.lblHdrDisalurkan = New System.Windows.Forms.Label()
            Me.pnlMetricPiutang = New System.Windows.Forms.Panel()
            Me.lblValPiutang = New System.Windows.Forms.Label()
            Me.lblHdrPiutang = New System.Windows.Forms.Label()
            Me.pnlMetricFasilitas = New System.Windows.Forms.Panel()
            Me.lblValFasilitas = New System.Windows.Forms.Label()
            Me.lblHdrFasilitas = New System.Windows.Forms.Label()
            Me.pnlHeader = New System.Windows.Forms.Panel()
            Me.lblSubtitle = New System.Windows.Forms.Label()
            Me.lblTitle = New System.Windows.Forms.Label()
            Me.tlpContent.SuspendLayout()
            Me.cardForm.SuspendLayout()
            Me.pnlScroll.SuspendLayout()
            Me.tlpForm.SuspendLayout()
            CType(Me.numTenor, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.numBunga, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.pnlSimulasi.SuspendLayout()
            Me.tlpSim.SuspendLayout()
            Me.cardRight.SuspendLayout()
            CType(Me.dgvPinjaman, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.flpGridActions.SuspendLayout()
            Me.flpFilter.SuspendLayout()
            Me.pnlSummary.SuspendLayout()
            Me.tlpSummary.SuspendLayout()
            Me.pnlMetricDisalurkan.SuspendLayout()
            Me.pnlMetricPiutang.SuspendLayout()
            Me.pnlMetricFasilitas.SuspendLayout()
            Me.pnlHeader.SuspendLayout()
            Me.SuspendLayout()
            '
            'tlpContent
            '
            Me.tlpContent.ColumnCount = 2
            Me.tlpContent.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 540.0!))
            Me.tlpContent.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
            Me.tlpContent.Controls.Add(Me.cardForm, 0, 0)
            Me.tlpContent.Controls.Add(Me.cardRight, 1, 0)
            Me.tlpContent.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tlpContent.Location = New System.Drawing.Point(36, 268)
            Me.tlpContent.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.tlpContent.Name = "tlpContent"
            Me.tlpContent.Padding = New System.Windows.Forms.Padding(0, 22, 0, 0)
            Me.tlpContent.RowCount = 1
            Me.tlpContent.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
            Me.tlpContent.Size = New System.Drawing.Size(1502, 742)
            Me.tlpContent.TabIndex = 0
            '
            'cardForm
            '
            Me.cardForm.BackColor = System.Drawing.Color.White
            Me.cardForm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.cardForm.Controls.Add(Me.pnlScroll)
            Me.cardForm.Controls.Add(Me.lblFormTitle)
            Me.cardForm.Dock = System.Windows.Forms.DockStyle.Fill
            Me.cardForm.Location = New System.Drawing.Point(0, 22)
            Me.cardForm.Margin = New System.Windows.Forms.Padding(0, 0, 14, 0)
            Me.cardForm.Name = "cardForm"
            Me.cardForm.Padding = New System.Windows.Forms.Padding(30, 30, 30, 30)
            Me.cardForm.Size = New System.Drawing.Size(526, 720)
            Me.cardForm.TabIndex = 0
            '
            'pnlScroll
            '
            Me.pnlScroll.AutoScroll = True
            Me.pnlScroll.Controls.Add(Me.tlpForm)
            Me.pnlScroll.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlScroll.Location = New System.Drawing.Point(30, 76)
            Me.pnlScroll.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.pnlScroll.Name = "pnlScroll"
            Me.pnlScroll.Size = New System.Drawing.Size(464, 612)
            Me.pnlScroll.TabIndex = 0
            '
            'tlpForm
            '
            Me.tlpForm.AutoSize = True
            Me.tlpForm.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
            Me.tlpForm.ColumnCount = 2
            Me.tlpForm.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
            Me.tlpForm.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
            Me.tlpForm.Controls.Add(Me.lblAnggota, 0, 0)
            Me.tlpForm.Controls.Add(Me.cmbAnggota, 0, 1)
            Me.tlpForm.Controls.Add(Me.lblPlafon, 0, 3)
            Me.tlpForm.Controls.Add(Me.lblTenor, 0, 6)
            Me.tlpForm.Controls.Add(Me.lblBunga, 1, 6)
            Me.tlpForm.Controls.Add(Me.numTenor, 0, 7)
            Me.tlpForm.Controls.Add(Me.numBunga, 1, 7)
            Me.tlpForm.Controls.Add(Me.pnlSimulasi, 0, 8)
            Me.tlpForm.Controls.Add(Me.btnSubmitPinjaman, 0, 9)
            Me.tlpForm.Controls.Add(Me.numPlafon, 0, 5)
            Me.tlpForm.Dock = System.Windows.Forms.DockStyle.Top
            Me.tlpForm.Location = New System.Drawing.Point(0, 0)
            Me.tlpForm.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.tlpForm.Name = "tlpForm"
            Me.tlpForm.RowCount = 10
            Me.tlpForm.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tlpForm.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tlpForm.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
            Me.tlpForm.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tlpForm.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tlpForm.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
            Me.tlpForm.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tlpForm.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tlpForm.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tlpForm.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tlpForm.Size = New System.Drawing.Size(464, 565)
            Me.tlpForm.TabIndex = 0
            '
            'lblAnggota
            '
            Me.lblAnggota.AutoSize = True
            Me.tlpForm.SetColumnSpan(Me.lblAnggota, 2)
            Me.lblAnggota.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblAnggota.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
            Me.lblAnggota.Location = New System.Drawing.Point(0, 18)
            Me.lblAnggota.Margin = New System.Windows.Forms.Padding(0, 18, 0, 4)
            Me.lblAnggota.Name = "lblAnggota"
            Me.lblAnggota.Size = New System.Drawing.Size(239, 25)
            Me.lblAnggota.TabIndex = 0
            Me.lblAnggota.Text = "Pilih Anggota Peminjam *"
            Me.lblAnggota.UseMnemonic = False
            '
            'cmbAnggota
            '
            Me.tlpForm.SetColumnSpan(Me.cmbAnggota, 2)
            Me.cmbAnggota.Dock = System.Windows.Forms.DockStyle.Fill
            Me.cmbAnggota.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cmbAnggota.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmbAnggota.FormattingEnabled = True
            Me.cmbAnggota.Location = New System.Drawing.Point(0, 47)
            Me.cmbAnggota.Margin = New System.Windows.Forms.Padding(0)
            Me.cmbAnggota.Name = "cmbAnggota"
            Me.cmbAnggota.Size = New System.Drawing.Size(464, 33)
            Me.cmbAnggota.TabIndex = 1
            '
            'lblPlafon
            '
            Me.lblPlafon.AutoSize = True
            Me.tlpForm.SetColumnSpan(Me.lblPlafon, 2)
            Me.lblPlafon.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblPlafon.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
            Me.lblPlafon.Location = New System.Drawing.Point(0, 118)
            Me.lblPlafon.Margin = New System.Windows.Forms.Padding(0, 18, 0, 4)
            Me.lblPlafon.Name = "lblPlafon"
            Me.lblPlafon.Size = New System.Drawing.Size(215, 25)
            Me.lblPlafon.TabIndex = 2
            Me.lblPlafon.Text = "Plafon Pinjaman (Rp) *"
            Me.lblPlafon.UseMnemonic = False
            '
            'lblTenor
            '
            Me.lblTenor.AutoSize = True
            Me.lblTenor.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblTenor.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
            Me.lblTenor.Location = New System.Drawing.Point(0, 185)
            Me.lblTenor.Margin = New System.Windows.Forms.Padding(0, 18, 0, 4)
            Me.lblTenor.Name = "lblTenor"
            Me.lblTenor.Size = New System.Drawing.Size(133, 25)
            Me.lblTenor.TabIndex = 4
            Me.lblTenor.Text = "Tenor (Bulan)"
            Me.lblTenor.UseMnemonic = False
            '
            'lblBunga
            '
            Me.lblBunga.AutoSize = True
            Me.lblBunga.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblBunga.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
            Me.lblBunga.Location = New System.Drawing.Point(242, 185)
            Me.lblBunga.Margin = New System.Windows.Forms.Padding(10, 18, 0, 4)
            Me.lblBunga.Name = "lblBunga"
            Me.lblBunga.Size = New System.Drawing.Size(189, 25)
            Me.lblBunga.TabIndex = 5
            Me.lblBunga.Text = "Bunga Flat / Bln (%)"
            Me.lblBunga.UseMnemonic = False
            '
            'numTenor
            '
            Me.numTenor.Dock = System.Windows.Forms.DockStyle.Fill
            Me.numTenor.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.numTenor.Location = New System.Drawing.Point(0, 214)
            Me.numTenor.Margin = New System.Windows.Forms.Padding(0, 0, 10, 0)
            Me.numTenor.Maximum = New Decimal(New Integer() {60, 0, 0, 0})
            Me.numTenor.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
            Me.numTenor.Name = "numTenor"
            Me.numTenor.Size = New System.Drawing.Size(222, 33)
            Me.numTenor.TabIndex = 6
            Me.numTenor.Value = New Decimal(New Integer() {12, 0, 0, 0})
            '
            'numBunga
            '
            Me.numBunga.DecimalPlaces = 1
            Me.numBunga.Dock = System.Windows.Forms.DockStyle.Fill
            Me.numBunga.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.numBunga.Increment = New Decimal(New Integer() {1, 0, 0, 65536})
            Me.numBunga.Location = New System.Drawing.Point(242, 214)
            Me.numBunga.Margin = New System.Windows.Forms.Padding(10, 0, 0, 0)
            Me.numBunga.Maximum = New Decimal(New Integer() {100, 0, 0, 65536})
            Me.numBunga.Minimum = New Decimal(New Integer() {5, 0, 0, 65536})
            Me.numBunga.Name = "numBunga"
            Me.numBunga.Size = New System.Drawing.Size(222, 33)
            Me.numBunga.TabIndex = 7
            Me.numBunga.Value = New Decimal(New Integer() {10, 0, 0, 65536})
            '
            'pnlSimulasi
            '
            Me.pnlSimulasi.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(235, Byte), Integer), CType(CType(238, Byte), Integer))
            Me.pnlSimulasi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.tlpForm.SetColumnSpan(Me.pnlSimulasi, 2)
            Me.pnlSimulasi.Controls.Add(Me.tlpSim)
            Me.pnlSimulasi.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlSimulasi.Location = New System.Drawing.Point(0, 271)
            Me.pnlSimulasi.Margin = New System.Windows.Forms.Padding(0, 24, 0, 0)
            Me.pnlSimulasi.MinimumSize = New System.Drawing.Size(2, 208)
            Me.pnlSimulasi.Name = "pnlSimulasi"
            Me.pnlSimulasi.Padding = New System.Windows.Forms.Padding(18, 18, 18, 18)
            Me.pnlSimulasi.Size = New System.Drawing.Size(464, 208)
            Me.pnlSimulasi.TabIndex = 8
            '
            'tlpSim
            '
            Me.tlpSim.ColumnCount = 2
            Me.tlpSim.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55.0!))
            Me.tlpSim.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45.0!))
            Me.tlpSim.Controls.Add(Me.lblSimTitle, 0, 0)
            Me.tlpSim.Controls.Add(Me.lblRow1, 0, 1)
            Me.tlpSim.Controls.Add(Me.lblCalcBungaNominal, 1, 1)
            Me.tlpSim.Controls.Add(Me.lblRow2, 0, 2)
            Me.tlpSim.Controls.Add(Me.lblCalcTotalKembali, 1, 2)
            Me.tlpSim.Controls.Add(Me.lblRow3, 0, 3)
            Me.tlpSim.Controls.Add(Me.lblCalcAngsuranBulan, 1, 3)
            Me.tlpSim.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tlpSim.Location = New System.Drawing.Point(18, 18)
            Me.tlpSim.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.tlpSim.Name = "tlpSim"
            Me.tlpSim.RowCount = 4
            Me.tlpSim.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tlpSim.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tlpSim.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tlpSim.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tlpSim.Size = New System.Drawing.Size(426, 170)
            Me.tlpSim.TabIndex = 0
            '
            'lblSimTitle
            '
            Me.lblSimTitle.AutoSize = True
            Me.tlpSim.SetColumnSpan(Me.lblSimTitle, 2)
            Me.lblSimTitle.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblSimTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(183, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(28, Byte), Integer))
            Me.lblSimTitle.Location = New System.Drawing.Point(0, 4)
            Me.lblSimTitle.Margin = New System.Windows.Forms.Padding(0, 4, 0, 4)
            Me.lblSimTitle.Name = "lblSimTitle"
            Me.lblSimTitle.Size = New System.Drawing.Size(267, 21)
            Me.lblSimTitle.TabIndex = 0
            Me.lblSimTitle.Text = "SIMULASI ANGSURAN PINJAMAN"
            Me.lblSimTitle.UseMnemonic = False
            '
            'lblRow1
            '
            Me.lblRow1.AutoSize = True
            Me.lblRow1.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblRow1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
            Me.lblRow1.Location = New System.Drawing.Point(0, 33)
            Me.lblRow1.Margin = New System.Windows.Forms.Padding(0, 4, 0, 4)
            Me.lblRow1.Name = "lblRow1"
            Me.lblRow1.Size = New System.Drawing.Size(104, 23)
            Me.lblRow1.TabIndex = 1
            Me.lblRow1.Text = "Bunga Total:"
            Me.lblRow1.UseMnemonic = False
            '
            'lblCalcBungaNominal
            '
            Me.lblCalcBungaNominal.AutoSize = True
            Me.lblCalcBungaNominal.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblCalcBungaNominal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
            Me.lblCalcBungaNominal.Location = New System.Drawing.Point(234, 33)
            Me.lblCalcBungaNominal.Margin = New System.Windows.Forms.Padding(0, 4, 0, 4)
            Me.lblCalcBungaNominal.Name = "lblCalcBungaNominal"
            Me.lblCalcBungaNominal.Size = New System.Drawing.Size(52, 25)
            Me.lblCalcBungaNominal.TabIndex = 2
            Me.lblCalcBungaNominal.Text = "Rp 0"
            Me.lblCalcBungaNominal.UseMnemonic = False
            '
            'lblRow2
            '
            Me.lblRow2.AutoSize = True
            Me.lblRow2.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblRow2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
            Me.lblRow2.Location = New System.Drawing.Point(0, 66)
            Me.lblRow2.Margin = New System.Windows.Forms.Padding(0, 4, 0, 4)
            Me.lblRow2.Name = "lblRow2"
            Me.lblRow2.Size = New System.Drawing.Size(163, 23)
            Me.lblRow2.TabIndex = 3
            Me.lblRow2.Text = "Total Pengembalian:"
            Me.lblRow2.UseMnemonic = False
            '
            'lblCalcTotalKembali
            '
            Me.lblCalcTotalKembali.AutoSize = True
            Me.lblCalcTotalKembali.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblCalcTotalKembali.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
            Me.lblCalcTotalKembali.Location = New System.Drawing.Point(234, 66)
            Me.lblCalcTotalKembali.Margin = New System.Windows.Forms.Padding(0, 4, 0, 4)
            Me.lblCalcTotalKembali.Name = "lblCalcTotalKembali"
            Me.lblCalcTotalKembali.Size = New System.Drawing.Size(52, 25)
            Me.lblCalcTotalKembali.TabIndex = 4
            Me.lblCalcTotalKembali.Text = "Rp 0"
            Me.lblCalcTotalKembali.UseMnemonic = False
            '
            'lblRow3
            '
            Me.lblRow3.AutoSize = True
            Me.lblRow3.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblRow3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(183, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(28, Byte), Integer))
            Me.lblRow3.Location = New System.Drawing.Point(0, 99)
            Me.lblRow3.Margin = New System.Windows.Forms.Padding(0, 4, 0, 4)
            Me.lblRow3.Name = "lblRow3"
            Me.lblRow3.Size = New System.Drawing.Size(173, 25)
            Me.lblRow3.TabIndex = 5
            Me.lblRow3.Text = "Angsuran / Bulan:"
            Me.lblRow3.UseMnemonic = False
            '
            'lblCalcAngsuranBulan
            '
            Me.lblCalcAngsuranBulan.AutoSize = True
            Me.lblCalcAngsuranBulan.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblCalcAngsuranBulan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(183, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(28, Byte), Integer))
            Me.lblCalcAngsuranBulan.Location = New System.Drawing.Point(234, 99)
            Me.lblCalcAngsuranBulan.Margin = New System.Windows.Forms.Padding(0, 4, 0, 4)
            Me.lblCalcAngsuranBulan.Name = "lblCalcAngsuranBulan"
            Me.lblCalcAngsuranBulan.Size = New System.Drawing.Size(66, 32)
            Me.lblCalcAngsuranBulan.TabIndex = 6
            Me.lblCalcAngsuranBulan.Text = "Rp 0"
            Me.lblCalcAngsuranBulan.UseMnemonic = False
            '
            'btnSubmitPinjaman
            '
            Me.btnSubmitPinjaman.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
            Me.btnSubmitPinjaman.BackColor = System.Drawing.Color.FromArgb(CType(CType(183, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(28, Byte), Integer))
            Me.tlpForm.SetColumnSpan(Me.btnSubmitPinjaman, 2)
            Me.btnSubmitPinjaman.Cursor = System.Windows.Forms.Cursors.Hand
            Me.btnSubmitPinjaman.Dock = System.Windows.Forms.DockStyle.Fill
            Me.btnSubmitPinjaman.FlatAppearance.BorderSize = 0
            Me.btnSubmitPinjaman.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.btnSubmitPinjaman.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnSubmitPinjaman.ForeColor = System.Drawing.Color.White
            Me.btnSubmitPinjaman.Location = New System.Drawing.Point(0, 503)
            Me.btnSubmitPinjaman.Margin = New System.Windows.Forms.Padding(0, 24, 0, 0)
            Me.btnSubmitPinjaman.MinimumSize = New System.Drawing.Size(0, 62)
            Me.btnSubmitPinjaman.Name = "btnSubmitPinjaman"
            Me.btnSubmitPinjaman.Padding = New System.Windows.Forms.Padding(18, 10, 18, 10)
            Me.btnSubmitPinjaman.Size = New System.Drawing.Size(464, 62)
            Me.btnSubmitPinjaman.TabIndex = 9
            Me.btnSubmitPinjaman.Text = "📝 Ajukan Pinjaman"
            Me.btnSubmitPinjaman.UseVisualStyleBackColor = False
            '
            'numPlafon
            '
            Me.tlpForm.SetColumnSpan(Me.numPlafon, 2)
            Me.numPlafon.Dock = System.Windows.Forms.DockStyle.Fill
            Me.numPlafon.Location = New System.Drawing.Point(2, 149)
            Me.numPlafon.Margin = New System.Windows.Forms.Padding(2)
            Me.numPlafon.Name = "numPlafon"
            Me.numPlafon.Size = New System.Drawing.Size(460, 26)
            Me.numPlafon.TabIndex = 3
            '
            'lblFormTitle
            '
            Me.lblFormTitle.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblFormTitle.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblFormTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(183, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(28, Byte), Integer))
            Me.lblFormTitle.Location = New System.Drawing.Point(30, 30)
            Me.lblFormTitle.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblFormTitle.Name = "lblFormTitle"
            Me.lblFormTitle.Size = New System.Drawing.Size(464, 46)
            Me.lblFormTitle.TabIndex = 1
            Me.lblFormTitle.Text = "Form Pengajuan Pinjaman"
            Me.lblFormTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            Me.lblFormTitle.UseMnemonic = False
            '
            'cardRight
            '
            Me.cardRight.BackColor = System.Drawing.Color.White
            Me.cardRight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.cardRight.Controls.Add(Me.dgvPinjaman)
            Me.cardRight.Controls.Add(Me.flpGridActions)
            Me.cardRight.Controls.Add(Me.flpFilter)
            Me.cardRight.Dock = System.Windows.Forms.DockStyle.Fill
            Me.cardRight.Location = New System.Drawing.Point(554, 22)
            Me.cardRight.Margin = New System.Windows.Forms.Padding(14, 0, 0, 0)
            Me.cardRight.Name = "cardRight"
            Me.cardRight.Padding = New System.Windows.Forms.Padding(24, 24, 24, 24)
            Me.cardRight.Size = New System.Drawing.Size(948, 720)
            Me.cardRight.TabIndex = 1
            '
            'dgvPinjaman
            '
            Me.dgvPinjaman.AllowUserToAddRows = False
            Me.dgvPinjaman.AllowUserToDeleteRows = False
            Me.dgvPinjaman.BackgroundColor = System.Drawing.Color.White
            Me.dgvPinjaman.BorderStyle = System.Windows.Forms.BorderStyle.None
            Me.dgvPinjaman.ColumnHeadersHeight = 34
            Me.dgvPinjaman.Dock = System.Windows.Forms.DockStyle.Fill
            Me.dgvPinjaman.Location = New System.Drawing.Point(24, 94)
            Me.dgvPinjaman.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.dgvPinjaman.MultiSelect = False
            Me.dgvPinjaman.Name = "dgvPinjaman"
            Me.dgvPinjaman.ReadOnly = True
            Me.dgvPinjaman.RowHeadersVisible = False
            Me.dgvPinjaman.RowHeadersWidth = 62
            Me.dgvPinjaman.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
            Me.dgvPinjaman.Size = New System.Drawing.Size(898, 526)
            Me.dgvPinjaman.TabIndex = 0
            '
            'flpGridActions
            '
            Me.flpGridActions.Controls.Add(Me.btnApprove)
            Me.flpGridActions.Controls.Add(Me.btnTolak)
            Me.flpGridActions.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.flpGridActions.Location = New System.Drawing.Point(24, 620)
            Me.flpGridActions.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.flpGridActions.Name = "flpGridActions"
            Me.flpGridActions.Padding = New System.Windows.Forms.Padding(0, 12, 0, 0)
            Me.flpGridActions.Size = New System.Drawing.Size(898, 74)
            Me.flpGridActions.TabIndex = 1
            Me.flpGridActions.WrapContents = False
            '
            'btnApprove
            '
            Me.btnApprove.AutoSize = True
            Me.btnApprove.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
            Me.btnApprove.BackColor = System.Drawing.Color.FromArgb(CType(CType(183, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(28, Byte), Integer))
            Me.btnApprove.Cursor = System.Windows.Forms.Cursors.Hand
            Me.btnApprove.FlatAppearance.BorderSize = 0
            Me.btnApprove.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.btnApprove.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnApprove.ForeColor = System.Drawing.Color.White
            Me.btnApprove.Location = New System.Drawing.Point(0, 12)
            Me.btnApprove.Margin = New System.Windows.Forms.Padding(0, 0, 14, 0)
            Me.btnApprove.MinimumSize = New System.Drawing.Size(0, 58)
            Me.btnApprove.Name = "btnApprove"
            Me.btnApprove.Padding = New System.Windows.Forms.Padding(18, 10, 18, 10)
            Me.btnApprove.Size = New System.Drawing.Size(147, 58)
            Me.btnApprove.TabIndex = 0
            Me.btnApprove.Text = "✅ Setujui"
            Me.btnApprove.UseVisualStyleBackColor = False
            '
            'btnTolak
            '
            Me.btnTolak.AutoSize = True
            Me.btnTolak.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
            Me.btnTolak.BackColor = System.Drawing.Color.FromArgb(CType(CType(183, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(28, Byte), Integer))
            Me.btnTolak.Cursor = System.Windows.Forms.Cursors.Hand
            Me.btnTolak.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer))
            Me.btnTolak.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.btnTolak.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnTolak.ForeColor = System.Drawing.Color.White
            Me.btnTolak.Location = New System.Drawing.Point(161, 12)
            Me.btnTolak.Margin = New System.Windows.Forms.Padding(0, 0, 14, 0)
            Me.btnTolak.MinimumSize = New System.Drawing.Size(0, 58)
            Me.btnTolak.Name = "btnTolak"
            Me.btnTolak.Padding = New System.Windows.Forms.Padding(18, 10, 18, 10)
            Me.btnTolak.Size = New System.Drawing.Size(248, 60)
            Me.btnTolak.TabIndex = 1
            Me.btnTolak.Text = "❌ Tolak Pengajuan"
            Me.btnTolak.UseVisualStyleBackColor = False
            '
            'flpFilter
            '
            Me.flpFilter.Controls.Add(Me.lblFilterStatus)
            Me.flpFilter.Controls.Add(Me.cmbFilterStatus)
            Me.flpFilter.Controls.Add(Me.lblSearch)
            Me.flpFilter.Controls.Add(Me.txtSearch)
            Me.flpFilter.Dock = System.Windows.Forms.DockStyle.Top
            Me.flpFilter.Location = New System.Drawing.Point(24, 24)
            Me.flpFilter.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.flpFilter.Name = "flpFilter"
            Me.flpFilter.Padding = New System.Windows.Forms.Padding(0, 6, 0, 6)
            Me.flpFilter.Size = New System.Drawing.Size(898, 70)
            Me.flpFilter.TabIndex = 2
            Me.flpFilter.WrapContents = False
            '
            'lblFilterStatus
            '
            Me.lblFilterStatus.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.lblFilterStatus.AutoSize = True
            Me.lblFilterStatus.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblFilterStatus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
            Me.lblFilterStatus.Location = New System.Drawing.Point(0, 10)
            Me.lblFilterStatus.Margin = New System.Windows.Forms.Padding(0, 0, 10, 0)
            Me.lblFilterStatus.Name = "lblFilterStatus"
            Me.lblFilterStatus.Size = New System.Drawing.Size(72, 25)
            Me.lblFilterStatus.TabIndex = 0
            Me.lblFilterStatus.Text = "Status:"
            Me.lblFilterStatus.UseMnemonic = False
            '
            'cmbFilterStatus
            '
            Me.cmbFilterStatus.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.cmbFilterStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cmbFilterStatus.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmbFilterStatus.FormattingEnabled = True
            Me.cmbFilterStatus.Items.AddRange(New Object() {"Semua", "Berjalan", "Menunggu Persetujuan", "Lunas", "Ditolak"})
            Me.cmbFilterStatus.Location = New System.Drawing.Point(82, 6)
            Me.cmbFilterStatus.Margin = New System.Windows.Forms.Padding(0, 0, 24, 0)
            Me.cmbFilterStatus.Name = "cmbFilterStatus"
            Me.cmbFilterStatus.Size = New System.Drawing.Size(268, 33)
            Me.cmbFilterStatus.TabIndex = 1
            '
            'lblSearch
            '
            Me.lblSearch.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.lblSearch.AutoSize = True
            Me.lblSearch.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblSearch.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
            Me.lblSearch.Location = New System.Drawing.Point(374, 10)
            Me.lblSearch.Margin = New System.Windows.Forms.Padding(0, 0, 10, 0)
            Me.lblSearch.Name = "lblSearch"
            Me.lblSearch.Size = New System.Drawing.Size(79, 25)
            Me.lblSearch.TabIndex = 2
            Me.lblSearch.Text = "🔍 Cari:"
            Me.lblSearch.UseMnemonic = False
            '
            'txtSearch
            '
            Me.txtSearch.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.txtSearch.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.txtSearch.Location = New System.Drawing.Point(463, 6)
            Me.txtSearch.Margin = New System.Windows.Forms.Padding(0)
            Me.txtSearch.Name = "txtSearch"
            Me.txtSearch.Size = New System.Drawing.Size(298, 33)
            Me.txtSearch.TabIndex = 3
            '
            'pnlSummary
            '
            Me.pnlSummary.BackColor = System.Drawing.Color.White
            Me.pnlSummary.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.pnlSummary.Controls.Add(Me.tlpSummary)
            Me.pnlSummary.Dock = System.Windows.Forms.DockStyle.Top
            Me.pnlSummary.Location = New System.Drawing.Point(36, 144)
            Me.pnlSummary.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.pnlSummary.Name = "pnlSummary"
            Me.pnlSummary.Padding = New System.Windows.Forms.Padding(22, 14, 22, 14)
            Me.pnlSummary.Size = New System.Drawing.Size(1502, 124)
            Me.pnlSummary.TabIndex = 1
            '
            'tlpSummary
            '
            Me.tlpSummary.ColumnCount = 3
            Me.tlpSummary.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35.0!))
            Me.tlpSummary.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35.0!))
            Me.tlpSummary.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30.0!))
            Me.tlpSummary.Controls.Add(Me.pnlMetricDisalurkan, 0, 0)
            Me.tlpSummary.Controls.Add(Me.pnlMetricPiutang, 1, 0)
            Me.tlpSummary.Controls.Add(Me.pnlMetricFasilitas, 2, 0)
            Me.tlpSummary.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tlpSummary.Location = New System.Drawing.Point(22, 14)
            Me.tlpSummary.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.tlpSummary.Name = "tlpSummary"
            Me.tlpSummary.RowCount = 1
            Me.tlpSummary.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
            Me.tlpSummary.Size = New System.Drawing.Size(1456, 94)
            Me.tlpSummary.TabIndex = 0
            '
            'pnlMetricDisalurkan
            '
            Me.pnlMetricDisalurkan.Controls.Add(Me.lblValDisalurkan)
            Me.pnlMetricDisalurkan.Controls.Add(Me.lblHdrDisalurkan)
            Me.pnlMetricDisalurkan.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlMetricDisalurkan.Location = New System.Drawing.Point(8, 8)
            Me.pnlMetricDisalurkan.Margin = New System.Windows.Forms.Padding(8, 8, 8, 8)
            Me.pnlMetricDisalurkan.Name = "pnlMetricDisalurkan"
            Me.pnlMetricDisalurkan.Size = New System.Drawing.Size(493, 78)
            Me.pnlMetricDisalurkan.TabIndex = 0
            '
            'lblValDisalurkan
            '
            Me.lblValDisalurkan.Dock = System.Windows.Forms.DockStyle.Fill
            Me.lblValDisalurkan.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblValDisalurkan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
            Me.lblValDisalurkan.Location = New System.Drawing.Point(0, 30)
            Me.lblValDisalurkan.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblValDisalurkan.Name = "lblValDisalurkan"
            Me.lblValDisalurkan.Size = New System.Drawing.Size(493, 48)
            Me.lblValDisalurkan.TabIndex = 0
            Me.lblValDisalurkan.Text = "Rp 0"
            Me.lblValDisalurkan.UseMnemonic = False
            '
            'lblHdrDisalurkan
            '
            Me.lblHdrDisalurkan.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblHdrDisalurkan.Font = New System.Drawing.Font("Segoe UI", 7.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblHdrDisalurkan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
            Me.lblHdrDisalurkan.Location = New System.Drawing.Point(0, 0)
            Me.lblHdrDisalurkan.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblHdrDisalurkan.Name = "lblHdrDisalurkan"
            Me.lblHdrDisalurkan.Size = New System.Drawing.Size(493, 30)
            Me.lblHdrDisalurkan.TabIndex = 1
            Me.lblHdrDisalurkan.Text = "TOTAL PLAFON DISALURKAN"
            Me.lblHdrDisalurkan.TextAlign = System.Drawing.ContentAlignment.BottomLeft
            Me.lblHdrDisalurkan.UseMnemonic = False
            '
            'pnlMetricPiutang
            '
            Me.pnlMetricPiutang.Controls.Add(Me.lblValPiutang)
            Me.pnlMetricPiutang.Controls.Add(Me.lblHdrPiutang)
            Me.pnlMetricPiutang.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlMetricPiutang.Location = New System.Drawing.Point(517, 8)
            Me.pnlMetricPiutang.Margin = New System.Windows.Forms.Padding(8, 8, 8, 8)
            Me.pnlMetricPiutang.Name = "pnlMetricPiutang"
            Me.pnlMetricPiutang.Size = New System.Drawing.Size(493, 78)
            Me.pnlMetricPiutang.TabIndex = 1
            '
            'lblValPiutang
            '
            Me.lblValPiutang.Dock = System.Windows.Forms.DockStyle.Fill
            Me.lblValPiutang.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblValPiutang.ForeColor = System.Drawing.Color.FromArgb(CType(CType(183, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(28, Byte), Integer))
            Me.lblValPiutang.Location = New System.Drawing.Point(0, 30)
            Me.lblValPiutang.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblValPiutang.Name = "lblValPiutang"
            Me.lblValPiutang.Size = New System.Drawing.Size(493, 48)
            Me.lblValPiutang.TabIndex = 0
            Me.lblValPiutang.Text = "Rp 0"
            Me.lblValPiutang.UseMnemonic = False
            '
            'lblHdrPiutang
            '
            Me.lblHdrPiutang.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblHdrPiutang.Font = New System.Drawing.Font("Segoe UI", 7.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblHdrPiutang.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
            Me.lblHdrPiutang.Location = New System.Drawing.Point(0, 0)
            Me.lblHdrPiutang.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblHdrPiutang.Name = "lblHdrPiutang"
            Me.lblHdrPiutang.Size = New System.Drawing.Size(493, 30)
            Me.lblHdrPiutang.TabIndex = 1
            Me.lblHdrPiutang.Text = "SISA PIUTANG BERJALAN"
            Me.lblHdrPiutang.TextAlign = System.Drawing.ContentAlignment.BottomLeft
            Me.lblHdrPiutang.UseMnemonic = False
            '
            'pnlMetricFasilitas
            '
            Me.pnlMetricFasilitas.Controls.Add(Me.lblValFasilitas)
            Me.pnlMetricFasilitas.Controls.Add(Me.lblHdrFasilitas)
            Me.pnlMetricFasilitas.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlMetricFasilitas.Location = New System.Drawing.Point(1026, 8)
            Me.pnlMetricFasilitas.Margin = New System.Windows.Forms.Padding(8, 8, 8, 8)
            Me.pnlMetricFasilitas.Name = "pnlMetricFasilitas"
            Me.pnlMetricFasilitas.Size = New System.Drawing.Size(422, 78)
            Me.pnlMetricFasilitas.TabIndex = 2
            '
            'lblValFasilitas
            '
            Me.lblValFasilitas.Dock = System.Windows.Forms.DockStyle.Fill
            Me.lblValFasilitas.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblValFasilitas.ForeColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(11, Byte), Integer))
            Me.lblValFasilitas.Location = New System.Drawing.Point(0, 30)
            Me.lblValFasilitas.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblValFasilitas.Name = "lblValFasilitas"
            Me.lblValFasilitas.Size = New System.Drawing.Size(422, 48)
            Me.lblValFasilitas.TabIndex = 0
            Me.lblValFasilitas.Text = "0 Pinjaman"
            Me.lblValFasilitas.UseMnemonic = False
            '
            'lblHdrFasilitas
            '
            Me.lblHdrFasilitas.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblHdrFasilitas.Font = New System.Drawing.Font("Segoe UI", 7.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblHdrFasilitas.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
            Me.lblHdrFasilitas.Location = New System.Drawing.Point(0, 0)
            Me.lblHdrFasilitas.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblHdrFasilitas.Name = "lblHdrFasilitas"
            Me.lblHdrFasilitas.Size = New System.Drawing.Size(422, 30)
            Me.lblHdrFasilitas.TabIndex = 1
            Me.lblHdrFasilitas.Text = "STATUS PINJAMAN"
            Me.lblHdrFasilitas.TextAlign = System.Drawing.ContentAlignment.BottomLeft
            Me.lblHdrFasilitas.UseMnemonic = False
            '
            'pnlHeader
            '
            Me.pnlHeader.BackColor = System.Drawing.Color.Transparent
            Me.pnlHeader.Controls.Add(Me.lblSubtitle)
            Me.pnlHeader.Controls.Add(Me.lblTitle)
            Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
            Me.pnlHeader.Location = New System.Drawing.Point(36, 36)
            Me.pnlHeader.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.pnlHeader.Name = "pnlHeader"
            Me.pnlHeader.Size = New System.Drawing.Size(1502, 108)
            Me.pnlHeader.TabIndex = 2
            '
            'lblSubtitle
            '
            Me.lblSubtitle.Dock = System.Windows.Forms.DockStyle.Fill
            Me.lblSubtitle.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
            Me.lblSubtitle.Location = New System.Drawing.Point(0, 60)
            Me.lblSubtitle.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblSubtitle.Name = "lblSubtitle"
            Me.lblSubtitle.Size = New System.Drawing.Size(1502, 48)
            Me.lblSubtitle.TabIndex = 0
            Me.lblSubtitle.Text = "Simulasi pinjaman flat, analisis kelayakan pembiayaan anggota, dan monitoring piu" &
    "tang."
            Me.lblSubtitle.UseMnemonic = False
            '
            'lblTitle
            '
            Me.lblTitle.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
            Me.lblTitle.Location = New System.Drawing.Point(0, 0)
            Me.lblTitle.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblTitle.Name = "lblTitle"
            Me.lblTitle.Size = New System.Drawing.Size(1502, 60)
            Me.lblTitle.TabIndex = 1
            Me.lblTitle.Text = "Pengajuan & Manajemen Pinjaman"
            Me.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            Me.lblTitle.UseMnemonic = False
            '
            'PinjamanView
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(144.0!, 144.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(250, Byte), Integer))
            Me.Controls.Add(Me.tlpContent)
            Me.Controls.Add(Me.pnlSummary)
            Me.Controls.Add(Me.pnlHeader)
            Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
            Me.Name = "PinjamanView"
            Me.Padding = New System.Windows.Forms.Padding(36, 36, 36, 36)
            Me.Size = New System.Drawing.Size(1574, 1046)
            Me.tlpContent.ResumeLayout(False)
            Me.cardForm.ResumeLayout(False)
            Me.pnlScroll.ResumeLayout(False)
            Me.pnlScroll.PerformLayout()
            Me.tlpForm.ResumeLayout(False)
            Me.tlpForm.PerformLayout()
            CType(Me.numTenor, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.numBunga, System.ComponentModel.ISupportInitialize).EndInit()
            Me.pnlSimulasi.ResumeLayout(False)
            Me.tlpSim.ResumeLayout(False)
            Me.tlpSim.PerformLayout()
            Me.cardRight.ResumeLayout(False)
            CType(Me.dgvPinjaman, System.ComponentModel.ISupportInitialize).EndInit()
            Me.flpGridActions.ResumeLayout(False)
            Me.flpGridActions.PerformLayout()
            Me.flpFilter.ResumeLayout(False)
            Me.flpFilter.PerformLayout()
            Me.pnlSummary.ResumeLayout(False)
            Me.tlpSummary.ResumeLayout(False)
            Me.pnlMetricDisalurkan.ResumeLayout(False)
            Me.pnlMetricPiutang.ResumeLayout(False)
            Me.pnlMetricFasilitas.ResumeLayout(False)
            Me.pnlHeader.ResumeLayout(False)
            Me.ResumeLayout(False)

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
