// OCP(Open/Closed Principle)
// Software entities should be open for extension, 
// but closed for modification

// Payment Processor
// 1. credit card
// 2. PayPal

class PaymentProcessor
{
    public virtual void ProcessPayment(double amount){}
}

class CreditCardPaymentProcessor: PaymentProcessor
{
    public override void ProcessPayment(double amount)
    {
        Console.WriteLine($"Processing credit card payment of ${amount}");
    }
}

class PayPalPaymentProcessor: PaymentProcessor
{
    public override void ProcessPayment(double amount)
    {
        Console.WriteLine($"Processing paypal payment of ${amount}");
    }
}
