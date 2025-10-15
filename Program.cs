namespace SRP_OCP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ILogger fileLogger = new FileLogger();
            ILogger databaseLogger = new DatabaseLogger();

            Logger fileLoggerClient = new Logger("file_log.txt");
            Logger databaseLoggerClient = new Logger("database_log.txt");

            fileLoggerClient.Log("This is a file log message.");
            databaseLoggerClient.Log("This is a database log message.");

            PaymentGateway paymentGateway = new PaymentGateway(new PayPalPayment());
            paymentGateway.MakePayment(100);

            while (true)
            {
                Console.WriteLine("\n=== SELECT A SHAPE ===");
                Console.WriteLine("1. Square");
                Console.WriteLine("2. Rectangle");
                Console.WriteLine("3. Circle");
                Console.WriteLine("4. Triangle");
                Console.WriteLine("5. Rhombus");
                Console.WriteLine("6. Parallelogram");
                Console.WriteLine("7. Trapezoid");
                Console.WriteLine("0. Exit");
                Console.Write("Enter your choice: ");

                string choice = Console.ReadLine();
                IShape shape = null;

                switch (choice)
                {
                    case "1":
                        Console.Write("Enter side length: ");
                        shape = new Square(double.Parse(Console.ReadLine()));
                        break;

                    case "2":
                        Console.Write("Enter width: ");
                        double w = double.Parse(Console.ReadLine());
                        Console.Write("Enter height: ");
                        double h = double.Parse(Console.ReadLine());
                        shape = new Rectangle(w, h);
                        break;

                    case "3":
                        Console.Write("Enter radius: ");
                        shape = new Circle(double.Parse(Console.ReadLine()));
                        break;

                    case "4":
                        Console.Write("Enter base: ");
                        double b = double.Parse(Console.ReadLine());
                        Console.Write("Enter height: ");
                        shape = new Triangle(b, double.Parse(Console.ReadLine()));
                        break;
                    case "5":
                        Console.Write("Enter diagonal 1: ");
                        double d1 = double.Parse(Console.ReadLine());
                        Console.Write("Enter diagonal 2: ");
                        shape = new Rhombus(d1, double.Parse(Console.ReadLine()));
                        break;
                    case "6":
                        Console.Write("Enter base: ");
                        double baseLength = double.Parse(Console.ReadLine());
                        Console.Write("Enter height: ");
                        shape = new Parallelogram(baseLength, double.Parse(Console.ReadLine()));
                        break;
                    case "7":
                        Console.Write("Enter base 1: ");
                        double base1 = double.Parse(Console.ReadLine());
                        Console.Write("Enter base 2: ");
                        double base2 = double.Parse(Console.ReadLine());
                        Console.Write("Enter height: ");
                        shape = new Trapezoid(base1, base2, double.Parse(Console.ReadLine()));
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Invalid choice!");
                        continue;
                }

                Console.WriteLine($"--> {shape.ShapeName} | Area = {shape.Area()}\n");
            }
        }
    }
}
