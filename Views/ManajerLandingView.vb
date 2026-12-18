Namespace Views

    ''' <summary>Beranda untuk peran Manajer Kredit dan Verifikasi.</summary>
    <System.ComponentModel.DesignerCategory("Code")>
    Public Class ManajerLandingView
        Inherits RoleLandingBase

        Public Sub New(username As String)
            MyBase.New(username, BuildContent())
        End Sub

        Private Shared Function BuildContent() As LandingContent
            Dim c As New LandingContent() With {
                .RoleIcon = "📋",
                .RoleLabel = "Manajer Kredit & Verifikasi",
                .Tagline = "Verifikasi pemohon, nilai kelayakan pengajuan, dan putuskan pinjaman yang layak dicairkan.",
                .CardsTitle = "Pekerjaan Kredit",
                .StepsTitle = "Alur Verifikasi Pinjaman",
                .Tip = "Pinjaman yang disetujui berstatus Disetujui & Dicairkan, lalu angsurannya dibayar lewat kasir teller."
            }

            c.Cards.Add(New LandingCard("💳", "Persetujuan Pinjaman", "Simulasikan, tinjau, lalu setujui atau tolak pengajuan.", "Pinjaman"))
            c.Cards.Add(New LandingCard("👥", "Verifikasi Anggota", "Cek data anggota pemohon sebelum pinjaman disetujui.", "Anggota"))
            c.Cards.Add(New LandingCard("📊", "Dashboard Monitoring", "Pantau pinjaman berjalan dan indikator utama koperasi.", "Dashboard"))

            c.Steps.Add("Buka Pinjaman dan lihat pengajuan berstatus Menunggu Persetujuan.")
            c.Steps.Add("Verifikasi data pemohon di Data Anggota.")
            c.Steps.Add("Gunakan simulasi untuk mengecek bunga flat, total pengembalian, dan angsuran per bulan.")
            c.Steps.Add("Putuskan Disetujui & Dicairkan atau Ditolak.")
            Return c
        End Function

    End Class

End Namespace
