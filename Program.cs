using System;

class Program
{
    static void Main(string[] args)
    {
        bool running = true;

        while (running)
        {
            Console.Clear();
            Console.WriteLine("=============================================");
            Console.WriteLine("    IMTIAZ GROCERY - QUEUE SIMULATOR");
            Console.WriteLine("=============================================");
            Console.WriteLine("1. M/M/1 (Poisson Arrivals / Exponential Service)");
            Console.WriteLine("2. M/G/1 (Poisson Arrivals / General Service)");
            Console.WriteLine("3. G/G/1 (General Arrivals / General Service)");
            Console.WriteLine("4. Exit");
            Console.WriteLine("---------------------------------------------");
            Console.Write("Select a model (1-4): ");

            // ?? "" lagane se CS8600 warning khatam ho gayi
            string choice = Console.ReadLine() ?? "";

            try
            {
                switch (choice)
                {
                    case "1":
                        RunMM1();
                        break;
                    case "2":
                        RunMG1();
                        break;
                    case "3":
                        RunGG1();
                        break;
                    case "4":
                        Console.WriteLine("\nExiting Imtiaz Queue System. Goodbye!");
                        running = false;
                        break;
                    default:
                        Console.WriteLine("\nInvalid selection. Press any key to try again.");
                        Console.ReadKey();
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nError: {ex.Message}");
                Console.WriteLine("Press any key to return to menu...");
                Console.ReadKey();
            }
        }
    }

    static void RunMM1()
    {
        Console.Write("Enter lambda (arrival rate): ");
        // ?? "0" lagane se CS8604 warning khatam ho gayi
        double lambda = double.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter mu (service rate): ");
        double mu = double.Parse(Console.ReadLine() ?? "0");

        MM1_Queue mm1 = new MM1_Queue(lambda, mu); // Uses existing class
        mm1.PrintResults(); 
        Pause();
    }

    static void RunMG1()
    {
        Console.Write("Enter lambda (arrival rate): ");
        double lambda = double.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter mu (service rate): ");
        double mu = double.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter service time variance: ");
        double variance = double.Parse(Console.ReadLine() ?? "0");

        MG1_Queue mg1 = new MG1_Queue(lambda, mu, variance); // Uses existing class
        mg1.PrintResults(); 
        Pause();
    }

    static void RunGG1()
    {
        Console.Write("Enter lambda (arrival rate): ");
        double lambda = double.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter mu (service rate): ");
        double mu = double.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter Ca^2 (arrival variability): ");
        double ca2 = double.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter Cs^2 (service variability): ");
        double cs2 = double.Parse(Console.ReadLine() ?? "0");

        GG1_Queue gg1 = new GG1_Queue(lambda, mu, ca2, cs2); // Uses existing class
        gg1.PrintResults(); 
        Pause();
    }

    static void Pause()
    {
        Console.WriteLine("\nPress any key to return to the main menu...");
        Console.ReadKey();
    }
}