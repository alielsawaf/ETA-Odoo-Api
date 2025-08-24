using EInvoice.SDK.Model.Request;
using Global.Helper;
using InternalDatabase.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EInvoice.Services
{
    public class OrderServices : OrderGlobleServices
    {

        public static async Task SaveOrder(List<Document> documents, string submissionId, string UUId = "", string Status = "", List<SDK.Model.Response.ResponseAfterSend.AcceptedDocument> acceptedDocument = null)
        {
            List<Order> lstOrders = new List<Order>();
            foreach (var document in documents)
            {
                if (acceptedDocument != null)
                {
                    var one = acceptedDocument.FirstOrDefault(x => x.internalId == document.internalID);
                    if (one != null)
                    {
                        UUId = one.uuid;
                    }
                }
                InvoiceStatus invoiceStatus = GetInvoicePostedStaus(Status);
                var date = Convert.ToDateTime(document.dateTimeIssued);
                var invoiceType = GetInvoiceTypeFromDocumentType(document.documentType);
                var order = await Session.UnitOfWork.Order.GetFirst(x => x.Date == date && x.InvoiceType == invoiceType && x.InvoiceId == document.internalID, "Orderdetails");
                if (order != null && order.Status == InvoiceStatus.Valid && (invoiceStatus != InvoiceStatus.Cancelled || invoiceStatus != InvoiceStatus.Rejected))
                {

                    continue;
                }
                else
                {
                    if (order != null)
                    {
                        try
                        {
                            await Session.UnitOfWork.Order.DeletePhysical(order);

                        }
                        catch
                        {
                            await Session.UnitOfWork.Order.Delete(order);
                            await Session.UnitOfWork.OrderDetail.Delete(order.Orderdetails.ToList());

                            order = null;

                        }
                    }
                    Order newOrder = await CreateOrder(order, Status, submissionId, UUId, document, invoiceType);

                    lstOrders.Add(newOrder);
                }

            }

            await Session.UnitOfWork.Order.Add(lstOrders);

        }

        private async static Task<Order> CreateOrder(Order order, string Status, string submissionId, string UUId, Document document, InvoiceType invoiceType)
        {
            var currecyCode = document.invoiceLines.FirstOrDefault().unitValue.currencySold;
            decimal TotalTax = document.taxTotals.Where(x => x.taxType != "T4").Sum(x => x.amount) - document.taxTotals.Where(x => x.taxType == "T4").Sum(x => x.amount);
            decimal TotalDiscount = document.totalDiscountAmount + document.extraDiscountAmount + document.totalItemsDiscountAmount;
            InvoiceStatus invoiceStatus = GetInvoicePostedStaus(Status);
            var orderSanded = GetOrderSandedBySubmissionId(submissionId);
            List<OrderDetail> lines = await CreateLines(document);
            var orderType = GetOrderType(document.receiver.id);

            string receiverId, receiverName, receiverType, buildingNumber, country, governate, regionCity, street;
            if (orderType == OrderType.Sale)
            {
                receiverId = document.receiver.id;
                receiverName = document.receiver.name;
                receiverType = document.receiver.type;
                buildingNumber = document.receiver.address.buildingNumber;
                country = document.receiver.address.country;
                governate = document.receiver.address.governate;
                regionCity = document.receiver.address.regionCity;
                street = document.receiver.address.street;
            }
            else
            {
                receiverId = document.issuer.id;
                receiverName = document.issuer.name;
                receiverType = document.issuer.type;
                buildingNumber = document.issuer.address.buildingNumber;
                country = document.issuer.address.country;
                governate = document.issuer.address.governate;
                regionCity = document.issuer.address.regionCity;
                street = document.issuer.address.street;
            }
            Customer Customer = new Customer
            {
                Name = receiverName,
                RegistrationNumber = receiverId,
                CustomerType = GetCustomerType(receiverType),
                BuildingNumber = buildingNumber,
                Country = country,
                Governate = governate,
                RegionCity = regionCity,
                Street = street,


            };

            Customer = await CheckIfCustomer(Customer);

            Delivery delivery = null;
            if (document.delivery != null)
            {
                delivery = new Delivery
                {
                    terms = document.delivery.terms,
                    approach = document.delivery.approach,
                    countryOfOrigin = document.delivery.countryOfOrigin,
                    dateValidity = document.delivery.dateValidity,
                    exportPort = document.delivery.exportPort,
                    grossWeight = document.delivery.grossWeight,
                    netWeight = document.delivery.netWeight,
                    packaging = document.delivery.packaging,

                };

            }
            else
            {
                delivery = new Delivery
                {
                    terms = "",
                    approach = "",
                    countryOfOrigin = "",
                    dateValidity = "",
                    exportPort = "",
                    grossWeight = 0,
                    netWeight = 0,
                    packaging = "",

                };
            }

            var newOrder = new Order
            {
                //Id = order?.Id ?? 0,
                InvoiceId = document.internalID,
                Currency = currecyCode,
                ExchangeRate = document.invoiceLines.First().unitValue.currencyExchangeRate,
                ExtraInvoiceDiscount = document.extraDiscountAmount,

                Customer = Customer,
                PurchaseOrderDescription = document.purchaseOrderDescription,
                PurchaseOrderReference = document.purchaseOrderReference,
                SalesOrderDescription = document.salesOrderDescription,
                SalesOrderReference = document.salesOrderReference,
                ProformaInvoiceNumber = document.proformaInvoiceNumber,
                BankName = document.payment?.bankName,
                BankAccountIBAN = document.payment?.bankAccountIBAN,
                BankAccountNo = document.payment?.bankAccountNo,
                SwiftCode = document.payment?.swiftCode,
                BankAddress = document.payment?.bankAddress,
                PaymentTerms = document.payment?.terms,
                DateTimeIssued = document.dateTimeIssued,
                UUId = UUId,
                OrderSanded = orderSanded,
                SubmissionUUID = submissionId,
                Total = document.totalAmount,
                TotalDiscount = TotalDiscount,
                StoreId = document.issuer.address.branchID,
                Date = Convert.ToDateTime(document.dateTimeIssued),
                TotalTax = TotalTax,
                NetTotal = document.netAmount,
                Status = invoiceStatus,
                InvoiceType = invoiceType,
                OrderType = orderType,
                Orderdetails = lines,
                CreationDate = order?.CreationDate ?? DateTime.Now,

                Approach = delivery.approach,
                CountryOfOrigin = delivery.countryOfOrigin,
                DateValidity = delivery.dateValidity,
                DeliveryTerms = delivery.terms,
                ExportPort = delivery.exportPort,
                GrossWeight = delivery.grossWeight,
                NetWeight = delivery.netWeight,
                Packaging = delivery.packaging,
                 
            };
            if (order != null)
                newOrder.Id = order.Id;
            return newOrder;
        }

        private static async Task<List<OrderDetail>> CreateLines(Document item)
        {
            var lines = new List<OrderDetail>();
            foreach (var line in item.invoiceLines)
            {
                Product product = await CheckIfProduct(line.description, line.itemCode, line.internalCode);
                decimal Price = line.unitValue.amountEGP;
                if (line.unitValue.currencySold != "EGP")
                {
                    Price = line.unitValue.amountSold;
                }
                if (Price <= 0)
                {
                    Price = 1;
                }
                lines.Add(new OrderDetail
                {
                    DiscountAmount = line.discount.amount,
                    DiscountPercentage = line.discount.rate,
                    DiscountAfterTax = line.itemsDiscount,
                    Price = Price,
                    ProductName = line.description,
                    TaxableItems = line.taxableItems.ToList().Select(d => new InternalDatabase.Models.TaxableItem { rate = d.rate, amount = d.amount, subType = d.subType, taxType = d.taxType }).ToList(),
                    Net = line.netTotal,
                    ProductId = product.Id,
                    Qty = line.quantity,
                    Total = line.total,


                });
            }

            return lines;
        }




    }
}
