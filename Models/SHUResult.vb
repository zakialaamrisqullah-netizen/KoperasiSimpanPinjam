Namespace Models
    Public Class SHUResult
        Public Property NoAnggota As String
        Public Property NamaAnggota As String
        Public Property TotalSimpanan As Decimal
        Public Property TotalPinjaman As Decimal
        Public Property SHUJasaModal As Decimal
        Public Property SHUJasaAnggota As Decimal
        Public Property TotalSHU As Decimal

        Public Sub New()
        End Sub

        Public Sub New(noAnggota As String, nama As String, simpanan As Decimal, pinjaman As Decimal, jasaModal As Decimal, jasaAnggota As Decimal)
            Me.NoAnggota = noAnggota
            Me.NamaAnggota = nama
            Me.TotalSimpanan = simpanan
            Me.TotalPinjaman = pinjaman
            Me.SHUJasaModal = jasaModal
            Me.SHUJasaAnggota = jasaAnggota
            Me.TotalSHU = jasaModal + jasaAnggota
        End Sub
    End Class
End Namespace
