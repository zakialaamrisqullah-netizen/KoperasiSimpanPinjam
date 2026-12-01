Namespace Views
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class AngsuranView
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
            lblPinjaman = New Label()
            cmbPinjaman = New ComboBox()
            pnlInfo = New Panel()
            lblDetailAngsuranKe = New Label()
            lblDetailAngsuranBln = New Label()
            lblDetailSisa = New Label()
            lblDetailPlafon = New Label()
            lblNominal = New Label()
            lblDenda = New Label()
            pnlTotal = New Panel()
            lblTotalBayarVal = New Label()
            lblTotalTitle = New Label()
            flpFormButtons = New FlowLayoutPanel()
            btnBayar = New Button()
            btnKuitansi = New Button()
            numNominalBayar = New TextBox()
            cmbMetode = New ComboBox()
            lblMetode = New Label()
            numDenda = New TextBox()
            lblFormTitle = New Label()
            cardRight = New Panel()
            dgvAngsuran = New DataGridView()
            flpFilter = New FlowLayoutPanel()
            lblSearch = New Label()
            txtSearch = New TextBox()
            pnlHeader = New Panel()
            lblSubtitle = New Label()
            lblTitle = New Label()
            tlpContent.SuspendLayout()
            cardForm.SuspendLayout()
            pnlScroll.SuspendLayout()
            tlpForm.SuspendLayout()
            pnlInfo.SuspendLayout()
            pnlTotal.SuspendLayout()
            flpFormButtons.SuspendLayout()
            cardRight.SuspendLayout()
            CType(dgvAngsuran, ComponentModel.ISupportInitialize).BeginInit()
            flpFilter.SuspendLayout()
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
            tlpContent.Location = New Point(36, 144)
            tlpContent.Margin = New Padding(4)
            tlpContent.Name = "tlpContent"
            tlpContent.Padding = New Padding(0, 15, 0, 0)
            tlpContent.RowCount = 1
            tlpContent.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
            tlpContent.Size = New Size(1503, 867)
            tlpContent.TabIndex = 0
            ' 
            ' cardForm
            ' 
            cardForm.BackColor = Color.White
            cardForm.BorderStyle = BorderStyle.FixedSingle
            cardForm.Controls.Add(pnlScroll)
            cardForm.Controls.Add(lblFormTitle)
            cardForm.Dock = DockStyle.Fill
            cardForm.Location = New Point(0, 15)
            cardForm.Margin = New Padding(0, 0, 15, 0)
            cardForm.Name = "cardForm"
            cardForm.Padding = New Padding(30)
            cardForm.Size = New Size(525, 852)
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
            pnlScroll.Size = New Size(463, 745)
            pnlScroll.TabIndex = 0
            ' 
            ' tlpForm
            ' 
            tlpForm.AutoSize = True
            tlpForm.AutoSizeMode = AutoSizeMode.GrowAndShrink
            tlpForm.ColumnCount = 1
            tlpForm.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
            tlpForm.Controls.Add(lblPinjaman, 0, 0)
            tlpForm.Controls.Add(cmbPinjaman, 0, 1)
            tlpForm.Controls.Add(pnlInfo, 0, 2)
            tlpForm.Controls.Add(lblNominal, 0, 3)
            tlpForm.Controls.Add(lblDenda, 0, 7)
            tlpForm.Controls.Add(pnlTotal, 0, 12)
            tlpForm.Controls.Add(flpFormButtons, 0, 13)
            tlpForm.Controls.Add(numNominalBayar, 0, 5)
            tlpForm.Controls.Add(cmbMetode, 0, 11)
            tlpForm.Controls.Add(lblMetode, 0, 10)
            tlpForm.Controls.Add(numDenda, 0, 9)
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
            tlpForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 20F))
            tlpForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 20F))
            tlpForm.RowStyles.Add(New RowStyle())
            tlpForm.RowStyles.Add(New RowStyle())
            tlpForm.RowStyles.Add(New RowStyle(SizeType.Absolute, 20F))
            tlpForm.RowStyles.Add(New RowStyle())
            tlpForm.RowStyles.Add(New RowStyle())
            tlpForm.RowStyles.Add(New RowStyle())
            tlpForm.RowStyles.Add(New RowStyle())
            tlpForm.Size = New Size(437, 774)
            tlpForm.TabIndex = 0
            ' 
            ' lblPinjaman
            ' 
            lblPinjaman.AutoSize = True
            lblPinjaman.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblPinjaman.ForeColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
            lblPinjaman.Location = New Point(0, 18)
            lblPinjaman.Margin = New Padding(0, 18, 0, 4)
            lblPinjaman.Name = "lblPinjaman"
            lblPinjaman.Size = New Size(272, 25)
            lblPinjaman.TabIndex = 0
            lblPinjaman.Text = "Pilih Fasilitas Pinjaman Aktif *"
            lblPinjaman.UseMnemonic = False
            ' 
            ' cmbPinjaman
            ' 
            cmbPinjaman.Dock = DockStyle.Fill
            cmbPinjaman.DropDownStyle = ComboBoxStyle.DropDownList
            cmbPinjaman.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
            cmbPinjaman.FormattingEnabled = True
            cmbPinjaman.Location = New Point(0, 47)
            cmbPinjaman.Margin = New Padding(0)
            cmbPinjaman.Name = "cmbPinjaman"
            cmbPinjaman.Size = New Size(437, 33)
            cmbPinjaman.TabIndex = 1
            ' 
            ' pnlInfo
            ' 
            pnlInfo.BackColor = Color.FromArgb(CByte(248), CByte(250), CByte(252))
            pnlInfo.BorderStyle = BorderStyle.FixedSingle
            pnlInfo.Controls.Add(lblDetailAngsuranKe)
            pnlInfo.Controls.Add(lblDetailAngsuranBln)
            pnlInfo.Controls.Add(lblDetailSisa)
            pnlInfo.Controls.Add(lblDetailPlafon)
            pnlInfo.Dock = DockStyle.Fill
            pnlInfo.Location = New Point(0, 101)
            pnlInfo.Margin = New Padding(0, 21, 0, 0)
            pnlInfo.MinimumSize = New Size(2, 179)
            pnlInfo.Name = "pnlInfo"
            pnlInfo.Padding = New Padding(15)
            pnlInfo.Size = New Size(437, 179)
            pnlInfo.TabIndex = 2
            ' 
            ' lblDetailAngsuranKe
            ' 
            lblDetailAngsuranKe.Dock = DockStyle.Top
            lblDetailAngsuranKe.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblDetailAngsuranKe.ForeColor = Color.FromArgb(CByte(16), CByte(185), CByte(129))
            lblDetailAngsuranKe.Location = New Point(15, 123)
            lblDetailAngsuranKe.Margin = New Padding(4, 0, 4, 0)
            lblDetailAngsuranKe.Name = "lblDetailAngsuranKe"
            lblDetailAngsuranKe.Size = New Size(405, 36)
            lblDetailAngsuranKe.TabIndex = 0
            lblDetailAngsuranKe.Text = "Rencana Angsuran Ke: -"
            lblDetailAngsuranKe.TextAlign = ContentAlignment.MiddleLeft
            lblDetailAngsuranKe.UseMnemonic = False
            ' 
            ' lblDetailAngsuranBln
            ' 
            lblDetailAngsuranBln.Dock = DockStyle.Top
            lblDetailAngsuranBln.Font = New Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
            lblDetailAngsuranBln.ForeColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
            lblDetailAngsuranBln.Location = New Point(15, 87)
            lblDetailAngsuranBln.Margin = New Padding(4, 0, 4, 0)
            lblDetailAngsuranBln.Name = "lblDetailAngsuranBln"
            lblDetailAngsuranBln.Size = New Size(405, 36)
            lblDetailAngsuranBln.TabIndex = 1
            lblDetailAngsuranBln.Text = "Angsuran / Bln: Rp 0"
            lblDetailAngsuranBln.TextAlign = ContentAlignment.MiddleLeft
            lblDetailAngsuranBln.UseMnemonic = False
            ' 
            ' lblDetailSisa
            ' 
            lblDetailSisa.Dock = DockStyle.Top
            lblDetailSisa.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblDetailSisa.ForeColor = Color.FromArgb(CByte(183), CByte(28), CByte(28))
            lblDetailSisa.Location = New Point(15, 51)
            lblDetailSisa.Margin = New Padding(4, 0, 4, 0)
            lblDetailSisa.Name = "lblDetailSisa"
            lblDetailSisa.Size = New Size(405, 36)
            lblDetailSisa.TabIndex = 2
            lblDetailSisa.Text = "Sisa Piutang: Rp 0"
            lblDetailSisa.TextAlign = ContentAlignment.MiddleLeft
            lblDetailSisa.UseMnemonic = False
            ' 
            ' lblDetailPlafon
            ' 
            lblDetailPlafon.Dock = DockStyle.Top
            lblDetailPlafon.Font = New Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
            lblDetailPlafon.ForeColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
            lblDetailPlafon.Location = New Point(15, 15)
            lblDetailPlafon.Margin = New Padding(4, 0, 4, 0)
            lblDetailPlafon.Name = "lblDetailPlafon"
            lblDetailPlafon.Size = New Size(405, 36)
            lblDetailPlafon.TabIndex = 3
            lblDetailPlafon.Text = "Total Pinjaman: Rp 0"
            lblDetailPlafon.TextAlign = ContentAlignment.MiddleLeft
            lblDetailPlafon.UseMnemonic = False
            ' 
            ' lblNominal
            ' 
            lblNominal.AutoSize = True
            lblNominal.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblNominal.ForeColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
            lblNominal.Location = New Point(0, 298)
            lblNominal.Margin = New Padding(0, 18, 0, 4)
            lblNominal.Name = "lblNominal"
            lblNominal.Size = New Size(237, 25)
            lblNominal.TabIndex = 3
            lblNominal.Text = "Nominal Angsuran (Rp) *"
            lblNominal.UseMnemonic = False
            ' 
            ' lblDenda
            ' 
            lblDenda.AutoSize = True
            lblDenda.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblDenda.ForeColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
            lblDenda.Location = New Point(0, 385)
            lblDenda.Margin = New Padding(0, 18, 0, 4)
            lblDenda.Name = "lblDenda"
            lblDenda.Size = New Size(261, 25)
            lblDenda.TabIndex = 5
            lblDenda.Text = "Denda / Keterlambatan (Rp)"
            lblDenda.UseMnemonic = False
            ' 
            ' pnlTotal
            ' 
            pnlTotal.BackColor = Color.FromArgb(CByte(255), CByte(235), CByte(238))
            pnlTotal.BorderStyle = BorderStyle.FixedSingle
            pnlTotal.Controls.Add(lblTotalBayarVal)
            pnlTotal.Controls.Add(lblTotalTitle)
            pnlTotal.Dock = DockStyle.Fill
            pnlTotal.Location = New Point(0, 535)
            pnlTotal.Margin = New Padding(0, 21, 0, 0)
            pnlTotal.MinimumSize = New Size(2, 101)
            pnlTotal.Name = "pnlTotal"
            pnlTotal.Padding = New Padding(15, 9, 15, 6)
            pnlTotal.Size = New Size(437, 101)
            pnlTotal.TabIndex = 9
            ' 
            ' lblTotalBayarVal
            ' 
            lblTotalBayarVal.Dock = DockStyle.Fill
            lblTotalBayarVal.Font = New Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblTotalBayarVal.ForeColor = Color.FromArgb(CByte(183), CByte(28), CByte(28))
            lblTotalBayarVal.Location = New Point(15, 39)
            lblTotalBayarVal.Margin = New Padding(4, 0, 4, 0)
            lblTotalBayarVal.Name = "lblTotalBayarVal"
            lblTotalBayarVal.Size = New Size(405, 54)
            lblTotalBayarVal.TabIndex = 0
            lblTotalBayarVal.Text = "Rp 0"
            lblTotalBayarVal.TextAlign = ContentAlignment.MiddleLeft
            lblTotalBayarVal.UseMnemonic = False
            ' 
            ' lblTotalTitle
            ' 
            lblTotalTitle.Dock = DockStyle.Top
            lblTotalTitle.Font = New Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
            lblTotalTitle.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
            lblTotalTitle.Location = New Point(15, 9)
            lblTotalTitle.Margin = New Padding(4, 0, 4, 0)
            lblTotalTitle.Name = "lblTotalTitle"
            lblTotalTitle.Size = New Size(405, 30)
            lblTotalTitle.TabIndex = 1
            lblTotalTitle.Text = "TOTAL BAYAR:"
            lblTotalTitle.TextAlign = ContentAlignment.BottomLeft
            lblTotalTitle.UseMnemonic = False
            ' 
            ' flpFormButtons
            ' 
            flpFormButtons.AutoSize = True
            flpFormButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink
            flpFormButtons.Controls.Add(btnBayar)
            flpFormButtons.Controls.Add(btnKuitansi)
            flpFormButtons.Dock = DockStyle.Fill
            flpFormButtons.Location = New Point(0, 660)
            flpFormButtons.Margin = New Padding(0, 24, 0, 0)
            flpFormButtons.Name = "flpFormButtons"
            flpFormButtons.Size = New Size(437, 114)
            flpFormButtons.TabIndex = 10
            ' 
            ' btnBayar
            ' 
            btnBayar.AutoSize = True
            btnBayar.AutoSizeMode = AutoSizeMode.GrowAndShrink
            btnBayar.BackColor = Color.FromArgb(CByte(183), CByte(28), CByte(28))
            btnBayar.Cursor = Cursors.Hand
            btnBayar.FlatAppearance.BorderSize = 0
            btnBayar.FlatStyle = FlatStyle.Flat
            btnBayar.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            btnBayar.ForeColor = Color.White
            btnBayar.Location = New Point(0, 0)
            btnBayar.Margin = New Padding(0, 0, 15, 0)
            btnBayar.MinimumSize = New Size(0, 57)
            btnBayar.Name = "btnBayar"
            btnBayar.Padding = New Padding(18, 9, 18, 9)
            btnBayar.Size = New Size(258, 57)
            btnBayar.TabIndex = 0
            btnBayar.Text = "💳 Proses Pembayaran"
            btnBayar.UseVisualStyleBackColor = False
            ' 
            ' btnKuitansi
            ' 
            btnKuitansi.AutoSize = True
            btnKuitansi.AutoSizeMode = AutoSizeMode.GrowAndShrink
            btnKuitansi.BackColor = Color.White
            btnKuitansi.Cursor = Cursors.Hand
            btnKuitansi.FlatAppearance.BorderColor = Color.FromArgb(CByte(183), CByte(28), CByte(28))
            btnKuitansi.FlatStyle = FlatStyle.Flat
            btnKuitansi.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            btnKuitansi.ForeColor = Color.FromArgb(CByte(183), CByte(28), CByte(28))
            btnKuitansi.Location = New Point(0, 57)
            btnKuitansi.Margin = New Padding(0, 0, 15, 0)
            btnKuitansi.MinimumSize = New Size(0, 57)
            btnKuitansi.Name = "btnKuitansi"
            btnKuitansi.Padding = New Padding(18, 9, 18, 9)
            btnKuitansi.Size = New Size(213, 57)
            btnKuitansi.TabIndex = 1
            btnKuitansi.Text = "🖨️ Cetak Kuitansi"
            btnKuitansi.UseVisualStyleBackColor = False
            ' 
            ' numNominalBayar
            ' 
            numNominalBayar.Dock = DockStyle.Fill
            numNominalBayar.Location = New Point(3, 330)
            numNominalBayar.Name = "numNominalBayar"
            numNominalBayar.Size = New Size(431, 31)
            numNominalBayar.TabIndex = 11
            ' 
            ' cmbMetode
            ' 
            cmbMetode.Dock = DockStyle.Fill
            cmbMetode.DropDownStyle = ComboBoxStyle.DropDownList
            cmbMetode.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
            cmbMetode.FormattingEnabled = True
            cmbMetode.Items.AddRange(New Object() {"Tunai (Kasir)", "Transfer Bank Mandiri", "Transfer Bank BCA", "Transfer Bank BRI", "Potong Saldo Sukarela"})
            cmbMetode.Location = New Point(0, 481)
            cmbMetode.Margin = New Padding(0)
            cmbMetode.Name = "cmbMetode"
            cmbMetode.Size = New Size(437, 33)
            cmbMetode.TabIndex = 8
            ' 
            ' lblMetode
            ' 
            lblMetode.AutoSize = True
            lblMetode.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblMetode.ForeColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
            lblMetode.Location = New Point(0, 452)
            lblMetode.Margin = New Padding(0, 18, 0, 4)
            lblMetode.Name = "lblMetode"
            lblMetode.Size = New Size(196, 25)
            lblMetode.TabIndex = 7
            lblMetode.Text = "Metode Pembayaran"
            lblMetode.UseMnemonic = False
            ' 
            ' numDenda
            ' 
            numDenda.Dock = DockStyle.Fill
            numDenda.Location = New Point(3, 417)
            numDenda.Name = "numDenda"
            numDenda.Size = New Size(431, 31)
            numDenda.TabIndex = 12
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
            lblFormTitle.Text = "Form Kasir Angsuran"
            lblFormTitle.TextAlign = ContentAlignment.MiddleLeft
            lblFormTitle.UseMnemonic = False
            ' 
            ' cardRight
            ' 
            cardRight.BackColor = Color.White
            cardRight.BorderStyle = BorderStyle.FixedSingle
            cardRight.Controls.Add(dgvAngsuran)
            cardRight.Controls.Add(flpFilter)
            cardRight.Dock = DockStyle.Fill
            cardRight.Location = New Point(555, 15)
            cardRight.Margin = New Padding(15, 0, 0, 0)
            cardRight.Name = "cardRight"
            cardRight.Padding = New Padding(24)
            cardRight.Size = New Size(948, 852)
            cardRight.TabIndex = 1
            ' 
            ' dgvAngsuran
            ' 
            dgvAngsuran.AllowUserToAddRows = False
            dgvAngsuran.AllowUserToDeleteRows = False
            dgvAngsuran.BackgroundColor = Color.White
            dgvAngsuran.BorderStyle = BorderStyle.None
            dgvAngsuran.ColumnHeadersHeight = 34
            dgvAngsuran.Dock = DockStyle.Fill
            dgvAngsuran.Location = New Point(24, 93)
            dgvAngsuran.Margin = New Padding(4)
            dgvAngsuran.MultiSelect = False
            dgvAngsuran.Name = "dgvAngsuran"
            dgvAngsuran.ReadOnly = True
            dgvAngsuran.RowHeadersVisible = False
            dgvAngsuran.RowHeadersWidth = 62
            dgvAngsuran.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            dgvAngsuran.Size = New Size(898, 733)
            dgvAngsuran.TabIndex = 0
            ' 
            ' flpFilter
            ' 
            flpFilter.Controls.Add(lblSearch)
            flpFilter.Controls.Add(txtSearch)
            flpFilter.Dock = DockStyle.Top
            flpFilter.Location = New Point(24, 24)
            flpFilter.Margin = New Padding(4)
            flpFilter.Name = "flpFilter"
            flpFilter.Padding = New Padding(0, 6, 0, 6)
            flpFilter.Size = New Size(898, 69)
            flpFilter.TabIndex = 1
            flpFilter.WrapContents = False
            ' 
            ' lblSearch
            ' 
            lblSearch.Anchor = AnchorStyles.Left
            lblSearch.AutoSize = True
            lblSearch.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
            lblSearch.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
            lblSearch.Location = New Point(0, 10)
            lblSearch.Margin = New Padding(0, 0, 9, 0)
            lblSearch.Name = "lblSearch"
            lblSearch.Size = New Size(166, 25)
            lblSearch.TabIndex = 0
            lblSearch.Text = "🔍 Cari Transaksi:"
            lblSearch.UseMnemonic = False
            ' 
            ' txtSearch
            ' 
            txtSearch.Anchor = AnchorStyles.Left
            txtSearch.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
            txtSearch.Location = New Point(175, 6)
            txtSearch.Margin = New Padding(0)
            txtSearch.Name = "txtSearch"
            txtSearch.Size = New Size(358, 33)
            txtSearch.TabIndex = 1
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
            pnlHeader.TabIndex = 1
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
            lblSubtitle.Text = "Penerimaan cicilan angsuran rutin, pemotongan pokok bunga, dan penerbitan kuitansi lunas."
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
            lblTitle.Text = "Pembayaran Angsuran Pinjaman"
            lblTitle.TextAlign = ContentAlignment.MiddleLeft
            lblTitle.UseMnemonic = False
            ' 
            ' AngsuranView
            ' 
            AutoScaleDimensions = New SizeF(144F, 144F)
            AutoScaleMode = AutoScaleMode.Dpi
            BackColor = Color.FromArgb(CByte(248), CByte(249), CByte(250))
            Controls.Add(tlpContent)
            Controls.Add(pnlHeader)
            Margin = New Padding(4)
            Name = "AngsuranView"
            Padding = New Padding(36)
            Size = New Size(1575, 1047)
            tlpContent.ResumeLayout(False)
            cardForm.ResumeLayout(False)
            pnlScroll.ResumeLayout(False)
            pnlScroll.PerformLayout()
            tlpForm.ResumeLayout(False)
            tlpForm.PerformLayout()
            pnlInfo.ResumeLayout(False)
            pnlTotal.ResumeLayout(False)
            flpFormButtons.ResumeLayout(False)
            flpFormButtons.PerformLayout()
            cardRight.ResumeLayout(False)
            CType(dgvAngsuran, ComponentModel.ISupportInitialize).EndInit()
            flpFilter.ResumeLayout(False)
            flpFilter.PerformLayout()
            pnlHeader.ResumeLayout(False)
            ResumeLayout(False)

        End Sub

        Friend WithEvents tlpContent As System.Windows.Forms.TableLayoutPanel
        Friend WithEvents cardForm As System.Windows.Forms.Panel
        Friend WithEvents pnlScroll As System.Windows.Forms.Panel
        Friend WithEvents tlpForm As System.Windows.Forms.TableLayoutPanel
        Friend WithEvents lblPinjaman As System.Windows.Forms.Label
        Friend WithEvents cmbPinjaman As System.Windows.Forms.ComboBox
        Friend WithEvents pnlInfo As System.Windows.Forms.Panel
        Friend WithEvents lblDetailAngsuranKe As System.Windows.Forms.Label
        Friend WithEvents lblDetailAngsuranBln As System.Windows.Forms.Label
        Friend WithEvents lblDetailSisa As System.Windows.Forms.Label
        Friend WithEvents lblDetailPlafon As System.Windows.Forms.Label
        Friend WithEvents lblNominal As System.Windows.Forms.Label
        Friend WithEvents lblDenda As System.Windows.Forms.Label
        Friend WithEvents lblMetode As System.Windows.Forms.Label
        Friend WithEvents cmbMetode As System.Windows.Forms.ComboBox
        Friend WithEvents pnlTotal As System.Windows.Forms.Panel
        Friend WithEvents lblTotalBayarVal As System.Windows.Forms.Label
        Friend WithEvents lblTotalTitle As System.Windows.Forms.Label
        Friend WithEvents flpFormButtons As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents btnBayar As System.Windows.Forms.Button
        Friend WithEvents btnKuitansi As System.Windows.Forms.Button
        Friend WithEvents lblFormTitle As System.Windows.Forms.Label
        Friend WithEvents cardRight As System.Windows.Forms.Panel
        Friend WithEvents dgvAngsuran As System.Windows.Forms.DataGridView
        Friend WithEvents flpFilter As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents lblSearch As System.Windows.Forms.Label
        Friend WithEvents txtSearch As System.Windows.Forms.TextBox
        Friend WithEvents pnlHeader As System.Windows.Forms.Panel
        Friend WithEvents lblSubtitle As System.Windows.Forms.Label
        Friend WithEvents lblTitle As System.Windows.Forms.Label
        Friend WithEvents numNominalBayar As TextBox
        Friend WithEvents numDenda As TextBox

    End Class
End Namespace
