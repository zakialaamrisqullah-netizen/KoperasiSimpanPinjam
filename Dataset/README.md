# Dataset Project Koperasi Simpan Pinjam (`KSP_New`)

Dataset ini dibuat berdasarkan struktur model (`Models/`) dan logika perhitungan (`Services/DataService.vb`) pada project `KoperasiSimpanPinjam`, mencakup seluruh data bawaan aplikasi ditambah data dummy realistis yang konsisten.

## Struktur Folder

- `csv/` — File CSV berformat UTF-8 with BOM (siap dibuka langsung di Microsoft Excel maupun diimpor ke Python/R/BI tools):
  - `anggota.csv` (25 baris)
  - `simpanan.csv` (69 baris)
  - `pinjaman.csv` (15 baris)
  - `angsuran.csv` (26 baris)
  - `shu_result.csv` (23 baris anggota aktif)
- `json/` — File JSON terstruktur untuk masing-masing entitas + 1 file gabungan:
  - `anggota.json`
  - `simpanan.json`
  - `pinjaman.json`
  - `angsuran.json`
  - `shu_result.json`
  - `ksp_dataset_lengkap.json`

## Ringkasan Skema Tabel

1. **`anggota`** (`Models/Anggota.vb`): `Id`, `NoAnggota`, `Nama`, `NIK`, `NoTelepon`, `Alamat`, `TanggalBergabung`, `Status` (`Aktif` / `Nonaktif`).
2. **`simpanan`** (`Models/TransaksiSimpanan.vb`): `Id`, `NoTransaksi`, `Tanggal`, `NoAnggota`, `NamaAnggota`, `JenisSimpanan` (`Pokok`, `Wajib`, `Sukarela`), `TipeTransaksi` (`Setor`, `Tarik`), `Jumlah`, `Keterangan`.
3. **`pinjaman`** (`Models/Pinjaman.vb`): `Id`, `NoPinjaman`, `TanggalPengajuan`, `NoAnggota`, `NamaAnggota`, `JumlahPinjaman`, `TenorBulan`, `BungaPersen`, `BungaNominal`, `TotalPinjaman`, `AngsuranPerBulan`, `SisaPokok`, `Status` (`Berjalan`, `Lunas`, `Menunggu Persetujuan`, `Ditolak`).
4. **`angsuran`** (`Models/Angsuran.vb`): `Id`, `NoKuitansi`, `NoPinjaman`, `TanggalBayar`, `NoAnggota`, `NamaAnggota`, `AngsuranKe`, `JumlahBayar`, `Denda`, `TotalBayar`, `SisaPinjaman`, `MetodeBayar`.
5. **`shu_result`** (`Models/SHUResult.vb`): `NoAnggota`, `NamaAnggota`, `TotalSimpanan`, `TotalPinjaman`, `SHUJasaModal`, `SHUJasaAnggota`, `TotalSHU` (dihitung memakai parameter bawaan `SHUView`: Total SHU Bersih `Rp 120.000.000`, Jasa Modal `40%`, Jasa Anggota `20%`).
