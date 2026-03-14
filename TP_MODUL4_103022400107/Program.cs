public class KodePos ()
{
    public int getKodePos(int index)
    {
        int[] kodePos = { 40266, 40287, 40267, 40256, 40287, 40286, 40286, 40286, 40272, 40274 };
        return kodePos[index];
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        KodePos kodePos = new KodePos();
        string[] kelurahan = { "Batununggal", "Kujangsari", "Mengger", "Wates", "Cijaura", "Jatisari", "Margasari", "Sekejati", "Kebonwaru", "Maleer" };
        Console.WriteLine("KODE POS KELURAHAN");
        for (int i = 0; i < kelurahan.Length; i++)
        {
            Console.WriteLine(kelurahan[i] + " : " + kodePos.getKodePos(i));
        }
    }
}
