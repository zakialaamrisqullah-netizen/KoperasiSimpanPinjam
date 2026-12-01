Namespace Models
    Public Class Pinjaman
        Public Property Id As Integer
        Public Property NoPinjaman As String
        Public Property TanggalPengajuan As DateTime
        Public Property NoAnggota As String
        Public Property NamaAnggota As String
        Public Property JumlahPinjaman As Decimal
        Public Property TenorBulan As Integer
        Public Property BungaPersen As Decimal ' misal 1.2% per bulan atau 14.4% per thn
        Public Property BungaNominal As Decimal
        Public Property TotalPinjaman As Decimal
        Public Property AngsuranPerBulan As Decimal
        Public Property SisaPokok As Decimal
        Public Property Status As String ' "Berjalan", "Lunas", "Menunggu Persetujuan", "Ditolak"

        Public Sub New()
            TanggalPengajuan = DateTime.Today
            TenorBulan = 12
            BungaPersen = 1.0D
            Status = "Berjalan"
        End Sub

        Public Sub New(id As Integer, noPinjam As String, tgl As DateTime, noAnggota As String, nama As String, jml As Decimal, tenor As Integer, bungaP As Decimal, status As String)
            Me.Id = id
            Me.NoPinjaman = noPinjam
            Me.TanggalPengajuan = tgl
            Me.NoAnggota = noAnggota
            Me.NamaAnggota = nama
            Me.JumlahPinjaman = jml
            Me.TenorBulan = tenor
            Me.BungaPersen = bungaP
            Me.Status = status

            ' Hitung Bunga & Angsuran Flat
            Me.BungaNominal = jml * (bungaP / 100D) * tenor
            Me.TotalPinjaman = jml + Me.BungaNominal
            Me.AngsuranPerBulan = Math.Round(Me.TotalPinjaman / tenor, 0)
            Me.SisaPokok = If(status = "Lunas", 0D, Me.TotalPinjaman)
        End Sub
    End Class
End Namespace
