Imports System.Collections.Generic
Imports System.Linq
Imports System.Text.RegularExpressions
Imports KoperasiSimpanPinjam.Models
Imports MySqlConnector

Namespace Services
    Public Class DataService
        Private Shared _instance As DataService
        Public Shared ReadOnly Property Instance As DataService
            Get
                If _instance Is Nothing Then
                    _instance = New DataService()
                End If
                Return _instance
            End Get
        End Property

        Public Property DaftarAnggota As List(Of Anggota)
        Public Property DaftarSimpanan As List(Of TransaksiSimpanan)
        Public Property DaftarPinjaman As List(Of Pinjaman)
        Public Property DaftarAngsuran As List(Of Angsuran)
        Public Property IsDatabaseConnected As Boolean
        Public Property LastDatabaseError As String

        Private Sub New()
            DaftarAnggota = New List(Of Anggota)()
            DaftarSimpanan = New List(Of TransaksiSimpanan)()
            DaftarPinjaman = New List(Of Pinjaman)()
            DaftarAngsuran = New List(Of Angsuran)()

            If Not TryLoadFromDatabase() Then
                SeedInitialData()
            End If
        End Sub

        Public Function TryLoadFromDatabase() As Boolean
            Try
                Using conn = DatabaseConfig.CreateConnection()
                    conn.Open()

                    Dim anggotaList As New List(Of Anggota)()
                    Using cmd As New MySqlCommand("SELECT id, no_anggota, nama, nik, no_telepon, alamat, tanggal_bergabung, status FROM anggota ORDER BY id ASC", conn)
                        Using rdr = cmd.ExecuteReader()
                            While rdr.Read()
                                anggotaList.Add(New Anggota(
                                    rdr.GetInt32("id"),
                                    rdr.GetString("no_anggota"),
                                    rdr.GetString("nama"),
                                    rdr.GetString("nik"),
                                    If(rdr.IsDBNull(rdr.GetOrdinal("no_telepon")), "", rdr.GetString("no_telepon")),
                                    If(rdr.IsDBNull(rdr.GetOrdinal("alamat")), "", rdr.GetString("alamat")),
                                    rdr.GetDateTime("tanggal_bergabung"),
                                    rdr.GetString("status")
                                ))
                            End While
                        End Using
                    End Using

                    Dim simpananList As New List(Of TransaksiSimpanan)()
                    Using cmd As New MySqlCommand("SELECT id, no_transaksi, tanggal, no_anggota, nama_anggota, jenis_simpanan, tipe_transaksi, jumlah, keterangan FROM simpanan ORDER BY id ASC", conn)
                        Using rdr = cmd.ExecuteReader()
                            While rdr.Read()
                                simpananList.Add(New TransaksiSimpanan(
                                    rdr.GetInt32("id"),
                                    rdr.GetString("no_transaksi"),
                                    rdr.GetDateTime("tanggal"),
                                    rdr.GetString("no_anggota"),
                                    rdr.GetString("nama_anggota"),
                                    rdr.GetString("jenis_simpanan"),
                                    rdr.GetString("tipe_transaksi"),
                                    rdr.GetDecimal("jumlah"),
                                    If(rdr.IsDBNull(rdr.GetOrdinal("keterangan")), "", rdr.GetString("keterangan"))
                                ))
                            End While
                        End Using
                    End Using

                    Dim pinjamanList As New List(Of Pinjaman)()
                    Using cmd As New MySqlCommand("SELECT id, no_pinjaman, tanggal_pengajuan, no_anggota, nama_anggota, jumlah_pinjaman, tenor_bulan, bunga_persen, bunga_nominal, total_pinjaman, angsuran_per_bulan, sisa_pokok, status FROM pinjaman ORDER BY id ASC", conn)
                        Using rdr = cmd.ExecuteReader()
                            While rdr.Read()
                                Dim p As New Pinjaman() With {
                                    .Id = rdr.GetInt32("id"),
                                    .NoPinjaman = rdr.GetString("no_pinjaman"),
                                    .TanggalPengajuan = rdr.GetDateTime("tanggal_pengajuan"),
                                    .NoAnggota = rdr.GetString("no_anggota"),
                                    .NamaAnggota = rdr.GetString("nama_anggota"),
                                    .JumlahPinjaman = rdr.GetDecimal("jumlah_pinjaman"),
                                    .TenorBulan = rdr.GetInt32("tenor_bulan"),
                                    .BungaPersen = rdr.GetDecimal("bunga_persen"),
                                    .BungaNominal = rdr.GetDecimal("bunga_nominal"),
                                    .TotalPinjaman = rdr.GetDecimal("total_pinjaman"),
                                    .AngsuranPerBulan = rdr.GetDecimal("angsuran_per_bulan"),
                                    .SisaPokok = rdr.GetDecimal("sisa_pokok"),
                                    .Status = rdr.GetString("status")
                                }
                                pinjamanList.Add(p)
                            End While
                        End Using
                    End Using

                    Dim angsuranList As New List(Of Angsuran)()
                    Using cmd As New MySqlCommand("SELECT id, no_kuitansi, no_pinjaman, tanggal_bayar, no_anggota, nama_anggota, angsuran_ke, jumlah_bayar, denda, total_bayar, sisa_pinjaman, metode_bayar FROM angsuran ORDER BY id ASC", conn)
                        Using rdr = cmd.ExecuteReader()
                            While rdr.Read()
                                Dim a As New Angsuran() With {
                                    .Id = rdr.GetInt32("id"),
                                    .NoKuitansi = rdr.GetString("no_kuitansi"),
                                    .NoPinjaman = rdr.GetString("no_pinjaman"),
                                    .TanggalBayar = rdr.GetDateTime("tanggal_bayar"),
                                    .NoAnggota = rdr.GetString("no_anggota"),
                                    .NamaAnggota = rdr.GetString("nama_anggota"),
                                    .AngsuranKe = rdr.GetInt32("angsuran_ke"),
                                    .JumlahBayar = rdr.GetDecimal("jumlah_bayar"),
                                    .Denda = rdr.GetDecimal("denda"),
                                    .TotalBayar = rdr.GetDecimal("total_bayar"),
                                    .SisaPinjaman = rdr.GetDecimal("sisa_pinjaman"),
                                    .MetodeBayar = rdr.GetString("metode_bayar")
                                }
                                angsuranList.Add(a)
                            End While
                        End Using
                    End Using

                    DaftarAnggota = anggotaList
                    DaftarSimpanan = simpananList
                    DaftarPinjaman = pinjamanList
                    DaftarAngsuran = angsuranList
                    IsDatabaseConnected = True
                    LastDatabaseError = String.Empty
                    Return True
                End Using
            Catch ex As Exception
                IsDatabaseConnected = False
                LastDatabaseError = ex.Message
                Return False
            End Try
        End Function

        Public Function ValidateLogin(username As String, password As String, ByRef dbRole As String) As Boolean
            dbRole = String.Empty
            Dim hash = DatabaseConfig.ComputeSha256(password)

            If IsDatabaseConnected Then
                Try
                    Using conn = DatabaseConfig.CreateConnection()
                        conn.Open()
                        Const sql = "SELECT role FROM users WHERE LOWER(username) = LOWER(@u) AND password_hash = @p AND is_active = 1 LIMIT 1"
                        Using cmd As New MySqlCommand(sql, conn)
                            cmd.Parameters.AddWithValue("@u", username.Trim())
                            cmd.Parameters.AddWithValue("@p", hash)
                            Dim result = cmd.ExecuteScalar()
                            If result IsNot Nothing AndAlso result IsNot DBNull.Value Then
                                dbRole = result.ToString()
                                Return True
                            End If
                            Return False
                        End Using
                    End Using
                Catch ex As Exception
                    IsDatabaseConnected = False
                    LastDatabaseError = ex.Message
                End Try
            End If

            ' Fallback jika database sedang offline
            Dim uLower = username.Trim().ToLower()
            If uLower = "admin1" AndAlso password = "admin123" Then
                dbRole = "Administrator"
                Return True
            ElseIf uLower = "izzi" AndAlso password = "teller123" Then
                dbRole = "Teller"
                Return True
            ElseIf uLower = "rafif" AndAlso password = "manager123" Then
                dbRole = "Manajer"
                Return True
            End If
            Return False
        End Function

        Public Sub AddAnggota(ag As Anggota, simpananPokokAwal As TransaksiSimpanan)
            If IsDatabaseConnected Then
                Using conn = DatabaseConfig.CreateConnection()
                    conn.Open()
                    Using tx = conn.BeginTransaction()
                        Const sqlAng = "INSERT INTO anggota (no_anggota, nama, nik, no_telepon, alamat, tanggal_bergabung, status) " &
                                       "VALUES (@no, @nama, @nik, @telp, @alamat, @tgl, @status)"
                        Using cmd As New MySqlCommand(sqlAng, conn, tx)
                            cmd.Parameters.AddWithValue("@no", ag.NoAnggota)
                            cmd.Parameters.AddWithValue("@nama", ag.Nama)
                            cmd.Parameters.AddWithValue("@nik", ag.NIK)
                            cmd.Parameters.AddWithValue("@telp", ag.NoTelepon)
                            cmd.Parameters.AddWithValue("@alamat", ag.Alamat)
                            cmd.Parameters.AddWithValue("@tgl", ag.TanggalBergabung.Date)
                            cmd.Parameters.AddWithValue("@status", ag.Status)
                            cmd.ExecuteNonQuery()
                            ag.Id = CInt(cmd.LastInsertedId)
                        End Using

                        If simpananPokokAwal IsNot Nothing Then
                            InsertSimpananInternal(conn, tx, simpananPokokAwal)
                        End If

                        tx.Commit()
                    End Using
                End Using
            End If

            DaftarAnggota.Add(ag)
            If simpananPokokAwal IsNot Nothing Then
                DaftarSimpanan.Add(simpananPokokAwal)
            End If
        End Sub

        Public Sub UpdateAnggota(ag As Anggota)
            If IsDatabaseConnected Then
                Using conn = DatabaseConfig.CreateConnection()
                    conn.Open()
                    Using tx = conn.BeginTransaction()
                        Const sql = "UPDATE anggota SET nama = @nama, nik = @nik, no_telepon = @telp, alamat = @alamat, tanggal_bergabung = @tgl, status = @status WHERE no_anggota = @no"
                        Using cmd As New MySqlCommand(sql, conn, tx)
                            cmd.Parameters.AddWithValue("@nama", ag.Nama)
                            cmd.Parameters.AddWithValue("@nik", ag.NIK)
                            cmd.Parameters.AddWithValue("@telp", ag.NoTelepon)
                            cmd.Parameters.AddWithValue("@alamat", ag.Alamat)
                            cmd.Parameters.AddWithValue("@tgl", ag.TanggalBergabung.Date)
                            cmd.Parameters.AddWithValue("@status", ag.Status)
                            cmd.Parameters.AddWithValue("@no", ag.NoAnggota)
                            cmd.ExecuteNonQuery()
                        End Using

                        For Each tbl In {"simpanan", "pinjaman", "angsuran"}
                            Using cmdSync As New MySqlCommand($"UPDATE {tbl} SET nama_anggota = @nama WHERE no_anggota = @no", conn, tx)
                                cmdSync.Parameters.AddWithValue("@nama", ag.Nama)
                                cmdSync.Parameters.AddWithValue("@no", ag.NoAnggota)
                                cmdSync.ExecuteNonQuery()
                            End Using
                        Next

                        tx.Commit()
                    End Using
                End Using
            End If

            For Each s In DaftarSimpanan.Where(Function(x) x.NoAnggota = ag.NoAnggota)
                s.NamaAnggota = ag.Nama
            Next
            For Each p In DaftarPinjaman.Where(Function(x) x.NoAnggota = ag.NoAnggota)
                p.NamaAnggota = ag.Nama
            Next
            For Each a In DaftarAngsuran.Where(Function(x) x.NoAnggota = ag.NoAnggota)
                a.NamaAnggota = ag.Nama
            Next
        End Sub

        Public Sub DeleteAnggota(noAnggota As String)
            If IsDatabaseConnected Then
                Using conn = DatabaseConfig.CreateConnection()
                    conn.Open()
                    Using cmd As New MySqlCommand("DELETE FROM anggota WHERE no_anggota = @no", conn)
                        cmd.Parameters.AddWithValue("@no", noAnggota)
                        cmd.ExecuteNonQuery()
                    End Using
                End Using
            End If

            DaftarAngsuran.RemoveAll(Function(x) x.NoAnggota = noAnggota)
            DaftarPinjaman.RemoveAll(Function(x) x.NoAnggota = noAnggota)
            DaftarSimpanan.RemoveAll(Function(x) x.NoAnggota = noAnggota)
            DaftarAnggota.RemoveAll(Function(x) x.NoAnggota = noAnggota)
        End Sub

        Public Sub AddSimpanan(trx As TransaksiSimpanan)
            If IsDatabaseConnected Then
                Using conn = DatabaseConfig.CreateConnection()
                    conn.Open()
                    InsertSimpananInternal(conn, Nothing, trx)
                End Using
            End If

            DaftarSimpanan.Add(trx)
        End Sub

        Private Sub InsertSimpananInternal(conn As MySqlConnection, tx As MySqlTransaction, trx As TransaksiSimpanan)
            Const sql = "INSERT INTO simpanan (no_transaksi, tanggal, no_anggota, nama_anggota, jenis_simpanan, tipe_transaksi, jumlah, keterangan) " &
                        "VALUES (@noTrx, @tgl, @noAng, @nama, @jenis, @tipe, @jml, @ket)"
            Using cmd As New MySqlCommand(sql, conn, tx)
                cmd.Parameters.AddWithValue("@noTrx", trx.NoTransaksi)
                cmd.Parameters.AddWithValue("@tgl", trx.Tanggal)
                cmd.Parameters.AddWithValue("@noAng", trx.NoAnggota)
                cmd.Parameters.AddWithValue("@nama", trx.NamaAnggota)
                cmd.Parameters.AddWithValue("@jenis", trx.JenisSimpanan)
                cmd.Parameters.AddWithValue("@tipe", trx.TipeTransaksi)
                cmd.Parameters.AddWithValue("@jml", trx.Jumlah)
                cmd.Parameters.AddWithValue("@ket", trx.Keterangan)
                cmd.ExecuteNonQuery()
                trx.Id = CInt(cmd.LastInsertedId)
            End Using
        End Sub

        Public Sub AddPinjaman(pinj As Pinjaman)
            If IsDatabaseConnected Then
                Using conn = DatabaseConfig.CreateConnection()
                    conn.Open()
                    Const sql = "INSERT INTO pinjaman (no_pinjaman, tanggal_pengajuan, no_anggota, nama_anggota, jumlah_pinjaman, tenor_bulan, bunga_persen, bunga_nominal, total_pinjaman, angsuran_per_bulan, sisa_pokok, status) " &
                                "VALUES (@noPinj, @tgl, @noAng, @nama, @jml, @tenor, @bungaP, @bungaNom, @total, @angsuran, @sisa, @status)"
                    Using cmd As New MySqlCommand(sql, conn)
                        cmd.Parameters.AddWithValue("@noPinj", pinj.NoPinjaman)
                        cmd.Parameters.AddWithValue("@tgl", pinj.TanggalPengajuan.Date)
                        cmd.Parameters.AddWithValue("@noAng", pinj.NoAnggota)
                        cmd.Parameters.AddWithValue("@nama", pinj.NamaAnggota)
                        cmd.Parameters.AddWithValue("@jml", pinj.JumlahPinjaman)
                        cmd.Parameters.AddWithValue("@tenor", pinj.TenorBulan)
                        cmd.Parameters.AddWithValue("@bungaP", pinj.BungaPersen)
                        cmd.Parameters.AddWithValue("@bungaNom", pinj.BungaNominal)
                        cmd.Parameters.AddWithValue("@total", pinj.TotalPinjaman)
                        cmd.Parameters.AddWithValue("@angsuran", pinj.AngsuranPerBulan)
                        cmd.Parameters.AddWithValue("@sisa", pinj.SisaPokok)
                        cmd.Parameters.AddWithValue("@status", pinj.Status)
                        cmd.ExecuteNonQuery()
                        pinj.Id = CInt(cmd.LastInsertedId)
                    End Using
                End Using
            End If

            DaftarPinjaman.Add(pinj)
        End Sub

        Public Sub UpdatePinjamanStatus(pinj As Pinjaman)
            If IsDatabaseConnected Then
                Using conn = DatabaseConfig.CreateConnection()
                    conn.Open()
                    Const sql = "UPDATE pinjaman SET status = @status, sisa_pokok = @sisa WHERE no_pinjaman = @noPinj"
                    Using cmd As New MySqlCommand(sql, conn)
                        cmd.Parameters.AddWithValue("@status", pinj.Status)
                        cmd.Parameters.AddWithValue("@sisa", pinj.SisaPokok)
                        cmd.Parameters.AddWithValue("@noPinj", pinj.NoPinjaman)
                        cmd.ExecuteNonQuery()
                    End Using
                End Using
            End If
        End Sub

        Public Sub AddAngsuran(ang As Angsuran, pinj As Pinjaman)
            If IsDatabaseConnected Then
                Using conn = DatabaseConfig.CreateConnection()
                    conn.Open()
                    Using tx = conn.BeginTransaction()
                        Const sqlAng = "INSERT INTO angsuran (no_kuitansi, no_pinjaman, tanggal_bayar, no_anggota, nama_anggota, angsuran_ke, jumlah_bayar, denda, total_bayar, sisa_pinjaman, metode_bayar) " &
                                       "VALUES (@kwt, @noPinj, @tgl, @noAng, @nama, @ke, @bayar, @denda, @total, @sisa, @metode)"
                        Using cmd As New MySqlCommand(sqlAng, conn, tx)
                            cmd.Parameters.AddWithValue("@kwt", ang.NoKuitansi)
                            cmd.Parameters.AddWithValue("@noPinj", ang.NoPinjaman)
                            cmd.Parameters.AddWithValue("@tgl", ang.TanggalBayar)
                            cmd.Parameters.AddWithValue("@noAng", ang.NoAnggota)
                            cmd.Parameters.AddWithValue("@nama", ang.NamaAnggota)
                            cmd.Parameters.AddWithValue("@ke", ang.AngsuranKe)
                            cmd.Parameters.AddWithValue("@bayar", ang.JumlahBayar)
                            cmd.Parameters.AddWithValue("@denda", ang.Denda)
                            cmd.Parameters.AddWithValue("@total", ang.TotalBayar)
                            cmd.Parameters.AddWithValue("@sisa", ang.SisaPinjaman)
                            cmd.Parameters.AddWithValue("@metode", ang.MetodeBayar)
                            cmd.ExecuteNonQuery()
                            ang.Id = CInt(cmd.LastInsertedId)
                        End Using

                        Const sqlPinj = "UPDATE pinjaman SET sisa_pokok = @sisa, status = @status WHERE no_pinjaman = @noPinj"
                        Using cmdPinj As New MySqlCommand(sqlPinj, conn, tx)
                            cmdPinj.Parameters.AddWithValue("@sisa", pinj.SisaPokok)
                            cmdPinj.Parameters.AddWithValue("@status", pinj.Status)
                            cmdPinj.Parameters.AddWithValue("@noPinj", pinj.NoPinjaman)
                            cmdPinj.ExecuteNonQuery()
                        End Using

                        tx.Commit()
                    End Using
                End Using
            End If

            DaftarAngsuran.Add(ang)
        End Sub

        Private Sub SeedInitialData()
            ' 1. Seed Anggota
            DaftarAnggota.Add(New Anggota(1, "ANG-001", "Ahmad Fauzi", "3201011203850001", "081234567890", "Jl. Merdeka No. 45, Jakarta", New DateTime(2023, 1, 15), "Aktif"))
            DaftarAnggota.Add(New Anggota(2, "ANG-002", "Siti Rahmawati", "3201015607900002", "081398765432", "Jl. Pahlawan No. 12, Bandung", New DateTime(2023, 2, 20), "Aktif"))
            DaftarAnggota.Add(New Anggota(3, "ANG-003", "Budi Santoso", "3201021408820003", "082155566778", "Jl. Diponegoro No. 88, Semarang", New DateTime(2023, 4, 10), "Aktif"))
            DaftarAnggota.Add(New Anggota(4, "ANG-004", "Dewi Lestari", "3201036811920004", "085277889900", "Jl. Sudirman No. 23, Surabaya", New DateTime(2023, 6, 5), "Aktif"))
            DaftarAnggota.Add(New Anggota(5, "ANG-005", "Eko Prasetyo", "3201042502880005", "087811223344", "Jl. Gajah Mada No. 101, Yogyakarta", New DateTime(2023, 9, 18), "Aktif"))
            DaftarAnggota.Add(New Anggota(6, "ANG-006", "Ratna Sari", "3201054309910006", "089633445566", "Jl. Kenari No. 7, Solo", New DateTime(2024, 1, 12), "Aktif"))

            ' 2. Seed Simpanan (Pokok Rp 500rb, Wajib Rp 100rb/bln, Sukarela variatif)
            Dim idTrx As Integer = 1
            For Each ag In DaftarAnggota
                DaftarSimpanan.Add(New TransaksiSimpanan(idTrx, $"TRX-S{idTrx:D4}", ag.TanggalBergabung, ag.NoAnggota, ag.Nama, "Pokok", "Setor", 500000D, "Setoran Awal Simpanan Pokok"))
                idTrx += 1
                DaftarSimpanan.Add(New TransaksiSimpanan(idTrx, $"TRX-S{idTrx:D4}", ag.TanggalBergabung.AddMonths(1), ag.NoAnggota, ag.Nama, "Wajib", "Setor", 1200000D, "Akumulasi Simpanan Wajib"))
                idTrx += 1
            Next

            DaftarSimpanan.Add(New TransaksiSimpanan(idTrx, $"TRX-S{idTrx:D4}", New DateTime(2024, 3, 1), "ANG-001", "Ahmad Fauzi", "Sukarela", "Setor", 5000000D, "Setor Sukarela Proyek Usaha"))
            idTrx += 1
            DaftarSimpanan.Add(New TransaksiSimpanan(idTrx, $"TRX-S{idTrx:D4}", New DateTime(2024, 3, 15), "ANG-003", "Budi Santoso", "Sukarela", "Setor", 3500000D, "Tabungan Kurban/Hari Raya"))
            idTrx += 1
            DaftarSimpanan.Add(New TransaksiSimpanan(idTrx, $"TRX-S{idTrx:D4}", New DateTime(2024, 4, 10), "ANG-004", "Dewi Lestari", "Sukarela", "Setor", 2000000D, "Setoran Sukarela Rutin"))

            ' 3. Seed Pinjaman
            Dim p1 As New Pinjaman(1, "PJ-2024-001", New DateTime(2024, 1, 10), "ANG-001", "Ahmad Fauzi", 15000000D, 12, 1.0D, "Berjalan")
            p1.SisaPokok = 7500000D
            DaftarPinjaman.Add(p1)

            Dim p2 As New Pinjaman(2, "PJ-2024-002", New DateTime(2024, 2, 15), "ANG-002", "Siti Rahmawati", 10000000D, 10, 1.0D, "Berjalan")
            p2.SisaPokok = 6600000D
            DaftarPinjaman.Add(p2)

            Dim p3 As New Pinjaman(3, "PJ-2024-003", New DateTime(2024, 3, 20), "ANG-003", "Budi Santoso", 25000000D, 24, 0.9D, "Berjalan")
            p3.SisaPokok = 21500000D
            DaftarPinjaman.Add(p3)

            Dim p4 As New Pinjaman(4, "PJ-2024-004", New DateTime(2024, 4, 1), "ANG-005", "Eko Prasetyo", 8000000D, 6, 1.2D, "Lunas")
            p4.SisaPokok = 0D
            DaftarPinjaman.Add(p4)

            Dim p5 As New Pinjaman(5, "PJ-2024-005", New DateTime(2024, 5, 5), "ANG-006", "Ratna Sari", 12000000D, 12, 1.0D, "Menunggu Persetujuan")
            DaftarPinjaman.Add(p5)

            ' 4. Seed Angsuran
            Dim idAng As Integer = 1
            DaftarAngsuran.Add(New Angsuran(idAng, $"KW-{idAng:D4}", "PJ-2024-001", New DateTime(2024, 2, 10), "ANG-001", "Ahmad Fauzi", 1, p1.AngsuranPerBulan, 0D, p1.TotalPinjaman - p1.AngsuranPerBulan, "Transfer Bank"))
            idAng += 1
            DaftarAngsuran.Add(New Angsuran(idAng, $"KW-{idAng:D4}", "PJ-2024-001", New DateTime(2024, 3, 10), "ANG-001", "Ahmad Fauzi", 2, p1.AngsuranPerBulan, 0D, p1.TotalPinjaman - (p1.AngsuranPerBulan * 2), "Transfer Bank"))
            idAng += 1
            DaftarAngsuran.Add(New Angsuran(idAng, $"KW-{idAng:D4}", "PJ-2024-002", New DateTime(2024, 3, 15), "ANG-002", "Siti Rahmawati", 1, p2.AngsuranPerBulan, 0D, p2.TotalPinjaman - p2.AngsuranPerBulan, "Tunai"))
            idAng += 1
            DaftarAngsuran.Add(New Angsuran(idAng, $"KW-{idAng:D4}", "PJ-2024-002", New DateTime(2024, 4, 15), "ANG-002", "Siti Rahmawati", 2, p2.AngsuranPerBulan, 0D, p2.TotalPinjaman - (p2.AngsuranPerBulan * 2), "Tunai"))
        End Sub

        Private Shared Function GetMaxNumericSuffix(codes As IEnumerable(Of String)) As Integer
            Dim maxNum As Integer = 0
            For Each code In codes
                If String.IsNullOrWhiteSpace(code) Then Continue For
                Dim m = Regex.Match(code, "(\d+)$")
                Dim n As Integer
                If m.Success AndAlso Integer.TryParse(m.Value, n) Then
                    If n > maxNum Then maxNum = n
                End If
            Next
            Return maxNum
        End Function

        ' Generator No Kode Otomatis (aman terhadap penghapusan data)
        Public Function GetNextNoAnggota() As String
            Dim nextNum = GetMaxNumericSuffix(DaftarAnggota.Select(Function(x) x.NoAnggota)) + 1
            Return $"ANG-{nextNum:D3}"
        End Function

        Public Function GetNextNoSimpanan() As String
            Dim nextNum = GetMaxNumericSuffix(DaftarSimpanan.Select(Function(x) x.NoTransaksi)) + 1
            Return $"TRX-S{nextNum:D4}"
        End Function

        Public Function GetNextNoPinjaman() As String
            Dim prefix = $"PJ-{DateTime.Now.Year}-"
            Dim nextNum = GetMaxNumericSuffix(DaftarPinjaman.Where(Function(x) x.NoPinjaman.StartsWith(prefix)).Select(Function(x) x.NoPinjaman)) + 1
            Return $"{prefix}{nextNum:D3}"
        End Function

        Public Function GetNextNoKuitansi() As String
            Dim nextNum = GetMaxNumericSuffix(DaftarAngsuran.Select(Function(x) x.NoKuitansi)) + 1
            Return $"KW-{nextNum:D4}"
        End Function

        ' Operasi Simpanan
        Public Function GetSaldoSimpanan(noAnggota As String, Optional jenis As String = "") As Decimal
            Dim query = DaftarSimpanan.Where(Function(s) s.NoAnggota = noAnggota)
            If Not String.IsNullOrEmpty(jenis) Then
                query = query.Where(Function(s) s.JenisSimpanan.Equals(jenis, StringComparison.OrdinalIgnoreCase))
            End If

            Dim totalSetor = query.Where(Function(s) s.TipeTransaksi = "Setor").Sum(Function(s) s.Jumlah)
            Dim totalTarik = query.Where(Function(s) s.TipeTransaksi = "Tarik").Sum(Function(s) s.Jumlah)
            Return totalSetor - totalTarik
        End Function

        Public Function GetTotalSimpananSemua() As Decimal
            Dim totalSetor = DaftarSimpanan.Where(Function(s) s.TipeTransaksi = "Setor").Sum(Function(s) s.Jumlah)
            Dim totalTarik = DaftarSimpanan.Where(Function(s) s.TipeTransaksi = "Tarik").Sum(Function(s) s.Jumlah)
            Return totalSetor - totalTarik
        End Function

        ' Operasi Pinjaman
        Public Function GetTotalPinjamanAktif() As Decimal
            Return DaftarPinjaman.Where(Function(p) p.Status = "Berjalan").Sum(Function(p) p.SisaPokok)
        End Function

        Public Function GetTotalAkumulasiPinjaman(noAnggota As String) As Decimal
            Return DaftarPinjaman.Where(Function(p) p.NoAnggota = noAnggota AndAlso (p.Status = "Berjalan" OrElse p.Status = "Lunas")).Sum(Function(p) p.JumlahPinjaman)
        End Function

        ' Kalkulator SHU (Sisa Hasil Usaha)
        Public Function HitungSHU(totalSHUKotor As Decimal, persenJasaModal As Decimal, persenJasaAnggota As Decimal) As List(Of SHUResult)
            Dim listResult As New List(Of SHUResult)()

            Dim danaJasaModal = totalSHUKotor * (persenJasaModal / 100D)
            Dim danaJasaAnggota = totalSHUKotor * (persenJasaAnggota / 100D)

            Dim totalSeluruhSimpanan = GetTotalSimpananSemua()
            Dim totalSeluruhPinjaman = DaftarPinjaman.Where(Function(p) p.Status = "Berjalan" OrElse p.Status = "Lunas").Sum(Function(p) p.JumlahPinjaman)

            For Each ag In DaftarAnggota.Where(Function(a) a.Status = "Aktif")
                Dim simpananAnggota = GetSaldoSimpanan(ag.NoAnggota)
                Dim pinjamanAnggota = GetTotalAkumulasiPinjaman(ag.NoAnggota)

                Dim shuModal As Decimal = 0D
                If totalSeluruhSimpanan > 0 Then
                    shuModal = Math.Round((simpananAnggota / totalSeluruhSimpanan) * danaJasaModal, 0)
                End If

                Dim shuAnggota As Decimal = 0D
                If totalSeluruhPinjaman > 0 Then
                    shuAnggota = Math.Round((pinjamanAnggota / totalSeluruhPinjaman) * danaJasaAnggota, 0)
                End If

                listResult.Add(New SHUResult(ag.NoAnggota, ag.Nama, simpananAnggota, pinjamanAnggota, shuModal, shuAnggota))
            Next

            Return listResult
        End Function
    End Class
End Namespace
