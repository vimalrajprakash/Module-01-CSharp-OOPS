
using System;
using System.Collections.Generic;

namespace PaymentSystem
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("================================");
            Console.WriteLine(" E-Commerce Payment System");
            Console.WriteLine("================================");

            List<PaymentProcessor> payments =
                new List<PaymentProcessor>
                {
                    new CreditCardProcessor(2500.00m),
                    new PayPalProcessor(1500.00m)
                };

            foreach (PaymentProcessor payment in payments)
            {
                payment.ProcessPayment();
                payment.PrintReceipt();
            }

            Console.WriteLine(
                "All payments processed successfully."
            );
        }
    }
}

