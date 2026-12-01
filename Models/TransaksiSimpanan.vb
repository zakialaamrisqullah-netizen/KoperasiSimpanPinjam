Namespace Models
    Public Class TransaksiSimpanan
        Public Property Id As Integer
        Public Property NoTransaksi As String
        Public Property Tanggal As DateTime
        Public Property NoAnggota As String
        Public Property NamaAnggota As String
        Public Property JenisSimpanan As String ' "Pokok", "Wajib", "Sukarela"
        Public Property TipeTransaksi As String ' "Setor", "Tarik"
        Public Property Jumlah As Decimal
        Public Property Keterangan As String

        Public Sub New()
            Tanggal = DateTime.Now
            TipeTransaksi = "Setor"
            JenisSimpanan = "Wajib"
        End Sub

        Public Sub New(id As Integer, noTrx As String, tgl As DateTime, noAnggota As String, nama As String, jenis As String, tipe As String, jml As Decimal, ket As String)
            Me.Id = id
            Me.NoTransaksi = noTrx
            Me.Tanggal = tgl
            Me.NoAnggota = noAnggota
            Me.NamaAnggota = nama
            Me.JenisSimpanan = jenis
            Me.TipeTransaksi = tipe
            Me.Jumlah = jml
            Me.Keterangan = ket
        End Sub
    End Class
End Namespace
