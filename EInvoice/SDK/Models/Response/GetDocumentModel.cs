using EInvoice.SDK.Model.Request;
using EInvoice.SDK.Models.Response;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;
namespace EInvoice.SDK.Model.Response
{
    public class ValidationStep
    {
        public string name { get; set; }
        public string status { get; set; }
        public object error { get; set; }
    }

    public class ValidationResults
    {
        public string status { get; set; }
        public List<ValidationStep> validationSteps { get; set; }
    }


    public class GetDocumentModel
    {
        private string validation;
        private string document1;

        public string document
        {
            get => document1; set
            {
                document1 = value;
                if (value.Contains("</"))
                {
                  DocumentSanded =  ConvcetFormXmlToDocument(value);
                }
                else
                {
                    try
                    {
                        DocumentSanded = FileJson.ReadJsonToClass<Document>(value);
                    }
                    catch
                    {
                        string replacestring = value.Replace("\\\"", "\"");

                        DocumentSanded = FileJson.ReadJsonToClass<Document>(replacestring);
                    }
                }



            }
        }

        private Document ConvcetFormXmlToDocument(string value)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(DocumentXML.Document));
            using (StringReader reader = new StringReader(value))
            {
                var documentXMl = (DocumentXML.Document)serializer.Deserialize(reader);
                var lstInvocieLines = new List<InvoiceLine>();
                foreach (var item in documentXMl.invoiceLines.invoiceLine)
                {
                    var lsttaxableitems = new List<TaxableItem>();
                    foreach (var tax in item.taxableItems.taxableItem)
                    {
                        var lineTax = new TaxableItem
                        {
                            amount = tax.amount,
                            rate = tax.rate,
                            subType = tax.subType,
                            taxType = tax.taxType,
                        };
                        lsttaxableitems.Add(lineTax);

                    }
                    var discout = new Discount { amount = 0, rate = 0 };
                    if (item.discount != null)
                    {
                        discout = new Discount { amount = item.discount.amount, rate = item.discount.amount };
                    }
                    var line = new InvoiceLine
                    {
                        description = item.description,
                        discount = discout,
                        unitValue = new UnitValue { amountEGP = item.unitValue.amountEGP, amountSold = 0, currencyExchangeRate = 0, currencySold = item.unitValue.currencySold },
                        internalCode = "1",
                        itemCode = item.itemCode,
                        itemsDiscount = item.itemsDiscount,
                        itemType = item.itemType,
                        netTotal = item.netTotal,
                        quantity = item.quantity,
                        salesTotal = item.salesTotal,
                        taxableItems = lsttaxableitems,
                        total = item.total,
                        totalTaxableFees = item.totalTaxableFees,
                        unitType = item.unitType,
                        valueDifference = item.valueDifference,


                    };
                    lstInvocieLines.Add(line);
                }
                var lstTaxTotal = new List<TaxTotal>();
                foreach (var item in documentXMl.taxTotals.taxTotal)
                {
                    lstTaxTotal.Add(new TaxTotal
                    {
                        amount = item.amount,
                        taxType = item.taxType,
                    });
                }
               return new Document
                {
                    dateTimeIssued = documentXMl.dateTimeIssued,
                    delivery = new Delivery(),
                    documentType = documentXMl.documentType,
                    documentTypeVersion = documentXMl.documentTypeVersion,
                    extraDiscountAmount = documentXMl.extraDiscountAmount,
                    internalID = documentXMl.internalID,
                    invoiceLines = lstInvocieLines,
                    netAmount = documentXMl.netAmount,
                    taxpayerActivityCode = documentXMl.taxpayerActivityCode,
                    totalAmount = documentXMl.totalAmount,
                    totalDiscountAmount = documentXMl.totalDiscountAmount,
                    totalSalesAmount = documentXMl.totalSalesAmount,
                    totalItemsDiscountAmount = documentXMl.totalItemsDiscountAmount,
                    taxTotals = lstTaxTotal,
                    proformaInvoiceNumber = "",
                    purchaseOrderDescription = "",
                    purchaseOrderReference = "",
                    salesOrderDescription = "",
                    salesOrderReference = "",
                    payment = new Payment(),
                    receiver = new Receiver
                    {
                        address = new Address2
                        {
                            buildingNumber = documentXMl.issuer.address.buildingNumber,
                            country = documentXMl.issuer.address.country,
                            governate = documentXMl.issuer.address.governate,
                            street = documentXMl.issuer.address.street,
                            postalCode = documentXMl.issuer.address.postalCode,
                            regionCity = documentXMl.issuer.address.regionCity,

                        },
                        id = documentXMl.issuer.id,
                        name = documentXMl.issuer.name,
                        type = documentXMl.issuer.type,

                    },
                    issuer = new Issuer
                    {
                        address = new Address
                        {
                            buildingNumber = documentXMl.issuer.address.buildingNumber,
                            branchID = documentXMl.issuer.address.branchID,
                            country = documentXMl.issuer.address.country,
                            governate = documentXMl.issuer.address.governate,
                            street = documentXMl.issuer.address.street,
                            postalCode = documentXMl.issuer.address.postalCode,
                            regionCity = documentXMl.issuer.address.regionCity,
                        },
                        id = documentXMl.issuer.id,
                        name = documentXMl.issuer.name,
                        type = documentXMl.issuer.type,

                    },

                };
            }
        }

        public ValidationResults validationResults { get; set; }
        public string uuid { get; set; }
        public string submissionUUID { get; set; }
        public string status { get; set; }
        public string message { get; set; }

        public Document DocumentSanded { get; set; }
        public string Validation
        {
            get
            {
                validation = string.Empty;
                if (validationResults == null)
                {
                    return validation;
                }
                validation = $"Status : {status}\n\n";
                var sb = new StringBuilder();
                foreach (var item in validationResults.validationSteps)
                {
                    sb.Clear();

                    if (item.status.ToLower() == "valid") continue;
                    var erre = FileJson.ReadJsonToClass<RootError>(item.error.ToString());
                    var innerError = erre.innerError.FirstOrDefault();

                    sb.AppendLine($"֎ Error Type: {erre.error}");
                    if (innerError != null)
                    {
                        sb.AppendLine($"֎ Error: {innerError?.error}");
                        sb.AppendLine($"֎ PropertyName: {innerError?.propertyName}");
                        sb.AppendLine($"֎ PropertyPath: {innerError?.propertyPath}");

                    }
                    sb.AppendLine("");
                    validation += sb.ToString();

                }
                return validation.Replace("Validator", "");
            }

        }
        public class InnerError
        {
            public string propertyName { get; set; }
            public string propertyPath { get; set; }
            public string errorCode { get; set; }
            public string error { get; set; }
            public List<InnerError> innerError { get; set; }
        }

        public class RootError
        {
            public object propertyName { get; set; }
            public object propertyPath { get; set; }
            public string errorCode { get; set; }
            public string error { get; set; }
            public List<InnerError> innerError { get; set; }
        }
    }

}
