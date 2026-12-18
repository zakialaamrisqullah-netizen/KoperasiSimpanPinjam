Imports System.Data
Imports System.IO
Imports CrystalDecisions.CrystalReports.Engine
Imports MySqlConnector
Imports KSPReportViewer.Services

Public Class Form1
    Private Sub TesKoneksiDatabase()

        Try
            Using conn As MySqlConnection = DatabaseConfig.CreateConnection()

                conn.Open()

                Dim sql As String = "SELECT COUNT(*) FROM angsuran"

                Using cmd As New MySqlCommand(sql, conn)

                    Dim jumlah As Long = Convert.ToInt64(cmd.ExecuteScalar())

                    MessageBox.Show(
                    "Koneksi MySQL berhasil!" & vbCrLf &
                    "Database: " & conn.Database & vbCrLf &
                    "Jumlah transaksi: " & jumlah.ToString(),
                    "Tes Koneksi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information)

                End Using

            End Using

        Catch ex As Exception

            MessageBox.Show(
            "Koneksi atau pembacaan data gagal!" & vbCrLf &
            ex.Message,
            "Error",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error)

        End Try

    End Sub
    Private laporan As CrystalReport1

    Private Sub Form1_Load(sender As Object,
                           e As EventArgs) Handles MyBase.Load

        TesKoneksiDatabase()

        Try

            ' Membuat DataSet
            Dim ds As New DataSet()

            ' Menentukan lokasi file
            Dim lokasiXSD As String =
                Path.Combine(Application.StartupPath, "DATA SET.xsd")

            Dim lokasiXML As String =
                Path.Combine(Application.StartupPath, "dsKSP.xml")

            ' Membaca struktur DataSet
            ds.ReadXmlSchema(lokasiXSD)

            ' Membaca data transaksi
            ds.ReadXml(lokasiXML, XmlReadMode.IgnoreSchema)

            ' Mengambil tabel laporan angsuran
            Dim dt As DataTable = ds.Tables("LaporanAngsuran")

            ' Memeriksa ketersediaan data
            If dt Is Nothing OrElse dt.Rows.Count = 0 Then

                MessageBox.Show("Data angsuran tidak ditemukan.")
                Return

            End If

            ' Membuat laporan
            laporan = New CrystalReport1()

            ' Menghubungkan data dengan Crystal Report
            laporan.SetDataSource(dt)

            ' Menampilkan laporan
            CrystalReportViewer1.ReportSource = laporan

            ' Menampilkan jumlah transaksi
            Me.Text = "Laporan Angsuran - " &
                      dt.Rows.Count.ToString() & " Transaksi"

        Catch ex As Exception

            MessageBox.Show(
                "Gagal menampilkan laporan." &
                Environment.NewLine & ex.Message,
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

        End Try

    End Sub

    Private Sub Form1_FormClosed(sender As Object,
                                 e As FormClosedEventArgs) _
                                 Handles MyBase.FormClosed

        If laporan IsNot Nothing Then
            laporan.Close()
            laporan.Dispose()
        End If

    End Sub

End Class