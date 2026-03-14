using System.Security.Cryptography;

public class KodePos ()
{
    public int getKodePos(int index)
    {
        int[] kodePos = { 40266, 40287, 40267, 40256, 40287, 40286, 40286, 40286, 40272, 40274 };
        return kodePos[index];
    }
}

//public class Program
//{
//    public static void Main(string[] args)
//    {
//        KodePos kodePos = new KodePos();
//        string[] kelurahan = { "Batununggal", "Kujangsari", "Mengger", "Wates", "Cijaura", "Jatisari", "Margasari", "Sekejati", "Kebonwaru", "Maleer" };
//        Console.WriteLine("KODE POS KELURAHAN");
//        for (int i = 0; i < kelurahan.Length; i++)
//        {
//            Console.WriteLine(kelurahan[i] + " : " + kodePos.getKodePos(i));
//        }
//    }
//}

public class DoorMachine
{
    enum State { Terkunci, Terbuka };
    public void stateDoor()
    {
        State state = State.Terkunci;
        Console.WriteLine("Pintu Terkunci " + state.ToString());
        while (true)
        {
            Console.WriteLine();
            Console.Write("Masukkan Perintah (BukaPintu/KunciPintu): ");
            string input = Console.ReadLine();

            switch (state)
            {
                case State.Terkunci:

                    if (input == "BukaPintu")
                    {
                        Console.WriteLine("Pintu tidak terkunci.");
                        state = State.Terbuka;
                    }

                    else if (input == "KunciPintu")
                    {
                        Console.WriteLine("Pintu Terkunci.");
                    }
                    break;

                case State.Terbuka:

                    if (input == "KunciPintu")
                    {
                        Console.WriteLine("Pintu terkunci.");
                        state = State.Terkunci;
                    }
                    else if (input == "BukaPintu")
                    {
                        Console.WriteLine("Pintu tidak terkunci.");
                    }   
                    break;
                default:
                    Console.WriteLine("State tidak dikenal.");
                    break;
            }
        }
    }
}
public class Program
{

    public static void Main(string[] args)
    {
        DoorMachine machine = new DoorMachine();
        machine.stateDoor();
    }
}