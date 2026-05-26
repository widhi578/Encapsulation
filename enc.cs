using System;

// File 2 untuk menampilkan data log dengan berbagai tingkat akses

public class PenampilLog : PenyimpanLog
{
    public void TampilkanKeLayar()
    {
        // memanggil data public dari file sebelah
        Console.WriteLine($"=== LAPORAN DARI: {NamaServer} ===\n");

        // memanggil data protected dari file sebelah
        if (DaftarLog.Count == 0)
        {
            Console.WriteLine("Belum ada data lalu lintas web.");
        }
        else
        {
            foreach (string log in DaftarLog)
            {
                Console.WriteLine(log);
            }
        }
        Console.WriteLine("\n=============================================");
    }

    public void HapusRiwayatLog(string KunciEnkripsiLog)
    {
        Console.WriteLine("[MEMPROSES...] Mencoba menghapus riwayat log...");

        // meminta bantuan class induk (Program 1) untuk mengecek sandi
        if (VerifikasiAdmin(KunciEnkripsiLog) == true)
        {
            DaftarLog.Clear(); // hapus log (Karena protected, ini diizinkan)
            Console.WriteLine("[SUKSES] Akses Diterima! Seluruh riwayat log telah dihapus.");
        }
        else
        {
            Console.WriteLine("[DITOLAK] Sandi Salah! Anda tidak memiliki izin untuk menghapus log.");
        }
    }
}

class Program
{
    static void Main()
    {
        // membuat alat penampil
        PenampilLog aplikasiPenampil = new PenampilLog();

        // mengisi data
        aplikasiPenampil.CatatLog("192.168.10.1", "Akses Diterima");
        aplikasiPenampil.CatatLog("10.5.5.22", "Akses Diterima");
        aplikasiPenampil.CatatLog("203.0.113.1", "BLOKIR - Serangan Cyber!");

        // menampilkan data
        aplikasiPenampil.TampilkanKeLayar();

        Console.WriteLine();
        Console.WriteLine("=== VERIFIKASI HAPUS DATA LOG ===");
        Console.Write("Masukkan sandi admin untuk hapus log: ");
        string inputSandi = Console.ReadLine();
        
        // mencoba hapus data
        aplikasiPenampil.HapusRiwayatLog(inputSandi);

        Console.ReadKey();
    }
}