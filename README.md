# Bromo Airlines Desktop

Aplikasi desktop reservasi tiket pesawat Bromo Airlines berbasis C# WinForms & EF6 mencakup manajemen bandara, maskapai, jadwal penerbangan, kode promo, dan transaksi.

## Fitur Utama
- **Manajemen Penerbangan:** Pengelolaan data maskapai, bandara, negara, dan jadwal penerbangan.
- **Monitoring Status Penerbangan:** Pelacakan perubahan status jadwal penerbangan secara terstruktur.
- **Pemesanan & Kode Promo:** Input detail penumpang, penerapan kode promo, dan pencatatan transaksi.

## Tech Stack
- **Bahasa & Framework:** C#, .NET Framework WinForms
- **Database / Backend:** SQL Server, Entity Framework 6 (EDMX)
- **Autentikasi & Tools:** Visual Studio, WinForms

## Struktur Projek
```text
BromoAirlines1/
├── Form1.cs / Form2.cs         # Antarmuka login & navigasi utama
├── DetailPenumpang.cs          # Form pengisian data penumpang
├── Model1.edmx                 # Entitas EF6 (Maskapai, Bandara, JadwalPenerbangan, Transaksi)
├── App.config                  # Konfigurasi koneksi database
└── BromoAirlines1.csproj
```

## Cara Menjalankan / Build
1. Buka file `.sln` / `.slnx` atau `.csproj` menggunakan **Visual Studio** (dengan workload *.NET Desktop Development*).
2. Jika projek terhubung ke SQL Server, siapkan database lokal dan sesuaikan connection string di `App.config` atau kelas koneksi.
3. Jalankan **Restore NuGet Packages** jika diperlukan, lalu tekan **F5** atau klik **Start** untuk mem-build dan menjalankan aplikasi.
