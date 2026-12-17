using System.Globalization;

namespace Payment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SalaryCalculator calculator = new SalaryCalculator();

            while (true)
            {
                Console.Write("Введите количество отработанных часов за день (или exit): ");
                string hoursWorked = Console.ReadLine();

                if (hoursWorked.Trim().ToLower() == "exit")
                    break;

                // БАГ: используется int.TryParse вместо double.TryParse()
                // if (!double.TryParse(hoursWorked, out double hours)) было

                if (!double.TryParse(hoursWorked.Replace(',', '.'), out double hours))
                {
                    Console.WriteLine("Ошибка! Введите количество часов числом или команду exit\n");
                    continue;
                }

                SalaryResult result = calculator.Calculate(hours);

                if (result.IsSuccess)
                {
                    Console.WriteLine($"Оплата по норме: {result.RegularPay} руб");
                    Console.WriteLine($"Оплата за переработку: {result.OvertimePay} руб");
                    Console.WriteLine($"Итого к выплате: {result.TotalPay} руб\n");
                }
                else
                {
                    Console.WriteLine($"Ошибка! {result.ErrorMsg}\n");
                }
            }
        }
    }
}
