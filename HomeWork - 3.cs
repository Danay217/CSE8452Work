//1
public class Order

{
    public string ProductName { get; set; }

    public int Quantity { get; set; }

    public double Price { get; set; }
    public class CalculateTotalPricOrder
    {
        public double CalculateTotalPrice(Order order)
        {
            // Рассчет стоимости с учетом скидок

            return order.Quantity * order.Price * 0.9;
        }
    }
    public class ProcessPaymentOrder
    {
        public void ProcessPayment(string paymentDetails)

        {
            // Логика обработки платежа
            Console.WriteLine("Payment processed using: " + paymentDetails);
        }
    }
    public class SendConfirmationEmailOrder
    {
        public void SendConfirmationEmail(string email)
    {
            // Логика отправки уведомления
            Console.WriteLine("Confirmation email sent to: " + email);
    }
}
}
//2
public class Employee
{
    public string Name { get; set; }
    public double BaseSalary { get; set; }
}
public interface IEmployeeSalaryCalculator
{
    double CalculateSalary(Employee Employee);
}
public class PermanentSalaryCalculator : IEmployeeSalaryCalculator
{
    public double CalculateSalary(Employee Employee) => Employee.BaseSalary * 1.2;
}
public class ContractSalaryCalculator : IEmployeeSalaryCalculator
{
    public double CalculateSalary(Employee Employee) => Employee.BaseSalary * 1.1;
}
public class InternSalaryCalculator : IEmployeeSalaryCalculator
{
    public double CalculateSalary(Employee Employee) => Employee.BaseSalary * 0.8;
}
public class FreelancerSalaryCalculator : IEmployeeSalaryCalculator
{
    public double CalculateSalary(Employee Employee) => Employee.BaseSalary * 1.0;
}
//3
public interface IPrinter
{
    void Print(string content);
}
public interface IScan
{
    void Scan(string content);
}
public interface IFax
{
    void Fax(string content);
}

public class AllInOnePrinter : IPrinter,IScan,IFax
{
    public void Print(string content)
    {
        Console.WriteLine("Printing: " + content);
    }
    public void Scan(string content)
    {
        Console.WriteLine("Scanning: " + content);
    }
    public void Fax(string content)
    {
        Console.WriteLine("Faxing: " + content);
    }
}
public class OnlyPrinter : IPrinter

{
    public void Print(string content)
    {
        Console.WriteLine("Printing: " + content);
    }
}
public class OnlyScan : IScan

{
    public void Scan(string content)
    {
        Console.WriteLine("Scanning: " + content);
    }
}
public class OnlyFax : IFax

{
    public void Fax(string content)
    {
        Console.WriteLine("Faxing: " + content);
    }
}
//4
public interface ISender
{
    void Send(string message);
}
public class EmailSender : ISender
{
    public void Send(string message) => Console.WriteLine($"Email: {message}");
}
public class SmsSender : ISender
{
    public void Send(string message) => Console.WriteLine($"SMS: {message}");
}
public class TelegramSender : ISender
{
    public void Send(string message) => Console.WriteLine($"Telegram: {message}");
}
public class NotificationService
{
    private readonly ISender _sender;
    public NotificationService(ISender sender)
    {
        _sender = sender;
    }
    public void Send(string message) => _sender.Send(message);
}
