Namespace Models
    Public Class Angsuran
        Public Property Id As Integer
        Public Property NoKuitansi As String
        Public Property NoPinjaman As String
        Public Property TanggalBayar As DateTime
        Public Property NoAnggota As String
        Public Property NamaAnggota As String
        Public Property AngsuranKe As Integer
        Public Property JumlahBayar As Decimal
        Public Property Denda As Decimal
        Public Property TotalBayar As Decimal
        Public Property SisaPinjaman As Decimal
        Public Property MetodeBayar As String ' "Tunai", "Transfer Bank"

        Public Sub New()
            TanggalBayar = DateTime.Now
            MetodeBayar = "Tunai"
        End Sub

        Public Sub New(id As Integer, noKuitansi As String, noPinjam As String, tgl As DateTime, noAnggota As String, nama As String, angsuranKe As Integer, bayar As Decimal, denda As Decimal, sisa As Decimal, metode As String)
            Me.Id = id
            Me.NoKuitansi = noKuitansi
            Me.NoPinjaman = noPinjam
            Me.TanggalBayar = tgl
            Me.NoAnggota = noAnggota
            Me.NamaAnggota = nama
            Me.AngsuranKe = angsuranKe
            Me.JumlahBayar = bayar
            Me.Denda = denda
            Me.TotalBayar = bayar + denda
            Me.SisaPinjaman = sisa
            Me.MetodeBayar = metode
        End Sub
    End Class
End Namespace
