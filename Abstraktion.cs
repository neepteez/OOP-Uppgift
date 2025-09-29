using OOP_Uppgift; 
namespace OOP_Uppgift
{
    // Abstrakt basklass 
    public abstract class PaymentMethod
    {
        // Abstrakt metod - måste implementeras i subklasser
        public abstract void Pay(decimal amount);
    }

    // Konkret klass för CreditCard
    public class CreditCard : PaymentMethod
    {
        public override void Pay(decimal amount)
        {
            Console.WriteLine($"Betalar {amount} kr med kreditkort.");
        }
    }

    // Konkret klass för PayPal
    public class PayPal : PaymentMethod
    {
        public override void Pay(decimal amount)
        {
            Console.WriteLine($"Betalar {amount} kr med PayPal.");
        }
    }
}










