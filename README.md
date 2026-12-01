# 🏛️ KOPERASI SIMPAN PINJAM (KSP) MERAH PUTIH
> **Sistem Informasi Manajemen Simpan Pinjam Modern Minimalist Berbasis VB.NET & Windows Forms**

Aplikasi desktop profesional untuk tata kelola Koperasi Simpan Pinjam (KSP) Indonesia, didesain dengan konsep **Modern Minimalist Merah Putih** (*Indonesian Pride & Executive Fintech Aesthetic*).

---

## 🎨 Design System & UI Highlights

- **Palette Warna Merah Putih Modern**:
  - **Primary Red**: `#B71C1C` / `#C62828` (Crimson Red premium ala perbankan nasional)
  - **Accent Red / Hover**: `#D32F2F`
  - **Light Red / Soft Tint**: `#FFEBEE` (Latar badge status & baris aktif)
  - **Clean Background**: `#F8F9FA` (Mencegah kelelahan mata / soft slate)
  - **Card Surface**: `#FFFFFF` dengan border tipis `#E2E8F0`
  - **Dark Sidebar**: `#191C24` (Kontras tinggi, modern & fokus)
- **Tipografi**: Menggunakan `Segoe UI` (Standard Windows 10/11) dengan hierarki visual yang tegas dan rapi.
- **Transisi Antar Form**: Menggunakan sistem *Single-Container View Navigation*, navigasi antar modul berlangsung instan tanpa kedip (*zero flicker*).

---

## 📂 Modul & Fitur Lengkap

### 1. 🔐 Form Login Modern (`LoginForm.vb`)
- Split banner elegan warna merah di sisi kiri dengan poin-poin keunggulan sistem.
- Form login minimalis di sisi kanan dengan input Username, Password (`●●●●`), dan Pilihan Hak Akses/Peran.
- **Kredensial Demo Langsung Pakai**:
  - **Username**: `admin`
  - **Password**: `admin123`
- Fitur drag form (borderless modern window).

### 2. 📊 Executive Dashboard (`DashboardView.vb`)
- **4 Stat Metric Cards**:
  1. *Total Anggota Aktif* (dengan persentase keaktifan)
  2. *Total Kas & Simpanan* (akumulasi pokok, wajib, sukarela)
  3. *Total Pinjaman Berjalan* (sisa piutang tertagih)
  4. *Estimasi SHU Berjalan* (proyeksi laba tahunan)
- **Bilah Aksi Cepat (Quick Action)**: Tombol pintas untuk Anggota Baru, Setor Simpanan, Ajukan Pinjaman, dan Bayar Angsuran.
- **Tabel Monitoring Terkini**: Menampilkan 7 transaksi simpanan terakhir dan daftar pinjaman berjalan secara real-time.

### 3. 👥 Manajemen Data Anggota (`AnggotaView.vb`)
- Pencarian data anggota instan (*Live Search*) berdasarkan Nama, No Anggota, atau NIK.
- Filter status keanggotaan (Semua / Aktif / Nonaktif).
- Form terintegrasi untuk pendaftaran anggota baru dan edit data.
- Generator nomor anggota otomatis (`ANG-001`, `ANG-002`, dst).
- Otomatis mencatat setoran awal Simpanan Pokok saat anggota baru didaftarkan.

### 4. 💰 Pengelolaan Simpanan (`SimpananView.vb`)
- Mendukung 3 jenis simpanan koperasi:
  - **Simpanan Pokok**: Dibayarkan sekali saat bergabung, tidak bisa ditarik selama aktif.
  - **Simpanan Wajib**: Iuran rutin bulanan.
  - **Simpanan Sukarela**: Tabungan fleksibel yang dapat disetor dan ditarik sewaktu-waktu.
- Kartu ringkasan saldo per jenis simpanan di bagian atas.
- Validasi penarikan saldo (mencegah penarikan melebihi saldo sukarela).
- Fitur **Cetak Bukti Transaksi / Kuitansi Struk**.

### 5. 💳 Pengajuan & Manajemen Pinjaman (`PinjamanView.vb`)
- **Kalkulator Simulasi Pinjaman Real-time**:
  - Menghitung bunga flat, total pengembalian, dan angsuran per bulan secara otomatis saat nominal/tenor diubah.
