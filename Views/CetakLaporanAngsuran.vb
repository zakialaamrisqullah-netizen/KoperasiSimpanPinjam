Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Data
Imports System.Globalization
Imports System.IO
Imports System.Windows.Forms
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Windows.Forms
Imports KoperasiSimpanPinjam.Services
Imports MySqlConnector

Namespace Views
    ' Tambahkan file ini ke project KoperasiSimpanPinjam.
    ' Kontrol btnCetakLaporan, dtpTanggalAwal dan dtpTanggalAkhir ada di AngsuranView.
    Partial Public Class AngsuranView
        Private Sub BukaLaporanAngsuran_Click(sender As Object, e As EventArgs) Handles btnCetakLaporan.Click
            Dim awal As DateTime = dtpTanggalAwal.Value.Date
            Dim akhir As DateTime = dtpTanggalAkhir.Value.Date
            If awal > akhir Then
                MessageBox.Show(Me, "Tanggal awal harus sama dengan atau sebelum tanggal akhir.",
                                "Periksa periode", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                dtpTanggalAwal.Focus()
                Return
            End If

            Dim budaya As CultureInfo = CultureInfo.GetCultureInfo("id-ID")
            Dim periode As String = awal.ToString("dd MMMM yyyy", budaya) & " - " &
                                    akhir.ToString("dd MMMM yyyy", budaya)
            Dim tahap As String = "membaca transaksi dari MySQL"
            btnCetakLaporan.Enabled = False
            Try
                Using tabel As New DataTable("LaporanAngsuran")
                    IsiTransaksiLaporan(tabel, awal, akhir.AddDays(1))
                    If tabel.Rows.Count = 0 Then
                        MessageBox.Show(Me, "Tidak ada pembayaran angsuran pada periode " & periode & ".",
                                        "Laporan Angsuran", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Return
                    End If

                    tahap = "membuka Crystal Report"
                    Using laporan As ReportDocument = MuatRancanganAngsuran()
                        Try
                            laporan.SetDataSource(tabel)
                            AturJudulPeriode(laporan, periode)
                            tahap = "menampilkan pratinjau"
                            Using jendela As New Form()
                                jendela.Text = "Laporan Angsuran | " & periode & " | " &
                                               tabel.Rows.Count.ToString(budaya) & " transaksi"
                                jendela.StartPosition = FormStartPosition.CenterParent
                                jendela.WindowState = FormWindowState.Maximized
                                Dim penampil As New CrystalReportViewer()
                                jendela.Controls.Add(penampil)
                                penampil.Dock = DockStyle.Fill
                                penampil.ShowRefreshButton = False
                                penampil.ReportSource = laporan
                                jendela.ShowDialog(Me.FindForm())
                            End Using
                        Finally
                            laporan.Close()
                        End Try
                    End Using
                End Using
            Catch ex As Exception
                MessageBox.Show(Me, "Gagal " & tahap & "." & Environment.NewLine &
                                ex.GetBaseException().Message, "Laporan Angsuran",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                btnCetakLaporan.Enabled = True
            End Try
        End Sub

        Private Shared Sub IsiTransaksiLaporan(tabel As DataTable, awal As DateTime, batas As DateTime)
            ' Batas eksklusif pada awal hari berikutnya mencakup jam terakhir tanggal akhir.
            Const sql As String =
                "SELECT tanggal_bayar AS TANGGAL_BAYAR, no_kuitansi AS NO_KUITANSI, " &
                "no_pinjaman AS NO_PINJAMAN, no_anggota AS NO_ANGGOTA, " &
                "nama_anggota AS NAMA_ANGGOTA, angsuran_ke AS ANGSURAN_KE, " &
                "jumlah_bayar AS JUMLAH_BAYAR, denda AS DENDA, total_bayar AS TOTAL_BAYAR, " &
                "sisa_pinjaman AS SISA_PINJAMAN, metode_bayar AS METODE_BAYAR " &
                "FROM angsuran WHERE tanggal_bayar >= @awal AND tanggal_bayar < @batas " &
                "ORDER BY tanggal_bayar, no_kuitansi"

            Using koneksi As MySqlConnection = DatabaseConfig.CreateConnection()
                koneksi.Open()
                Using perintah As New MySqlCommand(sql, koneksi)
                    perintah.Parameters.Add("@awal", MySqlDbType.DateTime).Value = awal
                    perintah.Parameters.Add("@batas", MySqlDbType.DateTime).Value = batas
                    Using pembaca As MySqlDataReader = perintah.ExecuteReader()
                        tabel.Load(pembaca)
                    End Using
                End Using
            End Using
        End Sub

        Private Shared Function MuatRancanganAngsuran() As ReportDocument
            ' Prioritaskan salinan .rpt di folder output jika Copy if newer diaktifkan.
            Dim lokasi As String = Path.Combine(Application.StartupPath, "Report", "CrystalReport1.rpt")
            If Not File.Exists(lokasi) Then Return New Global.KoperasiSimpanPinjam.CrystalReport1()
            Dim dokumen As New ReportDocument()
            Try
                dokumen.Load(lokasi)
                Return dokumen
            Catch
                dokumen.Dispose()
                Throw
            End Try
        End Function

        Private Shared Sub AturJudulPeriode(laporan As ReportDocument, periode As String)
            ' Ubah teks periode saat pratinjau saja. Desain .rpt tetap utuh.
            For Each bagian As Section In laporan.ReportDefinition.Sections
                For Each objek As ReportObject In bagian.ReportObjects
                    Dim judul As TextObject = TryCast(objek, TextObject)
                    If judul Is Nothing Then Continue For
                    If String.Equals(judul.Name, "txtPeriode", StringComparison.OrdinalIgnoreCase) OrElse
                       If(judul.Text, "").TrimStart().StartsWith("Periode", StringComparison.OrdinalIgnoreCase) Then
                        judul.Text = "Periode " & periode
                        Return
                    End If
                Next
            Next
        End Sub
    End Class
End Namespace
