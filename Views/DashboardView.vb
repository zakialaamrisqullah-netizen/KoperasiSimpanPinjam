Imports System.Drawing
Imports System.Linq
Imports System.Windows.Forms
Imports KoperasiSimpanPinjam.Services
Imports KoperasiSimpanPinjam.Theme

Namespace Views
    ' Tampilan ada di DashboardView.Designer.vb dan bisa diedit lewat tab [Design].
    ' File ini hanya berisi logika.
    Public Class DashboardView

        Public Event NavigateRequested(targetView As String)

        Public Sub New()
            InitializeComponent()
            ApplyStyles()
            RefreshData()
        End Sub

        ' Gaya tombol dan tabel dari UITheme (efek hover dan warna baris)
        Private Sub ApplyStyles()
            UITheme.ApplySecondaryButton(btnQuickRefresh)
            UITheme.ApplyPrimaryButton(btnAddMember)
            UITheme.ApplyPrimaryButton(btnAddSimpanan)
            UITheme.ApplySecondaryButton(btnAddPinjaman)
            UITheme.ApplySecondaryButton(btnPayAngsuran)
            UITheme.ApplyModernGrid(dgvRecentTransactions)
            UITheme.ApplyModernGrid(dgvActiveLoans)
        End Sub

        Private Sub btnQuickRefresh_Click(sender As Object, e As EventArgs) Handles btnQuickRefresh.Click
            RefreshData()
        End Sub

        Private Sub btnAddMember_Click(sender As Object, e As EventArgs) Handles btnAddMember.Click
            RaiseEvent NavigateRequested("Anggota")
        End Sub

        Private Sub btnAddSimpanan_Click(sender As Object, e As EventArgs) Handles btnAddSimpanan.Click
            RaiseEvent NavigateRequested("Simpanan")
        End Sub

        Private Sub btnAddPinjaman_Click(sender As Object, e As EventArgs) Handles btnAddPinjaman.Click
            RaiseEvent NavigateRequested("Pinjaman")
        End Sub

        Private Sub btnPayAngsuran_Click(sender As Object, e As EventArgs) Handles btnPayAngsuran.Click
            RaiseEvent NavigateRequested("Angsuran")
        End Sub

        Public Sub RefreshData()
            Dim ds = DataService.Instance

            Dim totalAnggota = ds.DaftarAnggota.Where(Function(a) a.Status = "Aktif").Count()
            Dim semuaAnggota = ds.DaftarAnggota.Count
            Dim persenAktif = If(semuaAnggota > 0, CInt(Math.Round(totalAnggota * 100.0 / semuaAnggota)), 0)
            Dim totalSimpanan = ds.GetTotalSimpananSemua()
            Dim totalPinjaman = ds.GetTotalPinjamanAktif()
            Dim estimasiSHU = totalSimpanan * 0.08D + totalPinjaman * 0.05D ' Estimasi SHU berjalan
            Dim countBerjalan = ds.DaftarPinjaman.Where(Function(p) p.Status = "Berjalan").Count()

            lblAnggotaValue.Text = $"{totalAnggota} Orang"
            lblAnggotaSub.Text = $"Status: {persenAktif}% Aktif"
            lblSimpananValue.Text = UITheme.FormatRupiah(totalSimpanan)
            lblPinjamanValue.Text = UITheme.FormatRupiah(totalPinjaman)
            lblPinjamanSub.Text = $"{countBerjalan} Anggota Berjalan"
            lblSHUValue.Text = UITheme.FormatRupiah(estimasiSHU)

            ' Mutasi simpanan terakhir
            Dim dtTrx As New DataTable()
            dtTrx.Columns.Add("No Trx")
            dtTrx.Columns.Add("Tanggal")
            dtTrx.Columns.Add("Anggota")
            dtTrx.Columns.Add("Jenis")
            dtTrx.Columns.Add("Nominal")

            For Each t In ds.DaftarSimpanan.OrderByDescending(Function(x) x.Tanggal).Take(7)
                dtTrx.Rows.Add(t.NoTransaksi, t.Tanggal.ToString("dd/MM/yyyy"), t.NamaAnggota, $"{t.JenisSimpanan} ({t.TipeTransaksi})", UITheme.FormatRupiah(t.Jumlah))
            Next
            dgvRecentTransactions.DataSource = dtTrx
            UITheme.FitGridColumns(dgvRecentTransactions)

            ' Pinjaman berjalan
            Dim dtLoans As New DataTable()
            dtLoans.Columns.Add("No Pinjam")
            dtLoans.Columns.Add("Peminjam")
            dtLoans.Columns.Add("Plafon")
            dtLoans.Columns.Add("Sisa Pokok")
            dtLoans.Columns.Add("Status")

            For Each p In ds.DaftarPinjaman.Take(7)
                dtLoans.Rows.Add(p.NoPinjaman, p.NamaAnggota, UITheme.FormatRupiah(p.JumlahPinjaman), UITheme.FormatRupiah(p.SisaPokok), p.Status)
            Next
            dgvActiveLoans.DataSource = dtLoans
            UITheme.FitGridColumns(dgvActiveLoans)
        End Sub
    End Class
End Namespace
