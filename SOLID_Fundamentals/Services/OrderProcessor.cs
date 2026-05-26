using SOLID_Fundamentals.Interfaces;
using SOLID_Fundamentals.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLID_Fundamentals.Services
{
    public class OrderRepository
    {
        private List<Order> orders = new();

        public void Add(Order order)
        {
            orders.Add(order);
            Console.WriteLine($"Order {order.Id} added");
        }

        public Order? GetById(int orderId)
        {
            return orders.FirstOrDefault(o => o.Id == orderId);
        }
    }

    public class PaymentService
    {
        public void ProcessPayment(string paymentMethod, decimal amount)
        {
            Console.WriteLine($"Payment {paymentMethod}: {amount}");
        }
    }

    public class InventoryService
    {
        public void UpdateInventory(List<string> items)
        {
            Console.WriteLine("Inventory updated");
        }
    }

    public class EmailNotifier : IEmailService
    {
        public void SendEmail(string to, string subject, string body)
        {
            Console.WriteLine($"Email to {to}: {subject}");
        }
    }

    public class DatabaseLogger
    {
        public void Log(string message)
        {
            Console.WriteLine($"Log: {message}");
        }
    }

    public class ReceiptGenerator
    {
        public void Generate(Order order)
        {
            Console.WriteLine($"Receipt for order {order.Id}");
        }
    }

    public class OrderProcessor
    {
        private readonly OrderRepository _repository;
        private readonly PaymentService _paymentService;
        private readonly InventoryService _inventoryService;
        private readonly IEmailService _emailNotifier;
        private readonly DatabaseLogger _logger;
        private readonly ReceiptGenerator _receiptGenerator;

        public OrderProcessor(OrderRepository repository, PaymentService paymentService,
                              InventoryService inventoryService, IEmailService emailNotifier,
                              DatabaseLogger logger, ReceiptGenerator receiptGenerator)
        {
            _repository = repository;
            _paymentService = paymentService;
            _inventoryService = inventoryService;
            _emailNotifier = emailNotifier;
            _logger = logger;
            _receiptGenerator = receiptGenerator;
        }

        public void ProcessOrder(int orderId)
        {
            var order = _repository.GetById(orderId);
            if (order == null)
            {
                Console.WriteLine("Order not found");
                return;
            }

            if (order.TotalAmount <= 0)
            {
                Console.WriteLine("Invalid order amount");
                return;
            }

            _paymentService.ProcessPayment(order.PaymentMethod, order.TotalAmount);
            _inventoryService.UpdateInventory(order.Items);
            _emailNotifier.SendEmail(order.CustomerEmail, "Order processed", $"Order {orderId} processed");
            _logger.Log($"Order {orderId} processed at {DateTime.Now}");
            _receiptGenerator.Generate(order);
        }
    }
}