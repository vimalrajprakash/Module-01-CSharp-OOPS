
using System;

namespace PaymentSystem
{
    public abstract class PaymentProcessor
    {
        protected decimal Amount { get; set; }

        protected PaymentProcessor(decimal amount)
        {
            Amount = amount;
        }

        public abstract void ProcessPayment();

        public void PrintReceipt()
        {
            Console.WriteLine(
                $"Receipt: Payment of Rs. {Amount:F2} completed."
            );

            Console.WriteLine("--------------------------------");
        }
    }
}
