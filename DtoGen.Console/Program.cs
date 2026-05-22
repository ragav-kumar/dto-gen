using System;
using DtoGen.Dtos;

namespace DtoGen.Console
{
    internal static class Program
    {
        private static void Main()
        {
            PersonDto person = new PersonDto(
                id: 1,
                firstName: "Ada",
                lastName: "Lovelace",
                email: "ada@example.com");

            OrderDto order = new OrderDto(
                orderNumber: "SO-1001",
                customerId: person.Id,
                totalAmount: 149.95m,
                currency: "USD");

            System.Console.WriteLine("DTO sample output");
            System.Console.WriteLine($"Customer: {person.FullName} ({person.Email})");
            System.Console.WriteLine($"Order: {order.OrderNumber} for customer #{order.CustomerId}");
            System.Console.WriteLine($"Total: {order.Currency} {order.TotalAmount:F2}");
        }
    }
}
