Imports System.Collections.Generic
Imports System.Linq
Imports KoperasiSimpanPinjam.Models

Namespace Services
    Public Class DataService
        Private Shared _instance As DataService
        Public Shared ReadOnly Property Instance As DataService
            Get
                If _instance Is Nothing Then
                    _instance = New DataService()
                End If
                Return _instance
            End Get
        End Property

        Public Property DaftarAnggota As List(Of Anggota)
        Public Property DaftarSimpanan As List(Of TransaksiSimpanan)
        Public Property DaftarPinjaman As List(Of Pinjaman)
        Public Property DaftarAngsuran As List(Of Angsuran)

        Private Sub New()
            DaftarAnggota = New List(Of Anggota)()
            DaftarSimpanan = New List(Of TransaksiSimpanan)()
            DaftarPinjaman = New List(Of Pinjaman)()
            DaftarAngsuran = New List(Of Angsuran)()
            SeedInitialData()
        End Sub

        Private Sub SeedInitialData()
            ' 1. Seed Anggota
            DaftarAnggota.Add(New Anggota(1, "ANG-001", "Ahmad Fauzi", "3201011203850001", "081234567890", "Jl. Merdeka No. 45, Jakarta", New DateTime(2023, 1, 15), "Aktif"))
            DaftarAnggota.Add(New Anggota(2, "ANG-002", "Siti Rahmawati", "3201015607900002", "081398765432", "Jl. Pahlawan No. 12, Bandung", New DateTime(2023, 2, 20), "Aktif"))
            DaftarAnggota.Add(New Anggota(3, "ANG-003", "Budi Santoso", "3201021408820003", "082155566778", "Jl. Diponegoro No. 88, Semarang", New DateTime(2023, 4, 10), "Aktif"))
            DaftarAnggota.Add(New Anggota(4, "ANG-004", "Dewi Lestari", "3201036811920004", "085277889900", "Jl. Sudirman No. 23, Surabaya", New DateTime(2023, 6, 5), "Aktif"))
            DaftarAnggota.Add(New Anggota(5, "ANG-005", "Eko Prasetyo", "3201042502880005", "087811223344", "Jl. Gajah Mada No. 101, Yogyakarta", New DateTime(2023, 9, 18), "Aktif"))
            DaftarAnggota.Add(New Anggota(6, "ANG-006", "Ratna Sari", "3201054309910006", "089633445566", "Jl. Kenari No. 7, Solo", New DateTime(2024, 1, 12), "Aktif"))

            ' 2. Seed Simpanan (Pokok Rp 500rb, Wajib Rp 100rb/bln, Sukarela variatif)
            Dim idTrx As Integer = 1
            For Each ag In DaftarAnggota
                ' Simpanan Pokok
                DaftarSimpanan.Add(New TransaksiSimpanan(idTrx, $"TRX-S{idTrx:D4}", ag.TanggalBergabung, ag.NoAnggota, ag.Nama, "Pokok", "Setor", 500000D, "Setoran Awal Simpanan Pokok"))
                idTrx += 1
                ' Simpanan Wajib
                DaftarSimpanan.Add(New TransaksiSimpanan(idTrx, $"TRX-S{idTrx:D4}", ag.TanggalBergabung.AddMonths(1), ag.NoAnggota, ag.Nama, "Wajib", "Setor", 1200000D, "Akumulasi Simpanan Wajib"))
                idTrx += 1
            Next

            ' Simpanan Sukarela tambahan
            DaftarSimpanan.Add(New TransaksiSimpanan(idTrx, $"TRX-S{idTrx:D4}", New DateTime(2024, 3, 1), "ANG-001", "Ahmad Fauzi", "Sukarela", "Setor", 5000000D, "Setor Sukarela Proyek Usaha"))
            idTrx += 1
            DaftarSimpanan.Add(New TransaksiSimpanan(idTrx, $"TRX-S{idTrx:D4}", New DateTime(2024, 3, 15), "ANG-003", "Budi Santoso", "Sukarela", "Setor", 3500000D, "Tabungan Kurban/Hari Raya"))
            idTrx += 1
            DaftarSimpanan.Add(New TransaksiSimpanan(idTrx, $"TRX-S{idTrx:D4}", New DateTime(2024, 4, 10), "ANG-004", "Dewi Lestari", "Sukarela", "Setor", 2000000D, "Setoran Sukarela Rutin"))
            idTrx += 1

            ' 3. Seed Pinjaman
            Dim p1 As New Pinjaman(1, "PJ-2024-001", New DateTime(2024, 1, 10), "ANG-001", "Ahmad Fauzi", 15000000D, 12, 1.0D, "Berjalan")
            p1.SisaPokok = 7500000D
            DaftarPinjaman.Add(p1)

            Dim p2 As New Pinjaman(2, "PJ-2024-002", New DateTime(2024, 2, 15), "ANG-002", "Siti Rahmawati", 10000000D, 10, 1.0D, "Berjalan")
            p2.SisaPokok = 6600000D
            DaftarPinjaman.Add(p2)

            Dim p3 As New Pinjaman(3, "PJ-2024-003", New DateTime(2024, 3, 20), "ANG-003", "Budi Santoso", 25000000D, 24, 0.9D, "Berjalan")
            p3.SisaPokok = 21500000D
            DaftarPinjaman.Add(p3)

            Dim p4 As New Pinjaman(4, "PJ-2024-004", New DateTime(2024, 4, 1), "ANG-005", "Eko Prasetyo", 8000000D, 6, 1.2D, "Lunas")
            p4.SisaPokok = 0D
            DaftarPinjaman.Add(p4)

            Dim p5 As New Pinjaman(5, "PJ-2024-005", New DateTime(2024, 5, 5), "ANG-006", "Ratna Sari", 12000000D, 12, 1.0D, "Menunggu Persetujuan")
            DaftarPinjaman.Add(p5)

            ' 4. Seed Angsuran
            Dim idAng As Integer = 1
            DaftarAngsuran.Add(New Angsuran(idAng, $"KW-{idAng:D4}", "PJ-2024-001", New DateTime(2024, 2, 10), "ANG-001", "Ahmad Fauzi", 1, p1.AngsuranPerBulan, 0D, p1.TotalPinjaman - p1.AngsuranPerBulan, "Transfer Bank"))
            idAng += 1
            DaftarAngsuran.Add(New Angsuran(idAng, $"KW-{idAng:D4}", "PJ-2024-001", New DateTime(2024, 3, 10), "ANG-001", "Ahmad Fauzi", 2, p1.AngsuranPerBulan, 0D, p1.TotalPinjaman - (p1.AngsuranPerBulan * 2), "Transfer Bank"))
            idAng += 1
            DaftarAngsuran.Add(New Angsuran(idAng, $"KW-{idAng:D4}", "PJ-2024-002", New DateTime(2024, 3, 15), "ANG-002", "Siti Rahmawati", 1, p2.AngsuranPerBulan, 0D, p2.TotalPinjaman - p2.AngsuranPerBulan, "Tunai"))
            idAng += 1
            DaftarAngsuran.Add(New Angsuran(idAng, $"KW-{idAng:D4}", "PJ-2024-002", New DateTime(2024, 4, 15), "ANG-002", "Siti Rahmawati", 2, p2.AngsuranPerBulan, 0D, p2.TotalPinjaman - (p2.AngsuranPerBulan * 2), "Tunai"))
            idAng += 1
        End Sub

        ' Generator No Kode Otomatis
        Public Function GetNextNoAnggota() As String
            Return $"ANG-{(DaftarAnggota.Count + 1):D3}"
        End Function

        Public Function GetNextNoSimpanan() As String
            Return $"TRX-S{(DaftarSimpanan.Count + 1):D4}"
        End Function

        Public Function GetNextNoPinjaman() As String
            Return $"PJ-{DateTime.Now.Year}-{(DaftarPinjaman.Count + 1):D3}"
        End Function

        Public Function GetNextNoKuitansi() As String
            Return $"KW-{(DaftarAngsuran.Count + 1):D4}"
        End Function

        ' Operasi Simpanan
        Public Function GetSaldoSimpanan(noAnggota As String, Optional jenis As String = "") As Decimal
            Dim query = DaftarSimpanan.Where(Function(s) s.NoAnggota = noAnggota)
            If Not String.IsNullOrEmpty(jenis) Then
                query = query.Where(Function(s) s.JenisSimpanan.Equals(jenis, StringComparison.OrdinalIgnoreCase))
            End If

            Dim totalSetor = query.Where(Function(s) s.TipeTransaksi = "Setor").Sum(Function(s) s.Jumlah)
            Dim totalTarik = query.Where(Function(s) s.TipeTransaksi = "Tarik").Sum(Function(s) s.Jumlah)
            Return totalSetor - totalTarik
        End Function

        Public Function GetTotalSimpananSemua() As Decimal
            Dim totalSetor = DaftarSimpanan.Where(Function(s) s.TipeTransaksi = "Setor").Sum(Function(s) s.Jumlah)
            Dim totalTarik = DaftarSimpanan.Where(Function(s) s.TipeTransaksi = "Tarik").Sum(Function(s) s.Jumlah)
            Return totalSetor - totalTarik
        End Function

        ' Operasi Pinjaman
        Public Function GetTotalPinjamanAktif() As Decimal
            Return DaftarPinjaman.Where(Function(p) p.Status = "Berjalan").Sum(Function(p) p.SisaPokok)
        End Function

        Public Function GetTotalAkumulasiPinjaman(noAnggota As String) As Decimal
            Return DaftarPinjaman.Where(Function(p) p.NoAnggota = noAnggota AndAlso (p.Status = "Berjalan" OrElse p.Status = "Lunas")).Sum(Function(p) p.JumlahPinjaman)
        End Function

        ' Kalkulator SHU (Sisa Hasil Usaha)
        Public Function HitungSHU(totalSHUKotor As Decimal, persenJasaModal As Decimal, persenJasaAnggota As Decimal) As List(Of SHUResult)
            Dim listResult As New List(Of SHUResult)()

            Dim danaJasaModal = totalSHUKotor * (persenJasaModal / 100D)
            Dim danaJasaAnggota = totalSHUKotor * (persenJasaAnggota / 100D)

            Dim totalSeluruhSimpanan = GetTotalSimpananSemua()
            Dim totalSeluruhPinjaman = DaftarPinjaman.Where(Function(p) p.Status = "Berjalan" OrElse p.Status = "Lunas").Sum(Function(p) p.JumlahPinjaman)

            For Each ag In DaftarAnggota.Where(Function(a) a.Status = "Aktif")
                Dim simpananAnggota = GetSaldoSimpanan(ag.NoAnggota)
                Dim pinjamanAnggota = GetTotalAkumulasiPinjaman(ag.NoAnggota)

                Dim shuModal As Decimal = 0D
                If totalSeluruhSimpanan > 0 Then
                    shuModal = Math.Round((simpananAnggota / totalSeluruhSimpanan) * danaJasaModal, 0)
                End If

                Dim shuAnggota As Decimal = 0D
                If totalSeluruhPinjaman > 0 Then
                    shuAnggota = Math.Round((pinjamanAnggota / totalSeluruhPinjaman) * danaJasaAnggota, 0)
                End If

                listResult.Add(New SHUResult(ag.NoAnggota, ag.Nama, simpananAnggota, pinjamanAnggota, shuModal, shuAnggota))
            Next

            Return listResult
        End Function
    End Class
End Namespace
