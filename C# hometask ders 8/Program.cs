using System.Text;

namespace C__hometask_ders_8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Academy academy = new Academy { Name = "Step Academy" };

            while (true)
            {
                Console.WriteLine($"\n=== {academy.Name} ===");
                Console.WriteLine("1. Yeni group yarat");
                Console.WriteLine("2. Bütün group-ları göster");
                Console.WriteLine("0. Çıxış");

                Console.Write("Seçim: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        academy.CreateGroup();
                        break;
                    case "2":
                        academy.ShowGroups();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Yanlış seçim!");
                        break;
                }
            }
        }
    }
}
