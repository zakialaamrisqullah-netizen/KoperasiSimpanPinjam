Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

Namespace Theme
    Public Module UITheme
        ' Color Palette - Indonesian Merah Putih Modern Minimalist
        Public ReadOnly PrimaryRed As Color = Color.FromArgb(183, 28, 28)       ' Deep Crimson Red #B71C1C
        Public ReadOnly DarkRed As Color = Color.FromArgb(127, 0, 0)          ' Deep Dark Red #7F0000
        Public ReadOnly AccentRed As Color = Color.FromArgb(211, 47, 47)       ' Vivid Red #D32F2F
        Public ReadOnly LightRed As Color = Color.FromArgb(255, 235, 238)      ' Soft Red Tint #FFEBEE
        Public ReadOnly LightRedBorder As Color = Color.FromArgb(255, 205, 210)

        Public ReadOnly Background As Color = Color.FromArgb(248, 249, 250)     ' Crisp Light Gray #F8F9FA
        Public ReadOnly CardBg As Color = Color.White
        Public ReadOnly CardBorder As Color = Color.FromArgb(226, 232, 240)    ' Soft Slate Border #E2E8F0
        Public ReadOnly SidebarBg As Color = Color.FromArgb(25, 28, 36)        ' Dark Slate / Contrast Navy
        Public ReadOnly SidebarActive As Color = Color.FromArgb(183, 28, 28)    ' Active Red Pill

        Public ReadOnly TextPrimary As Color = Color.FromArgb(30, 41, 59)      ' Slate 800
        Public ReadOnly TextSecondary As Color = Color.FromArgb(100, 116, 139) ' Slate 500
        Public ReadOnly TextMuted As Color = Color.FromArgb(148, 163, 184)     ' Slate 400

        Public ReadOnly Success As Color = Color.FromArgb(16, 185, 129)        ' Emerald Green
        Public ReadOnly SuccessBg As Color = Color.FromArgb(236, 253, 245)
        Public ReadOnly Warning As Color = Color.FromArgb(245, 158, 11)        ' Amber
        Public ReadOnly WarningBg As Color = Color.FromArgb(254, 243, 199)
        Public ReadOnly Info As Color = Color.FromArgb(59, 130, 246)           ' Blue
        Public ReadOnly InfoBg As Color = Color.FromArgb(239, 246, 255)

        ' Fonts
        Public ReadOnly TitleFont As New Font("Segoe UI", 16.0F, FontStyle.Bold)
        Public ReadOnly SubtitleFont As New Font("Segoe UI", 12.0F, FontStyle.Bold)
        Public ReadOnly SectionHeaderFont As New Font("Segoe UI", 10.5F, FontStyle.Bold)
        Public ReadOnly BodyFont As New Font("Segoe UI", 9.5F, FontStyle.Regular)
        Public ReadOnly BodyBoldFont As New Font("Segoe UI", 9.5F, FontStyle.Bold)
        Public ReadOnly SmallFont As New Font("Segoe UI", 8.5F, FontStyle.Regular)
        Public ReadOnly StatNumberFont As New Font("Segoe UI", 18.0F, FontStyle.Bold)

        ' Helper to format currency
        Public Function FormatRupiah(amount As Decimal) As String
            Return "Rp " & amount.ToString("N0", New System.Globalization.CultureInfo("id-ID"))
        End Function


        ' Mengubah nilai TextBox menjadi Decimal.
        ' Mendukung format angka Indonesia.
        ' Contoh: 1500000, 1.500.000, dan 1.500.000,50.

        Public Function TryParseNominal(teks As String, ByRef nominal As Decimal) As Boolean
            nominal = 0D

            If String.IsNullOrWhiteSpace(teks) Then Return False

            Dim bersih As String = teks.Trim()
            If bersih.StartsWith("Rp", StringComparison.OrdinalIgnoreCase) Then
                bersih = bersih.Substring(2)
            End If
            bersih = bersih.Replace(" ", "")

            Return Decimal.TryParse(bersih, System.Globalization.NumberStyles.Number,
                                    System.Globalization.CultureInfo.GetCultureInfo("id-ID"), nominal)
        End Function


        ' Apply Primary Button Style (Red with White text)
        Public Sub ApplyPrimaryButton(btn As Button)
            btn.FlatStyle = FlatStyle.Flat
            btn.FlatAppearance.BorderSize = 0
            btn.BackColor = PrimaryRed
            btn.ForeColor = Color.White
            btn.Font = BodyBoldFont
            btn.Cursor = Cursors.Hand
            btn.Padding = New Padding(12, 6, 12, 6)
            AddHandler btn.MouseEnter, Sub(s, e) btn.BackColor = AccentRed
            AddHandler btn.MouseLeave, Sub(s, e) btn.BackColor = PrimaryRed
        End Sub

        ' Apply Secondary Button Style (White with Red border and text)
        Public Sub ApplySecondaryButton(btn As Button)
            btn.FlatStyle = FlatStyle.Flat
            btn.FlatAppearance.BorderSize = 1
            btn.FlatAppearance.BorderColor = PrimaryRed
            btn.BackColor = Color.White
            btn.ForeColor = PrimaryRed
            btn.Font = BodyBoldFont
            btn.Cursor = Cursors.Hand
            btn.Padding = New Padding(12, 6, 12, 6)
            AddHandler btn.MouseEnter, Sub(s, e)
                                           btn.BackColor = LightRed
                                       End Sub
            AddHandler btn.MouseLeave, Sub(s, e)
                                           btn.BackColor = Color.White
                                       End Sub
        End Sub

        ' Apply Light Gray Button Style
        Public Sub ApplyNeutralButton(btn As Button)
            btn.FlatStyle = FlatStyle.Flat
            btn.FlatAppearance.BorderSize = 1
            btn.FlatAppearance.BorderColor = CardBorder
            btn.BackColor = Color.White
            btn.ForeColor = TextPrimary
            btn.Font = BodyFont
            btn.Cursor = Cursors.Hand
            btn.Padding = New Padding(10, 5, 10, 5)
            AddHandler btn.MouseEnter, Sub(s, e) btn.BackColor = Color.FromArgb(241, 245, 249)
            AddHandler btn.MouseLeave, Sub(s, e) btn.BackColor = Color.White
        End Sub

        ' Apply Modern DataGridView Styling
        Public Sub ApplyModernGrid(grid As DataGridView)
            grid.BackgroundColor = Color.White
            grid.BorderStyle = BorderStyle.None
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
            grid.GridColor = Color.FromArgb(241, 245, 249)
            grid.RowHeadersVisible = False
            grid.AllowUserToAddRows = False
            grid.AllowUserToDeleteRows = False
            grid.AllowUserToResizeRows = False
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            grid.MultiSelect = False
            grid.ReadOnly = True
            grid.EnableHeadersVisualStyles = False

            ' Header Style
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250)
            grid.ColumnHeadersDefaultCellStyle.ForeColor = TextSecondary
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(248, 249, 250) ' cegah header kolom 1 jadi biru
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = TextSecondary
            grid.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
            grid.ColumnHeadersDefaultCellStyle.Padding = New Padding(10, 10, 10, 10)
            grid.ColumnHeadersHeight = 42
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing

            ' Rows Style
            grid.RowTemplate.Height = 38
            grid.DefaultCellStyle.BackColor = Color.White
            grid.DefaultCellStyle.ForeColor = TextPrimary
            grid.DefaultCellStyle.Font = BodyFont
            grid.DefaultCellStyle.Padding = New Padding(8, 0, 8, 0)
            grid.DefaultCellStyle.SelectionBackColor = LightRed
            grid.DefaultCellStyle.SelectionForeColor = PrimaryRed

            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(253, 253, 254)
            grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = LightRed
            grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = PrimaryRed
        End Sub

        ' Atur lebar kolom: tetap mengisi lebar tabel, tapi tidak lebih sempit dari isi teksnya.
        ' Panggil setelah DataSource diisi. Ini hanya soal tampilan, jadi kalau gagal
        ' aplikasi tetap jalan dengan lebar kolom bawaan (Fill).
        Public Sub FitGridColumns(grid As DataGridView)
            If grid.Columns.Count = 0 Then Return
            Try
                Dim cellFont As Font = If(grid.DefaultCellStyle.Font, grid.Font)
                Dim headFont As Font = If(grid.ColumnHeadersDefaultCellStyle.Font, grid.Font)
                Dim lebar(grid.Columns.Count - 1) As Integer

                ' 1. Ukur dulu semua kolom (tanpa mengubah tabel)
                For i As Integer = 0 To grid.Columns.Count - 1
                    Dim w As Integer = TextRenderer.MeasureText(grid.Columns(i).HeaderText, headFont).Width
                    For Each row As DataGridViewRow In grid.Rows
                        Dim v As Object = row.Cells(i).FormattedValue
                        If v IsNot Nothing Then
                            w = Math.Max(w, TextRenderer.MeasureText(v.ToString(), cellFont).Width)
                        End If
                    Next
                    lebar(i) = w
                Next

                ' 2. Terapkan saat mode otomatis dimatikan, lalu nyalakan Fill sekali di akhir
                grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None
                For i As Integer = 0 To grid.Columns.Count - 1
                    grid.Columns(i).MinimumWidth = Math.Max(Math.Min(lebar(i) + 34, 260), 30)
                    grid.Columns(i).FillWeight = Math.Max(lebar(i), 30)
                Next
                grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            Catch ex As Exception
                Try
                    grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                Catch
                End Try
            End Try
        End Sub

        ' Create a stat card
        Public Function CreateStatCard(title As String, value As String, subtitle As String, icon As String, badgeColor As Color, badgeBg As Color) As Panel
            Dim pnl As New Panel()
            pnl.BackColor = CardBg
            pnl.BorderStyle = BorderStyle.FixedSingle
            pnl.Padding = New Padding(16)
            pnl.Margin = New Padding(8)

            Dim lblIcon As New Label()
            lblIcon.Text = icon
            lblIcon.Font = New Font("Segoe UI Emoji", 20.0F, FontStyle.Regular)
            lblIcon.ForeColor = badgeColor
            lblIcon.Location = New Point(16, 16)
            lblIcon.Size = New Size(40, 40)
            lblIcon.TextAlign = ContentAlignment.MiddleCenter

            Dim lblTitle As New Label()
            lblTitle.Text = title.ToUpper()
            lblTitle.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
            lblTitle.ForeColor = TextSecondary
            lblTitle.Location = New Point(64, 16)
            lblTitle.Size = New Size(180, 18)

            Dim lblVal As New Label()
            lblVal.Text = value
            lblVal.Font = StatNumberFont
            lblVal.ForeColor = TextPrimary
            lblVal.Location = New Point(64, 34)
            lblVal.Size = New Size(220, 32)
            lblVal.Name = "lblStatValue"

            Dim lblSub As New Label()
            lblSub.Text = subtitle
            lblSub.Font = SmallFont
            lblSub.ForeColor = badgeColor
            lblSub.Location = New Point(64, 68)
            lblSub.Size = New Size(220, 18)
            lblSub.Name = "lblStatSubtitle"

            pnl.Controls.Add(lblIcon)
            pnl.Controls.Add(lblTitle)
            pnl.Controls.Add(lblVal)
            pnl.Controls.Add(lblSub)
            Return pnl
        End Function
    End Module
End Namespace