- Alur persetujuan pembiayaan (*Approval Workflow*):
  - Status: *Menunggu Persetujuan* ➔ *Disetujui & Dicairkan* atau *Ditolak*.
- Monitoring sisa pokok pinjaman dan riwayat pinjaman lunas.

### 6. 📝 Kasir Pembayaran Angsuran (`AngsuranView.vb`)
- Pencarian dan pemilihan fasilitas pinjaman berjalan.
- Informasi otomatis mengenai: sisa pokok pinjaman, besar cicilan standar, dan rencana angsuran ke-X.
- Input denda keterlambatan jika ada.
- Pilihan metode bayar: Tunai, Transfer Bank (Mandiri, BCA, BRI), atau Potong Saldo Sukarela.
- Otomatis memperbarui status menjadi **LUNAS** jika sisa pinjaman telah mencapai Rp 0.
- Cetak Kuitansi Pembayaran Angsuran Resmi.

### 7. 📈 Kalkulator Pembagian SHU (`SHUView.vb`)
- Perhitungan pembagian Sisa Hasil Usaha (SHU) berdasarkan ketentuan AD/ART Koperasi Indonesia:
  - **Jasa Modal / Simpanan (40%)**: Dibagikan proporsional sesuai saldo simpanan anggota terhadap total simpanan koperasi.
  - **Jasa Anggota / Pinjaman (20%)**: Dibagikan proporsional sesuai kontribusi pinjaman anggota terhadap total perputaran pinjaman.
  - **Dana Cadangan (30%)** & **Dana Pendidikan/Sosial (10%)**.
- Menampilkan rincian hak SHU untuk setiap anggota dalam tabel interaktif.
- Fitur cetak **Berita Acara Pembagian SHU RAT**.

---

## 🚀 Cara Menjalankan Aplikasi

### Opsi A: Langsung Eksekusi File `.exe`
Aplikasi sudah ter-compile dan siap dijalankan langsung:
1. Buka File Explorer di Windows.
2. Masuk ke folder:
   ```
   C:\Users\HP\.gemini\antigravity\scratch\KoperasiSimpanPinjam\publish
   ```
   atau
   ```
   C:\Users\HP\.gemini\antigravity\scratch\KoperasiSimpanPinjam\bin\Debug\net10.0-windows
   ```
3. Klik dua kali file **`KoperasiSimpanPinjam.exe`**.

### Opsi B: Jalankan via Terminal / CMD / PowerShell
```powershell
cd "C:\Users\HP\.gemini\antigravity\scratch\KoperasiSimpanPinjam"
dotnet run
```

### Opsi C: Buka di Visual Studio 2022 / 2025
1. Buka Visual Studio.
2. Pilih **Open a project or solution**.
3. Pilih file **`KoperasiSimpanPinjam.vbproj`**.
4. Anda dapat melihat, mendesain ulang dengan Windows Forms Designer (drag & drop), atau menekan `F5` untuk menjalankan aplikasi.

---

## 🛠️ Struktur Project

```
KoperasiSimpanPinjam/
├── KoperasiSimpanPinjam.vbproj   # Project file .NET 10 / Windows Forms
├── Program.vb                    # Entry point aplikasi
├── LoginForm.vb                  # Form Login Modern Merah Putih
├── MainForm.vb                   # Dashboard Induk & Sidebar Navigation
├── Models/
│   ├── Anggota.vb                # Model Data Anggota
│   ├── TransaksiSimpanan.vb      # Model Mutasi Simpanan
│   ├── Pinjaman.vb               # Model Fasilitas Pinjaman
│   ├── Angsuran.vb               # Model Pembayaran Angsuran
│   └── SHUResult.vb              # Model Hasil Kalkulasi SHU
├── Services/
│   └── DataService.vb            # Layanan Data Terpusat & Mock Data Realistis
├── Theme/
│   └── UITheme.vb                # Palet Warna Merah Putih & Styling Komponen
└── Views/
    ├── DashboardView.vb          # Tampilan Eksekutif & Statistik
    ├── AnggotaView.vb            # Tampilan Kelola Anggota
    ├── SimpananView.vb           # Tampilan Tabungan/Simpanan
    ├── PinjamanView.vb           # Tampilan Pengajuan & Approval Pinjaman
    ├── AngsuranView.vb           # Tampilan Pembayaran Cicilan
    └── SHUView.vb                # Tampilan Perhitungan SHU RAT
```
