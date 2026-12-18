Imports System.Drawing
Imports System.Linq
Imports System.Data
Imports System.Windows.Forms
Imports KoperasiSimpanPinjam.Models
Imports KoperasiSimpanPinjam.Services
Imports KoperasiSimpanPinjam.Theme

Namespace Views
    ' Tampilan ada di AngsuranView.Designer.vb dan bisa diedit lewat tab [Design].
    ' File ini hanya berisi logika.
    Public Class AngsuranView

        Private _ready As Boolean = False

        Private Const MIN_ANGSURAN As Decimal = 50000D
        Private Const DENDA_PERSEN_PER_HARI As Decimal = 0.005D ' 0,5% per hari dari angsuran/bulan
        Private Const DENDA_MAKS_PERSEN As Decimal = 0.2D       ' Maksimal 20% dari angsuran/bulan

        Public Sub New()
            InitializeComponent()
            ApplyStyles()
            cmbMetode.SelectedIndex = 0
            _ready = True
            LoadPinjamanCombo()
            RefreshGrid()
        End Sub
        Private Function ParseNominal(txt As String) As Decimal
            Dim bersih = New String(txt.Where(Function(c) Char.IsDigit(c)).ToArray())
            Dim d As Decimal
            If Decimal.TryParse(bersih, d) Then Return d
            Return 0D
        End Function

        Private Sub Nominal_KeyPress(sender As Object, e As KeyPressEventArgs) Handles numNominalBayar.KeyPress
            If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then e.Handled = True
        End Sub

        Private Sub ApplyStyles()
            UITheme.ApplyPrimaryButton(btnBayar)
            UITheme.ApplySecondaryButton(btnKuitansi)
            UITheme.ApplyModernGrid(dgvAngsuran)

            ' Kunci kolom denda agar tidak bisa diubah manual oleh admin/petugas
            numDenda.ReadOnly = True
            numDenda.TabStop = False
            numDenda.BackColor = Color.FromArgb(241, 245, 249)
            numDenda.ForeColor = UITheme.TextSecondary
        End Sub

        Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
            If _ready Then RefreshGrid()
        End Sub


        ' Item combo berbentuk "PJ-2024-001 - Nama (Sisa: ...)". Nomor pinjaman dibaca dari bagian sebelum " - ".
        ' (Versi lama memotong di tanda "-" pertama sehingga hanya "PJ" yang terbaca dan data tidak pernah ketemu.)
        Private Function GetSelectedPinjaman() As Pinjaman
            If cmbPinjaman.SelectedItem Is Nothing Then Return Nothing
            Dim noPinj = cmbPinjaman.SelectedItem.ToString().Split(New String() {" - "}, StringSplitOptions.None)(0).Trim()
            Return DataService.Instance.DaftarPinjaman.FirstOrDefault(Function(p) p.NoPinjaman = noPinj)
        End Function

        Public Sub LoadPinjamanCombo()
            cmbPinjaman.Items.Clear()
            For Each p In DataService.Instance.DaftarPinjaman.Where(Function(x) x.Status = "Berjalan")
                cmbPinjaman.Items.Add($"{p.NoPinjaman} - {p.NamaAnggota} (Sisa: {UITheme.FormatRupiah(p.SisaPokok)})")
            Next
            If cmbPinjaman.Items.Count > 0 Then
                cmbPinjaman.SelectedIndex = 0
            Else
                ResetDetail()
            End If
        End Sub
        Private Sub Nominal_TextChanged(sender As Object, e As EventArgs) Handles numNominalBayar.TextChanged, numDenda.TextChanged
            UpdateTotalBayar()
        End Sub

        Private Sub UpdateTotalBayar()
            If Not _ready Then Return
            Dim total = ParseNominal(numNominalBayar.Text) + ParseNominal(numDenda.Text)
            lblTotalBayarVal.Text = UITheme.FormatRupiah(total)
        End Sub
        Private Function HitungDendaOtomatis(pinj As Pinjaman, angsuranKe As Integer, ByRef hariTerlambat As Integer, ByRef jatuhTempo As DateTime) As Decimal
            hariTerlambat = 0
            jatuhTempo = pinj.TanggalPengajuan.Date.AddMonths(angsuranKe)
            If DateTime.Today <= jatuhTempo Then Return 0D

            hariTerlambat = (DateTime.Today - jatuhTempo).Days
            Dim dendaHarian = pinj.AngsuranPerBulan * DENDA_PERSEN_PER_HARI * hariTerlambat
            Dim dendaMaks = pinj.AngsuranPerBulan * DENDA_MAKS_PERSEN
            Return Math.Round(Math.Min(dendaHarian, dendaMaks), 0)
        End Function

        Private Sub ResetDetail()
            numNominalBayar.Text = "0"
            numDenda.Text = "0"
            lblDenda.Text = "Denda / Keterlambatan (Otomatis)"

            lblDetailPlafon.Text = "Total Pinjaman: Rp 0"
            lblDetailSisa.Text = "Sisa Piutang: Rp 0"
            lblDetailAngsuranBln.Text = "Angsuran / Bln: Rp 0"
            lblDetailAngsuranKe.Text = "Rencana Angsuran Ke: -"

            UpdateTotalBayar()
        End Sub

        Private Sub cmbPinjaman_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbPinjaman.SelectedIndexChanged
            If Not _ready Then Return

            Dim ds = DataService.Instance
            Dim pinj = GetSelectedPinjaman()

            If pinj Is Nothing Then
                ResetDetail()
                Return
            End If

            lblDetailPlafon.Text = $"Total Pinjaman: {UITheme.FormatRupiah(pinj.TotalPinjaman)}"
            lblDetailSisa.Text = $"Sisa Piutang: {UITheme.FormatRupiah(pinj.SisaPokok)}"
            lblDetailAngsuranBln.Text = $"Angsuran / Bln: {UITheme.FormatRupiah(pinj.AngsuranPerBulan)}"

            Dim riwayatCount = ds.DaftarAngsuran.Where(Function(a) a.NoPinjaman = pinj.NoPinjaman).Count()
            Dim angsuranKe = riwayatCount + 1
            Dim hariTerlambat As Integer = 0
            Dim jatuhTempo As DateTime = DateTime.Today
            Dim dendaOtomatis = HitungDendaOtomatis(pinj, angsuranKe, hariTerlambat, jatuhTempo)

            lblDetailAngsuranKe.Text = $"Rencana Angsuran Ke: {angsuranKe} dari {pinj.TenorBulan} (Jatuh Tempo: {jatuhTempo:dd/MM/yyyy})"
            numDenda.Text = dendaOtomatis.ToString("0")
            lblDenda.Text = If(hariTerlambat > 0,
                               $"Denda Otomatis (Telat {hariTerlambat} hari)",
                               "Denda Otomatis (Tepat Waktu)")

            numNominalBayar.Text = Math.Round(
    Math.Min(pinj.AngsuranPerBulan, pinj.SisaPokok),
    0
).ToString("0")

            UpdateTotalBayar()
        End Sub

        Private Sub RefreshGrid()
            Dim ds = DataService.Instance
            Dim query = ds.DaftarAngsuran.AsEnumerable()

            If Not String.IsNullOrWhiteSpace(txtSearch.Text) Then
                Dim k = txtSearch.Text.ToLower().Trim()
                query = query.Where(Function(a) a.NamaAnggota.ToLower().Contains(k) OrElse a.NoKuitansi.ToLower().Contains(k) OrElse a.NoPinjaman.ToLower().Contains(k))
            End If

            Dim dt As New DataTable()
            dt.Columns.Add("No Kuitansi")
            dt.Columns.Add("Tanggal")
            dt.Columns.Add("No Pinjam")
            dt.Columns.Add("Anggota")
            dt.Columns.Add("Ke-")
            dt.Columns.Add("Angsuran")
            dt.Columns.Add("Denda")
            dt.Columns.Add("Total Bayar")
            dt.Columns.Add("Sisa Piutang")

            For Each item In query.OrderByDescending(Function(x) x.TanggalBayar)
                dt.Rows.Add(item.NoKuitansi, item.TanggalBayar.ToString("dd/MM/yyyy HH:mm"), item.NoPinjaman, item.NamaAnggota, item.AngsuranKe, UITheme.FormatRupiah(item.JumlahBayar), UITheme.FormatRupiah(item.Denda), UITheme.FormatRupiah(item.TotalBayar), UITheme.FormatRupiah(item.SisaPinjaman))
            Next

            dgvAngsuran.DataSource = dt
            UITheme.FitGridColumns(dgvAngsuran)
        End Sub


        Private Sub btnBayar_Click(sender As Object, e As EventArgs) Handles btnBayar.Click

            If cmbPinjaman.SelectedIndex < 0 Then
                MessageBox.Show("Silakan pilih fasilitas pinjaman aktif yang ingin dibayar.",
                        "Peringatan",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning)
                Return
            End If

            If cmbMetode.SelectedIndex < 0 Then
                MessageBox.Show("Silakan pilih metode pembayaran.")
                Return
            End If

            Dim ds = DataService.Instance
            Dim pinj = GetSelectedPinjaman()

            If pinj Is Nothing Then Return

            Dim riwayatCount = ds.DaftarAngsuran.Where(Function(a) a.NoPinjaman = pinj.NoPinjaman).Count()
            Dim angsuranKe = riwayatCount + 1
            Dim hariTerlambat As Integer = 0
            Dim jatuhTempo As DateTime = DateTime.Today

            Dim bayar As Decimal = ParseNominal(numNominalBayar.Text)
            ' Hitung ulang denda dari sistem agar tidak bisa dimanipulasi dari UI
            Dim denda As Decimal = HitungDendaOtomatis(pinj, angsuranKe, hariTerlambat, jatuhTempo)
            numDenda.Text = denda.ToString("0")

            If bayar <= 0D Then
                MessageBox.Show("Nominal pembayaran harus lebih dari 0.")
                Return
            End If

            If pinj.SisaPokok >= MIN_ANGSURAN AndAlso bayar < MIN_ANGSURAN Then
                MessageBox.Show($"Nominal pembayaran minimal {UITheme.FormatRupiah(MIN_ANGSURAN)}.",
                                "Peringatan",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning)
                Return
            ElseIf pinj.SisaPokok < MIN_ANGSURAN AndAlso bayar < pinj.SisaPokok Then
                MessageBox.Show($"Sisa piutang kurang dari {UITheme.FormatRupiah(MIN_ANGSURAN)}. Silakan bayar lunas sebesar {UITheme.FormatRupiah(pinj.SisaPokok)}.",
                                "Peringatan",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning)
                Return
            End If

            If bayar > pinj.SisaPokok Then
                MessageBox.Show("Nominal pembayaran melebihi sisa piutang.")
                Return
            End If

            Dim sisaBaru As Decimal =
        Math.Max(0D, pinj.SisaPokok - bayar)

            Dim newId As Integer =
        If(ds.DaftarAngsuran.Any(),
           ds.DaftarAngsuran.Max(Function(x) x.Id) + 1,
           1)

            Dim noKwt = ds.GetNextNoKuitansi()

            Dim ang As New Angsuran(
        newId,
        noKwt,
        pinj.NoPinjaman,
        DateTime.Now,
        pinj.NoAnggota,
        pinj.NamaAnggota,
        riwayatCount + 1,
        bayar,
        denda,
        sisaBaru,
        cmbMetode.SelectedItem.ToString()
    )

            pinj.SisaPokok = sisaBaru

            If sisaBaru <= 0D Then
                pinj.Status = "Lunas"
            End If

            ds.AddAngsuran(ang, pinj)

            RefreshGrid()
            LoadPinjamanCombo()

            Dim statusMsg As String =
        If(sisaBaru <= 0D,
           "PINJAMAN TELAH LUNAS SEPENUHNYA!",
           $"Sisa piutang pinjaman kini: {UITheme.FormatRupiah(sisaBaru)}")

            MessageBox.Show(
        $"Pembayaran angsuran ke-{ang.AngsuranKe} berhasil diproses!" &
        Environment.NewLine &
        $"No Kuitansi: {noKwt}" &
        Environment.NewLine &
        $"Total Bayar: {UITheme.FormatRupiah(ang.TotalBayar)}" &
        Environment.NewLine & Environment.NewLine &
        statusMsg,
        "Transaksi Sukses",
        MessageBoxButtons.OK,
        MessageBoxIcon.Information
    )

        End Sub


        Private Sub btnKuitansi_Click(sender As Object, e As EventArgs) Handles btnKuitansi.Click
            If dgvAngsuran.SelectedRows.Count = 0 Then
                MessageBox.Show("Pilih transaksi angsuran dari tabel riwayat untuk mencetak kuitansi.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            Dim row = dgvAngsuran.SelectedRows(0)
            Dim msg = $"========================================{Environment.NewLine}" &
                      $"      KOPERASI SIMPAN PINJAM MERAH PUTIH{Environment.NewLine}" &
                      $"            KUITANSI ANGSURAN PINJAMAN{Environment.NewLine}" &
                      $"========================================{Environment.NewLine}" &
                      $"No Kuitansi  : {row.Cells("No Kuitansi").Value}{Environment.NewLine}" &
                      $"Tanggal      : {row.Cells("Tanggal").Value}{Environment.NewLine}" &
                      $"No Fasilitas : {row.Cells("No Pinjam").Value}{Environment.NewLine}" &
                      $"Anggota      : {row.Cells("Anggota").Value}{Environment.NewLine}" &
                      $"Angsuran Ke  : {row.Cells("Ke-").Value}{Environment.NewLine}" &
                      $"Nominal Bayar: {row.Cells("Angsuran").Value}{Environment.NewLine}" &
                      $"Denda        : {row.Cells("Denda").Value}{Environment.NewLine}" &
                      $"TOTAL BAYAR  : {row.Cells("Total Bayar").Value}{Environment.NewLine}" &
                      $"Sisa Piutang : {row.Cells("Sisa Piutang").Value}{Environment.NewLine}" &
                      $"========================================{Environment.NewLine}" &
                      $"Kuitansi ini dicetak secara otomatis oleh sistem komputer."

            MessageBox.Show(msg, "Cetak Kuitansi Angsuran", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End Sub

        Private Sub tlpForm_Paint(sender As Object, e As PaintEventArgs) Handles tlpForm.Paint

        End Sub

    End Class
End Namespace
