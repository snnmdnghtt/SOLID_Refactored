using SOLID_Fundamentals.Models;
using SOLID_Fundamentals.Services;

namespace SOLID_Refactored
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Проверка ISP (CustomerPortal не имеет лишних методов)
            var customerPortal = new CustomerPortal();
            customerPortal.CreateOrder(new Order { Id = 1 });
            customerPortal.SendNotification(new Order { Id = 1 });

            // 2. Проверка DIP (зависимости через конструктор)
            var emailService = new EmailService();
            var smsService = new SmsService();
            var orderService = new OrderService(emailService, smsService);
            var testOrder = new Order { CustomerEmail = "test@example.com", CustomerPhone = "+123456789" };
            orderService.PlaceOrder(testOrder);

            // 3. Проверка OCP (скидки)
            var discountCalc = new DiscountCalculator();
            var discount = discountCalc.CalculateDiscount("VIP", 1000m);
            Console.WriteLine($"VIP discount: {discount}");

            var shippingCost = discountCalc.CalculateShippingCost("Express", 10, "USA");
            Console.WriteLine($"Shipping cost: {shippingCost}");

            // 4. Проверка LSP (банковские счета)
            SavingsAccount savings = new SavingsAccount();
            savings.Deposit(500);
            CheckingAccount checking = new CheckingAccount();
            checking.Deposit(200);

            var bank = new BankService();
            bank.ProcessWithdrawal(savings, 50);
            bank.ProcessWithdrawal(checking, 300);

            // 5. Проверка SRP (OrderProcessor)
            var repository = new OrderRepository();
            var paymentService = new PaymentService();
            var inventoryService = new InventoryService();
            var emailNotifier = new EmailNotifier();
            var logger = new DatabaseLogger();
            var receiptGenerator = new ReceiptGenerator();

            var orderProcessor = new OrderProcessor(repository, paymentService, inventoryService,
                                                     emailNotifier, logger, receiptGenerator);

            var newOrder = new Order { Id = 999, TotalAmount = 150, PaymentMethod = "CreditCard", Items = new() { "Item1" }, CustomerEmail = "buyer@example.com" };
            repository.Add(newOrder);
            orderProcessor.ProcessOrder(999);

            Console.ReadKey();
        }
    }
}