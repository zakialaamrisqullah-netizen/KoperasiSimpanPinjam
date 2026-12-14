-- =====================================================================
-- Database: koperasi_simpan_pinjam
-- Proyek  : Koperasi Simpan Pinjam (KSP) Merah Putih (VB.NET WinForms)
-- Engine  : MySQL / MariaDB (XAMPP)
-- =====================================================================

CREATE DATABASE IF NOT EXISTS `koperasi_simpan_pinjam`
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE `koperasi_simpan_pinjam`;

-- 1. Tabel Pengguna / Login
CREATE TABLE IF NOT EXISTS `users` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `username` VARCHAR(50) NOT NULL,
  `password_hash` CHAR(64) NOT NULL,
  `nama_lengkap` VARCHAR(100) NOT NULL,
  `role` ENUM('Administrator', 'Teller', 'Manajer') NOT NULL DEFAULT 'Administrator',
  `is_active` TINYINT(1) NOT NULL DEFAULT 1,
  `created_at` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uq_users_username` (`username`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 2. Tabel Anggota
CREATE TABLE IF NOT EXISTS `anggota` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `no_anggota` VARCHAR(20) NOT NULL,
  `nama` VARCHAR(120) NOT NULL,
  `nik` VARCHAR(20) NOT NULL,
  `no_telepon` VARCHAR(25) NOT NULL DEFAULT '',
  `alamat` TEXT,
  `tanggal_bergabung` DATE NOT NULL,
  `status` ENUM('Aktif', 'Nonaktif') NOT NULL DEFAULT 'Aktif',
  `created_at` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uq_anggota_no` (`no_anggota`),
  KEY `idx_anggota_nama` (`nama`),
  KEY `idx_anggota_status` (`status`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 3. Tabel Transaksi Simpanan
CREATE TABLE IF NOT EXISTS `simpanan` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `no_transaksi` VARCHAR(30) NOT NULL,
  `tanggal` DATETIME NOT NULL,
  `no_anggota` VARCHAR(20) NOT NULL,
  `nama_anggota` VARCHAR(120) NOT NULL,
  `jenis_simpanan` ENUM('Pokok', 'Wajib', 'Sukarela') NOT NULL,
  `tipe_transaksi` ENUM('Setor', 'Tarik') NOT NULL,
  `jumlah` DECIMAL(15,2) NOT NULL,
  `keterangan` VARCHAR(255) NOT NULL DEFAULT '',
  PRIMARY KEY (`id`),
  UNIQUE KEY `uq_simpanan_no` (`no_transaksi`),
  KEY `idx_simpanan_anggota` (`no_anggota`),
  KEY `idx_simpanan_tanggal` (`tanggal`),
  CONSTRAINT `fk_simpanan_anggota`
    FOREIGN KEY (`no_anggota`) REFERENCES `anggota` (`no_anggota`)
    ON UPDATE CASCADE ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 4. Tabel Pinjaman
CREATE TABLE IF NOT EXISTS `pinjaman` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `no_pinjaman` VARCHAR(30) NOT NULL,
  `tanggal_pengajuan` DATE NOT NULL,
  `no_anggota` VARCHAR(20) NOT NULL,
  `nama_anggota` VARCHAR(120) NOT NULL,
  `jumlah_pinjaman` DECIMAL(15,2) NOT NULL,
  `tenor_bulan` INT NOT NULL,
  `bunga_persen` DECIMAL(5,2) NOT NULL,
  `bunga_nominal` DECIMAL(15,2) NOT NULL,
  `total_pinjaman` DECIMAL(15,2) NOT NULL,
  `angsuran_per_bulan` DECIMAL(15,2) NOT NULL,
  `sisa_pokok` DECIMAL(15,2) NOT NULL,
  `status` ENUM('Menunggu Persetujuan', 'Berjalan', 'Lunas', 'Ditolak') NOT NULL DEFAULT 'Menunggu Persetujuan',
  PRIMARY KEY (`id`),
  UNIQUE KEY `uq_pinjaman_no` (`no_pinjaman`),
  KEY `idx_pinjaman_anggota` (`no_anggota`),
  KEY `idx_pinjaman_status` (`status`),
  CONSTRAINT `fk_pinjaman_anggota`
    FOREIGN KEY (`no_anggota`) REFERENCES `anggota` (`no_anggota`)
    ON UPDATE CASCADE ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 5. Tabel Pembayaran Angsuran
CREATE TABLE IF NOT EXISTS `angsuran` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `no_kuitansi` VARCHAR(30) NOT NULL,
  `no_pinjaman` VARCHAR(30) NOT NULL,
  `tanggal_bayar` DATETIME NOT NULL,
  `no_anggota` VARCHAR(20) NOT NULL,
  `nama_anggota` VARCHAR(120) NOT NULL,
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
  CONSTRAINT `fk_angsuran_pinjaman`
    FOREIGN KEY (`no_pinjaman`) REFERENCES `pinjaman` (`no_pinjaman`)
    ON UPDATE CASCADE ON DELETE CASCADE,
  CONSTRAINT `fk_angsuran_anggota`
    FOREIGN KEY (`no_anggota`) REFERENCES `anggota` (`no_anggota`)
    ON UPDATE CASCADE ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- =====================================================================
-- Seed Data Awal (Idempotent dengan INSERT IGNORE)
-- =====================================================================

INSERT IGNORE INTO `users` (`id`, `username`, `password_hash`, `nama_lengkap`, `role`, `is_active`) VALUES
(1, 'admin',   SHA2('admin123', 256),   'Administrator KSP', 'Administrator', 1),
(2, 'teller',  SHA2('teller123', 256),  'Teller Koperasi',   'Teller',        1),
(3, 'manajer', SHA2('manajer123', 256), 'Manajer Kredit',    'Manajer',       1);

INSERT IGNORE INTO `anggota` (`id`, `no_anggota`, `nama`, `nik`, `no_telepon`, `alamat`, `tanggal_bergabung`, `status`) VALUES
(1, 'ANG-001', 'Ahmad Fauzi',    '3201011203850001', '081234567890', 'Jl. Merdeka No. 45, Jakarta',     '2023-01-15', 'Aktif'),
(2, 'ANG-002', 'Siti Rahmawati', '3201015607900002', '081398765432', 'Jl. Pahlawan No. 12, Bandung',    '2023-02-20', 'Aktif'),
(3, 'ANG-003', 'Budi Santoso',   '3201021408820003', '082155566778', 'Jl. Diponegoro No. 88, Semarang', '2023-04-10', 'Aktif'),
(4, 'ANG-004', 'Dewi Lestari',   '3201036811920004', '085277889900', 'Jl. Sudirman No. 23, Surabaya',   '2023-06-05', 'Aktif'),
(5, 'ANG-005', 'Eko Prasetyo',   '3201042502880005', '087811223344', 'Jl. Gajah Mada No. 101, Yogyakarta','2023-09-18', 'Aktif'),
(6, 'ANG-006', 'Ratna Sari',     '3201054309910006', '089633445566', 'Jl. Kenari No. 7, Solo',          '2024-01-12', 'Aktif');

INSERT IGNORE INTO `simpanan` (`id`, `no_transaksi`, `tanggal`, `no_anggota`, `nama_anggota`, `jenis_simpanan`, `tipe_transaksi`, `jumlah`, `keterangan`) VALUES
(1,  'TRX-S0001', '2023-01-15 00:00:00', 'ANG-001', 'Ahmad Fauzi',    'Pokok',    'Setor',  500000.00, 'Setoran Awal Simpanan Pokok'),
(2,  'TRX-S0002', '2023-02-15 00:00:00', 'ANG-001', 'Ahmad Fauzi',    'Wajib',    'Setor', 1200000.00, 'Akumulasi Simpanan Wajib'),
(3,  'TRX-S0003', '2023-02-20 00:00:00', 'ANG-002', 'Siti Rahmawati', 'Pokok',    'Setor',  500000.00, 'Setoran Awal Simpanan Pokok'),
(4,  'TRX-S0004', '2023-03-20 00:00:00', 'ANG-002', 'Siti Rahmawati', 'Wajib',    'Setor', 1200000.00, 'Akumulasi Simpanan Wajib'),
(5,  'TRX-S0005', '2023-04-10 00:00:00', 'ANG-003', 'Budi Santoso',   'Pokok',    'Setor',  500000.00, 'Setoran Awal Simpanan Pokok'),
(6,  'TRX-S0006', '2023-05-10 00:00:00', 'ANG-003', 'Budi Santoso',   'Wajib',    'Setor', 1200000.00, 'Akumulasi Simpanan Wajib'),
(7,  'TRX-S0007', '2023-06-05 00:00:00', 'ANG-004', 'Dewi Lestari',   'Pokok',    'Setor',  500000.00, 'Setoran Awal Simpanan Pokok'),
(8,  'TRX-S0008', '2023-07-05 00:00:00', 'ANG-004', 'Dewi Lestari',   'Wajib',    'Setor', 1200000.00, 'Akumulasi Simpanan Wajib'),
(9,  'TRX-S0009', '2023-09-18 00:00:00', 'ANG-005', 'Eko Prasetyo',   'Pokok',    'Setor',  500000.00, 'Setoran Awal Simpanan Pokok'),
(10, 'TRX-S0010', '2023-10-18 00:00:00', 'ANG-005', 'Eko Prasetyo',   'Wajib',    'Setor', 1200000.00, 'Akumulasi Simpanan Wajib'),
(11, 'TRX-S0011', '2024-01-12 00:00:00', 'ANG-006', 'Ratna Sari',     'Pokok',    'Setor',  500000.00, 'Setoran Awal Simpanan Pokok'),
(12, 'TRX-S0012', '2024-02-12 00:00:00', 'ANG-006', 'Ratna Sari',     'Wajib',    'Setor', 1200000.00, 'Akumulasi Simpanan Wajib'),
(13, 'TRX-S0013', '2024-03-01 00:00:00', 'ANG-001', 'Ahmad Fauzi',    'Sukarela', 'Setor', 5000000.00, 'Setor Sukarela Proyek Usaha'),
(14, 'TRX-S0014', '2024-03-15 00:00:00', 'ANG-003', 'Budi Santoso',   'Sukarela', 'Setor', 3500000.00, 'Tabungan Kurban/Hari Raya'),
(15, 'TRX-S0015', '2024-04-10 00:00:00', 'ANG-004', 'Dewi Lestari',   'Sukarela', 'Setor', 2000000.00, 'Setoran Sukarela Rutin');

INSERT IGNORE INTO `pinjaman` (`id`, `no_pinjaman`, `tanggal_pengajuan`, `no_anggota`, `nama_anggota`, `jumlah_pinjaman`, `tenor_bulan`, `bunga_persen`, `bunga_nominal`, `total_pinjaman`, `angsuran_per_bulan`, `sisa_pokok`, `status`) VALUES
(1, 'PJ-2024-001', '2024-01-10', 'ANG-001', 'Ahmad Fauzi',    15000000.00, 12, 1.00, 1800000.00, 16800000.00, 1400000.00,  7500000.00, 'Berjalan'),
(2, 'PJ-2024-002', '2024-02-15', 'ANG-002', 'Siti Rahmawati', 10000000.00, 10, 1.00, 1000000.00, 11000000.00, 1100000.00,  6600000.00, 'Berjalan'),
(3, 'PJ-2024-003', '2024-03-20', 'ANG-003', 'Budi Santoso',   25000000.00, 24, 0.90, 5400000.00, 30400000.00, 1266667.00, 21500000.00, 'Berjalan'),
(4, 'PJ-2024-004', '2024-04-01', 'ANG-005', 'Eko Prasetyo',    8000000.00,  6, 1.20,  576000.00,  8576000.00, 1429333.00,        0.00, 'Lunas'),
(5, 'PJ-2024-005', '2024-05-05', 'ANG-006', 'Ratna Sari',     12000000.00, 12, 1.00, 1440000.00, 13440000.00, 1120000.00, 13440000.00, 'Menunggu Persetujuan');

INSERT IGNORE INTO `angsuran` (`id`, `no_kuitansi`, `no_pinjaman`, `tanggal_bayar`, `no_anggota`, `nama_anggota`, `angsuran_ke`, `jumlah_bayar`, `denda`, `total_bayar`, `sisa_pinjaman`, `metode_bayar`) VALUES
(1, 'KW-0001', 'PJ-2024-001', '2024-02-10 00:00:00', 'ANG-001', 'Ahmad Fauzi',    1, 1400000.00, 0.00, 1400000.00, 15400000.00, 'Transfer Bank'),
(2, 'KW-0002', 'PJ-2024-001', '2024-03-10 00:00:00', 'ANG-001', 'Ahmad Fauzi',    2, 1400000.00, 0.00, 1400000.00, 14000000.00, 'Transfer Bank'),
(3, 'KW-0003', 'PJ-2024-002', '2024-03-15 00:00:00', 'ANG-002', 'Siti Rahmawati', 1, 1100000.00, 0.00, 1100000.00,  9900000.00, 'Tunai'),
(4, 'KW-0004', 'PJ-2024-002', '2024-04-15 00:00:00', 'ANG-002', 'Siti Rahmawati', 2, 1100000.00, 0.00, 1100000.00,  8800000.00, 'Tunai');
