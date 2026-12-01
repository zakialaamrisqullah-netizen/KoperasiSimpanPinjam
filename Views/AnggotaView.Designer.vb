Namespace Views
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class AnggotaView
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
            Me.cardLeft = New System.Windows.Forms.Panel()
            Me.dgvAnggota = New System.Windows.Forms.DataGridView()
            Me.flpGridActions = New System.Windows.Forms.FlowLayoutPanel()
            Me.btnEdit = New System.Windows.Forms.Button()
            Me.btnHapus = New System.Windows.Forms.Button()
            Me.flpSearch = New System.Windows.Forms.FlowLayoutPanel()
            Me.lblSearch = New System.Windows.Forms.Label()
            Me.txtSearch = New System.Windows.Forms.TextBox()
            Me.lblFilterStatus = New System.Windows.Forms.Label()
            Me.cmbStatusFilter = New System.Windows.Forms.ComboBox()
            Me.cardRight = New System.Windows.Forms.Panel()
            Me.pnlInputs = New System.Windows.Forms.Panel()
            Me.tlpForm = New System.Windows.Forms.TableLayoutPanel()
            Me.lblNoAnggota = New System.Windows.Forms.Label()
            Me.txtNoAnggota = New System.Windows.Forms.TextBox()
            Me.lblNama = New System.Windows.Forms.Label()
            Me.txtNama = New System.Windows.Forms.TextBox()
            Me.lblNIK = New System.Windows.Forms.Label()
            Me.txtNIK = New System.Windows.Forms.TextBox()
            Me.lblTelp = New System.Windows.Forms.Label()
            Me.txtTelepon = New System.Windows.Forms.TextBox()
            Me.lblAlamat = New System.Windows.Forms.Label()
            Me.txtAlamat = New System.Windows.Forms.TextBox()
            Me.lblTanggal = New System.Windows.Forms.Label()
            Me.dtpTanggal = New System.Windows.Forms.DateTimePicker()
            Me.lblStatus = New System.Windows.Forms.Label()
            Me.cmbStatus = New System.Windows.Forms.ComboBox()
            Me.flpFormButtons = New System.Windows.Forms.FlowLayoutPanel()
            Me.btnSave = New System.Windows.Forms.Button()
            Me.btnCancel = New System.Windows.Forms.Button()
            Me.lblFormTitle = New System.Windows.Forms.Label()
            Me.pnlHeader = New System.Windows.Forms.Panel()
            Me.lblSubtitle = New System.Windows.Forms.Label()
            Me.lblTitle = New System.Windows.Forms.Label()
            CType(Me.dgvAnggota, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tlpContent.SuspendLayout()
            Me.cardLeft.SuspendLayout()
            Me.flpGridActions.SuspendLayout()
            Me.flpSearch.SuspendLayout()
            Me.cardRight.SuspendLayout()
            Me.pnlInputs.SuspendLayout()
            Me.tlpForm.SuspendLayout()
            Me.flpFormButtons.SuspendLayout()
            Me.pnlHeader.SuspendLayout()
            Me.SuspendLayout()
            '
            'tlpContent
            '
            Me.tlpContent.ColumnCount = 2
            Me.tlpContent.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
            Me.tlpContent.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 340.0!))
            Me.tlpContent.Controls.Add(Me.cardLeft, 0, 0)
            Me.tlpContent.Controls.Add(Me.cardRight, 1, 0)
            Me.tlpContent.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tlpContent.Name = "tlpContent"
            Me.tlpContent.Padding = New System.Windows.Forms.Padding(0, 10, 0, 0)
            Me.tlpContent.RowCount = 1
            Me.tlpContent.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
            Me.tlpContent.TabIndex = 0
            '
            'cardLeft
            '
            Me.cardLeft.BackColor = System.Drawing.Color.White
            Me.cardLeft.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.cardLeft.Controls.Add(Me.dgvAnggota)
            Me.cardLeft.Controls.Add(Me.flpGridActions)
            Me.cardLeft.Controls.Add(Me.flpSearch)
            Me.cardLeft.Dock = System.Windows.Forms.DockStyle.Fill
            Me.cardLeft.Margin = New System.Windows.Forms.Padding(0, 0, 10, 0)
            Me.cardLeft.Name = "cardLeft"
            Me.cardLeft.Padding = New System.Windows.Forms.Padding(16)
            Me.cardLeft.TabIndex = 0
            '
            'dgvAnggota
            '
            Me.dgvAnggota.AllowUserToAddRows = False
            Me.dgvAnggota.AllowUserToDeleteRows = False
            Me.dgvAnggota.BackgroundColor = System.Drawing.Color.White
            Me.dgvAnggota.BorderStyle = System.Windows.Forms.BorderStyle.None
            Me.dgvAnggota.Dock = System.Windows.Forms.DockStyle.Fill
            Me.dgvAnggota.MultiSelect = False
            Me.dgvAnggota.Name = "dgvAnggota"
            Me.dgvAnggota.ReadOnly = True
            Me.dgvAnggota.RowHeadersVisible = False
            Me.dgvAnggota.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
            Me.dgvAnggota.TabIndex = 0
            '
            'flpGridActions
            '
            Me.flpGridActions.Controls.Add(Me.btnEdit)
            Me.flpGridActions.Controls.Add(Me.btnHapus)
            Me.flpGridActions.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.flpGridActions.Name = "flpGridActions"
            Me.flpGridActions.Padding = New System.Windows.Forms.Padding(0, 8, 0, 0)
            Me.flpGridActions.Size = New System.Drawing.Size(300, 50)
            Me.flpGridActions.TabIndex = 1
            Me.flpGridActions.WrapContents = False
            '
            'btnEdit
            '
            Me.btnEdit.AutoSize = True
            Me.btnEdit.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
            Me.btnEdit.BackColor = System.Drawing.Color.White
            Me.btnEdit.Cursor = System.Windows.Forms.Cursors.Hand
            Me.btnEdit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(183, 28, 28)
            Me.btnEdit.FlatAppearance.BorderSize = 1
            Me.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.btnEdit.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnEdit.ForeColor = System.Drawing.Color.FromArgb(183, 28, 28)
            Me.btnEdit.Margin = New System.Windows.Forms.Padding(0, 0, 10, 0)
            Me.btnEdit.MinimumSize = New System.Drawing.Size(0, 38)
            Me.btnEdit.Name = "btnEdit"
            Me.btnEdit.Padding = New System.Windows.Forms.Padding(12, 6, 12, 6)
            Me.btnEdit.TabIndex = 0
            Me.btnEdit.Text = "✏️ Edit Terpilih"
            Me.btnEdit.UseVisualStyleBackColor = False
            '
            'btnHapus
            '
            Me.btnHapus.AutoSize = True
            Me.btnHapus.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
            Me.btnHapus.BackColor = System.Drawing.Color.White
            Me.btnHapus.Cursor = System.Windows.Forms.Cursors.Hand
            Me.btnHapus.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240)
            Me.btnHapus.FlatAppearance.BorderSize = 1
            Me.btnHapus.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.btnHapus.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnHapus.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59)
            Me.btnHapus.Margin = New System.Windows.Forms.Padding(0, 0, 10, 0)
            Me.btnHapus.MinimumSize = New System.Drawing.Size(0, 38)
            Me.btnHapus.Name = "btnHapus"
            Me.btnHapus.Padding = New System.Windows.Forms.Padding(12, 6, 12, 6)
            Me.btnHapus.TabIndex = 1
            Me.btnHapus.Text = "🗑️ Hapus"
            Me.btnHapus.UseVisualStyleBackColor = False
            '
            'flpSearch
            '
            Me.flpSearch.Controls.Add(Me.lblSearch)
            Me.flpSearch.Controls.Add(Me.txtSearch)
            Me.flpSearch.Controls.Add(Me.lblFilterStatus)
            Me.flpSearch.Controls.Add(Me.cmbStatusFilter)
            Me.flpSearch.Dock = System.Windows.Forms.DockStyle.Top
            Me.flpSearch.Name = "flpSearch"
            Me.flpSearch.Padding = New System.Windows.Forms.Padding(0, 4, 0, 4)
            Me.flpSearch.Size = New System.Drawing.Size(300, 46)
            Me.flpSearch.TabIndex = 2
            Me.flpSearch.WrapContents = False
            '
            'lblSearch
            '
            Me.lblSearch.Anchor = CType((System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.lblSearch.AutoSize = True
            Me.lblSearch.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblSearch.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
            Me.lblSearch.Margin = New System.Windows.Forms.Padding(0, 0, 6, 0)
            Me.lblSearch.Name = "lblSearch"
            Me.lblSearch.TabIndex = 0
            Me.lblSearch.Text = "🔍 Cari:"
            Me.lblSearch.UseMnemonic = False
            '
            'txtSearch
            '
            Me.txtSearch.Anchor = CType((System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.txtSearch.Dock = System.Windows.Forms.DockStyle.None
            Me.txtSearch.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.txtSearch.Margin = New System.Windows.Forms.Padding(0, 0, 16, 0)
            Me.txtSearch.Name = "txtSearch"
            Me.txtSearch.Size = New System.Drawing.Size(220, 25)
            Me.txtSearch.TabIndex = 1
            '
            'lblFilterStatus
            '
            Me.lblFilterStatus.Anchor = CType((System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.lblFilterStatus.AutoSize = True
            Me.lblFilterStatus.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblFilterStatus.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
            Me.lblFilterStatus.Margin = New System.Windows.Forms.Padding(0, 0, 6, 0)
            Me.lblFilterStatus.Name = "lblFilterStatus"
            Me.lblFilterStatus.TabIndex = 2
            Me.lblFilterStatus.Text = "Status:"
            Me.lblFilterStatus.UseMnemonic = False
            '
            'cmbStatusFilter
            '
            Me.cmbStatusFilter.Anchor = CType((System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
            Me.cmbStatusFilter.Dock = System.Windows.Forms.DockStyle.None
            Me.cmbStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cmbStatusFilter.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmbStatusFilter.FormattingEnabled = True
            Me.cmbStatusFilter.Items.AddRange(New Object() {"Semua", "Aktif", "Nonaktif"})
            Me.cmbStatusFilter.Margin = New System.Windows.Forms.Padding(0, 0, 0, 0)
            Me.cmbStatusFilter.Name = "cmbStatusFilter"
            Me.cmbStatusFilter.Size = New System.Drawing.Size(130, 25)
            Me.cmbStatusFilter.TabIndex = 3
            '
            'cardRight
            '
            Me.cardRight.BackColor = System.Drawing.Color.White
            Me.cardRight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.cardRight.Controls.Add(Me.pnlInputs)
            Me.cardRight.Controls.Add(Me.lblFormTitle)
            Me.cardRight.Dock = System.Windows.Forms.DockStyle.Fill
            Me.cardRight.Margin = New System.Windows.Forms.Padding(10, 0, 0, 0)
            Me.cardRight.Name = "cardRight"
            Me.cardRight.Padding = New System.Windows.Forms.Padding(20)
            Me.cardRight.TabIndex = 1
            '
            'pnlInputs
            '
            Me.pnlInputs.AutoScroll = True
            Me.pnlInputs.Controls.Add(Me.tlpForm)
            Me.pnlInputs.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlInputs.Name = "pnlInputs"
            Me.pnlInputs.TabIndex = 0
            '
            'tlpForm
            '
            Me.tlpForm.AutoSize = True
            Me.tlpForm.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
            Me.tlpForm.ColumnCount = 1
            Me.tlpForm.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
            Me.tlpForm.Controls.Add(Me.lblNoAnggota, 0, 0)
            Me.tlpForm.Controls.Add(Me.txtNoAnggota, 0, 1)
            Me.tlpForm.Controls.Add(Me.lblNama, 0, 2)
            Me.tlpForm.Controls.Add(Me.txtNama, 0, 3)
            Me.tlpForm.Controls.Add(Me.lblNIK, 0, 4)
            Me.tlpForm.Controls.Add(Me.txtNIK, 0, 5)
            Me.tlpForm.Controls.Add(Me.lblTelp, 0, 6)
            Me.tlpForm.Controls.Add(Me.txtTelepon, 0, 7)
            Me.tlpForm.Controls.Add(Me.lblAlamat, 0, 8)
            Me.tlpForm.Controls.Add(Me.txtAlamat, 0, 9)
            Me.tlpForm.Controls.Add(Me.lblTanggal, 0, 10)
            Me.tlpForm.Controls.Add(Me.dtpTanggal, 0, 11)
            Me.tlpForm.Controls.Add(Me.lblStatus, 0, 12)
            Me.tlpForm.Controls.Add(Me.cmbStatus, 0, 13)
            Me.tlpForm.Controls.Add(Me.flpFormButtons, 0, 14)
            Me.tlpForm.Dock = System.Windows.Forms.DockStyle.Top
            Me.tlpForm.Name = "tlpForm"
            Me.tlpForm.RowCount = 15
            Me.tlpForm.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tlpForm.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tlpForm.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tlpForm.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tlpForm.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tlpForm.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tlpForm.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tlpForm.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tlpForm.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tlpForm.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tlpForm.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tlpForm.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tlpForm.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tlpForm.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tlpForm.RowStyles.Add(New System.Windows.Forms.RowStyle())
            Me.tlpForm.TabIndex = 0
            '
            'lblNoAnggota
            '
            Me.lblNoAnggota.AutoSize = True
            Me.lblNoAnggota.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblNoAnggota.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59)
            Me.lblNoAnggota.Margin = New System.Windows.Forms.Padding(0, 12, 0, 3)
            Me.lblNoAnggota.Name = "lblNoAnggota"
            Me.lblNoAnggota.TabIndex = 0
            Me.lblNoAnggota.Text = "No Anggota"
            Me.lblNoAnggota.UseMnemonic = False
            '
            'txtNoAnggota
            '
            Me.txtNoAnggota.BackColor = System.Drawing.Color.FromArgb(245, 245, 245)
            Me.txtNoAnggota.Dock = System.Windows.Forms.DockStyle.Fill
            Me.txtNoAnggota.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.txtNoAnggota.Margin = New System.Windows.Forms.Padding(0, 0, 0, 0)
            Me.txtNoAnggota.Name = "txtNoAnggota"
            Me.txtNoAnggota.ReadOnly = True
            Me.txtNoAnggota.TabIndex = 1
            '
            'lblNama
            '
            Me.lblNama.AutoSize = True
            Me.lblNama.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblNama.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59)
            Me.lblNama.Margin = New System.Windows.Forms.Padding(0, 12, 0, 3)
            Me.lblNama.Name = "lblNama"
            Me.lblNama.TabIndex = 2
            Me.lblNama.Text = "Nama Lengkap *"
            Me.lblNama.UseMnemonic = False
            '
            'txtNama
            '
            Me.txtNama.Dock = System.Windows.Forms.DockStyle.Fill
            Me.txtNama.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.txtNama.Margin = New System.Windows.Forms.Padding(0, 0, 0, 0)
            Me.txtNama.Name = "txtNama"
            Me.txtNama.TabIndex = 3
            '
            'lblNIK
            '
            Me.lblNIK.AutoSize = True
            Me.lblNIK.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblNIK.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59)
            Me.lblNIK.Margin = New System.Windows.Forms.Padding(0, 12, 0, 3)
            Me.lblNIK.Name = "lblNIK"
            Me.lblNIK.TabIndex = 4
            Me.lblNIK.Text = "Nomor Induk Kependudukan (NIK) *"
            Me.lblNIK.UseMnemonic = False
            '
            'txtNIK
            '
            Me.txtNIK.Dock = System.Windows.Forms.DockStyle.Fill
            Me.txtNIK.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.txtNIK.Margin = New System.Windows.Forms.Padding(0, 0, 0, 0)
            Me.txtNIK.Name = "txtNIK"
            Me.txtNIK.TabIndex = 5
            '
            'lblTelp
            '
            Me.lblTelp.AutoSize = True
            Me.lblTelp.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblTelp.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59)
            Me.lblTelp.Margin = New System.Windows.Forms.Padding(0, 12, 0, 3)
            Me.lblTelp.Name = "lblTelp"
            Me.lblTelp.TabIndex = 6
            Me.lblTelp.Text = "Nomor Telepon / WhatsApp *"
            Me.lblTelp.UseMnemonic = False
            '
            'txtTelepon
            '
            Me.txtTelepon.Dock = System.Windows.Forms.DockStyle.Fill
            Me.txtTelepon.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.txtTelepon.Margin = New System.Windows.Forms.Padding(0, 0, 0, 0)
            Me.txtTelepon.Name = "txtTelepon"
            Me.txtTelepon.TabIndex = 7
            '
            'lblAlamat
            '
            Me.lblAlamat.AutoSize = True
            Me.lblAlamat.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblAlamat.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59)
            Me.lblAlamat.Margin = New System.Windows.Forms.Padding(0, 12, 0, 3)
            Me.lblAlamat.Name = "lblAlamat"
            Me.lblAlamat.TabIndex = 8
            Me.lblAlamat.Text = "Alamat Domisili"
            Me.lblAlamat.UseMnemonic = False
            '
            'txtAlamat
            '
            Me.txtAlamat.Dock = System.Windows.Forms.DockStyle.Fill
            Me.txtAlamat.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.txtAlamat.Margin = New System.Windows.Forms.Padding(0, 0, 0, 0)
            Me.txtAlamat.MinimumSize = New System.Drawing.Size(0, 64)
            Me.txtAlamat.Multiline = True
            Me.txtAlamat.Name = "txtAlamat"
            Me.txtAlamat.TabIndex = 9
            '
            'lblTanggal
            '
            Me.lblTanggal.AutoSize = True
            Me.lblTanggal.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblTanggal.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59)
            Me.lblTanggal.Margin = New System.Windows.Forms.Padding(0, 12, 0, 3)
            Me.lblTanggal.Name = "lblTanggal"
            Me.lblTanggal.TabIndex = 10
            Me.lblTanggal.Text = "Tanggal Bergabung"
            Me.lblTanggal.UseMnemonic = False
            '
            'dtpTanggal
            '
            Me.dtpTanggal.Dock = System.Windows.Forms.DockStyle.Fill
            Me.dtpTanggal.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.dtpTanggal.Format = System.Windows.Forms.DateTimePickerFormat.Short
            Me.dtpTanggal.Margin = New System.Windows.Forms.Padding(0)
            Me.dtpTanggal.Name = "dtpTanggal"
            Me.dtpTanggal.TabIndex = 11
            '
            'lblStatus
            '
            Me.lblStatus.AutoSize = True
            Me.lblStatus.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblStatus.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59)
            Me.lblStatus.Margin = New System.Windows.Forms.Padding(0, 12, 0, 3)
            Me.lblStatus.Name = "lblStatus"
            Me.lblStatus.TabIndex = 12
            Me.lblStatus.Text = "Status Keanggotaan"
            Me.lblStatus.UseMnemonic = False
            '
            'cmbStatus
            '
            Me.cmbStatus.Dock = System.Windows.Forms.DockStyle.Fill
            Me.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cmbStatus.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmbStatus.FormattingEnabled = True
            Me.cmbStatus.Items.AddRange(New Object() {"Aktif", "Nonaktif"})
            Me.cmbStatus.Margin = New System.Windows.Forms.Padding(0, 0, 0, 0)
            Me.cmbStatus.Name = "cmbStatus"
            Me.cmbStatus.TabIndex = 13
            '
            'flpFormButtons
            '
            Me.flpFormButtons.AutoSize = True
            Me.flpFormButtons.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
            Me.flpFormButtons.Controls.Add(Me.btnSave)
            Me.flpFormButtons.Controls.Add(Me.btnCancel)
            Me.flpFormButtons.Dock = System.Windows.Forms.DockStyle.Fill
            Me.flpFormButtons.Margin = New System.Windows.Forms.Padding(0, 16, 0, 0)
            Me.flpFormButtons.Name = "flpFormButtons"
            Me.flpFormButtons.TabIndex = 14
            Me.flpFormButtons.WrapContents = True
            '
            'btnSave
            '
            Me.btnSave.AutoSize = True
            Me.btnSave.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
            Me.btnSave.BackColor = System.Drawing.Color.FromArgb(183, 28, 28)
            Me.btnSave.Cursor = System.Windows.Forms.Cursors.Hand
            Me.btnSave.FlatAppearance.BorderSize = 0
            Me.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.btnSave.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnSave.ForeColor = System.Drawing.Color.White
            Me.btnSave.Margin = New System.Windows.Forms.Padding(0, 0, 10, 0)
            Me.btnSave.MinimumSize = New System.Drawing.Size(0, 38)
            Me.btnSave.Name = "btnSave"
            Me.btnSave.Padding = New System.Windows.Forms.Padding(12, 6, 12, 6)
            Me.btnSave.TabIndex = 0
            Me.btnSave.Text = "💾 Simpan Anggota"
            Me.btnSave.UseVisualStyleBackColor = False
            '
            'btnCancel
            '
            Me.btnCancel.AutoSize = True
            Me.btnCancel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
            Me.btnCancel.BackColor = System.Drawing.Color.White
            Me.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand
            Me.btnCancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240)
            Me.btnCancel.FlatAppearance.BorderSize = 1
            Me.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.btnCancel.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.btnCancel.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59)
            Me.btnCancel.Margin = New System.Windows.Forms.Padding(0, 0, 10, 0)
            Me.btnCancel.MinimumSize = New System.Drawing.Size(0, 38)
            Me.btnCancel.Name = "btnCancel"
            Me.btnCancel.Padding = New System.Windows.Forms.Padding(12, 6, 12, 6)
            Me.btnCancel.TabIndex = 1
            Me.btnCancel.Text = "Reset / Baru"
            Me.btnCancel.UseVisualStyleBackColor = False
            '
            'lblFormTitle
            '
            Me.lblFormTitle.AutoSize = False
            Me.lblFormTitle.Dock = System.Windows.Forms.DockStyle.Top
            Me.lblFormTitle.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblFormTitle.ForeColor = System.Drawing.Color.FromArgb(183, 28, 28)
            Me.lblFormTitle.Name = "lblFormTitle"
            Me.lblFormTitle.Size = New System.Drawing.Size(300, 30)
            Me.lblFormTitle.TabIndex = 1
            Me.lblFormTitle.Text = "Form Data Anggota"
            Me.lblFormTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            Me.lblFormTitle.UseMnemonic = False
            '
            'pnlHeader
            '
            Me.pnlHeader.BackColor = System.Drawing.Color.Transparent
            Me.pnlHeader.Controls.Add(Me.lblSubtitle)
            Me.pnlHeader.Controls.Add(Me.lblTitle)
            Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
            Me.pnlHeader.Name = "pnlHeader"
            Me.pnlHeader.Size = New System.Drawing.Size(1002, 72)
            Me.pnlHeader.TabIndex = 1
            '
            'lblSubtitle
            '
            Me.lblSubtitle.AutoSize = False
            Me.lblSubtitle.Dock = System.Windows.Forms.DockStyle.Fill
            Me.lblSubtitle.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
            Me.lblSubtitle.Name = "lblSubtitle"
            Me.lblSubtitle.TabIndex = 0
            Me.lblSubtitle.Text = "Kelola data master keanggotaan koperasi, status kepesertaan, dan kontak."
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
            Me.lblTitle.TabIndex = 1
            Me.lblTitle.Text = "Manajemen Data Anggota"
            Me.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            Me.lblTitle.UseMnemonic = False
            '
            'AnggotaView
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.BackColor = System.Drawing.Color.FromArgb(248, 249, 250)
            Me.Padding = New System.Windows.Forms.Padding(24)
            Me.Size = New System.Drawing.Size(1050, 698)
            Me.Controls.Add(Me.tlpContent)
            Me.Controls.Add(Me.pnlHeader)
            Me.Name = "AnggotaView"
            Me.pnlHeader.ResumeLayout(False)
            Me.flpFormButtons.ResumeLayout(False)
            Me.flpFormButtons.PerformLayout()
            Me.tlpForm.ResumeLayout(False)
            Me.tlpForm.PerformLayout()
            Me.pnlInputs.ResumeLayout(False)
            Me.pnlInputs.PerformLayout()
            Me.cardRight.ResumeLayout(False)
            Me.flpSearch.ResumeLayout(False)
            Me.flpSearch.PerformLayout()
            Me.flpGridActions.ResumeLayout(False)
            Me.flpGridActions.PerformLayout()
            Me.cardLeft.ResumeLayout(False)
            Me.tlpContent.ResumeLayout(False)
            Me.tlpContent.PerformLayout()
            CType(Me.dgvAnggota, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)

        End Sub

        Friend WithEvents tlpContent As System.Windows.Forms.TableLayoutPanel
        Friend WithEvents cardLeft As System.Windows.Forms.Panel
        Friend WithEvents dgvAnggota As System.Windows.Forms.DataGridView
        Friend WithEvents flpGridActions As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents btnEdit As System.Windows.Forms.Button
        Friend WithEvents btnHapus As System.Windows.Forms.Button
        Friend WithEvents flpSearch As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents lblSearch As System.Windows.Forms.Label
        Friend WithEvents txtSearch As System.Windows.Forms.TextBox
        Friend WithEvents lblFilterStatus As System.Windows.Forms.Label
        Friend WithEvents cmbStatusFilter As System.Windows.Forms.ComboBox
        Friend WithEvents cardRight As System.Windows.Forms.Panel
        Friend WithEvents pnlInputs As System.Windows.Forms.Panel
        Friend WithEvents tlpForm As System.Windows.Forms.TableLayoutPanel
        Friend WithEvents lblNoAnggota As System.Windows.Forms.Label
        Friend WithEvents txtNoAnggota As System.Windows.Forms.TextBox
        Friend WithEvents lblNama As System.Windows.Forms.Label
        Friend WithEvents txtNama As System.Windows.Forms.TextBox
        Friend WithEvents lblNIK As System.Windows.Forms.Label
        Friend WithEvents txtNIK As System.Windows.Forms.TextBox
        Friend WithEvents lblTelp As System.Windows.Forms.Label
        Friend WithEvents txtTelepon As System.Windows.Forms.TextBox
        Friend WithEvents lblAlamat As System.Windows.Forms.Label
        Friend WithEvents txtAlamat As System.Windows.Forms.TextBox
        Friend WithEvents lblTanggal As System.Windows.Forms.Label
        Friend WithEvents dtpTanggal As System.Windows.Forms.DateTimePicker
        Friend WithEvents lblStatus As System.Windows.Forms.Label
        Friend WithEvents cmbStatus As System.Windows.Forms.ComboBox
        Friend WithEvents flpFormButtons As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents btnSave As System.Windows.Forms.Button
        Friend WithEvents btnCancel As System.Windows.Forms.Button
        Friend WithEvents lblFormTitle As System.Windows.Forms.Label
        Friend WithEvents pnlHeader As System.Windows.Forms.Panel
        Friend WithEvents lblSubtitle As System.Windows.Forms.Label
        Friend WithEvents lblTitle As System.Windows.Forms.Label

    End Class
End Namespace
