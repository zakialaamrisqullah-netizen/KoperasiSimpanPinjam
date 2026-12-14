Imports System.Drawing
Imports System.Windows.Forms
Imports KoperasiSimpanPinjam.Theme

Namespace Views

    ''' <summary>Satu kartu akses cepat di halaman beranda.</summary>
    Public Class LandingCard
        Public ReadOnly Property Icon As String
        Public ReadOnly Property Title As String
        Public ReadOnly Property Description As String
        ''' <summary>Nama modul tujuan, sama dengan Tag tombol sidebar (mis. "Simpanan").</summary>
        Public ReadOnly Property Target As String

        Public Sub New(icon As String, title As String, description As String, target As String)
            Me.Icon = icon
            Me.Title = title
            Me.Description = description
            Me.Target = target
        End Sub
    End Class

    ''' <summary>Isi halaman beranda untuk satu peran.</summary>
    Public Class LandingContent
        Public Property RoleIcon As String = ""
        Public Property RoleLabel As String = ""
        Public Property Tagline As String = ""
        Public Property CardsTitle As String = "Akses Cepat"
        Public Property StepsTitle As String = "Alur Kerja"
        Public Property Tip As String = ""
        Public ReadOnly Property Cards As New List(Of LandingCard)()
        Public ReadOnly Property Steps As New List(Of String)()
    End Class

    ''' <summary>
    ''' Kerangka halaman beranda (landing page) per peran. Dibangun lewat kode, tanpa Designer.
    ''' Tiap peran mewarisi kelas ini dan hanya mengisi LandingContent.
    ''' </summary>
    <System.ComponentModel.DesignerCategory("Code")>
    Public MustInherit Class RoleLandingBase
        Inherits UserControl

        ''' <summary>Dipicu saat kartu diklik. Sama polanya dengan DashboardView.NavigateRequested.</summary>
        Public Event NavigateRequested(viewName As String)

        Private Const SidePadding As Integer = 32
        Private Shared ReadOnly HoverColor As Color = Color.FromArgb(255, 246, 246)
        Private Shared ReadOnly BorderColor As Color = Color.FromArgb(226, 232, 240)

        Private ReadOnly _root As New FlowLayoutPanel()
        ' Kontrol yang lebarnya mengikuti lebar halaman, dikurangi inset tertentu
        Private ReadOnly _widths As New List(Of KeyValuePair(Of Control, Integer))()
        Private _cardFlow As FlowLayoutPanel

        Protected Sub New(username As String, content As LandingContent)
            SuspendLayout()
            BackColor = UITheme.Background
            Dock = DockStyle.Fill
            DoubleBuffered = True

            _root.Dock = DockStyle.Fill
            _root.FlowDirection = FlowDirection.TopDown
            _root.WrapContents = False
            _root.AutoScroll = True
            _root.BackColor = UITheme.Background
            _root.Padding = New Padding(SidePadding, 28, 0, 28)
            Controls.Add(_root)

            AddHero(username, content)
            AddCards(content)
            AddSteps(content)
            AddTip(content)

            Dim spacer As New Label() With {.AutoSize = False, .Height = 12, .Width = 10, .Margin = New Padding(0)}
            _root.Controls.Add(spacer)

            ResumeLayout(True)
            ResizeContent()
        End Sub

        ' ---------- Bagian halaman ----------
        Private Sub AddHero(username As String, content As LandingContent)
            Dim hero As New Panel() With {
                .Height = 156,
                .BackColor = UITheme.PrimaryRed,
                .Margin = New Padding(0)
            }

            Dim badge As New Label() With {
                .AutoSize = True,
                .Text = content.RoleIcon & "  " & content.RoleLabel.ToUpper(),
                .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold),
                .ForeColor = UITheme.PrimaryRed,
                .BackColor = UITheme.LightRed,
                .Padding = New Padding(10, 4, 10, 4),
                .Location = New Point(28, 22),
                .UseMnemonic = False
            }

            Dim greeting As New Label() With {
                .AutoSize = False,
                .Text = GreetingByTime() & ", " & Capitalize(username),
                .Font = New Font("Segoe UI", 20.0F, FontStyle.Bold),
                .ForeColor = Color.White,
                .BackColor = Color.Transparent,
                .AutoEllipsis = True,
                .Location = New Point(28, 58),
                .Size = New Size(600, 40),
                .UseMnemonic = False
            }

            Dim tagline As New Label() With {
                .AutoSize = False,
                .Text = content.Tagline,
                .Font = New Font("Segoe UI", 10.0F),
                .ForeColor = Color.FromArgb(255, 230, 230),
                .BackColor = Color.Transparent,
                .Location = New Point(28, 102),
                .Size = New Size(600, 44),
                .UseMnemonic = False
            }

            hero.Controls.Add(badge)
            hero.Controls.Add(greeting)
            hero.Controls.Add(tagline)
            _root.Controls.Add(hero)

            Register(hero, 0)
            Register(greeting, 56)
            Register(tagline, 56)
        End Sub

        Private Sub AddCards(content As LandingContent)
            If content.Cards.Count = 0 Then Return
            AddSectionTitle(content.CardsTitle)

            _cardFlow = New FlowLayoutPanel() With {
                .AutoSize = True,
                .AutoSizeMode = AutoSizeMode.GrowAndShrink,
                .WrapContents = True,
                .FlowDirection = FlowDirection.LeftToRight,
                .Margin = New Padding(0),
                .BackColor = UITheme.Background
            }
            For Each c As LandingCard In content.Cards
                _cardFlow.Controls.Add(CreateCard(c))
            Next
            _root.Controls.Add(_cardFlow)
        End Sub

        Private Sub AddSteps(content As LandingContent)
            If content.Steps.Count = 0 Then Return
            AddSectionTitle(content.StepsTitle)

            Const rowH As Integer = 40
            Dim box As New Panel() With {
                .BackColor = Color.White,
                .Height = content.Steps.Count * rowH + 24,
                .Margin = New Padding(0)
            }
            AddHandler box.Paint, AddressOf Box_Paint

            For i As Integer = 0 To content.Steps.Count - 1
                Dim y As Integer = 12 + i * rowH

                Dim num As New Label() With {
                    .AutoSize = False,
                    .Text = (i + 1).ToString(),
                    .Font = New Font("Segoe UI", 10.0F, FontStyle.Bold),
                    .ForeColor = UITheme.PrimaryRed,
                    .BackColor = UITheme.LightRed,
                    .TextAlign = ContentAlignment.MiddleCenter,
                    .Location = New Point(20, y + 4),
                    .Size = New Size(28, 28)
                }
                Dim txt As New Label() With {
                    .AutoSize = False,
                    .Text = content.Steps(i),
                    .Font = New Font("Segoe UI", 10.0F),
                    .ForeColor = UITheme.TextPrimary,
                    .BackColor = Color.Transparent,
                    .TextAlign = ContentAlignment.MiddleLeft,
                    .Location = New Point(62, y),
                    .Size = New Size(600, rowH - 4),
                    .UseMnemonic = False
                }
                box.Controls.Add(num)
                box.Controls.Add(txt)
                Register(txt, 62 + 20)
            Next

            _root.Controls.Add(box)
            Register(box, 0)
        End Sub

        Private Sub AddTip(content As LandingContent)
            If String.IsNullOrWhiteSpace(content.Tip) Then Return

            Dim tip As New Panel() With {
                .Height = 56,
                .BackColor = UITheme.LightRed,
                .Margin = New Padding(0, 22, 0, 0)
            }
            Dim lbl As New Label() With {
                .AutoSize = False,
                .Text = "💡  " & content.Tip,
                .Font = New Font("Segoe UI", 9.5F),
                .ForeColor = UITheme.PrimaryRed,
                .BackColor = Color.Transparent,
                .TextAlign = ContentAlignment.MiddleLeft,
                .Location = New Point(20, 0),
                .Size = New Size(600, 56),
                .UseMnemonic = False
            }
            tip.Controls.Add(lbl)
            _root.Controls.Add(tip)

            Register(tip, 0)
            Register(lbl, 40)
        End Sub

        Private Sub AddSectionTitle(text As String)
            Dim lbl As New Label() With {
                .AutoSize = False,
                .Text = text,
                .Height = 28,
                .Font = New Font("Segoe UI", 13.0F, FontStyle.Bold),
                .ForeColor = UITheme.TextPrimary,
                .BackColor = Color.Transparent,
                .TextAlign = ContentAlignment.MiddleLeft,
                .Margin = New Padding(0, 26, 0, 8),
                .UseMnemonic = False
            }
            _root.Controls.Add(lbl)
            Register(lbl, 0)
        End Sub

        ' ---------- Kartu ----------
        Private Function CreateCard(c As LandingCard) As Panel
            Dim card As New Panel() With {
                .Size = New Size(296, 140),
                .BackColor = Color.White,
                .Margin = New Padding(0, 0, 18, 18),
                .Tag = c.Target
            }

            Dim icon As New Label() With {
                .AutoSize = False,
                .Text = c.Icon,
                .Font = New Font("Segoe UI Emoji", 20.0F),
                .BackColor = UITheme.LightRed,
                .TextAlign = ContentAlignment.MiddleCenter,
                .Location = New Point(20, 18),
                .Size = New Size(48, 48)
            }
            Dim title As New Label() With {
                .AutoSize = False,
                .Text = c.Title,
                .Font = New Font("Segoe UI", 11.0F, FontStyle.Bold),
                .ForeColor = UITheme.TextPrimary,
                .BackColor = Color.Transparent,
                .TextAlign = ContentAlignment.MiddleLeft,
                .Location = New Point(80, 20),
                .Size = New Size(200, 44),
                .UseMnemonic = False
            }
            Dim desc As New Label() With {
                .AutoSize = False,
                .Text = c.Description,
                .Font = New Font("Segoe UI", 9.0F),
                .ForeColor = UITheme.TextSecondary,
                .BackColor = Color.Transparent,
                .Location = New Point(20, 76),
                .Size = New Size(260, 56),
                .UseMnemonic = False
            }

            card.Controls.Add(icon)
            card.Controls.Add(title)
            card.Controls.Add(desc)
            AddHandler card.Paint, AddressOf Card_Paint

            ' Klik dan hover berlaku untuk kartu dan semua isinya
            WireCardEvents(card)
            For Each child As Control In card.Controls
                WireCardEvents(child)
            Next
            Return card
        End Function

        Private Sub WireCardEvents(ctl As Control)
            ctl.Cursor = Cursors.Hand
            AddHandler ctl.Click, AddressOf Card_Click
            AddHandler ctl.MouseEnter, AddressOf Card_MouseEnter
            AddHandler ctl.MouseLeave, AddressOf Card_MouseLeave
        End Sub

        Private Shared Function FindCard(ctl As Control) As Panel
            Dim cur As Control = ctl
            Do While cur IsNot Nothing
                Dim p = TryCast(cur, Panel)
                If p IsNot Nothing AndAlso p.Tag IsNot Nothing Then Return p
                cur = cur.Parent
            Loop
            Return Nothing
        End Function

        Private Sub Card_Click(sender As Object, e As EventArgs)
            Dim card = FindCard(TryCast(sender, Control))
            If card IsNot Nothing Then RaiseEvent NavigateRequested(card.Tag.ToString())
        End Sub

        Private Sub Card_MouseEnter(sender As Object, e As EventArgs)
            Dim card = FindCard(TryCast(sender, Control))
            If card IsNot Nothing Then card.BackColor = HoverColor
        End Sub

        Private Sub Card_MouseLeave(sender As Object, e As EventArgs)
            Dim card = FindCard(TryCast(sender, Control))
            If card Is Nothing Then Return
            ' Jangan reset kalau kursor hanya pindah ke label di dalam kartu yang sama
            If Not card.ClientRectangle.Contains(card.PointToClient(Cursor.Position)) Then
                card.BackColor = Color.White
            End If
        End Sub

        Private Sub Card_Paint(sender As Object, e As PaintEventArgs)
            Dim p = DirectCast(sender, Panel)
            Using pen As New Pen(BorderColor)
                e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1)
            End Using
            Using br As New SolidBrush(UITheme.PrimaryRed)
                e.Graphics.FillRectangle(br, 0, 0, 4, p.Height)
            End Using
        End Sub

        Private Sub Box_Paint(sender As Object, e As PaintEventArgs)
            Dim p = DirectCast(sender, Panel)
            Using pen As New Pen(BorderColor)
                e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1)
            End Using
        End Sub

        ' ---------- Ukuran ----------
        Private Sub Register(ctl As Control, inset As Integer)
            _widths.Add(New KeyValuePair(Of Control, Integer)(ctl, inset))
        End Sub

        Private Sub Landing_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
            ResizeContent()
        End Sub

        Private Sub ResizeContent()
            Dim w As Integer = Math.Max(560, ClientSize.Width - SidePadding * 2 - SystemInformation.VerticalScrollBarWidth)
            For Each item In _widths
                item.Key.Width = w - item.Value
            Next
            If _cardFlow IsNot Nothing Then _cardFlow.MaximumSize = New Size(w, 0)
        End Sub

        ' ---------- Util ----------
        Private Shared Function GreetingByTime() As String
            Dim h As Integer = DateTime.Now.Hour
            If h < 11 Then Return "Selamat pagi"
            If h < 15 Then Return "Selamat siang"
            If h < 18 Then Return "Selamat sore"
            Return "Selamat malam"
        End Function

        Private Shared Function Capitalize(s As String) As String
            If String.IsNullOrWhiteSpace(s) Then Return "Pengguna"
            Dim t As String = s.Trim()
            Return t.Substring(0, 1).ToUpper() & t.Substring(1)
        End Function

    End Class

End Namespace
