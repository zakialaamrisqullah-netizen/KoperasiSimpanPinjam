Namespace Views

    ''' <summary>Beranda untuk peran Teller / Kasir Simpan Pinjam.</summary>
    <System.ComponentModel.DesignerCategory("Code")>
    Public Class TellerLandingView
        Inherits RoleLandingBase

        Public Sub New(username As String)
            MyBase.New(username, BuildContent())
        End Sub

        Private Shared Function BuildContent() As LandingContent
            Dim c As New LandingContent() With {
                .RoleIcon = "💵",
                .RoleLabel = "Teller / Kasir Simpan Pinjam",
                .Tagline = "Layani transaksi anggota dengan cepat, mulai dari setoran dan penarikan simpanan sampai pembayaran angsuran.",
                .CardsTitle = "Transaksi Kasir",
                .StepsTitle = "Alur Melayani Anggota",
                .Tip = "Penarikan simpanan sukarela tidak bisa melebihi saldo, dan simpanan pokok tidak bisa ditarik selama anggota aktif."
            }

            c.Cards.Add(New LandingCard("💰", "Setor & Tarik Simpanan", "Catat setoran atau penarikan, lalu cetak bukti transaksi.", "Simpanan"))
            c.Cards.Add(New LandingCard("📝", "Bayar Angsuran", "Terima pembayaran cicilan dan cetak kuitansi resmi.", "Angsuran"))
            c.Cards.Add(New LandingCard("👥", "Data Anggota", "Cari anggota atau daftarkan anggota baru.", "Anggota"))

            c.Steps.Add("Cari data anggota lewat nama, nomor anggota, atau NIK.")
            c.Steps.Add("Catat setoran atau penarikan di Simpanan, atau pembayaran cicilan di Angsuran.")
            c.Steps.Add("Periksa kembali nominal sebelum menyimpan transaksi.")
            c.Steps.Add("Cetak bukti atau kuitansi, lalu serahkan ke anggota.")
            Return c
        End Function

    End Class

End Namespace
