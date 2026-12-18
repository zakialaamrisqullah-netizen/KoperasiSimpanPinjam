Imports System.Drawing
Imports System.Linq
Imports System.Windows.Forms
Imports KoperasiSimpanPinjam.Models
Imports KoperasiSimpanPinjam.Services
Imports KoperasiSimpanPinjam.Theme

Namespace Views
    ' Tampilan ada di SimpananView.Designer.vb dan bisa diedit lewat tab [Design].
    ' File ini hanya berisi logika.
    Public Class SimpananView

        Private _ready As Boolean = False

        Public Sub New()
            InitializeComponent()
            ApplyStyles()
            cmbJenisSimpanan.SelectedIndex = 0
            cmbTipeTransaksi.SelectedIndex = 0
            cmbFilterJenis.SelectedIndex = 0
            _ready = True
            LoadAnggotaCombo()
            RefreshGrid()
            UpdateSummaryCards()
        End Sub

        Private Function ParseNominal(txt As String) As Decimal
            Dim bersih = New String(If(txt, "").Where(Function(c) Char.IsDigit(c)).ToArray())
            Dim d As Decimal
            If Decimal.TryParse(bersih, d) Then Return d
            Return 0D
        End Function

        Private Sub Nominal_KeyPress(sender As Object, e As KeyPressEventArgs) Handles numJumlah.KeyPress
            If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then e.Handled = True
        End Sub

        Private Sub ApplyStyles()
            UITheme.ApplyPrimaryButton(btnSubmit)

            UITheme.ApplyModernGrid(dgvSimpanan)
        End Sub

        Private Sub cmbFilterJenis_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbFilterJenis.SelectedIndexChanged
            If _ready Then RefreshGrid()
        End Sub

        Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
            If _ready Then RefreshGrid()
        End Sub

        Private Sub UpdateSummaryCards()
            Dim ds = DataService.Instance
            Dim totalPokok = ds.DaftarSimpanan.Where(Function(s) s.JenisSimpanan = "Pokok" AndAlso s.TipeTransaksi = "Setor").Sum(Function(s) s.Jumlah) -
                             ds.DaftarSimpanan.Where(Function(s) s.JenisSimpanan = "Pokok" AndAlso s.TipeTransaksi = "Tarik").Sum(Function(s) s.Jumlah)
            Dim totalWajib = ds.DaftarSimpanan.Where(Function(s) s.JenisSimpanan = "Wajib" AndAlso s.TipeTransaksi = "Setor").Sum(Function(s) s.Jumlah) -
                             ds.DaftarSimpanan.Where(Function(s) s.JenisSimpanan = "Wajib" AndAlso s.TipeTransaksi = "Tarik").Sum(Function(s) s.Jumlah)
            Dim totalSukarela = ds.DaftarSimpanan.Where(Function(s) s.JenisSimpanan = "Sukarela" AndAlso s.TipeTransaksi = "Setor").Sum(Function(s) s.Jumlah) -
                                ds.DaftarSimpanan.Where(Function(s) s.JenisSimpanan = "Sukarela" AndAlso s.TipeTransaksi = "Tarik").Sum(Function(s) s.Jumlah)
            Dim totalSemua = ds.GetTotalSimpananSemua()

            lblValPokok.Text = UITheme.FormatRupiah(totalPokok)
            lblValWajib.Text = UITheme.FormatRupiah(totalWajib)
            lblValSukarela.Text = UITheme.FormatRupiah(totalSukarela)
            lblValTotal.Text = UITheme.FormatRupiah(totalSemua)
        End Sub

        Public Sub LoadAnggotaCombo()
            cmbAnggota.Items.Clear()
            For Each ag In DataService.Instance.DaftarAnggota.Where(Function(a) a.Status = "Aktif")
                cmbAnggota.Items.Add(ag)
            Next
            If cmbAnggota.Items.Count > 0 Then
                cmbAnggota.SelectedIndex = 0
            End If
        End Sub

        Private Sub RefreshGrid()
            Dim ds = DataService.Instance
            Dim query = ds.DaftarSimpanan.AsEnumerable()

            If cmbFilterJenis.SelectedIndex > 0 Then
                Dim jenis = cmbFilterJenis.SelectedItem.ToString()
                query = query.Where(Function(s) s.JenisSimpanan.Equals(jenis, StringComparison.OrdinalIgnoreCase))
            End If

            If Not String.IsNullOrWhiteSpace(txtSearch.Text) Then
                Dim k = txtSearch.Text.ToLower().Trim()
                query = query.Where(Function(s) s.NamaAnggota.ToLower().Contains(k) OrElse s.NoTransaksi.ToLower().Contains(k) OrElse s.NoAnggota.ToLower().Contains(k))
            End If

            Dim dt As New DataTable()
            dt.Columns.Add("No Trx")
            dt.Columns.Add("Tanggal")
            dt.Columns.Add("No Anggota")
            dt.Columns.Add("Nama Anggota")
            dt.Columns.Add("Jenis Simpanan")
            dt.Columns.Add("Tipe")
            dt.Columns.Add("Nominal")
            dt.Columns.Add("Keterangan")

            For Each item In query.OrderByDescending(Function(x) x.Tanggal)
                dt.Rows.Add(item.NoTransaksi, item.Tanggal.ToString("dd/MM/yyyy HH:mm"), item.NoAnggota, item.NamaAnggota, item.JenisSimpanan, item.TipeTransaksi, UITheme.FormatRupiah(item.Jumlah), item.Keterangan)
            Next

            dgvSimpanan.DataSource = dt
            UITheme.FitGridColumns(dgvSimpanan)
        End Sub

        Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
            If cmbAnggota.SelectedItem Is Nothing Then
                MessageBox.Show("Silakan pilih anggota terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            If cmbJenisSimpanan.SelectedItem Is Nothing Then Return

            Dim ag = CType(cmbAnggota.SelectedItem, Anggota)
            Dim jenis = cmbJenisSimpanan.SelectedItem.ToString()
            Dim tipe = If(cmbTipeTransaksi.SelectedIndex = 0, "Setor", "Tarik")
            Dim nominal As Decimal = ParseNominal(numJumlah.Text)

            If nominal <= 0D Then
                MessageBox.Show("Nominal transaksi harus lebih dari 0!", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                numJumlah.Focus()
                Return
            End If


            ' Validasi nominal simpanan
            Dim nominal As Decimal

            If Not UITheme.TryParseNominal(numJumlah.Text, nominal) OrElse nominal <= 0D Then
                MessageBox.Show("Masukkan nominal simpanan yang valid dan lebih besar dari 0.",
                    "Nominal Tidak Valid",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning)
                numJumlah.Focus()
                Return
            End If

            ' Validasi penarikan
            Dim ds = DataService.Instance

            If tipe = "Tarik" Then

                If jenis = "Pokok" Then
                    MessageBox.Show("Simpanan Pokok tidak dapat ditarik selama masih menjadi anggota aktif!",
                        "Penolakan Transaksi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning)
                    Return
                End If

                Dim saldoTersedia As Decimal = ds.GetSaldoSimpanan(ag.NoAnggota, jenis)

                If nominal > saldoTersedia Then
                    MessageBox.Show("Saldo tidak mencukupi untuk penarikan.",
                        "Saldo Tidak Cukup",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning)
                    Return
                End If

            End If

            ' Membuat transaksi
            Dim newId = If(ds.DaftarSimpanan.Any(),
               ds.DaftarSimpanan.Max(Function(x) x.Id) + 1, 1)

            Dim noTrx = ds.GetNextNoSimpanan()

            Dim trx As New TransaksiSimpanan(
    newId,
    noTrx,
    DateTime.Now,
    ag.NoAnggota,
    ag.Nama,
    jenis,
    tipe,
    nominal,
    txtKeterangan.Text.Trim()
)

            ds.DaftarSimpanan.Add(trx)

            RefreshGrid()
            UpdateSummaryCards()


            MessageBox.Show($"Transaksi {tipe} Simpanan {jenis} sebesar {UITheme.FormatRupiah(nominal)} untuk {ag.Nama} berhasil diproses!{Environment.NewLine}No Bukti: {noTrx}", "Transaksi Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End Sub

        Private Sub btnReceipt_Click(sender As Object, e As EventArgs)
            If dgvSimpanan.SelectedRows.Count = 0 Then
                MessageBox.Show("Pilih transaksi dari tabel riwayat untuk mencetak kuitansi.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            Dim row = dgvSimpanan.SelectedRows(0)
            Dim msg = $"========================================{Environment.NewLine}" &
                      $"      KOPERASI SIMPAN PINJAM MERAH PUTIH{Environment.NewLine}" &
                      $"           BUKTI TRANSAKSI SIMPANAN{Environment.NewLine}" &
                      $"========================================{Environment.NewLine}" &
                      $"No Transaksi : {row.Cells("No Trx").Value}{Environment.NewLine}" &
                      $"Tanggal      : {row.Cells("Tanggal").Value}{Environment.NewLine}" &
                      $"Anggota      : {row.Cells("No Anggota").Value} - {row.Cells("Nama Anggota").Value}{Environment.NewLine}" &
                      $"Jenis        : {row.Cells("Jenis Simpanan").Value} ({row.Cells("Tipe").Value}){Environment.NewLine}" &
                      $"Nominal      : {row.Cells("Nominal").Value}{Environment.NewLine}" &
                      $"Keterangan   : {row.Cells("Keterangan").Value}{Environment.NewLine}" &
                      $"Status       : TERVERIFIKASI SISTEM{Environment.NewLine}" &
                      $"========================================{Environment.NewLine}" &
                      $"Simpan struk ini sebagai bukti pembayaran yang sah."

            MessageBox.Show(msg, "Cetak Bukti Transaksi", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End Sub
    End Class
End Namespace
