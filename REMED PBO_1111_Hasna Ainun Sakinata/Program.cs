using System;
using System.Collections.Generic;

abstract class PesananKopi
{
    private string namaPelanggan;
    private string nomorAntrian;
    private string menuKopi;

    public string NamaPelanggan
    {
        get { return namaPelanggan; }
        set { namaPelanggan = value; }
    }
    public string NomorAntrian
    {
        get { return nomorAntrian; }
        set { nomorAntrian = value; }
    }
    public string MenuKopi
    {
        get { return menuKopi; }
        set { menuKopi = value; }
    }

    public PesananKopi(string NamaPelanggan, string NomorAntrian, string MenuKopi)
    {
        namaPelanggan = NamaPelanggan;
        nomorAntrian = NomorAntrian;
        menuKopi = MenuKopi;
    }

    public void tampilInfo()
    {
        Console.WriteLine($"Nama: {namaPelanggan} | No: {nomorAntrian} | Menu: {menuKopi}");
    }

    public abstract int hitungTotalBayar(int jumlahCup);
}

class PesananDineIn : PesananKopi
{
    public int hargaPerCup;

    public PesananDineIn(string NamaPelanggan, string NomorAntrian, string MenuKopi, int HargaPerCup)
        : base(NamaPelanggan, NomorAntrian, MenuKopi)
    {
        hargaPerCup = HargaPerCup;
    }

    // rumus: jumlahCup x hargaPerCup
    public override int hitungTotalBayar(int jumlahCup)
    {
        return jumlahCup * hargaPerCup;
    }
}

class PesananTakeAway : PesananKopi
{
    public int hargaPerCup;
    public int biayaKemasan;

    public PesananTakeAway(string NamaPelanggan, string NomorAntrian, string MenuKopi, int HargaPerCup, int BiayaKemasan)
        : base(NamaPelanggan, NomorAntrian, MenuKopi)
    {
        hargaPerCup = HargaPerCup;
        biayaKemasan = BiayaKemasan; 
    }

    // rumus: (jumlahCup x hargaPerCup) + biayaKemasan
    public override int hitungTotalBayar(int jumlahCup)
    {
        return (jumlahCup * hargaPerCup) + biayaKemasan;
    }
}

class RiwayatTransaksi
{
    private List<string> daftarTransaksi = new List<string>();

    public void tambahTransaksi(string jenisPesanan, int jumlahCup, string tanggalBeli)
    {
        daftarTransaksi.Add($"{jenisPesanan} | {jumlahCup} cup | {tanggalBeli}");
    }

    public void cetakRiwayat()
    {
        for (int i = 0; i < daftarTransaksi.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {daftarTransaksi[i]}");
        }
    }
}

class Program
{
    static void Main()
    {
        PesananTakeAway pt = new PesananTakeAway("Siti", "A01", "Latte", 25000, 3000);
        pt.tampilInfo();
        Console.WriteLine($"Total: Rp {pt.hitungTotalBayar(2)}");

        RiwayatTransaksi riwayat = new RiwayatTransaksi();
        riwayat.tambahTransaksi("Take Away", 2, "11-10-2025");
        riwayat.cetakRiwayat();
    }
}