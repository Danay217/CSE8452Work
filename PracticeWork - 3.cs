public class Order
{
    public string Item { get; set; }
    public double Price { get; set; }
}
//Оплата
public interface IPayment { void ProcessPayment(double amount); }
//Доставка
public interface IDelivery { void DeliverOrder(Order order); }
//сообщение
public interface INotification { void SendNotification(string message); }
//Расчет цены
public interface IDiscount { double Apply(double amount); }
// Реализация Оплаты
public class CreditCardPayment : IPayment
{
    public void ProcessPayment(double amount) => Console.WriteLine($"Оплата картой: {amount}");
}
// Реализация доставки
public class CourierDelivery : IDelivery
{
    public void DeliverOrder(Order order) => Console.WriteLine($"Доставка курьером: {order.Item}");
}
// Реализация сообщения
public class EmailNotification : INotification
{
    public void SendNotification(string msg) => Console.WriteLine($"Email: {msg}");
}
// Реализация цены
public class TenPercentDiscount : IDiscount
{
    public double Apply(double amount) => amount * 0.9;
}
public class OrderManager
{
    private readonly IPayment _payment;
    private readonly IDelivery _delivery;
    private readonly INotification _notification;
    public OrderManager(IPayment payment, IDelivery delivery, INotification notification)
    {
        _payment = payment;
        _delivery = delivery;
        _notification = notification;
    }
}