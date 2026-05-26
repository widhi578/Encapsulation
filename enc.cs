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
    }
}