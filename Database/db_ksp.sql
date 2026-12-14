-- =============================================================================
-- Database: db_ksp (Koperasi Simpan Pinjam Merah Putih)
-- Engine  : MySQL / MariaDB (InnoDB, utf8mb4)
-- =============================================================================

CREATE DATABASE IF NOT EXISTS `db_ksp` CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE `db_ksp`;

SET FOREIGN_KEY_CHECKS = 0;
DROP TABLE IF EXISTS `angsuran`;
DROP TABLE IF EXISTS `pinjaman`;
DROP TABLE IF EXISTS `transaksi_simpanan`;
DROP TABLE IF EXISTS `anggota`;
DROP TABLE IF EXISTS `pengguna`;
SET FOREIGN_KEY_CHECKS = 1;

CREATE TABLE `pengguna` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `username` VARCHAR(50) NOT NULL,
  `password` VARCHAR(100) NOT NULL,
  `nama_lengkap` VARCHAR(100) NOT NULL,
  `role` VARCHAR(50) NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uq_pengguna_username` (`username`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `anggota` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `no_anggota` VARCHAR(20) NOT NULL,
  `nama` VARCHAR(100) NOT NULL,
  `nik` VARCHAR(20) NOT NULL,
  `no_telepon` VARCHAR(25) NOT NULL DEFAULT '',
  `alamat` VARCHAR(255) NOT NULL DEFAULT '',
  `tanggal_bergabung` DATE NOT NULL,
  `status` VARCHAR(20) NOT NULL DEFAULT 'Aktif',
  PRIMARY KEY (`id`),
  UNIQUE KEY `uq_anggota_no` (`no_anggota`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `transaksi_simpanan` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `no_transaksi` VARCHAR(25) NOT NULL,
  `tanggal` DATETIME NOT NULL,
  `no_anggota` VARCHAR(20) NOT NULL,
  `jenis_simpanan` VARCHAR(20) NOT NULL,
  `tipe_transaksi` VARCHAR(20) NOT NULL,
  `jumlah` DECIMAL(15,2) NOT NULL,
  `keterangan` VARCHAR(255) NOT NULL DEFAULT '',
  PRIMARY KEY (`id`),
  UNIQUE KEY `uq_simpanan_no` (`no_transaksi`),
  KEY `idx_simpanan_anggota` (`no_anggota`),
  KEY `idx_simpanan_tanggal` (`tanggal`),
  CONSTRAINT `fk_simpanan_anggota` FOREIGN KEY (`no_anggota`) REFERENCES `anggota` (`no_anggota`) ON UPDATE CASCADE ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `pinjaman` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `no_pinjaman` VARCHAR(25) NOT NULL,
  `tanggal_pengajuan` DATE NOT NULL,
  `no_anggota` VARCHAR(20) NOT NULL,
  `jumlah_pinjaman` DECIMAL(15,2) NOT NULL,
  `tenor_bulan` INT NOT NULL,
  `bunga_persen` DECIMAL(5,2) NOT NULL,
  `bunga_nominal` DECIMAL(15,2) NOT NULL,
  `total_pinjaman` DECIMAL(15,2) NOT NULL,
  `angsuran_per_bulan` DECIMAL(15,2) NOT NULL,
  `sisa_pokok` DECIMAL(15,2) NOT NULL,
  `status` VARCHAR(30) NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uq_pinjaman_no` (`no_pinjaman`),
  KEY `idx_pinjaman_anggota` (`no_anggota`),
  KEY `idx_pinjaman_tanggal` (`tanggal_pengajuan`),
  CONSTRAINT `fk_pinjaman_anggota` FOREIGN KEY (`no_anggota`) REFERENCES `anggota` (`no_anggota`) ON UPDATE CASCADE ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `angsuran` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `no_kuitansi` VARCHAR(25) NOT NULL,
  `no_pinjaman` VARCHAR(25) NOT NULL,
  `tanggal_bayar` DATETIME NOT NULL,
  `no_anggota` VARCHAR(20) NOT NULL,
  `angsuran_ke` INT NOT NULL,
  `jumlah_bayar` DECIMAL(15,2) NOT NULL,
  `denda` DECIMAL(15,2) NOT NULL DEFAULT 0.00,
  `total_bayar` DECIMAL(15,2) NOT NULL,
  `sisa_pinjaman` DECIMAL(15,2) NOT NULL,
  `metode_bayar` VARCHAR(50) NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uq_angsuran_kuitansi` (`no_kuitansi`),
  KEY `idx_angsuran_pinjaman` (`no_pinjaman`),
  KEY `idx_angsuran_anggota` (`no_anggota`),
  KEY `idx_angsuran_tanggal` (`tanggal_bayar`),
  CONSTRAINT `fk_angsuran_pinjaman` FOREIGN KEY (`no_pinjaman`) REFERENCES `pinjaman` (`no_pinjaman`) ON UPDATE CASCADE ON DELETE CASCADE,
  CONSTRAINT `fk_angsuran_anggota` FOREIGN KEY (`no_anggota`) REFERENCES `anggota` (`no_anggota`) ON UPDATE CASCADE ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

INSERT INTO `pengguna` (`id`, `username`, `password`, `nama_lengkap`, `role`) VALUES
(1, 'admin', 'admin123', 'Administrator Koperasi', 'Administrator & Pengurus'),
(2, 'teller', 'teller123', 'Teller Kasir KSP', 'Teller / Kasir Simpan Pinjam'),
(3, 'manajer', 'manajer123', 'Manajer Kredit KSP', 'Manajer Kredit & Verifikasi');

INSERT INTO `anggota` (`id`, `no_anggota`, `nama`, `nik`, `no_telepon`, `alamat`, `tanggal_bergabung`, `status`) VALUES
(1, 'ANG-001', 'Ahmad Fauzi', '3201011203850001', '081234567890', 'Jl. Merdeka No. 45, Jakarta', '2023-01-15', 'Aktif'),
(2, 'ANG-002', 'Siti Rahmawati', '3201015607900002', '081398765432', 'Jl. Pahlawan No. 12, Bandung', '2023-02-20', 'Aktif'),
(3, 'ANG-003', 'Budi Santoso', '3201021408820003', '082155566778', 'Jl. Diponegoro No. 88, Semarang', '2023-04-10', 'Aktif'),
(4, 'ANG-004', 'Dewi Lestari', '3201036811920004', '085277889900', 'Jl. Sudirman No. 23, Surabaya', '2023-06-05', 'Aktif'),
(5, 'ANG-005', 'Eko Prasetyo', '3201042502880005', '087811223344', 'Jl. Gajah Mada No. 101, Yogyakarta', '2023-09-18', 'Aktif'),
(6, 'ANG-006', 'Ratna Sari', '3201054309910006', '089633445566', 'Jl. Kenari No. 7, Solo', '2024-01-12', 'Aktif'),
(7, 'ANG-007', 'Hendra Wijaya', '3273011504860007', '081223344556', 'Jl. Asia Afrika No. 19, Bandung', '2024-02-03', 'Aktif'),
(8, 'ANG-008', 'Nurul Hidayah', '3374026208930008', '081345678901', 'Jl. Pemuda No. 64, Semarang', '2024-03-11', 'Aktif'),
(9, 'ANG-009', 'Rizky Pratama', '3171030905890009', '085678901234', 'Jl. Tebet Raya No. 31, Jakarta', '2024-04-22', 'Aktif'),
(10, 'ANG-010', 'Maya Kusuma', '3578045112940010', '082233445566', 'Jl. Basuki Rahmat No. 14, Surabaya', '2024-05-09', 'Aktif'),
(11, 'ANG-011', 'Andi Kurniawan', '3471051807840011', '087712345678', 'Jl. Malioboro No. 52, Yogyakarta', '2024-06-14', 'Aktif'),
(12, 'ANG-012', 'Putri Wulandari', '3275066603950012', '081987654321', 'Jl. Ahmad Yani No. 78, Bekasi', '2024-07-02', 'Aktif'),
(13, 'ANG-013', 'Dian Permata', '3671074410900013', '081567891234', 'Jl. Veteran No. 9, Tangerang', '2024-08-19', 'Aktif'),
(14, 'ANG-014', 'Fajar Nugroho', '3372082101870014', '085321098765', 'Jl. Slamet Riyadi No. 110, Solo', '2024-09-05', 'Aktif'),
(15, 'ANG-015', 'Indah Puspita', '3573095506920015', '082345678912', 'Jl. Ijen No. 28, Malang', '2024-10-12', 'Nonaktif'),
(16, 'ANG-016', 'Agus Setiawan', '3276100309830016', '081765432109', 'Jl. Margonda Raya No. 40, Depok', '2024-11-25', 'Aktif'),
(17, 'ANG-017', 'Lestari Handayani', '3271117004960017', '089512345670', 'Jl. Pajajaran No. 16, Bogor', '2025-01-08', 'Aktif'),
(18, 'ANG-018', 'Bayu Saputra', '3174121211880018', '081289012345', 'Jl. Kemang Selatan No. 5, Jakarta', '2025-02-14', 'Aktif'),
(19, 'ANG-019', 'Kartika Dewi', '3273134802910019', '085790123456', 'Jl. Dago No. 73, Bandung', '2025-03-20', 'Aktif'),
(20, 'ANG-020', 'Yusuf Maulana', '3374142705850020', '082198765430', 'Jl. Pandanaran No. 33, Semarang', '2025-04-17', 'Aktif'),
(21, 'ANG-021', 'Sari Ningsih', '3578156408930021', '081334455667', 'Jl. Darmo No. 61, Surabaya', '2025-05-28', 'Nonaktif'),
(22, 'ANG-022', 'Taufik Hidayat', '3471161912860022', '087845671234', 'Jl. Kaliurang No. 22, Yogyakarta', '2025-07-04', 'Aktif'),
(23, 'ANG-023', 'Nadia Safitri', '3275175201970023', '085211223344', 'Jl. Kalimalang No. 18, Bekasi', '2025-08-16', 'Aktif'),
(24, 'ANG-024', 'Dimas Anggara', '3173180706900024', '081900112233', 'Jl. Panjang No. 47, Jakarta', '2025-10-09', 'Aktif'),
(25, 'ANG-025', 'Fitriani Rahma', '3573196809940025', '089677889911', 'Jl. Soekarno Hatta No. 82, Malang', '2026-01-19', 'Aktif');

INSERT INTO `transaksi_simpanan` (`id`, `no_transaksi`, `tanggal`, `no_anggota`, `jenis_simpanan`, `tipe_transaksi`, `jumlah`, `keterangan`) VALUES
(1, 'TRX-S0001', '2023-01-15 00:00:00', 'ANG-001', 'Pokok', 'Setor', 500000, 'Setoran Awal Simpanan Pokok'),
(2, 'TRX-S0002', '2023-02-15 00:00:00', 'ANG-001', 'Wajib', 'Setor', 1200000, 'Akumulasi Simpanan Wajib'),
(3, 'TRX-S0003', '2023-02-20 00:00:00', 'ANG-002', 'Pokok', 'Setor', 500000, 'Setoran Awal Simpanan Pokok'),
(4, 'TRX-S0004', '2023-03-20 00:00:00', 'ANG-002', 'Wajib', 'Setor', 1200000, 'Akumulasi Simpanan Wajib'),
(5, 'TRX-S0005', '2023-04-10 00:00:00', 'ANG-003', 'Pokok', 'Setor', 500000, 'Setoran Awal Simpanan Pokok'),
(6, 'TRX-S0006', '2023-05-10 00:00:00', 'ANG-003', 'Wajib', 'Setor', 1200000, 'Akumulasi Simpanan Wajib'),
(7, 'TRX-S0007', '2023-06-05 00:00:00', 'ANG-004', 'Pokok', 'Setor', 500000, 'Setoran Awal Simpanan Pokok'),
(8, 'TRX-S0008', '2023-07-05 00:00:00', 'ANG-004', 'Wajib', 'Setor', 1200000, 'Akumulasi Simpanan Wajib'),
(9, 'TRX-S0009', '2023-09-18 00:00:00', 'ANG-005', 'Pokok', 'Setor', 500000, 'Setoran Awal Simpanan Pokok'),
(10, 'TRX-S0010', '2023-10-18 00:00:00', 'ANG-005', 'Wajib', 'Setor', 1200000, 'Akumulasi Simpanan Wajib'),
(11, 'TRX-S0011', '2024-01-12 00:00:00', 'ANG-006', 'Pokok', 'Setor', 500000, 'Setoran Awal Simpanan Pokok'),
(12, 'TRX-S0012', '2024-02-12 00:00:00', 'ANG-006', 'Wajib', 'Setor', 1200000, 'Akumulasi Simpanan Wajib'),
(13, 'TRX-S0013', '2024-03-01 09:15:00', 'ANG-001', 'Sukarela', 'Setor', 5000000, 'Setor Sukarela Proyek Usaha'),
(14, 'TRX-S0014', '2024-03-15 10:30:00', 'ANG-003', 'Sukarela', 'Setor', 3500000, 'Tabungan Kurban/Hari Raya'),
(15, 'TRX-S0015', '2024-04-10 14:00:00', 'ANG-004', 'Sukarela', 'Setor', 2000000, 'Setoran Sukarela Rutin'),
(16, 'TRX-S0016', '2024-02-03 09:00:00', 'ANG-007', 'Pokok', 'Setor', 500000, 'Setoran Awal Simpanan Pokok'),
(17, 'TRX-S0017', '2024-03-03 10:00:00', 'ANG-007', 'Wajib', 'Setor', 1000000, 'Akumulasi Simpanan Wajib'),
(18, 'TRX-S0018', '2024-04-03 11:00:00', 'ANG-007', 'Sukarela', 'Setor', 2500000, 'Setoran Simpanan Sukarela'),
(19, 'TRX-S0019', '2024-05-03 14:00:00', 'ANG-007', 'Sukarela', 'Tarik', 500000, 'Penarikan Dana Sukarela'),
(20, 'TRX-S0020', '2024-03-11 09:00:00', 'ANG-008', 'Pokok', 'Setor', 500000, 'Setoran Awal Simpanan Pokok'),
(21, 'TRX-S0021', '2024-04-11 10:00:00', 'ANG-008', 'Wajib', 'Setor', 900000, 'Akumulasi Simpanan Wajib'),
(22, 'TRX-S0022', '2024-05-11 11:00:00', 'ANG-008', 'Sukarela', 'Setor', 1500000, 'Setoran Simpanan Sukarela'),
(23, 'TRX-S0023', '2024-04-22 09:00:00', 'ANG-009', 'Pokok', 'Setor', 500000, 'Setoran Awal Simpanan Pokok'),
(24, 'TRX-S0024', '2024-05-22 10:00:00', 'ANG-009', 'Wajib', 'Setor', 1200000, 'Akumulasi Simpanan Wajib'),
(25, 'TRX-S0025', '2024-06-22 11:00:00', 'ANG-009', 'Sukarela', 'Setor', 4000000, 'Setoran Simpanan Sukarela'),
(26, 'TRX-S0026', '2024-07-22 14:00:00', 'ANG-009', 'Sukarela', 'Tarik', 1000000, 'Penarikan Dana Sukarela'),
(27, 'TRX-S0027', '2024-05-09 09:00:00', 'ANG-010', 'Pokok', 'Setor', 500000, 'Setoran Awal Simpanan Pokok'),
(28, 'TRX-S0028', '2024-06-09 10:00:00', 'ANG-010', 'Wajib', 'Setor', 800000, 'Akumulasi Simpanan Wajib'),
(29, 'TRX-S0029', '2024-06-14 09:00:00', 'ANG-011', 'Pokok', 'Setor', 500000, 'Setoran Awal Simpanan Pokok'),
(30, 'TRX-S0030', '2024-07-14 10:00:00', 'ANG-011', 'Wajib', 'Setor', 1100000, 'Akumulasi Simpanan Wajib'),
(31, 'TRX-S0031', '2024-08-14 11:00:00', 'ANG-011', 'Sukarela', 'Setor', 3000000, 'Setoran Simpanan Sukarela'),
(32, 'TRX-S0032', '2024-07-02 09:00:00', 'ANG-012', 'Pokok', 'Setor', 500000, 'Setoran Awal Simpanan Pokok'),
(33, 'TRX-S0033', '2024-08-02 10:00:00', 'ANG-012', 'Wajib', 'Setor', 700000, 'Akumulasi Simpanan Wajib'),
(34, 'TRX-S0034', '2024-09-02 11:00:00', 'ANG-012', 'Sukarela', 'Setor', 1800000, 'Setoran Simpanan Sukarela'),
(35, 'TRX-S0035', '2024-10-02 14:00:00', 'ANG-012', 'Sukarela', 'Tarik', 300000, 'Penarikan Dana Sukarela'),
(36, 'TRX-S0036', '2024-08-19 09:00:00', 'ANG-013', 'Pokok', 'Setor', 500000, 'Setoran Awal Simpanan Pokok'),
(37, 'TRX-S0037', '2024-09-19 10:00:00', 'ANG-013', 'Wajib', 'Setor', 1000000, 'Akumulasi Simpanan Wajib'),
(38, 'TRX-S0038', '2024-09-05 09:00:00', 'ANG-014', 'Pokok', 'Setor', 500000, 'Setoran Awal Simpanan Pokok'),
(39, 'TRX-S0039', '2024-10-05 10:00:00', 'ANG-014', 'Wajib', 'Setor', 900000, 'Akumulasi Simpanan Wajib'),
(40, 'TRX-S0040', '2024-11-05 11:00:00', 'ANG-014', 'Sukarela', 'Setor', 2200000, 'Setoran Simpanan Sukarela'),
(41, 'TRX-S0041', '2024-10-12 09:00:00', 'ANG-015', 'Pokok', 'Setor', 500000, 'Setoran Awal Simpanan Pokok'),
(42, 'TRX-S0042', '2024-11-12 10:00:00', 'ANG-015', 'Wajib', 'Setor', 400000, 'Akumulasi Simpanan Wajib'),
(43, 'TRX-S0043', '2024-11-25 09:00:00', 'ANG-016', 'Pokok', 'Setor', 500000, 'Setoran Awal Simpanan Pokok'),
(44, 'TRX-S0044', '2024-12-25 10:00:00', 'ANG-016', 'Wajib', 'Setor', 800000, 'Akumulasi Simpanan Wajib'),
(45, 'TRX-S0045', '2025-01-25 11:00:00', 'ANG-016', 'Sukarela', 'Setor', 1200000, 'Setoran Simpanan Sukarela'),
(46, 'TRX-S0046', '2025-01-08 09:00:00', 'ANG-017', 'Pokok', 'Setor', 500000, 'Setoran Awal Simpanan Pokok'),
(47, 'TRX-S0047', '2025-02-08 10:00:00', 'ANG-017', 'Wajib', 'Setor', 600000, 'Akumulasi Simpanan Wajib'),
(48, 'TRX-S0048', '2025-02-14 09:00:00', 'ANG-018', 'Pokok', 'Setor', 500000, 'Setoran Awal Simpanan Pokok'),
(49, 'TRX-S0049', '2025-03-14 10:00:00', 'ANG-018', 'Wajib', 'Setor', 700000, 'Akumulasi Simpanan Wajib'),
(50, 'TRX-S0050', '2025-04-14 11:00:00', 'ANG-018', 'Sukarela', 'Setor', 2750000, 'Setoran Simpanan Sukarela'),
(51, 'TRX-S0051', '2025-05-14 14:00:00', 'ANG-018', 'Sukarela', 'Tarik', 750000, 'Penarikan Dana Sukarela'),
(52, 'TRX-S0052', '2025-03-20 09:00:00', 'ANG-019', 'Pokok', 'Setor', 500000, 'Setoran Awal Simpanan Pokok'),
(53, 'TRX-S0053', '2025-04-20 10:00:00', 'ANG-019', 'Wajib', 'Setor', 600000, 'Akumulasi Simpanan Wajib'),
(54, 'TRX-S0054', '2025-04-17 09:00:00', 'ANG-020', 'Pokok', 'Setor', 500000, 'Setoran Awal Simpanan Pokok'),
(55, 'TRX-S0055', '2025-05-17 10:00:00', 'ANG-020', 'Wajib', 'Setor', 500000, 'Akumulasi Simpanan Wajib'),
(56, 'TRX-S0056', '2025-06-17 11:00:00', 'ANG-020', 'Sukarela', 'Setor', 1600000, 'Setoran Simpanan Sukarela'),
(57, 'TRX-S0057', '2025-05-28 09:00:00', 'ANG-021', 'Pokok', 'Setor', 500000, 'Setoran Awal Simpanan Pokok'),
(58, 'TRX-S0058', '2025-06-28 10:00:00', 'ANG-021', 'Wajib', 'Setor', 300000, 'Akumulasi Simpanan Wajib'),
(59, 'TRX-S0059', '2025-07-04 09:00:00', 'ANG-022', 'Pokok', 'Setor', 500000, 'Setoran Awal Simpanan Pokok'),
(60, 'TRX-S0060', '2025-08-04 10:00:00', 'ANG-022', 'Wajib', 'Setor', 600000, 'Akumulasi Simpanan Wajib'),
(61, 'TRX-S0061', '2025-09-04 11:00:00', 'ANG-022', 'Sukarela', 'Setor', 2100000, 'Setoran Simpanan Sukarela'),
(62, 'TRX-S0062', '2025-08-16 09:00:00', 'ANG-023', 'Pokok', 'Setor', 500000, 'Setoran Awal Simpanan Pokok'),
(63, 'TRX-S0063', '2025-09-16 10:00:00', 'ANG-023', 'Wajib', 'Setor', 500000, 'Akumulasi Simpanan Wajib'),
(64, 'TRX-S0064', '2025-10-09 09:00:00', 'ANG-024', 'Pokok', 'Setor', 500000, 'Setoran Awal Simpanan Pokok'),
(65, 'TRX-S0065', '2025-11-09 10:00:00', 'ANG-024', 'Wajib', 'Setor', 400000, 'Akumulasi Simpanan Wajib'),
(66, 'TRX-S0066', '2025-12-09 11:00:00', 'ANG-024', 'Sukarela', 'Setor', 1400000, 'Setoran Simpanan Sukarela'),
(67, 'TRX-S0067', '2026-01-09 14:00:00', 'ANG-024', 'Sukarela', 'Tarik', 400000, 'Penarikan Dana Sukarela'),
(68, 'TRX-S0068', '2026-01-19 09:00:00', 'ANG-025', 'Pokok', 'Setor', 500000, 'Setoran Awal Simpanan Pokok'),
(69, 'TRX-S0069', '2026-02-19 10:00:00', 'ANG-025', 'Wajib', 'Setor', 300000, 'Akumulasi Simpanan Wajib');

INSERT INTO `pinjaman` (`id`, `no_pinjaman`, `tanggal_pengajuan`, `no_anggota`, `jumlah_pinjaman`, `tenor_bulan`, `bunga_persen`, `bunga_nominal`, `total_pinjaman`, `angsuran_per_bulan`, `sisa_pokok`, `status`) VALUES
(1, 'PJ-2024-001', '2024-01-10', 'ANG-001', 15000000, 12, 1, 1800000.00, 16800000.00, 1400000, 7500000, 'Berjalan'),
(2, 'PJ-2024-002', '2024-02-15', 'ANG-002', 10000000, 10, 1, 1000000.00, 11000000.00, 1100000, 6600000, 'Berjalan'),
(3, 'PJ-2024-003', '2024-03-20', 'ANG-003', 25000000, 24, 0.9, 5400000.000, 30400000.000, 1266667, 21500000, 'Berjalan'),
(4, 'PJ-2024-004', '2024-04-01', 'ANG-005', 8000000, 6, 1.2, 576000.000, 8576000.000, 1429333, 0, 'Lunas'),
(5, 'PJ-2024-005', '2024-05-05', 'ANG-006', 12000000, 12, 1, 1440000.00, 13440000.00, 1120000, 13440000.00, 'Menunggu Persetujuan'),
(6, 'PJ-2024-006', '2024-06-12', 'ANG-007', 18000000, 12, 1, 2160000.00, 20160000.00, 1680000, 15120000, 'Berjalan'),
(7, 'PJ-2024-007', '2024-07-18', 'ANG-008', 6000000, 6, 1, 360000.00, 6360000.00, 1060000, 0, 'Lunas'),
(8, 'PJ-2024-008', '2024-09-02', 'ANG-009', 20000000, 18, 1, 3600000.00, 23600000.00, 1311111, 20977778, 'Berjalan'),
(9, 'PJ-2024-009', '2024-11-10', 'ANG-011', 9000000, 12, 1, 1080000.00, 10080000.00, 840000, 10080000.00, 'Ditolak'),
(10, 'PJ-2025-010', '2025-01-20', 'ANG-012', 12000000, 12, 1, 1440000.00, 13440000.00, 1120000, 11200000, 'Berjalan'),
(11, 'PJ-2025-011', '2025-03-14', 'ANG-014', 15000000, 15, 1, 2250000.00, 17250000.00, 1150000, 14950000, 'Berjalan'),
(12, 'PJ-2025-012', '2025-05-22', 'ANG-016', 5000000, 6, 1, 300000.00, 5300000.00, 883333, 0, 'Lunas'),
(13, 'PJ-2025-013', '2025-08-11', 'ANG-018', 16000000, 12, 1, 1920000.00, 17920000.00, 1493333, 16426667, 'Berjalan'),
(14, 'PJ-2026-014', '2026-02-05', 'ANG-020', 10000000, 10, 1, 1000000.00, 11000000.00, 1100000, 11000000.00, 'Menunggu Persetujuan'),
(15, 'PJ-2026-015', '2026-03-10', 'ANG-022', 14000000, 12, 1, 1680000.00, 15680000.00, 1306667, 15680000.00, 'Menunggu Persetujuan');

INSERT INTO `angsuran` (`id`, `no_kuitansi`, `no_pinjaman`, `tanggal_bayar`, `no_anggota`, `angsuran_ke`, `jumlah_bayar`, `denda`, `total_bayar`, `sisa_pinjaman`, `metode_bayar`) VALUES
(1, 'KW-0001', 'PJ-2024-001', '2024-02-10 10:00:00', 'ANG-001', 1, 1400000, 0, 1400000, 15400000.00, 'Transfer Bank'),
(2, 'KW-0002', 'PJ-2024-001', '2024-03-10 10:00:00', 'ANG-001', 2, 1400000, 0, 1400000, 14000000.00, 'Transfer Bank'),
(3, 'KW-0003', 'PJ-2024-002', '2024-03-15 11:00:00', 'ANG-002', 1, 1100000, 0, 1100000, 9900000.00, 'Tunai'),
(4, 'KW-0004', 'PJ-2024-002', '2024-04-15 11:00:00', 'ANG-002', 2, 1100000, 0, 1100000, 8800000.00, 'Tunai'),
(5, 'KW-0005', 'PJ-2024-006', '2024-07-12 10:00:00', 'ANG-007', 1, 1680000, 0, 1680000, 18480000, 'Transfer Bank BRI'),
(6, 'KW-0006', 'PJ-2024-006', '2024-08-12 11:00:00', 'ANG-007', 2, 1680000, 0, 1680000, 16800000, 'Tunai (Kasir)'),
(7, 'KW-0007', 'PJ-2024-006', '2024-09-12 12:00:00', 'ANG-007', 3, 1680000, 0, 1680000, 15120000, 'Transfer Bank Mandiri'),
(8, 'KW-0008', 'PJ-2024-007', '2024-08-18 10:00:00', 'ANG-008', 1, 1060000, 0, 1060000, 5300000, 'Tunai (Kasir)'),
(9, 'KW-0009', 'PJ-2024-007', '2024-09-18 11:00:00', 'ANG-008', 2, 1060000, 0, 1060000, 4240000, 'Transfer Bank Mandiri'),
(10, 'KW-0010', 'PJ-2024-007', '2024-10-18 12:00:00', 'ANG-008', 3, 1060000, 0, 1060000, 3180000, 'Transfer Bank BCA'),
(11, 'KW-0011', 'PJ-2024-007', '2024-11-18 13:00:00', 'ANG-008', 4, 1060000, 0, 1060000, 2120000, 'Transfer Bank BRI'),
(12, 'KW-0012', 'PJ-2024-007', '2024-12-18 09:00:00', 'ANG-008', 5, 1060000, 0, 1060000, 1060000, 'Tunai (Kasir)'),
(13, 'KW-0013', 'PJ-2024-007', '2025-01-18 10:00:00', 'ANG-008', 6, 1060000, 0, 1060000, 0, 'Transfer Bank Mandiri'),
(14, 'KW-0014', 'PJ-2024-008', '2024-10-02 10:00:00', 'ANG-009', 1, 1311111, 0, 1311111, 22288889, 'Transfer Bank Mandiri'),
(15, 'KW-0015', 'PJ-2024-008', '2024-11-02 11:00:00', 'ANG-009', 2, 1311111, 25000, 1336111, 20977778, 'Transfer Bank BCA'),
(16, 'KW-0016', 'PJ-2025-010', '2025-02-20 10:00:00', 'ANG-012', 1, 1120000, 0, 1120000, 12320000, 'Transfer Bank BRI'),
(17, 'KW-0017', 'PJ-2025-010', '2025-03-20 11:00:00', 'ANG-012', 2, 1120000, 0, 1120000, 11200000, 'Tunai (Kasir)'),
(18, 'KW-0018', 'PJ-2025-011', '2025-04-14 10:00:00', 'ANG-014', 1, 1150000, 0, 1150000, 16100000, 'Tunai (Kasir)'),
(19, 'KW-0019', 'PJ-2025-011', '2025-05-14 11:00:00', 'ANG-014', 2, 1150000, 0, 1150000, 14950000, 'Transfer Bank Mandiri'),
(20, 'KW-0020', 'PJ-2025-012', '2025-06-22 10:00:00', 'ANG-016', 1, 883333, 0, 883333, 4416667, 'Transfer Bank Mandiri'),
(21, 'KW-0021', 'PJ-2025-012', '2025-07-22 11:00:00', 'ANG-016', 2, 883333, 0, 883333, 3533334, 'Transfer Bank BCA'),
(22, 'KW-0022', 'PJ-2025-012', '2025-08-22 12:00:00', 'ANG-016', 3, 883333, 0, 883333, 2650001, 'Transfer Bank BRI'),
(23, 'KW-0023', 'PJ-2025-012', '2025-09-22 13:00:00', 'ANG-016', 4, 883333, 0, 883333, 1766668, 'Tunai (Kasir)'),
(24, 'KW-0024', 'PJ-2025-012', '2025-10-22 09:00:00', 'ANG-016', 5, 883333, 0, 883333, 883335, 'Transfer Bank Mandiri'),
(25, 'KW-0025', 'PJ-2025-012', '2025-11-22 10:00:00', 'ANG-016', 6, 883335, 0, 883335, 0, 'Transfer Bank BCA'),
(26, 'KW-0026', 'PJ-2025-013', '2025-09-11 10:00:00', 'ANG-018', 1, 1493333, 0, 1493333, 16426667, 'Transfer Bank BCA');

