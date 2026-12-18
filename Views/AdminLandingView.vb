Namespace Views

    ''' <summary>Beranda untuk peran Administrator dan Pengurus.</summary>
    <System.ComponentModel.DesignerCategory("Code")>
    Public Class AdminLandingView
        Inherits RoleLandingBase

        Public Sub New(username As String)
            MyBase.New(username, BuildContent())
        End Sub

        Private Shared Function BuildContent() As LandingContent
            Dim c As New LandingContent() With {
                .RoleIcon = "🛡️",
                .RoleLabel = "Administrator & Pengurus",
                .Tagline = "Pantau seluruh kegiatan koperasi, dari keanggotaan, simpanan, pinjaman, sampai pembagian SHU, dalam satu tempat.",
                .CardsTitle = "Akses Cepat Seluruh Modul",
                .StepsTitle = "Yang Bisa Dikerjakan Hari Ini",
                .Tip = "Sebagai administrator, Anda punya akses ke seluruh modul aplikasi."
            }

            c.Cards.Add(New LandingCard("📊", "Dashboard Eksekutif", "Lihat anggota aktif, total kas, pinjaman berjalan, dan estimasi SHU.", "Dashboard"))
            c.Cards.Add(New LandingCard("👥", "Data Anggota", "Kelola pendaftaran, ubah data, dan status keanggotaan.", "Anggota"))
            c.Cards.Add(New LandingCard("💰", "Simpanan", "Pantau simpanan pokok, wajib, dan sukarela.", "Simpanan"))
            c.Cards.Add(New LandingCard("💳", "Pinjaman", "Tinjau pengajuan dan status persetujuan pinjaman.", "Pinjaman"))
            c.Cards.Add(New LandingCard("📝", "Angsuran", "Cek pembayaran angsuran dan status pelunasan.", "Angsuran"))
            c.Cards.Add(New LandingCard("📈", "Pembagian SHU", "Hitung dan cetak pembagian SHU untuk RAT.", "SHU"))

            c.Steps.Add("Buka Dashboard untuk melihat kondisi kas, simpanan, dan pinjaman.")
            c.Steps.Add("Tinjau pinjaman yang masih menunggu persetujuan.")
            c.Steps.Add("Periksa data anggota dan transaksi terbaru.")
            c.Steps.Add("Siapkan perhitungan SHU menjelang RAT.")
            Return c
        End Function

    End Class

End Namespace
