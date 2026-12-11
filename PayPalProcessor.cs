
using System;

namespace PaymentSystem
{
    public class PayPalProcessor : PaymentProcessor
    {
        public PayPalProcessor(decimal amount)
            : base(amount)
        {
        }

        public override void ProcessPayment()
        {
            Console.WriteLine("Payment Method: PayPal");

            Console.WriteLine("Checking PayPal login...");

            Console.WriteLine("Verifying PayPal account...");

            Console.WriteLine(
                $"PayPal payment of Rs. {Amount:F2} successful."
            );
        }
    }
}
