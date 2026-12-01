Namespace Services

    ''' <summary>Peran pengguna yang tersedia di halaman login.</summary>
    Public Enum AppRole
        Administrator
        Teller
        Manajer
    End Enum

    ''' <summary>
    ''' Pemetaan teks peran di ComboBox login ke AppRole, plus daftar menu yang boleh dibuka tiap peran.
    ''' Untuk mengubah hak akses cukup edit fungsi AllowedModules di bawah ini.
    ''' </summary>
    Public Module RoleAccess

        Public Function FromText(roleText As String) As AppRole
            Dim t As String = If(roleText, "").ToLowerInvariant()
            If t.Contains("teller") OrElse t.Contains("kasir") Then Return AppRole.Teller
            If t.Contains("manajer") OrElse t.Contains("kredit") Then Return AppRole.Manajer
            Return AppRole.Administrator
        End Function

        ''' <summary>Nama modul (sesuai Tag tombol sidebar) yang boleh dibuka oleh peran ini.</summary>
        Public Function AllowedModules(role As AppRole) As String()
            Select Case role
                Case AppRole.Teller
                    Return {"Anggota", "Simpanan", "Angsuran"}
                Case AppRole.Manajer
                    Return {"Dashboard", "Anggota", "Pinjaman"}
                Case Else
                    Return {"Dashboard", "Anggota", "Simpanan", "Pinjaman", "Angsuran", "SHU"}
            End Select
        End Function

        Public Function IsAllowed(role As AppRole, viewName As String) As Boolean
            If role = AppRole.Administrator Then Return True
            If String.Equals(viewName, "Beranda", StringComparison.OrdinalIgnoreCase) Then Return True
            For Each m As String In AllowedModules(role)
                If String.Equals(m, viewName, StringComparison.OrdinalIgnoreCase) Then Return True
            Next
            Return False
        End Function

    End Module

End Namespace
