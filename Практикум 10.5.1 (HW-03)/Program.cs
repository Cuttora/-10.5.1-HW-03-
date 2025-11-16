namespace Практикум_10._5._1__HW_03_
{
    public interface ILogger
    {
        void Event(string message);
        void Error(string message);
    }
    public class Logger : ILogger
    {
        public void Error(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(message);
        }

        public void Event(string message)
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine(message);
        }
    }
    public interface ISum
    {
        void Sum(double firstValue, double secondValuey);
    }

    public class realization : ISum
    {
        ILogger logger { get;}
        public realization(ILogger logger)
        {
            this.logger = logger;
        }


        public void Sum(double firstValue, double secondValue)
        {
            
            logger.Event("Калькулятор считает....");
            Thread.Sleep(2000);
            var result = firstValue + secondValue;
            Console.WriteLine("Сумма: " + result);
        }
        public void ShowError()
        {
            logger.Error("Некорректно введено значение/значения!!!");
        }
    }
    internal class Program
    {
        static ILogger logger { get; set; }
        static void Main(string[] args)
        {
            double firstvalue;
            double secondvalue;

            logger = new Logger();
            realization sum = new realization(logger);

            try
            {
                Console.WriteLine("Введите первое значение: ");
                bool Checkfirstvalue = double.TryParse(Console.ReadLine(), out firstvalue);

                Console.WriteLine("Введите второе значение: ");
                bool Checksecondvalue = double.TryParse(Console.ReadLine(), out secondvalue);


                if (Checkfirstvalue == false || Checksecondvalue == false)
                {
                    sum.ShowError();
                }
                else
                {
                    sum.Sum(firstvalue, secondvalue);
                }
            }
            catch (Exception e)
            {

                Console.WriteLine(e.Message);
            }
            
                


            
        }
    }
}
