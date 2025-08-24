using Global.BaseForms;
using InternalDatabase.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Global.Helper
{
    public class OrderGlobleServices
    {


        public static InvoiceType GetInvoiceTypeFromDocumentType(string documentType)
        {
            switch (documentType.ToUpper())
            {
                case "I":
                    return InvoiceType.Invoice;
                case "C":
                    return InvoiceType.CreditNote;
                case "D":
                    return InvoiceType.DebitNote;
                case "S":
                    return InvoiceType.Receipt;
                case "R":
                    return InvoiceType.ReturnReceipt;
                case "EI":
                    return InvoiceType.ExportInvoice;
                case "EC":
                    return InvoiceType.ExportCreditNote;
                case "ED":
                    return InvoiceType.ExportDebitNote;
                case "RWR":
                    return InvoiceType.ReturnReceiptWithoutReference;

                default:
                    return InvoiceType.Invoice;

            }
        }
        public static OrderSanded GetOrderSandedBySubmissionId(string submissionId)
        {
            if (string.IsNullOrWhiteSpace(submissionId))

                return OrderSanded.NotSent;
            else
                return OrderSanded.Sanded;
        }
        public static OrderType GetOrderType(string ReceiverId)
        {

            if (ReceiverId == StaticData.Configuration.IssuerId)
            {
                return OrderType.Purchase;
            }
            else
            {
                return OrderType.Sale;
            }
        }

        public static InvoiceStatus GetInvoicePostedStaus(string status)
        {
            if (string.IsNullOrWhiteSpace(status)) return InvoiceStatus.NotAsync;
            switch (status.ToLower())
            {
                case "valid":
                    return InvoiceStatus.Valid;
                case "submitted":
                    return InvoiceStatus.Submitted;
                case "invalid":
                    return InvoiceStatus.Invalid;
                case "cancelled":
                    return InvoiceStatus.Cancelled;
                case "rejected":
                    return InvoiceStatus.Rejected;

                default:
                    return InvoiceStatus.NotAsync;

            }
        }

        public static async Task<Customer> CheckIfCustomer(Customer _customer)
        {
            Customer c = Session.Customers.FirstOrDefault(x => x.RegistrationNumber == _customer.RegistrationNumber && x.Name == _customer.Name);
            if (c != null)
            {
                return c;
            }
            else
            {

                c = Session.Customers.LastOrDefault();
                int internalId = 1;
                if (c != null)
                {
                    internalId = c.Id + 1;
                }
                c = new Customer
                {
                    CustomerType = _customer.CustomerType,
                    InternalId = internalId.ToString(),
                    Name = _customer.Name,
                    RegistrationNumber = _customer.RegistrationNumber,
                    Governate = _customer.Governate,
                    Street = _customer.Street,
                    Email = _customer.Email,
                    RegionCity = _customer.RegionCity,
                    BuildingNumber = _customer.BuildingNumber,
                    Country = _customer.Country,
                    Phone = _customer.Phone,
                    RowStatus = RowStatus.Active,

                };
                await Session.UnitOfWork.Customer.Add(c);
                Session.Customers.Add(c);
                return c;
            }
        }

        public static CustomerType GetCustomerType(string customerType)
        {
            switch (customerType.ToLower())
            {
                case "p":
                    return CustomerType.Person;
                case "b":
                    return CustomerType.Business;
                case "f":
                    return CustomerType.Foreigner;

                default:
                    return CustomerType.Person;
            }
        }
        public static async Task<Product> CheckIfProduct(string ProductName, string ItemCode, string internalCode)
        {
            var product = Session.Products.FirstOrDefault(x => x.Name == ProductName);
            if (product == null)
            {
                product = Session.Products.Where(x => !string.IsNullOrWhiteSpace(x.InternalId)).FirstOrDefault(x => x.InternalId == internalCode);
            }
            if (product == null)
            {
                product = Session.Products.Where(x => !string.IsNullOrWhiteSpace(x.InternalId)).FirstOrDefault(x => x.ItemCode == ItemCode);
            }

            if (product != null)
            {

                return product;
            }

            product = new Product
            {
                Name = ProductName,
                DescaraptionEnglish = ProductName,
                InternalId = internalCode,
                Price = 50,
                ItemCode = ItemCode,
                UnitCode = Validations.CheckUnitType(""),
            };
            await Session.UnitOfWork.Product.Add(product);
            Session.Products.Add(product);
            return product;
        }

        public static async Task<List<Order>> CreateOrderFormDocumentSummary(params DocumentSummaryModel[] documentSummary)
        {
            var lstofOrders = new List<Order>();

            foreach (var item in documentSummary)
            {
                var order = await Session.UnitOfWork.Order.GetFirst(x => x.InvoiceId == item.InvoiceId && x.UUId == item.UUID && x.SubmissionUUID == item.SubmissionUUID && x.Status != InvoiceStatus.Valid);

                if (order == null) continue;
                order.OrderSanded = OrderSanded.Sanded;
                order.Status = item.Status;
                order.DateTimeIssued = item.DateTimeIssued;
                lstofOrders.Add(order);

            }

            return lstofOrders;

        }
        public async static Task<List<Order>> UpdateOrders(params Order[] orders)
        {
            var lstOrders = orders.ToList();
            await Session.UnitOfWork.Order.Update(lstOrders);
            return lstOrders;
        }

        public async static Task<List<Order>> GetOrdersByDate(DateTime from, DateTime To)
        {
            var lstOrders = await Session.UnitOfWork.Order.GetBy(x => (x.Status == InvoiceStatus.Valid || x.Status == InvoiceStatus.Submitted) && (x.Date.Date >= from.Date && x.Date.Date <= To.Date));
            return lstOrders.ToList();
        }
    }
}
