using System;
using DtoGen.Dtos;

namespace DtoGen.Console
{
    internal static class Program
    {
        private static void Main()
        {
            PersonDto person = new PersonDto
            {
                Id = 1,
                FirstName = "Ada",
                LastName = "Lovelace",
                Email = "ada@example.com"
            };

            OrderDto order = new OrderDto
            {
                OrderNumber = "SO-1001",
                CustomerId = person.Id,
                TotalAmount = 149.95m,
                Currency = "USD"
            };

            PatchPersonDto patchPerson = new PatchPersonDto
            {
                FirstName = "Augusta Ada",
                Email = "augusta.ada@example.com"
            };

            LitePersonDto litePerson = new LitePersonDto
            {
                Id = person.Id,
                FirstName = person.FirstName,
                Email = person.Email
            };

            LiteOrderDto liteOrder = new LiteOrderDto
            {
                OrderNumber = order.OrderNumber,
                CustomerId = order.CustomerId
            };

            System.Console.WriteLine("DTO sample output");
            System.Console.WriteLine($"Customer: {person.FirstName} {person.LastName} ({person.Email})");
            System.Console.WriteLine($"Order: {order.OrderNumber} for customer #{order.CustomerId}");
            System.Console.WriteLine($"Total: {order.Currency} {order.TotalAmount:F2}");
            System.Console.WriteLine($"Patch has first name: {patchPerson.FirstName.HasValue}");
            System.Console.WriteLine($"Lite customer: #{litePerson.Id} {litePerson.FirstName} ({litePerson.Email})");
            System.Console.WriteLine($"Lite order: {liteOrder.OrderNumber} for customer #{liteOrder.CustomerId}");
        }
    }
}
