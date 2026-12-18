Imports System.Drawing
Imports System.Globalization
Imports System.Linq
Imports System.Windows.Forms
Imports KoperasiSimpanPinjam.Models
Imports KoperasiSimpanPinjam.Services
Imports KoperasiSimpanPinjam.Theme

Namespace Views
    ' Tampilan ada di PinjamanView.Designer.vb dan bisa diedit lewat tab [Design].
    ' File ini hanya berisi logika.
    Public Class PinjamanView

        Private _ready As Boolean = False

        Public Sub New()
            InitializeComponent()
            ApplyStyles()
            cmbFilterStatus.SelectedIndex = 0
            _ready = True
            LoadAnggotaCombo()
            CalculateSimulation()
            RefreshGrid()
            UpdateStats()
        End Sub

        Private Sub ApplyStyles()
            UITheme.ApplyPrimaryButton(btnSubmitPinjaman)
            UITheme.ApplyPrimaryButton(btnApprove)
            UITheme.ApplyNeutralButton(btnTolak)
            UITheme.ApplyModernGrid(dgvPinjaman)
        End Sub

        Private Function ParseNominal(txt As String) As Decimal
            Dim bersih = New String(If(txt, "").Where(Function(c) Char.IsDigit(c)).ToArray())
            Dim d As Decimal
            If Decimal.TryParse(bersih, d) Then Return d
            Return 0D
        End Function

        Private Sub Nominal_KeyPress(sender As Object, e As KeyPressEventArgs) Handles numPlafon.KeyPress
            If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then e.Handled = True
        End Sub

        Private Sub Simulation_ValueChanged(sender As Object, e As EventArgs) Handles numTenor.ValueChanged, numBunga.ValueChanged, numPlafon.TextChanged
            CalculateSimulation()
        End Sub

        Private Sub cmbFilterStatus_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbFilterStatus.SelectedIndexChanged
            If _ready Then RefreshGrid()
        End Sub

        Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
            If _ready Then RefreshGrid()
        End Sub



        Private Sub CalculateSimulation()

            Dim jml As Decimal
            Dim tenor As Integer = CInt(numTenor.Value)
            Dim bungaPersen As Decimal = numBunga.Value

            ' Membaca nominal dari TextBox
            If Not UITheme.TryParseNominal(numPlafon.Text, jml) Then
                lblCalcBungaNominal.Text = "Rp0"
                lblCalcTotalKembali.Text = "Rp0"
                lblCalcAngsuranBulan.Text = "Rp0"
                Return
            End If

            ' Validasi nilai pinjaman dan tenor
            If jml <= 0D OrElse tenor <= 0 Then
                lblCalcBungaNominal.Text = "Rp0"
                lblCalcTotalKembali.Text = "Rp0"
                lblCalcAngsuranBulan.Text = "Rp0"
                Return
            End If

            ' Menghitung total bunga
            Dim totalBunga As Decimal =
        jml * (bungaPersen / 100D) * tenor

            ' Menghitung total pengembalian
            Dim totalKembali As Decimal =
        jml + totalBunga

            ' Menghitung angsuran per bulan
            Dim angsuranPerBulan As Decimal =
        Math.Round(totalKembali / tenor)

            Dim jml As Decimal = ParseNominal(numPlafon.Text)
            Dim tenor = CInt(numTenor.Value)
            If tenor <= 0 Then Return
            Dim bungaPersen = numBunga.Value

            lblCalcTotalKembali.Text =
        UITheme.FormatRupiah(totalKembali)

            lblCalcAngsuranBulan.Text =
        UITheme.FormatRupiah(angsuranPerBulan)

        End Sub



        Private Sub UpdateStats()
            Dim ds = DataService.Instance
            Dim disalurkan = ds.DaftarPinjaman.Where(Function(p) p.Status = "Berjalan" OrElse p.Status = "Lunas").Sum(Function(p) p.JumlahPinjaman)
            Dim piutang = ds.GetTotalPinjamanAktif()
            Dim countBerjalan = ds.DaftarPinjaman.Where(Function(p) p.Status = "Berjalan").Count()
            Dim countPending = ds.DaftarPinjaman.Where(Function(p) p.Status = "Menunggu Persetujuan").Count()

            lblValDisalurkan.Text = UITheme.FormatRupiah(disalurkan)
            lblValPiutang.Text = UITheme.FormatRupiah(piutang)
            lblValFasilitas.Text = $"{countBerjalan} Berjalan | {countPending} Pending"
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
            Dim query = ds.DaftarPinjaman.AsEnumerable()

            If cmbFilterStatus.SelectedIndex > 0 Then
                Dim st = cmbFilterStatus.SelectedItem.ToString()
                query = query.Where(Function(p) p.Status.Equals(st, StringComparison.OrdinalIgnoreCase))
            End If

            If Not String.IsNullOrWhiteSpace(txtSearch.Text) Then
                Dim k = txtSearch.Text.ToLower().Trim()
                query = query.Where(Function(p) p.NamaAnggota.ToLower().Contains(k) OrElse p.NoPinjaman.ToLower().Contains(k) OrElse p.NoAnggota.ToLower().Contains(k))
            End If

            Dim dt As New DataTable()
            dt.Columns.Add("No Pinjam")
            dt.Columns.Add("Tgl Ajuan")
            dt.Columns.Add("Peminjam")
            dt.Columns.Add("Plafon")
            dt.Columns.Add("Tenor")
            dt.Columns.Add("Angsuran/Bln")
            dt.Columns.Add("Sisa Pokok")
            dt.Columns.Add("Status")

            For Each item In query.OrderByDescending(Function(x) x.TanggalPengajuan)
                dt.Rows.Add(item.NoPinjaman, item.TanggalPengajuan.ToString("dd/MM/yyyy"), $"{item.NamaAnggota}", UITheme.FormatRupiah(item.JumlahPinjaman), $"{item.TenorBulan} Bln", UITheme.FormatRupiah(item.AngsuranPerBulan), UITheme.FormatRupiah(item.SisaPokok), item.Status)
            Next

            dgvPinjaman.DataSource = dt
            UITheme.FitGridColumns(dgvPinjaman)
        End Sub

        Private Sub btnSubmitPinjaman_Click(sender As Object, e As EventArgs) Handles btnSubmitPinjaman.Click
            If cmbAnggota.SelectedItem Is Nothing Then
                MessageBox.Show("Silakan pilih anggota terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If


            Dim nominalPinjaman As Decimal

            If Not UITheme.TryParseNominal(numPlafon.Text, nominalPinjaman) _
            OrElse nominalPinjaman <= 0D Then

                MessageBox.Show(
            "Masukkan nominal pinjaman yang valid dan lebih besar dari 0.",
            "Nominal Tidak Valid",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning
            )

                numPlafon.Focus()
                Return
            End If


            Dim ag = CType(cmbAnggota.SelectedItem, Anggota)
            Dim ds = DataService.Instance

            ' Cek apakah masih ada pinjaman berjalan
            Dim adaPinjamanAktif = ds.DaftarPinjaman.Any(Function(p) p.NoAnggota = ag.NoAnggota AndAlso p.Status = "Berjalan")
            If adaPinjamanAktif Then
                Dim tanya = MessageBox.Show($"Anggota {ag.Nama} masih memiliki pinjaman aktif yang belum lunas.{Environment.NewLine}Tetap lanjutkan pengajuan fasilitas pinjaman baru?", "Konfirmasi Fasilitas Tambahan", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                If tanya = DialogResult.No Then Return
            End If

            Dim plafon As Decimal = ParseNominal(numPlafon.Text)
            If plafon <= 0D Then
                MessageBox.Show("Nominal plafon pinjaman harus lebih dari 0!", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                numPlafon.Focus()
                Return
            End If

            Dim newId = If(ds.DaftarPinjaman.Any(), ds.DaftarPinjaman.Max(Function(x) x.Id) + 1, 1)
            Dim noPinj = ds.GetNextNoPinjaman()
            Dim pinj As New Pinjaman(newId, noPinj, DateTime.Today, ag.NoAnggota, ag.Nama, plafon, CInt(numTenor.Value), numBunga.Value, "Menunggu Persetujuan")

            ds.DaftarPinjaman.Add(pinj)
            RefreshGrid()
            UpdateStats()

            MessageBox.Show($"Pengajuan pinjaman {noPinj} untuk {ag.Nama} sebesar {UITheme.FormatRupiah(plafon)} berhasil didaftarkan!{Environment.NewLine}Status: Menunggu Persetujuan Pengurus.", "Pengajuan Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End Sub

        Private Sub btnApprove_Click(sender As Object, e As EventArgs) Handles btnApprove.Click
            If dgvPinjaman.SelectedRows.Count = 0 Then
                MessageBox.Show("Pilih fasilitas pinjaman dari tabel terlebih dahulu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim noPinjam = dgvPinjaman.SelectedRows(0).Cells("No Pinjam").Value.ToString()
            Dim ds = DataService.Instance
            Dim pinj = ds.DaftarPinjaman.FirstOrDefault(Function(p) p.NoPinjaman = noPinjam)

            If pinj IsNot Nothing Then
                If pinj.Status <> "Menunggu Persetujuan" Then
                    MessageBox.Show($"Pinjaman ini sudah berstatus '{pinj.Status}', tidak dapat disetujui ulang.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Return
                End If

                pinj.Status = "Berjalan"
                pinj.SisaPokok = pinj.TotalPinjaman

                RefreshGrid()
                UpdateStats()

                MessageBox.Show($"Pinjaman {pinj.NoPinjaman} untuk {pinj.NamaAnggota} sebesar {UITheme.FormatRupiah(pinj.JumlahPinjaman)} telah DISETUJUI & DICAIRKAN!{Environment.NewLine}Fasilitas cicilan kini aktif.", "Persetujuan Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End Sub

        Private Sub btnTolak_Click(sender As Object, e As EventArgs) Handles btnTolak.Click
            If dgvPinjaman.SelectedRows.Count = 0 Then
                MessageBox.Show("Pilih fasilitas pinjaman dari tabel terlebih dahulu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim noPinjam = dgvPinjaman.SelectedRows(0).Cells("No Pinjam").Value.ToString()
            Dim ds = DataService.Instance
            Dim pinj = ds.DaftarPinjaman.FirstOrDefault(Function(p) p.NoPinjaman = noPinjam)

            If pinj IsNot Nothing Then
                If pinj.Status <> "Menunggu Persetujuan" Then
                    MessageBox.Show($"Pinjaman berstatus '{pinj.Status}' tidak dapat ditolak.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Return
                End If

                pinj.Status = "Ditolak"
                RefreshGrid()
                UpdateStats()

                MessageBox.Show($"Pengajuan pinjaman {pinj.NoPinjaman} telah DITOLAK.", "Penolakan Selesai", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End Sub

        Private Sub pnlScroll_Paint(sender As Object, e As PaintEventArgs) Handles pnlScroll.Paint

        End Sub
    End Class
End Namespace
