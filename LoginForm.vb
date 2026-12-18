Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms
Imports KoperasiSimpanPinjam.Services
Imports KoperasiSimpanPinjam.Theme

' Tampilan form ini ada di LoginForm.Designer.vb dan bisa diedit lewat tab [Design].
' File ini hanya berisi logika (event dan perilaku).
Public Class LoginForm

    ' Untuk geser jendela borderless lewat API Windows
    Private Const WM_NCLBUTTONDOWN As Integer = &HA1
    Private Const HTCAPTION As Integer = 2
    Private Declare Function ReleaseCapture Lib "user32.dll" () As Boolean
    Private Declare Function SendMessage Lib "user32.dll" Alias "SendMessageW" (hWnd As IntPtr, msg As Integer, wParam As Integer, lParam As Integer) As IntPtr

    Private Sub LoginForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbRole.SelectedIndex = 0
        ApplyThemeColors()
        UITheme.ApplyPrimaryButton(btnLogin)
    End Sub

    ' Menyamakan warna dengan UITheme saat aplikasi berjalan.
    ' Warna di tab [Design] adalah perkiraan. Kalau ingin warna diatur penuh dari Properties,
    ' hapus Sub ini beserta pemanggilannya di LoginForm_Load.
    Private Sub ApplyThemeColors()
        pnlBrand.BackColor = UITheme.PrimaryRed
        btnClose.ForeColor = UITheme.TextMuted
        lblLoginTitle.ForeColor = UITheme.TextPrimary
        lblLoginSub.ForeColor = UITheme.TextSecondary
        lblUsername.ForeColor = UITheme.TextPrimary
        lblPassword.ForeColor = UITheme.TextPrimary
        lblRole.ForeColor = UITheme.TextPrimary
        pnlDemo.BackColor = UITheme.LightRed
        lblDemo.ForeColor = UITheme.PrimaryRed
    End Sub

    ' ---------- Tombol tutup ----------
    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Application.Exit()
    End Sub

    Private Sub btnClose_MouseEnter(sender As Object, e As EventArgs) Handles btnClose.MouseEnter
        btnClose.ForeColor = UITheme.PrimaryRed
    End Sub

    Private Sub btnClose_MouseLeave(sender As Object, e As EventArgs) Handles btnClose.MouseLeave
        btnClose.ForeColor = UITheme.TextMuted
    End Sub

    ' ---------- Geser jendela ----------
    Private Sub DragWindow_MouseDown(sender As Object, e As MouseEventArgs) Handles pnlBrand.MouseDown, pnlForm.MouseDown, lblBrandTitle.MouseDown, lblBrandSub.MouseDown, lblFeatures.MouseDown, lblVersion.MouseDown, lblLoginTitle.MouseDown
        If e.Button = MouseButtons.Left Then
            ReleaseCapture
            SendMessage(Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0)
        End If
    End Sub

    ' ---------- Login ----------
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim u = txtUsername.Text.Trim()
        Dim p = txtPassword.Text.Trim()

        If String.IsNullOrWhiteSpace(u) OrElse String.IsNullOrWhiteSpace(p) Then
            MessageBox.Show("Silakan masukkan username dan kata sandi Anda.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim dbRole As String = String.Empty
        If DataService.Instance.ValidateLogin(u, p, dbRole) Then
            Dim selectedRole = If(u.ToLower() = "admin" AndAlso cmbRole.SelectedItem IsNot Nothing, cmbRole.SelectedItem.ToString(), dbRole)
            Me.Hide()
            Dim mainApp As New MainForm(u, selectedRole)
            AddHandler mainApp.FormClosed, AddressOf MainApp_FormClosed
            mainApp.Show()
        Else
            MessageBox.Show("Username atau kata sandi yang Anda masukkan salah!" & Environment.NewLine &
                            "Silakan gunakan demo: admin / admin123", "Gagal Masuk", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub MainApp_FormClosed(sender As Object, e As FormClosedEventArgs)
        Dim main = TryCast(sender, MainForm)
        If main IsNot Nothing AndAlso main.LogoutRequested Then
            ' Pengguna memilih Keluar: tampilkan lagi form login yang sama
            txtPassword.Clear()
            Me.Show()
            txtPassword.Focus()
        Else
            Me.Close()   ' tombol X di MainForm: tutup seluruh aplikasi
        End If
    End Sub
End Class
