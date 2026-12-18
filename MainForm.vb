Imports System.Drawing
Imports System.Windows.Forms
Imports KoperasiSimpanPinjam.Theme
Imports KoperasiSimpanPinjam.Views
Imports KoperasiSimpanPinjam.Services

' Tampilan form ini ada di MainForm.Designer.vb dan bisa diedit lewat tab [Design].
' File ini hanya berisi logika (navigasi, jam, logout).
Public Class MainForm

    Private loggedInUser As String
    Private loggedInRole As String
    Private activeNavButton As Button
    Private _navFontRegular As Font
    Private _navFontBold As Font

    ' View Instances
    Private viewDashboard As DashboardView
    Private viewAnggota As AnggotaView
    Private viewSimpanan As SimpananView
    Private viewPinjaman As PinjamanView
    Private viewAngsuran As AngsuranView
    Private viewSHU As SHUView
    Private viewLanding As RoleLandingBase
    Private btnNavBeranda As Button
    Private currentRole As AppRole

    ''' <summary>True jika form ditutup karena pengguna memilih Keluar (bukan menutup aplikasi).</summary>
    ''' 
    <System.ComponentModel.Browsable(False)>
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property LogoutRequested As Boolean

    ' Konstruktor tanpa parameter diperlukan oleh VS Designer
    Public Sub New()
        Me.New("admin", "Administrator")
    End Sub

    Public Sub New(username As String, role As String)
        InitializeComponent()
        loggedInUser = username
        loggedInRole = role
        currentRole = RoleAccess.FromText(role)

        _navFontRegular = btnNavDashboard.Font
        _navFontBold = New Font(btnNavDashboard.Font, FontStyle.Bold)

        ApplyTheme()
        lblUser.Text = "👤 " & loggedInUser.ToUpper()
        UpdateClock()

        SetupViews()
        SetupRoleNavigation()
        NavigateTo("Beranda")
    End Sub

    ' Menyamakan warna dan font dasar dengan UITheme saat aplikasi berjalan.
    ' Warna di tab [Design] adalah perkiraan. Kalau ingin warna diatur penuh dari Properties,
    ' hapus isi Sub ini kecuali baris Me.Font.
    Private Sub ApplyTheme()
        Me.Font = UITheme.BodyFont
        Me.BackColor = UITheme.Background
        pnlMainContainer.BackColor = UITheme.Background
        pnlSidebar.BackColor = UITheme.SidebarBg
        pnlNavItems.BackColor = UITheme.SidebarBg
        lblAppName.ForeColor = UITheme.PrimaryRed
        lblBadgeEdition.ForeColor = UITheme.PrimaryRed
        lblBadgeEdition.BackColor = UITheme.LightRed
        lblClock.ForeColor = UITheme.TextSecondary
        lblUser.ForeColor = UITheme.TextPrimary
        btnLogout.ForeColor = UITheme.PrimaryRed
        btnLogout.FlatAppearance.BorderColor = UITheme.PrimaryRed
        If DataService.Instance.IsDatabaseConnected Then
            lblConnStatus.Text = "● Database: MySQL Terhubung"
            lblConnStatus.ForeColor = UITheme.Success
        Else
            lblConnStatus.Text = "● Database: Offline (Demo)"
            lblConnStatus.ForeColor = UITheme.Warning
        End If
    End Sub

    Private Sub SetupViews()
        viewDashboard = New DashboardView()
        AddHandler viewDashboard.NavigateRequested, AddressOf NavigateTo

        viewAnggota = New AnggotaView()
        viewSimpanan = New SimpananView()
        viewPinjaman = New PinjamanView()
        viewAngsuran = New AngsuranView()
        viewSHU = New SHUView()

        ' Beranda (landing page) khusus untuk tiap peran
        Select Case currentRole
            Case AppRole.Teller
                viewLanding = New TellerLandingView(loggedInUser)
            Case AppRole.Manajer
                viewLanding = New ManajerLandingView(loggedInUser)
            Case Else
                viewLanding = New AdminLandingView(loggedInUser)
        End Select
        AddHandler viewLanding.NavigateRequested, AddressOf NavigateTo
    End Sub

    ' Menambah tombol Beranda di sidebar dan menyembunyikan menu yang tidak boleh dibuka peran ini.
    ' Untuk mengubah hak akses, edit RoleAccess.AllowedModules (Services\RoleAccess.vb).
    Private Sub SetupRoleNavigation()
        btnNavBeranda = New Button()
        With btnNavBeranda
            .Name = "btnNavBeranda"
            .Tag = "Beranda"
            .Text = "🏠  Beranda"
            .Dock = DockStyle.Top
            .Size = New Size(btnNavDashboard.Width, btnNavDashboard.Height)
            .Cursor = Cursors.Hand
            .FlatStyle = FlatStyle.Flat
            .FlatAppearance.BorderSize = 0
            .FlatAppearance.MouseDownBackColor = btnNavDashboard.FlatAppearance.MouseDownBackColor
            .FlatAppearance.MouseOverBackColor = btnNavDashboard.FlatAppearance.MouseOverBackColor
            .Font = btnNavDashboard.Font
            .Padding = btnNavDashboard.Padding
            .TextAlign = ContentAlignment.MiddleLeft
            .BackColor = UITheme.SidebarBg
            .ForeColor = Color.FromArgb(226, 232, 240)
            .UseVisualStyleBackColor = False
        End With
        AddHandler btnNavBeranda.Click, AddressOf NavButton_Click
        ' Ditambahkan terakhir supaya posisinya paling atas di sidebar
        pnlNavItems.Controls.Add(btnNavBeranda)

        For Each btn In {btnNavDashboard, btnNavAnggota, btnNavSimpanan, btnNavPinjaman, btnNavAngsuran, btnNavSHU}
            btn.Visible = RoleAccess.IsAllowed(currentRole, CStr(btn.Tag))
        Next
    End Sub

    ' ---------- Jam ----------
    Private Sub UpdateClock()
        lblClock.Text = "📅 " & DateTime.Now.ToString("dddd, dd MMMM yyyy | HH:mm:ss", New System.Globalization.CultureInfo("id-ID")) & " WIB"
    End Sub

    Private Sub timerClock_Tick(sender As Object, e As EventArgs) Handles timerClock.Tick
        UpdateClock()
    End Sub

    ' ---------- Navigasi ----------
    Private Function NavButtons() As Button()
        Return {btnNavBeranda, btnNavDashboard, btnNavAnggota, btnNavSimpanan, btnNavPinjaman, btnNavAngsuran, btnNavSHU}
    End Function

    Private Sub NavButton_Click(sender As Object, e As EventArgs) Handles btnNavDashboard.Click, btnNavAnggota.Click,
            btnNavSimpanan.Click, btnNavPinjaman.Click, btnNavAngsuran.Click, btnNavSHU.Click
        Dim b = TryCast(sender, Button)
        If b IsNot Nothing AndAlso b.Tag IsNot Nothing Then NavigateTo(b.Tag.ToString())
    End Sub

    Private Sub ShowView(v As Control)

        ' Menghentikan sementara proses pengaturan layout
        pnlMainContainer.SuspendLayout()

        Try
            ' Menambahkan halaman hanya jika belum terpasang
            If v.Parent IsNot pnlMainContainer Then
                v.Dock = DockStyle.Fill
                pnlMainContainer.Controls.Add(v)
            End If

            ' Menyembunyikan halaman lainnya
            For Each page As Control In pnlMainContainer.Controls
                If page IsNot v Then
                    page.Hide()
                End If
            Next

            ' Menampilkan halaman yang dipilih
            v.Show()
            v.BringToFront()

        Finally
            ' Mengaktifkan kembali pengaturan layout
            pnlMainContainer.ResumeLayout(True)
        End Try

    End Sub

    Public Sub NavigateTo(viewName As String)
        If Not RoleAccess.IsAllowed(currentRole, viewName) Then
            MessageBox.Show("Menu ini tidak tersedia untuk peran " & loggedInRole & ".", "Akses Dibatasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        ' Reset gaya semua tombol menu
        For Each btn In NavButtons()
            btn.BackColor = UITheme.SidebarBg
            btn.ForeColor = Color.FromArgb(226, 232, 240)
            btn.Font = _navFontRegular
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 44, 56)
        Next

        Select Case viewName.ToLower()
            Case "beranda"
                activeNavButton = btnNavBeranda
                ShowView(viewLanding)

            Case "dashboard"
                activeNavButton = btnNavDashboard
                viewDashboard.RefreshData()
                ShowView(viewDashboard)

            Case "anggota"
                activeNavButton = btnNavAnggota
                ShowView(viewAnggota)

            Case "simpanan"
                activeNavButton = btnNavSimpanan
                viewSimpanan.LoadAnggotaCombo()
                ShowView(viewSimpanan)

            Case "pinjaman"
                activeNavButton = btnNavPinjaman
                viewPinjaman.LoadAnggotaCombo()
                ShowView(viewPinjaman)

            Case "angsuran"
                activeNavButton = btnNavAngsuran
                viewAngsuran.LoadPinjamanCombo()
                ShowView(viewAngsuran)

            Case "shu"
                activeNavButton = btnNavSHU
                viewSHU.HitungDanTampilkanSHU()
                ShowView(viewSHU)
        End Select

        If activeNavButton IsNot Nothing Then
            activeNavButton.BackColor = UITheme.SidebarActive
            activeNavButton.ForeColor = Color.White
            activeNavButton.Font = _navFontBold
            activeNavButton.FlatAppearance.MouseOverBackColor = UITheme.SidebarActive
        End If
    End Sub

    ' ---------- Keluar akun ----------
    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Dim ask = MessageBox.Show("Apakah Anda yakin ingin keluar dari sesi aplikasi?", "Konfirmasi Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If ask = DialogResult.Yes Then
            LogoutRequested = True
            Me.Close()   ' LoginForm yang menampilkan dirinya lagi (lihat MainApp_FormClosed)
        End If
    End Sub

    Private Sub MainForm_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        If _navFontBold IsNot Nothing Then _navFontBold.Dispose()
    End Sub
End Class
