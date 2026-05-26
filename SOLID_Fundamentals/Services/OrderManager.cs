using SOLID_Fundamentals.Interfaces;
using SOLID_Fundamentals.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLID_Fundamentals.Services
{
    public class OrderManager : IOrderCrud, IPaymentProcessor, IShippingProcessor,
                                IInvoiceGenerator, INotificationSender, IReportGenerator,
                                IDataExporter, IDatabaseBackup
    {
        public void CreateOrder(Order order) => Console.WriteLine("Order created");
        public void UpdateOrder(Order order) => Console.WriteLine("Order updated");
        public void DeleteOrder(int orderId) => Console.WriteLine("Order deleted");
        public void ProcessPayment(Order order) => Console.WriteLine("Payment processed");
        public void ShipOrder(Order order) => Console.WriteLine("Order shipped");
        public void GenerateInvoice(Order order) => Console.WriteLine("Invoice generated");
        public void SendNotification(Order order) => Console.WriteLine("Notification sent");
        public void GenerateReport(DateTime from, DateTime to) => Console.WriteLine("Report generated");
        public void ExportToExcel(string filePath) => Console.WriteLine("Exported to Excel");
        public void BackupDatabase() => Console.WriteLine("Database backed up");
        public void RestoreDatabase() => Console.WriteLine("Database restored");
    }
}
