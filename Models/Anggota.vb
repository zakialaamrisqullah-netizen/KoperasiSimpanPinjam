Namespace Models
    Public Class Anggota
        Public Property Id As Integer
        Public Property NoAnggota As String
        Public Property Nama As String
        Public Property NIK As String
        Public Property NoTelepon As String
        Public Property Alamat As String
        Public Property TanggalBergabung As DateTime
        Public Property Status As String ' "Aktif" / "Nonaktif"

        Public Sub New()
            TanggalBergabung = DateTime.Today
            Status = "Aktif"
        End Sub

        Public Sub New(id As Integer, noAnggota As String, nama As String, nik As String, telp As String, alamat As String, tgl As DateTime, status As String)
            Me.Id = id
            Me.NoAnggota = noAnggota
            Me.Nama = nama
            Me.NIK = nik
            Me.NoTelepon = telp
            Me.Alamat = alamat
            Me.TanggalBergabung = tgl
            Me.Status = status
        End Sub

        Public Overrides Function ToString() As String
            Return $"{NoAnggota} - {Nama}"
        End Function
    End Class
End Namespace
