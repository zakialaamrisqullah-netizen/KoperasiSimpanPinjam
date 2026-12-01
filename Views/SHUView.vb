Imports System.Drawing
Imports System.Linq
Imports System.Windows.Forms
Imports KoperasiSimpanPinjam.Models
Imports KoperasiSimpanPinjam.Services
Imports KoperasiSimpanPinjam.Theme

Namespace Views
    ' Tampilan ada di SHUView.Designer.vb dan bisa diedit lewat tab [Design].
    ' File ini hanya berisi logika.
    Public Class SHUView

        Private _ready As Boolean = False

        Public Sub New()
            InitializeComponent()
            ApplyStyles()
            cmbTahunBuku.SelectedIndex = 1
            _ready = True
            HitungDanTampilkanSHU()
        End Sub

        Private Sub ApplyStyles()
            UITheme.ApplyPrimaryButton(btnHitung)
            UITheme.ApplySecondaryButton(btnCetakRekap)
            UITheme.ApplyModernGrid(dgvSHU)
        End Sub

        Private Sub btnHitung_Click(sender As Object, e As EventArgs) Handles btnHitung.Click
            HitungDanTampilkanSHU()
        End Sub

        Public Sub HitungDanTampilkanSHU()
            If Not _ready Then Return

            Dim totalPersen = numJasaModal.Value + numJasaAnggota.Value + numDanaCadangan.Value + numDanaSosial.Value
            If totalPersen <> 100 Then
                MessageBox.Show($"Total persentase alokasi saat ini adalah {totalPersen}%. Jumlah total alokasi harus tepat 100%!", "Peringatan Alokasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim totalSHU = numTotalSHU.Value
            Dim ds = DataService.Instance
            Dim hasilSHU = ds.HitungSHU(totalSHU, numJasaModal.Value, numJasaAnggota.Value)

            ' Kartu ringkasan (judul ikut persentase yang dipilih)
            Dim nominalJasaModal = totalSHU * (numJasaModal.Value / 100D)
            Dim nominalJasaAnggota = totalSHU * (numJasaAnggota.Value / 100D)
            Dim nominalCadangan = totalSHU * (numDanaCadangan.Value / 100D)

            lblHdrJasaModal.Text = $"DANA JASA MODAL ({numJasaModal.Value}%)"
            lblHdrJasaAnggota.Text = $"DANA JASA ANGGOTA ({numJasaAnggota.Value}%)"
            lblHdrCadangan.Text = $"DANA CADANGAN ({numDanaCadangan.Value}%)"

            lblValJasaModal.Text = UITheme.FormatRupiah(nominalJasaModal)
            lblValJasaAnggota.Text = UITheme.FormatRupiah(nominalJasaAnggota)
            lblValCadangan.Text = UITheme.FormatRupiah(nominalCadangan)
            lblValTotal.Text = UITheme.FormatRupiah(nominalJasaModal + nominalJasaAnggota)

            ' Tabel rincian
            Dim dt As New DataTable()
            dt.Columns.Add("No Anggota")
            dt.Columns.Add("Nama Anggota")
            dt.Columns.Add("Saldo Simpanan")
            dt.Columns.Add("Omset Pinjaman")
            dt.Columns.Add("SHU Jasa Modal")
            dt.Columns.Add("SHU Jasa Anggota")
            dt.Columns.Add("Total Diterima")

            For Each r In hasilSHU
                dt.Rows.Add(r.NoAnggota, r.NamaAnggota, UITheme.FormatRupiah(r.TotalSimpanan), UITheme.FormatRupiah(r.TotalPinjaman), UITheme.FormatRupiah(r.SHUJasaModal), UITheme.FormatRupiah(r.SHUJasaAnggota), UITheme.FormatRupiah(r.TotalSHU))
            Next

            dgvSHU.DataSource = dt
            UITheme.FitGridColumns(dgvSHU)
        End Sub

        Private Sub btnCetakRekap_Click(sender As Object, e As EventArgs) Handles btnCetakRekap.Click
            Dim msg = $"====================================================={Environment.NewLine}" &
                      $"      KOPERASI SIMPAN PINJAM MERAH PUTIH{Environment.NewLine}" &
                      $"     BERITA ACARA PEMBAGIAN SISA HASIL USAHA (SHU){Environment.NewLine}" &
                      $"====================================================={Environment.NewLine}" &
                      $"Tahun Buku           : {cmbTahunBuku.SelectedItem}{Environment.NewLine}" &
                      $"Total SHU Bersih     : {UITheme.FormatRupiah(numTotalSHU.Value)}{Environment.NewLine}" &
                      $"Dana Jasa Modal      : {lblValJasaModal.Text} ({numJasaModal.Value}%){Environment.NewLine}" &
                      $"Dana Jasa Anggota    : {lblValJasaAnggota.Text} ({numJasaAnggota.Value}%){Environment.NewLine}" &
                      $"Dana Cadangan        : {lblValCadangan.Text} ({numDanaCadangan.Value}%){Environment.NewLine}" &
                      $"Total Dibagikan      : {lblValTotal.Text}{Environment.NewLine}" &
                      $"Jumlah Penerima      : {dgvSHU.Rows.Count} Anggota Aktif{Environment.NewLine}" &
                      $"====================================================={Environment.NewLine}" &
                      $"Laporan telah diverifikasi oleh Badan Pengawas Koperasi."

            MessageBox.Show(msg, "Berita Acara Pembagian SHU", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End Sub

        Private Sub AnggotaView1_Load(sender As Object, e As EventArgs) Handles AnggotaView1.Load

        End Sub
    End Class
End Namespace
