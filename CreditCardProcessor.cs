
using System;

namespace PaymentSystem
{
    public class CreditCardProcessor : PaymentProcessor
    {
        public CreditCardProcessor(decimal amount)
            : base(amount)
        {
        }

        public override void ProcessPayment()
        {
            Console.WriteLine("Payment Method: Credit Card");

            Console.WriteLine("Validating credit card...");

            Console.WriteLine("Authorizing card transaction...");

            Console.WriteLine(
                $"Credit Card payment of Rs. {Amount:F2} successful."
            );
        }
    }
}
