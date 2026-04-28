using System;
using System.Collections.Generic;

namespace TokoInventorySystem
{
    // 2a. Kelas Produk
    public class Produk
    {
        public string Nama { get; set; }
        public double Harga { get; set; }

        public Produk(string nama, double harga)
        {
            Nama = nama;
            Harga = harga;
        }

        // 3a. InfoProduk (Virtual agar bisa di-override)
        public virtual void InfoProduk()
        {
            Console.WriteLine($"Nama: {Nama}, Harga: Rp{Harga:N0}");
        }

        // 3b. Kategori
        public virtual string Kategori() => "Umum";
    }

    // 2b. Kelas Elektronik
    public class Elektronik : Produk
    {
        public int Garansi { get; set; }

        public Elektronik(string nama, double harga, int garansi) : base(nama, harga)
        {
            Garansi = garansi;
        }

        public void CekGaransi() => Console.WriteLine($"Garansi: {Garansi} bulan.");

        // PERBAIKAN: Override InfoProduk agar Garansi muncul di daftar
        public override void InfoProduk()
        {
            base.InfoProduk();
            CekGaransi(); // Memanggil method sesuai poin 2b
        }

        public override string Kategori() => "Elektronik";
    }

    // 2c. Kelas Makanan
    public class Makanan : Produk
    {
        public string TanggalKadaluarsa { get; set; }

        public Makanan(string nama, double harga, string tgl) : base(nama, harga)
        {
            TanggalKadaluarsa = tgl;
        }

        public void CekKadaluarsa() => Console.WriteLine($"Kadaluarsa: {TanggalKadaluarsa}");

        // PERBAIKAN: Override InfoProduk agar Kadaluarsa muncul di daftar
        public override void InfoProduk()
        {
            base.InfoProduk();
            CekKadaluarsa(); // Memanggil method sesuai poin 2c
        }

        public override string Kategori() => "Makanan";
    }

    // 2d. Laptop & HP
    public class Laptop : Elektronik
    {
        public Laptop(string nama, double harga, int garansi) : base(nama, harga, garansi) { }
        public void InstallSoftware() => Console.WriteLine($"{Nama}: Menginstal software...");
        public override string Kategori() => "Elektronik - Laptop";
    }

    public class HP : Elektronik
    {
        public HP(string nama, double harga, int garansi) : base(nama, harga, garansi) { }
        public void Telepon() => Console.WriteLine($"{Nama}: Melakukan panggilan...");
        public override string Kategori() => "Elektronik - HP";
    }

    // 2e. Snack & Minuman
    public class Snack : Makanan
    {
        public Snack(string nama, double harga, string tgl) : base(nama, harga, tgl) { }
        public void Makan() => Console.WriteLine($"{Nama}: Sedang dimakan.");
        public override string Kategori() => "Makanan - Snack";
    }

    public class Minuman : Makanan
    {
        public Minuman(string nama, double harga, string tgl) : base(nama, harga, tgl) { }
        public void Dinginkan() => Console.WriteLine($"{Nama}: Dimasukkan kulkas.");
        public override string Kategori() => "Makanan - Minuman";
    }

    // 2f & 5. Kelas Toko
    public class Toko
    {
        private List<Produk> koleksi = new List<Produk>();
        public void TambahProduk(Produk p) => koleksi.Add(p);

        public void DaftarProduk()
        {
            Console.WriteLine("=== DAFTAR BARANG TOKO ===");
            foreach (var p in koleksi)
            {
                p.InfoProduk(); // Ini akan memanggil InfoProduk milik subclass (Polymorphism)
                Console.WriteLine($"Kategori: {p.Kategori()}");
                Console.WriteLine("--------------------------");
            }
        }
    }

    class Program
    {
        static void Main()
        {
            Toko toko = new Toko();

            // Membuat objek
            Laptop lp = new Laptop("Asus ROG", 15000000, 24);
            HP hp = new HP("iPhone 15", 20000000, 12);
            Snack sn = new Snack("Chiki Ball", 5000, "2025-10-10");
            Minuman mn = new Minuman("Coca Cola", 7000, "2024-12-12");

            toko.TambahProduk(lp);
            toko.TambahProduk(hp);
            toko.TambahProduk(sn);
            toko.TambahProduk(mn);

            // Tampilkan Data
            toko.DaftarProduk();

            // 6e & 6f. Demonstrasi Khusus
            Console.WriteLine("\n--- Memanggil Method Khusus ---");
            lp.InstallSoftware();
            mn.Dinginkan();

            Console.WriteLine("\n--- Contoh Polymorphism ---");
            Produk produkRandom = hp; // Variabel Produk tapi berisi HP
            Console.WriteLine($"Kategori lewat variabel Produk: {produkRandom.Kategori()}");

            Console.WriteLine("\nTekan ENTER untuk menutup...");
            Console.ReadLine();
        }
    }
}