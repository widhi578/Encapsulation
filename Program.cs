using System;
using System.Collections.Generic;

// File 1 untuk simpan data log dengan berbagai tingkat akses
public class PenyimpanLog
{
    // 1. Public
    public string NamaServer = "Server Log Web Jaringan";

    // 2. Private
    private string KunciEnkripsiLog = "Admin123";

    // 3. Protected
    protected List<string> DaftarLog = new List<string>();

    public void CatatLog(string ipAddress, string status)
    {
        DaftarLog.Add($"IP: {ipAddress} - Status: {status}");
    }
}