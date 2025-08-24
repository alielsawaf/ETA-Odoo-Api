using EReceipt.SDK.Models.Request;
using Global.Helper;
using InternalDatabase.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static EReceipt.SDK.Model.Response.ResponseAfterSandReceipt;

namespace EReceipt.Services
{
    public class OrderServices : OrderGlobleServices
    {

        public static async Task SaveOrder(List<Receipt> receipts, string submissionId, string UUId = "", string Status = "", List<AcceptedDocument> acceptedDocuments = null)
        {
            List<Order> lstOrders = new List<Order>();
            foreach (var receipt in receipts)
            {
                if (acceptedDocuments != null)
                {
                    var one = acceptedDocuments.FirstOrDefault(x => x.receiptNumber == receipt.header.receiptNumber);
                    if (one != null)
                    {
                        UUId = one.uuid;

                    }
                }
                var date = Convert.ToDateTime(receipt.header.dateTimeIssued);
                var invoiceType = GetInvoiceTypeFromDocumentType(receipt.documentType.receiptType);

                var order = await Session.UnitOfWork.Order.GetFirst(x => x.Date == date && string.IsNullOrWhiteSpace(receipt.header.uuid) ? true : x.UUId == receipt.header.uuid && x.InvoiceType == invoiceType && x.InvoiceId == receipt.header.receiptNumber, "Orderdetails");
                if (order != null && order.Status == InvoiceStatus.Valid)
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
                        catch (Exception)
                        {
                            await Session.UnitOfWork.Order.Delete(order);
                            await Session.UnitOfWork.OrderDetail.Delete(order.Orderdetails.ToList());

                            order = null;
                        }
                    }
                    Order newOrder = await CreateOrder(order, Status, submissionId, receipt, invoiceType);

                    lstOrders.Add(newOrder);
                }


            }

            await Session.UnitOfWork.Order.Add(lstOrders);



        }

        private async static Task<Order> CreateOrder(Order order, string Status, string submissionId, Receipt receipt, InvoiceType invoiceType)
        {
            decimal TotalTax = receipt.taxTotals.Where(x => x.taxType != "T4").Sum(x => x.amount) - receipt.taxTotals.Where(x => x.taxType == "T4").Sum(x => x.amount);
            decimal TotalDiscount = receipt.extraReceiptDiscountData.Sum(d => d.amount) + receipt.totalCommercialDiscount + receipt.totalItemsDiscount;
            var orderSanded = GetOrderSandedBySubmissionId(submissionId);
            var orderType = GetOrderType(receipt.buyer.id);

            string receiverId, receiverName, receiverType, phone, buildingNumber, country, governate, regionCity, street;
            if (orderType == OrderType.Sale)
            {
                receiverId = receipt.buyer.id;
                receiverName = receipt.buyer.name;
                receiverType = receipt.buyer.type;
                phone = receipt.buyer.mobileNumber;
                buildingNumber = "";
                country = "EG";
                governate = "";
                regionCity = "";
                street = "";
            }
            else
            {
                receiverId = receipt.seller.rin;
                receiverName = receipt.seller.companyTradeName;
                receiverType = "B";
                buildingNumber = receipt.seller.branchAddress.buildingNumber;
                country = receipt.seller.branchAddress.country;
                governate = receipt.seller.branchAddress.governate;
                regionCity = receipt.seller.branchAddress.regionCity;
                street = receipt.seller.branchAddress.street;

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
            List<OrderDetail> lines = await CreateLines(receipt);

            var currecyName = receipt.header.currency;
            var neworder = new Order
            {
                Id = order?.Id ?? 0,
                InvoiceId = receipt.header.receiptNumber,
                Currency = currecyName,
                Customer = Customer,
                PaymentMethod = receipt.paymentMethod,
                ExchangeRate = receipt.header.exchangeRate,
                DateTimeIssued = receipt.header.dateTimeIssued,
                UUId = receipt.header.uuid,
                OrderSanded = orderSanded,
                SubmissionUUID = submissionId,
                Total = receipt.totalAmount,
                TotalDiscount = TotalDiscount,
                StoreId = receipt.seller.branchCode,
                Date = Convert.ToDateTime(receipt.header.dateTimeIssued),
                CreationDate = order?.CreationDate ?? DateTime.Now,
                TotalTax = TotalTax,
                NetTotal = receipt.netAmount,
                ExtraInvoiceDiscount = receipt.extraReceiptDiscountData.Sum(d => d.amount),
                Status = GetInvoicePostedStaus(Status),
                InvoiceType = invoiceType,
                OrderType = orderType,
                Orderdetails = lines,
            };
            return neworder;
        }


        private static async Task<List<OrderDetail>> CreateLines(Receipt item)
        {
            var lines = new List<OrderDetail>();
            foreach (var line in item.itemData)
            {
                Product product = await CheckIfProduct(line.description, line.itemCode, line.internalCode);

                lines.Add(new OrderDetail
                {
                    Qty = line.quantity,
                    Price = line.unitPrice,
                    Total = line.total,
                    DiscountAmount = line.itemDiscountData.Sum(x => x.amount),
                    DiscountPercentage = 0,
                    TaxableItems = line.taxableItems.ToList().Select(d => new InternalDatabase.Models.TaxableItem { rate = d.rate, amount = d.amount, subType = d.subType, taxType = d.taxType }).ToList(),
                    Net = line.totalSale,
                    ProductId = product.Id,


                });
            }

            return lines;
        }







    }
}
