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
            Me.tlpContent = New System.Windows.Forms.TableLayoutPanel()
            Me.cardForm = New System.Windows.Forms.Panel()
            Me.pnlScroll = New System.Windows.Forms.Panel()
            Me.tlpForm = New System.Windows.Forms.TableLayoutPanel()
            Me.lblPinjaman = New System.Windows.Forms.Label()
            Me.cmbPinjaman = New System.Windows.Forms.ComboBox()
            Me.pnlInfo = New System.Windows.Forms.Panel()
            Me.lblDetailAngsuranKe = New System.Windows.Forms.Label()
            Me.lblDetailAngsuranBln = New System.Windows.Forms.Label()
            Me.lblDetailSisa = New System.Windows.Forms.Label()
            Me.lblDetailPlafon = New System.Windows.Forms.Label()
            Me.lblNominal = New System.Windows.Forms.Label()
            Me.lblDenda = New System.Windows.Forms.Label()
            Me.pnlTotal = New System.Windows.Forms.Panel()
            Me.lblTotalBayarVal = New System.Windows.Forms.Label()
            Me.lblTotalTitle = New System.Windows.Forms.Label()
            Me.flpFormButtons = New System.Windows.Forms.FlowLayoutPanel()
            Me.btnBayar = New System.Windows.Forms.Button()
            Me.btnKuitansi = New System.Windows.Forms.Button()
            Me.numNominalBayar = New System.Windows.Forms.TextBox()
            Me.cmbMetode = New System.Windows.Forms.ComboBox()
            Me.lblMetode = New System.Windows.Forms.Label()
            Me.numDenda = New System.Windows.Forms.TextBox()
            Me.lblFormTitle = New System.Windows.Forms.Label()
            Me.cardRight = New System.Windows.Forms.Panel()
            Me.dgvAngsuran = New System.Windows.Forms.DataGridView()
            Me.flpFilter = New System.Windows.Forms.FlowLayoutPanel()
            Me.lblSearch = New System.Windows.Forms.Label()
            Me.txtSearch = New System.Windows.Forms.TextBox()
            Me.lblPeriode = New System.Windows.Forms.Label()
            Me.dtpTanggalAkhir = New System.Windows.Forms.DateTimePicker()
            Me.lblSampai = New System.Windows.Forms.Label()
            Me.dtpTanggalAwal = New System.Windows.Forms.DateTimePicker()
            Me.btnCetakLaporan = New System.Windows.Forms.Button()
            Me.pnlHeader = New System.Windows.Forms.Panel()
            Me.lblSubtitle = New System.Windows.Forms.Label()
            Me.lblTitle = New System.Windows.Forms.Label()
            Me.tlpContent.SuspendLayout()
            Me.cardForm.SuspendLayout()
            Me.pnlScroll.SuspendLayout()
            Me.tlpForm.SuspendLayout()
            Me.pnlInfo.SuspendLayout()
            Me.pnlTotal.SuspendLayout()
            Me.flpFormButtons.SuspendLayout()
            Me.cardRight.SuspendLayout()
            CType(Me.dgvAngsuran, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.flpFilter.SuspendLayout()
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
            Me.tlpContent.Location = New System.Drawing.Point(36, 144)
            Me.tlpContent.Margin = New System.Windows.Forms.Padding(4)
            Me.tlpContent.Name = "tlpContent"
            Me.tlpContent.Padding = New System.Windows.Forms.Padding(0, 14, 0, 0)
            Me.tlpContent.RowCount = 1
            Me.tlpContent.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
            Me.tlpContent.Size = New System.Drawing.Size(1502, 866)
            Me.tlpContent.TabIndex = 0
            '
            'cardForm
            '
            Me.cardForm.BackColor = System.Drawing.Color.White
            Me.cardForm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.cardForm.Controls.Add(Me.pnlScroll)
            Me.cardForm.Controls.Add(Me.lblFormTitle)
            Me.cardForm.Dock = System.Windows.Forms.DockStyle.Fill
            Me.cardForm.Location = New System.Drawing.Point(0, 14)
            Me.cardForm.Margin = New System.Windows.Forms.Padding(0, 0, 14, 0)
            Me.cardForm.Name = "cardForm"
            Me.cardForm.Padding = New System.Windows.Forms.Padding(30)
            Me.cardForm.Size = New System.Drawing.Size(526, 852)
            Me.cardForm.TabIndex = 0
            '
            'pnlScroll
            '
            Me.pnlScroll.AutoScroll = True
            Me.pnlScroll.Controls.Add(Me.tlpForm)
            Me.pnlScroll.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlScroll.Location = New System.Drawing.Point(30, 76)
            Me.pnlScroll.Margin = New System.Windows.Forms.Padding(4)
            Me.pnlScroll.Name = "pnlScroll"
            Me.pnlScroll.Size = New System.Drawing.Size(464, 744)
            Me.pnlScroll.TabIndex = 0
            '
            'tlpForm
            '
            Me.tlpForm.AutoSize = True
            Me.tlpForm.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
            Me.tlpForm.ColumnCount = 1
            Me.tlpForm.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
            Me.tlpForm.Controls.Add(Me.lblPinjaman, 0, 0)
            Me.tlpForm.Controls.Add(Me.cmbPinjaman, 0, 1)
            Me.tlpForm.Controls.Add(Me.pnlInfo, 0, 2)
            Me.tlpForm.Controls.Add(Me.lblNominal, 0, 3)
            Me.tlpForm.Controls.Add(Me.lblDenda, 0, 7)
            Me.tlpForm.Controls.Add(Me.pnlTotal, 0, 12)
            Me.tlpForm.Controls.Add(Me.flpFormButtons, 0, 13)
            Me.tlpForm.Controls.Add(Me.numNominalBayar, 0, 5)
            Me.tlpForm.Controls.Add(Me.cmbMetode, 0, 11)
            Me.tlpForm.Controls.Add(Me.lblMetode, 0, 10)
            Me.tlpForm.Controls.Add(Me.numDenda, 0, 9)
            Me.tlpForm.Dock = System.Windows.Forms.DockStyle.Top
            Me.tlpForm.Location = New System.Drawing.Point(0, 0)
            Me.tlpForm.Margin = New System.Windows.Forms.Padding(4)
            Me.tlpForm.Name = "tlpForm"
            Me.tlpForm.RowCount = 14
            Me.tlpForm.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tlpForm.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tlpForm.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tlpForm.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tlpForm.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tlpForm.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
            Me.tlpForm.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
            Me.tlpForm.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tlpForm.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tlpForm.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
            Me.tlpForm.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tlpForm.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tlpForm.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tlpForm.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tlpForm.Size = New System.Drawing.Size(438, 778)
            Me.tlpForm.TabIndex = 0
            '
            'lblPinjaman
            '
            Me.lblPinjaman.AutoSize = True
            Me.lblPinjaman.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblPinjaman.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
            Me.lblPinjaman.Location = New System.Drawing.Point(0, 18)
            Me.lblPinjaman.Margin = New System.Windows.Forms.Padding(0, 18, 0, 4)
            Me.lblPinjaman.Name = "lblPinjaman"
            Me.lblPinjaman.Size = New System.Drawing.Size(272, 25)
            Me.lblPinjaman.TabIndex = 0
            Me.lblPinjaman.Text = "Pilih Fasilitas Pinjaman Aktif *"
            Me.lblPinjaman.UseMnemonic = False
            '
            'cmbPinjaman
            '
            Me.cmbPinjaman.Dock = System.Windows.Forms.DockStyle.Fill
            Me.cmbPinjaman.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cmbPinjaman.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmbPinjaman.FormattingEnabled = True
            Me.cmbPinjaman.Location = New System.Drawing.Point(0, 47)
            Me.cmbPinjaman.Margin = New System.Windows.Forms.Padding(0)
            Me.cmbPinjaman.Name = "cmbPinjaman"
            Me.cmbPinjaman.Size = New System.Drawing.Size(438, 33)
            Me.cmbPinjaman.TabIndex = 1
            '
            'pnlInfo
            '
            Me.pnlInfo.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(252, Byte), Integer))
            Me.pnlInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.pnlInfo.Controls.Add(Me.lblDetailAngsuranKe)
            Me.pnlInfo.Controls.Add(Me.lblDetailAngsuranBln)
            Me.pnlInfo.Controls.Add(Me.lblDetailSisa)
            Me.pnlInfo.Controls.Add(Me.lblDetailPlafon)
            Me.pnlInfo.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlInfo.Location = New System.Drawing.Point(0, 102)
            Me.pnlInfo.Margin = New System.Windows.Forms.Padding(0, 22, 0, 0)
            Me.pnlInfo.MinimumSize = New System.Drawing.Size(2, 180)
            Me.pnlInfo.Name = "pnlInfo"
            Me.pnlInfo.Padding = New System.Windows.Forms.Padding(14)
            Me.pnlInfo.Size = New System.Drawing.Size(438, 180)
            Me.pnlInfo.TabIndex = 2
            '
            'lblDetailAngsuranKe
            '
            Me.lblDetailAngsuranKe.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblDetailAngsuranKe.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblDetailAngsuranKe.ForeColor = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(185, Byte), Integer), CType(CType(129, Byte), Integer))
            Me.lblDetailAngsuranKe.Location = New System.Drawing.Point(14, 122)
            Me.lblDetailAngsuranKe.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblDetailAngsuranKe.Name = "lblDetailAngsuranKe"
            Me.lblDetailAngsuranKe.Size = New System.Drawing.Size(408, 36)
            Me.lblDetailAngsuranKe.TabIndex = 0
            Me.lblDetailAngsuranKe.Text = "Rencana Angsuran Ke: -"
            Me.lblDetailAngsuranKe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            Me.lblDetailAngsuranKe.UseMnemonic = False
            '
            'lblDetailAngsuranBln
            '
            Me.lblDetailAngsuranBln.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblDetailAngsuranBln.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblDetailAngsuranBln.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
            Me.lblDetailAngsuranBln.Location = New System.Drawing.Point(14, 86)
            Me.lblDetailAngsuranBln.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblDetailAngsuranBln.Name = "lblDetailAngsuranBln"
            Me.lblDetailAngsuranBln.Size = New System.Drawing.Size(408, 36)
            Me.lblDetailAngsuranBln.TabIndex = 1
            Me.lblDetailAngsuranBln.Text = "Angsuran / Bln: Rp 0"
            Me.lblDetailAngsuranBln.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            Me.lblDetailAngsuranBln.UseMnemonic = False
            '
            'lblDetailSisa
            '
            Me.lblDetailSisa.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblDetailSisa.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblDetailSisa.ForeColor = System.Drawing.Color.FromArgb(CType(CType(183, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(28, Byte), Integer))
            Me.lblDetailSisa.Location = New System.Drawing.Point(14, 50)
            Me.lblDetailSisa.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblDetailSisa.Name = "lblDetailSisa"
            Me.lblDetailSisa.Size = New System.Drawing.Size(408, 36)
            Me.lblDetailSisa.TabIndex = 2
            Me.lblDetailSisa.Text = "Sisa Piutang: Rp 0"
            Me.lblDetailSisa.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            Me.lblDetailSisa.UseMnemonic = False
            '
            'lblDetailPlafon
            '
            Me.lblDetailPlafon.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblDetailPlafon.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblDetailPlafon.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
            Me.lblDetailPlafon.Location = New System.Drawing.Point(14, 14)
            Me.lblDetailPlafon.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblDetailPlafon.Name = "lblDetailPlafon"
            Me.lblDetailPlafon.Size = New System.Drawing.Size(408, 36)
            Me.lblDetailPlafon.TabIndex = 3
            Me.lblDetailPlafon.Text = "Total Pinjaman: Rp 0"
            Me.lblDetailPlafon.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            Me.lblDetailPlafon.UseMnemonic = False
            '
            'lblNominal
            '
            Me.lblNominal.AutoSize = True
            Me.lblNominal.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblNominal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
            Me.lblNominal.Location = New System.Drawing.Point(0, 300)
            Me.lblNominal.Margin = New System.Windows.Forms.Padding(0, 18, 0, 4)
            Me.lblNominal.Name = "lblNominal"
            Me.lblNominal.Size = New System.Drawing.Size(237, 25)
            Me.lblNominal.TabIndex = 3
            Me.lblNominal.Text = "Nominal Angsuran (Rp) *"
            Me.lblNominal.UseMnemonic = False
            '
            'lblDenda
            '
            Me.lblDenda.AutoSize = True
            Me.lblDenda.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblDenda.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
            Me.lblDenda.Location = New System.Drawing.Point(0, 387)
            Me.lblDenda.Margin = New System.Windows.Forms.Padding(0, 18, 0, 4)
            Me.lblDenda.Name = "lblDenda"
            Me.lblDenda.Size = New System.Drawing.Size(261, 25)
            Me.lblDenda.TabIndex = 5
            Me.lblDenda.Text = "Denda / Keterlambatan (Rp)"
            Me.lblDenda.UseMnemonic = False
            '
            'pnlTotal
            '
            Me.pnlTotal.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(235, Byte), Integer), CType(CType(238, Byte), Integer))
            Me.pnlTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.pnlTotal.Controls.Add(Me.lblTotalBayarVal)
            Me.pnlTotal.Controls.Add(Me.lblTotalTitle)
            Me.pnlTotal.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlTotal.Location = New System.Drawing.Point(0, 538)
            Me.pnlTotal.Margin = New System.Windows.Forms.Padding(0, 22, 0, 0)
            Me.pnlTotal.MinimumSize = New System.Drawing.Size(2, 100)
            Me.pnlTotal.Name = "pnlTotal"
            Me.pnlTotal.Padding = New System.Windows.Forms.Padding(14, 10, 14, 6)
            Me.pnlTotal.Size = New System.Drawing.Size(438, 100)
            Me.pnlTotal.TabIndex = 9
            '
            'lblTotalBayarVal
            '
            Me.lblTotalBayarVal.Dock = System.Windows.Forms.DockStyle.Fill
            Me.lblTotalBayarVal.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblTotalBayarVal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(183, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(28, Byte), Integer))
            Me.lblTotalBayarVal.Location = New System.Drawing.Point(14, 40)
            Me.lblTotalBayarVal.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblTotalBayarVal.Name = "lblTotalBayarVal"
            Me.lblTotalBayarVal.Size = New System.Drawing.Size(408, 52)
            Me.lblTotalBayarVal.TabIndex = 0
            Me.lblTotalBayarVal.Text = "Rp 0"
            Me.lblTotalBayarVal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            Me.lblTotalBayarVal.UseMnemonic = False
            '
            'lblTotalTitle
            '
            Me.lblTotalTitle.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblTotalTitle.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblTotalTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
            Me.lblTotalTitle.Location = New System.Drawing.Point(14, 10)
            Me.lblTotalTitle.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblTotalTitle.Name = "lblTotalTitle"
            Me.lblTotalTitle.Size = New System.Drawing.Size(408, 30)
            Me.lblTotalTitle.TabIndex = 1
            Me.lblTotalTitle.Text = "TOTAL BAYAR:"
            Me.lblTotalTitle.TextAlign = System.Drawing.ContentAlignment.BottomLeft
            Me.lblTotalTitle.UseMnemonic = False
            '
            'flpFormButtons
            '
            Me.flpFormButtons.AutoSize = True
            Me.flpFormButtons.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
            Me.flpFormButtons.Controls.Add(Me.btnBayar)
            Me.flpFormButtons.Controls.Add(Me.btnKuitansi)
            Me.flpFormButtons.Dock = System.Windows.Forms.DockStyle.Fill
            Me.flpFormButtons.Location = New System.Drawing.Point(0, 662)
            Me.flpFormButtons.Margin = New System.Windows.Forms.Padding(0, 24, 0, 0)
            Me.flpFormButtons.Name = "flpFormButtons"
            Me.flpFormButtons.Size = New System.Drawing.Size(438, 116)
            Me.flpFormButtons.TabIndex = 10
            '
            'btnBayar
            '
            Me.btnBayar.AutoSize = True
            Me.btnBayar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
            Me.btnBayar.BackColor = System.Drawing.Color.FromArgb(CType(CType(183, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(28, Byte), Integer))
            Me.btnBayar.Cursor = System.Windows.Forms.Cursors.Hand
            Me.btnBayar.FlatAppearance.BorderSize = 0
            Me.btnBayar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.btnBayar.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnBayar.ForeColor = System.Drawing.Color.White
            Me.btnBayar.Location = New System.Drawing.Point(0, 0)
            Me.btnBayar.Margin = New System.Windows.Forms.Padding(0, 0, 14, 0)
            Me.btnBayar.MinimumSize = New System.Drawing.Size(0, 58)
            Me.btnBayar.Name = "btnBayar"
            Me.btnBayar.Padding = New System.Windows.Forms.Padding(18, 10, 18, 10)
            Me.btnBayar.Size = New System.Drawing.Size(258, 58)
            Me.btnBayar.TabIndex = 0
            Me.btnBayar.Text = "💳 Proses Pembayaran"
            Me.btnBayar.UseVisualStyleBackColor = False
            '
            'btnKuitansi
            '
            Me.btnKuitansi.AutoSize = True
            Me.btnKuitansi.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
            Me.btnKuitansi.BackColor = System.Drawing.Color.White
            Me.btnKuitansi.Cursor = System.Windows.Forms.Cursors.Hand
            Me.btnKuitansi.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(183, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(28, Byte), Integer))
            Me.btnKuitansi.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.btnKuitansi.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnKuitansi.ForeColor = System.Drawing.Color.FromArgb(CType(CType(183, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(28, Byte), Integer))
            Me.btnKuitansi.Location = New System.Drawing.Point(0, 58)
            Me.btnKuitansi.Margin = New System.Windows.Forms.Padding(0, 0, 14, 0)
            Me.btnKuitansi.MinimumSize = New System.Drawing.Size(0, 58)
            Me.btnKuitansi.Name = "btnKuitansi"
            Me.btnKuitansi.Padding = New System.Windows.Forms.Padding(18, 10, 18, 10)
            Me.btnKuitansi.Size = New System.Drawing.Size(213, 58)
            Me.btnKuitansi.TabIndex = 1
            Me.btnKuitansi.Text = "🖨️ Cetak Kuitansi"
            Me.btnKuitansi.UseVisualStyleBackColor = False
            '
            'numNominalBayar
            '
            Me.numNominalBayar.Dock = System.Windows.Forms.DockStyle.Fill
            Me.numNominalBayar.Location = New System.Drawing.Point(2, 331)
            Me.numNominalBayar.Margin = New System.Windows.Forms.Padding(2)
            Me.numNominalBayar.Name = "numNominalBayar"
            Me.numNominalBayar.Size = New System.Drawing.Size(434, 26)
            Me.numNominalBayar.TabIndex = 11
            '
            'cmbMetode
            '
            Me.cmbMetode.Dock = System.Windows.Forms.DockStyle.Fill
            Me.cmbMetode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cmbMetode.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmbMetode.FormattingEnabled = True
            Me.cmbMetode.Items.AddRange(New Object() {"Tunai (Kasir)", "Transfer Bank Mandiri", "Transfer Bank BCA", "Transfer Bank BRI", "Potong Saldo Sukarela"})
            Me.cmbMetode.Location = New System.Drawing.Point(0, 483)
            Me.cmbMetode.Margin = New System.Windows.Forms.Padding(0)
            Me.cmbMetode.Name = "cmbMetode"
            Me.cmbMetode.Size = New System.Drawing.Size(438, 33)
            Me.cmbMetode.TabIndex = 8
            '
            'lblMetode
            '
            Me.lblMetode.AutoSize = True
            Me.lblMetode.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblMetode.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
            Me.lblMetode.Location = New System.Drawing.Point(0, 454)
            Me.lblMetode.Margin = New System.Windows.Forms.Padding(0, 18, 0, 4)
            Me.lblMetode.Name = "lblMetode"
            Me.lblMetode.Size = New System.Drawing.Size(196, 25)
            Me.lblMetode.TabIndex = 7
            Me.lblMetode.Text = "Metode Pembayaran"
            Me.lblMetode.UseMnemonic = False
            '
            'numDenda
            '
            Me.numDenda.Dock = System.Windows.Forms.DockStyle.Fill
            Me.numDenda.Location = New System.Drawing.Point(2, 418)
            Me.numDenda.Margin = New System.Windows.Forms.Padding(2)
            Me.numDenda.Name = "numDenda"
            Me.numDenda.Size = New System.Drawing.Size(434, 26)
            Me.numDenda.TabIndex = 12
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
            Me.lblFormTitle.Text = "Form Kasir Angsuran"
            Me.lblFormTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            Me.lblFormTitle.UseMnemonic = False
            '
            'cardRight
            '
            Me.cardRight.BackColor = System.Drawing.Color.White
            Me.cardRight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.cardRight.Controls.Add(Me.dgvAngsuran)
            Me.cardRight.Controls.Add(Me.flpFilter)
            Me.cardRight.Dock = System.Windows.Forms.DockStyle.Fill
            Me.cardRight.Location = New System.Drawing.Point(554, 14)
            Me.cardRight.Margin = New System.Windows.Forms.Padding(14, 0, 0, 0)
            Me.cardRight.Name = "cardRight"
            Me.cardRight.Padding = New System.Windows.Forms.Padding(24)
            Me.cardRight.Size = New System.Drawing.Size(948, 852)
            Me.cardRight.TabIndex = 1
            '
            'dgvAngsuran
            '
            Me.dgvAngsuran.AllowUserToAddRows = False
            Me.dgvAngsuran.AllowUserToDeleteRows = False
            Me.dgvAngsuran.BackgroundColor = System.Drawing.Color.White
            Me.dgvAngsuran.BorderStyle = System.Windows.Forms.BorderStyle.None
            Me.dgvAngsuran.ColumnHeadersHeight = 34
            Me.dgvAngsuran.Dock = System.Windows.Forms.DockStyle.Fill
            Me.dgvAngsuran.Location = New System.Drawing.Point(24, 154)
            Me.dgvAngsuran.Margin = New System.Windows.Forms.Padding(4)
            Me.dgvAngsuran.MultiSelect = False
            Me.dgvAngsuran.Name = "dgvAngsuran"
            Me.dgvAngsuran.ReadOnly = True
            Me.dgvAngsuran.RowHeadersVisible = False
            Me.dgvAngsuran.RowHeadersWidth = 62
            Me.dgvAngsuran.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
            Me.dgvAngsuran.Size = New System.Drawing.Size(898, 672)
            Me.dgvAngsuran.TabIndex = 0
            '
            'flpFilter
            '
            Me.flpFilter.Controls.Add(Me.lblSearch)
            Me.flpFilter.Controls.Add(Me.txtSearch)
            Me.flpFilter.Controls.Add(Me.lblPeriode)
            Me.flpFilter.Controls.Add(Me.dtpTanggalAkhir)
            Me.flpFilter.Controls.Add(Me.lblSampai)
            Me.flpFilter.Controls.Add(Me.dtpTanggalAwal)
            Me.flpFilter.Controls.Add(Me.btnCetakLaporan)
            Me.flpFilter.Dock = System.Windows.Forms.DockStyle.Top
            Me.flpFilter.Location = New System.Drawing.Point(24, 24)
            Me.flpFilter.Margin = New System.Windows.Forms.Padding(4)
            Me.flpFilter.Name = "flpFilter"
            Me.flpFilter.Padding = New System.Windows.Forms.Padding(0, 6, 0, 6)
            Me.flpFilter.Size = New System.Drawing.Size(898, 130)
            Me.flpFilter.TabIndex = 1
            '
            'lblSearch
            '
            Me.lblSearch.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.lblSearch.AutoSize = True
            Me.lblSearch.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblSearch.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
            Me.lblSearch.Location = New System.Drawing.Point(0, 10)
            Me.lblSearch.Margin = New System.Windows.Forms.Padding(0, 0, 10, 0)
            Me.lblSearch.Name = "lblSearch"
            Me.lblSearch.Size = New System.Drawing.Size(166, 25)
            Me.lblSearch.TabIndex = 0
            Me.lblSearch.Text = "🔍 Cari Transaksi:"
            Me.lblSearch.UseMnemonic = False
            '
            'txtSearch
            '
            Me.txtSearch.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.flpFilter.SetFlowBreak(Me.txtSearch, True)
            Me.txtSearch.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.txtSearch.Location = New System.Drawing.Point(176, 6)
            Me.txtSearch.Margin = New System.Windows.Forms.Padding(0)
            Me.txtSearch.Name = "txtSearch"
            Me.txtSearch.Size = New System.Drawing.Size(358, 33)
            Me.txtSearch.TabIndex = 1
            '
            'lblPeriode
            '
            Me.lblPeriode.AutoSize = True
            Me.lblPeriode.Location = New System.Drawing.Point(3, 39)
            Me.lblPeriode.Name = "lblPeriode"
            Me.lblPeriode.Size = New System.Drawing.Size(104, 20)
            Me.lblPeriode.TabIndex = 2
            Me.lblPeriode.Text = "Tanggal Awal"
            '
            'dtpTanggalAkhir
            '
            Me.dtpTanggalAkhir.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.dtpTanggalAkhir.CustomFormat = "dd/MM/yyyy"
            Me.dtpTanggalAkhir.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpTanggalAkhir.Location = New System.Drawing.Point(113, 50)
            Me.dtpTanggalAkhir.Name = "dtpTanggalAkhir"
            Me.dtpTanggalAkhir.Size = New System.Drawing.Size(150, 26)
            Me.dtpTanggalAkhir.TabIndex = 5
            '
            'lblSampai
            '
            Me.lblSampai.AutoSize = True
            Me.lblSampai.Location = New System.Drawing.Point(269, 39)
            Me.lblSampai.Name = "lblSampai"
            Me.lblSampai.Size = New System.Drawing.Size(106, 20)
            Me.lblSampai.TabIndex = 4
            Me.lblSampai.Text = "Tanggal Akhir"
            '
            'dtpTanggalAwal
            '
            Me.dtpTanggalAwal.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.dtpTanggalAwal.CustomFormat = "dd/MM/yyyy"
            Me.dtpTanggalAwal.Format = System.Windows.Forms.DateTimePickerFormat.Custom
            Me.dtpTanggalAwal.Location = New System.Drawing.Point(381, 50)
            Me.dtpTanggalAwal.Name = "dtpTanggalAwal"
            Me.dtpTanggalAwal.Size = New System.Drawing.Size(150, 26)
            Me.dtpTanggalAwal.TabIndex = 3
            '
            'btnCetakLaporan
            '
            Me.btnCetakLaporan.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.btnCetakLaporan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.btnCetakLaporan.Location = New System.Drawing.Point(537, 42)
            Me.btnCetakLaporan.Name = "btnCetakLaporan"
            Me.btnCetakLaporan.Size = New System.Drawing.Size(165, 42)
            Me.btnCetakLaporan.TabIndex = 6
            Me.btnCetakLaporan.Text = "Cetak Laporan"
            Me.btnCetakLaporan.UseVisualStyleBackColor = True
            '
            'pnlHeader
            '
            Me.pnlHeader.BackColor = System.Drawing.Color.Transparent
            Me.pnlHeader.Controls.Add(Me.lblSubtitle)
            Me.pnlHeader.Controls.Add(Me.lblTitle)
            Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
            Me.pnlHeader.Location = New System.Drawing.Point(36, 36)
            Me.pnlHeader.Margin = New System.Windows.Forms.Padding(4)
            Me.pnlHeader.Name = "pnlHeader"
            Me.pnlHeader.Size = New System.Drawing.Size(1502, 108)
            Me.pnlHeader.TabIndex = 1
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
            Me.lblSubtitle.Text = "Penerimaan cicilan angsuran rutin, pemotongan pokok bunga, dan penerbitan kuitans" &
    "i lunas."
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
            Me.lblTitle.Text = "Pembayaran Angsuran Pinjaman"
            Me.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            Me.lblTitle.UseMnemonic = False
            '
            'AngsuranView
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(144.0!, 144.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(250, Byte), Integer))
            Me.Controls.Add(Me.tlpContent)
            Me.Controls.Add(Me.pnlHeader)
            Me.Margin = New System.Windows.Forms.Padding(4)
            Me.Name = "AngsuranView"
            Me.Padding = New System.Windows.Forms.Padding(36)
            Me.Size = New System.Drawing.Size(1574, 1046)
            Me.tlpContent.ResumeLayout(False)
            Me.cardForm.ResumeLayout(False)
            Me.pnlScroll.ResumeLayout(False)
            Me.pnlScroll.PerformLayout()
            Me.tlpForm.ResumeLayout(False)
            Me.tlpForm.PerformLayout()
            Me.pnlInfo.ResumeLayout(False)
            Me.pnlTotal.ResumeLayout(False)
            Me.flpFormButtons.ResumeLayout(False)
            Me.flpFormButtons.PerformLayout()
            Me.cardRight.ResumeLayout(False)
            CType(Me.dgvAngsuran, System.ComponentModel.ISupportInitialize).EndInit()
            Me.flpFilter.ResumeLayout(False)
            Me.flpFilter.PerformLayout()
            Me.pnlHeader.ResumeLayout(False)
            Me.ResumeLayout(False)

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
        Friend WithEvents lblPeriode As Label
        Friend WithEvents dtpTanggalAwal As DateTimePicker
        Friend WithEvents lblSampai As Label
        Friend WithEvents btnCetakLaporan As Button
        Friend WithEvents dtpTanggalAkhir As DateTimePicker
    End Class
End Namespace
