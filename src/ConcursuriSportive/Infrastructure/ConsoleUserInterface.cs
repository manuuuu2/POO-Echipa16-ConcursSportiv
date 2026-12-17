using System.Globalization;

namespace ConcursuriSportive;

public class ConsoleUserInterface : IUserInterface
{
    public ConsoleUserInterface()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
    }

    public void Afiseaza(string text)
    {
        Console.WriteLine(text);
    }

    public string CitesteText(string eticheta)
    {
        while (true)
        {
            Console.Write($"{eticheta}: ");
            string text = Console.ReadLine() ?? "";

            if (!string.IsNullOrWhiteSpace(text))
                return text.Trim();

            Console.WriteLine("Câmpul nu poate fi gol.");
        }
    }

    public int CitesteNumar(string eticheta)
    {
        while (true)
        {
            Console.Write($"{eticheta}: ");
            int numar;

            if (int.TryParse(Console.ReadLine(), out numar))
                return numar;

            Console.WriteLine("Introdu un număr întreg.");
        }
    }

    public DateTime CitesteData(string eticheta)
    {
        while (true)
        {
            Console.Write($"{eticheta}: ");
            DateTime data;

            if (DateTime.TryParseExact(Console.ReadLine(), "dd.MM.yyyy HH:mm",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out data))
                return data;

            Console.WriteLine("Format greșit. Exemplu: 25.01.2027 10:30");
        }
    }
}
