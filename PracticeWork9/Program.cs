using PracticeWork9;
using System.Diagnostics.Metrics;
using System.Globalization;
using System.Text;

internal static class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("uk-UA");
        CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("uk-UA");

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("Оберіть завдання:");
            Console.WriteLine("1 - Завдання 1");
            Console.WriteLine("2 - Завдання 2");
            Console.WriteLine("3 - Завдання 3");
            Console.WriteLine("0 - Вихід");
            Console.Write("Ваш вибір: ");

            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    RunTask1();
                    break;

                case "2":
                    RunTask2();
                    break;

                case "3":
                    RunTask3();
                    break;

                case "0":
                    Console.WriteLine("Програму завершено.");
                    return;

                default:
                    Console.WriteLine("Невірний вибір.");
                    break;
            }
        }
    }

    static void RunTask1()
    {
        IceRink rink1 = new IceRink("Велика ковзанка", -3);
        IceRink rink2 = new IceRink("Мала ковзанка", -5);

        Chiller chiller = new Chiller();
        IceMaster iceMaster = new IceMaster();

        rink1.IceSoftened += chiller.IncreasePower;

        rink1.IceSoftened += iceMaster.HandleSoftIce;
        rink2.IceSoftened += iceMaster.HandleSoftIce;

        Console.WriteLine("=== Вимірювання температури ===");

        rink1.Measure(-4);
        rink2.Measure(-6);

        rink1.Measure(-2);
        rink2.Measure(-4);

        rink1.IceSoftened -= iceMaster.HandleSoftIce;

        Console.WriteLine("\n=== Після відписки ===");

        rink1.Measure(-1);
        rink2.Measure(-3);
    }

    static void RunTask2()
    {
        IceRink rink = new IceRink("Головна ковзанка", -3);

        Resurfacer resurfacer = new Resurfacer();
        SkaterCounter counter = new SkaterCounter();

        rink.SessionStarting += resurfacer.CheckReadiness;
        rink.SessionStarted += counter.CountSkaters;
        rink.SessionStarted += Scoreboard.DisplaySession;

        resurfacer.Working = false;
        rink.StartSession("Діти", 15);

        resurfacer.Working = true;
        rink.StartSession("Дорослі", 20);

        resurfacer.Working = false;
        rink.StartSession("Студенти", 25);

        resurfacer.Working = false;
        rink.StartSession("Спортсмени", 10);

        Console.WriteLine($"Загальна кількість ковзанярів: {counter.TotalSkaters}");
    }

    static void RunTask3()
    {
        IceRink hockey = new HockeyRink("Хокейна арена", -3, 6);

        hockey.SessionStarted += Scoreboard.DisplaySession;

        using (CoachApp coach = new CoachApp(hockey))
        {
            Console.WriteLine(
                $"Кількість обробників усередині using: " +
                $"{hockey.SessionStartedSubscribers}");

            hockey.StartSession("Хокеїсти", 20);
            hockey.StartSession("Юніори", 15);
        }

        Console.WriteLine(
            $"Кількість обробників після using: " +
            $"{hockey.SessionStartedSubscribers}");

        hockey.StartSession("Професіонали", 30);
    }
}
