using SRPOCP.Log;
using SRPOCP.Payment;
using SRPOCP.Shape;

namespace SRPOCP
{
    internal class Program
    {

        static void Main(string[] args)
        {
            IShape shape1 = new Circle(5);
            Console.WriteLine($"Area of Circle with radius 5: {shape1.Area()}");
            IShape square = new Square(4);
            Console.WriteLine($"Area of Square with side 4: {square.Area()}");

            Console.WriteLine("----------------------");
            ILogger filelogger = new FileLogger();
            Logger logger = new Logger(filelogger);
            logger.Log("This is a log message to file.");

            ILogger dbLogger = new DatebaseLogger();
            Logger logger2 = new Logger(dbLogger);
            logger2.Log("This is a log message to database.");

            Console.WriteLine("-----------------------");
            IPaymentProcessor payment1 = new PaypalPayment();
            MomoPayment payment2 = new MomoPayment();
            PaymentGetway way1 = new PaymentGetway(payment1);
            way1.MakePayment(100);
            PaymentGetway way2 = new PaymentGetway(payment2);
            way2.MakePayment(200);

        }
    }
}