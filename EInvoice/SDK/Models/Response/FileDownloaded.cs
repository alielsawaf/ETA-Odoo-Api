using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace EInvoice.SDK.Models.Response
{
    public class FileDownloaded
	{
		public string DocumentUUID { get; set; }
		public string DocumentSubmissionUUID { get; set; }
		public string DocumentType { get; set; }
		public string DocumentTypeVersion { get; set; }
		public string InternalID { get; set; }
		public string TaxpayerActivityCode { get; set; }
		public string IssuerType { get; set; }
		public string ReceiverType { get; set; }
		public string IssuerId { get; set; }
		public string RecevierId { get; set; }
		public string IssuerName { get; set; }
		public string RecevierName { get; set; }
		public string IssuerAddress1 { get; set; }
		public string IssuerAddressBuildingNumber { get; set; }
		public string IssuerAddressCityRegion { get; set; }
		public string IssuerPostalCode { get; set; }
		public string IssuerAddressFloor { get; set; }
		public string IssuerAddressRoom { get; set; }
		public string IssuerAddressGovernorate { get; set; }
		public string RecevierAddressBuildingNumber { get; set; }
		public string RecevierAddressCityRegion { get; set; }
		public string RecevierAddressCountry { get; set; }
		public string RecevierAddressPostalCode { get; set; }
		public string RecevierAddress1 { get; set; }
		public string RecevierAddressFloor { get; set; }
		public string RecevierAddressRoom { get; set; }
		public string RecevierAddressGovernorate { get; set; }
		public DateTime IssuanceDatetime { get; set; }
		public DateTime RegistrationDate { get; set; }
		public int InvoiceLineCount { get; set; }
		public decimal TotalValueDifference { get; set; }
		public decimal TotalSales { get; set; }
		public decimal TotalDiscount { get; set; }
		public decimal TotalNetAmount { get; set; }
		public decimal TotalInvoiceAmount { get; set; }
		public decimal TotalItemsDiscountAmount { get; set; }
		public decimal ExtraDiscountAmount { get; set; }
		public decimal TotalVAT { get; set; }
		public decimal TotalTableTax { get; set; }
		public decimal TotalWHT { get; set; }
		public decimal TotalTaxableFees { get; set; }

		[JsonProperty("TotalNon-TaxableFees")]
		public decimal TotalNonTaxableFees { get; set; }
		public string InvoiceStatus { get; set; }
		public string PurchaseOrderReference { get; set; }
		public string SalesOrderReference { get; set; }
		public int DeliveryGrossWeight { get; set; }
	}

	[XmlRoot(ElementName = "record")]
	public class Record
	{

		[XmlElement(ElementName = "DocumentUUID")]
		public string DocumentUUID { get; set; }

		[XmlElement(ElementName = "DocumentSubmissionUUID")]
		public string DocumentSubmissionUUID { get; set; }

		[XmlElement(ElementName = "DocumentType")]
		public string DocumentType { get; set; }

		[XmlElement(ElementName = "DocumentTypeVersion")]
		public decimal DocumentTypeVersion { get; set; }

		[XmlElement(ElementName = "InternalID")]
		public string InternalID { get; set; }

		[XmlElement(ElementName = "TaxpayerActivityCode")]
		public int TaxpayerActivityCode { get; set; }

		[XmlElement(ElementName = "IssuerType")]
		public string IssuerType { get; set; }

		[XmlElement(ElementName = "ReceiverType")]
		public string ReceiverType { get; set; }

		[XmlElement(ElementName = "IssuerId")]
		public int IssuerId { get; set; }

		[XmlElement(ElementName = "RecevierId")]
		public decimal RecevierId { get; set; }

		[XmlElement(ElementName = "IssuerName")]
		public string IssuerName { get; set; }

		[XmlElement(ElementName = "RecevierName")]
		public string RecevierName { get; set; }

		[XmlElement(ElementName = "IssuerAddress1")]
		public string IssuerAddress1 { get; set; }

		[XmlElement(ElementName = "IssuerAddressBuildingNumber")]
		public int IssuerAddressBuildingNumber { get; set; }

		[XmlElement(ElementName = "IssuerAddressCityRegion")]
		public string IssuerAddressCityRegion { get; set; }

		[XmlElement(ElementName = "IssuerPostalCode")]
		public int IssuerPostalCode { get; set; }

		[XmlElement(ElementName = "IssuerAddressFloor")]
		public int IssuerAddressFloor { get; set; }

		[XmlElement(ElementName = "IssuerAddressRoom")]
		public int IssuerAddressRoom { get; set; }

		[XmlElement(ElementName = "IssuerAddressGovernorate")]
		public string IssuerAddressGovernorate { get; set; }

		[XmlElement(ElementName = "RecevierAddressBuildingNumber")]
		public int RecevierAddressBuildingNumber { get; set; }

		[XmlElement(ElementName = "RecevierAddressCityRegion")]
		public string RecevierAddressCityRegion { get; set; }

		[XmlElement(ElementName = "RecevierAddressCountry")]
		public string RecevierAddressCountry { get; set; }

		[XmlElement(ElementName = "RecevierAddressPostalCode")]
		public int RecevierAddressPostalCode { get; set; }

		[XmlElement(ElementName = "RecevierAddress1")]
		public string RecevierAddress1 { get; set; }

		[XmlElement(ElementName = "RecevierAddressFloor")]
		public int RecevierAddressFloor { get; set; }

		[XmlElement(ElementName = "RecevierAddressRoom")]
		public int RecevierAddressRoom { get; set; }

		[XmlElement(ElementName = "RecevierAddressGovernorate")]
		public string RecevierAddressGovernorate { get; set; }

		[XmlElement(ElementName = "IssuanceDatetime")]
		public string IssuanceDatetime { get; set; }

		[XmlElement(ElementName = "RegistrationDate")]
		public string RegistrationDate { get; set; }

		[XmlElement(ElementName = "InvoiceLineCount")]
		public int InvoiceLineCount { get; set; }

		[XmlElement(ElementName = "TotalValueDifference")]
		public decimal TotalValueDifference { get; set; }

		[XmlElement(ElementName = "TotalSales")]
		public decimal TotalSales { get; set; }

		[XmlElement(ElementName = "TotalDiscount")]
		public decimal TotalDiscount { get; set; }

		[XmlElement(ElementName = "TotalNetAmount")]
		public decimal TotalNetAmount { get; set; }

		[XmlElement(ElementName = "TotalInvoiceAmount")]
		public decimal TotalInvoiceAmount { get; set; }

		[XmlElement(ElementName = "TotalItemsDiscountAmount")]
		public decimal TotalItemsDiscountAmount { get; set; }

		[XmlElement(ElementName = "ExtraDiscountAmount")]
		public decimal ExtraDiscountAmount { get; set; }

		[XmlElement(ElementName = "TotalVAT")]
		public decimal TotalVAT { get; set; }

		[XmlElement(ElementName = "TotalTableTax")]
		public decimal TotalTableTax { get; set; }

		[XmlElement(ElementName = "TotalWHT")]
		public decimal TotalWHT { get; set; }

		[XmlElement(ElementName = "TotalTaxableFees")]
		public decimal TotalTaxableFees { get; set; }

		[XmlElement(ElementName = "TotalNon-TaxableFees")]
		public decimal TotalNonTaxableFees { get; set; }

		[XmlElement(ElementName = "InvoiceStatus")]
		public string InvoiceStatus { get; set; }

		[XmlElement(ElementName = "PurchaseOrderReference")]
		public string PurchaseOrderReference { get; set; }

		[XmlElement(ElementName = "SalesOrderReference")]
		public string SalesOrderReference { get; set; }

		[XmlElement(ElementName = "DeliveryGrossWeight")]
		public int DeliveryGrossWeight { get; set; }
	}

	[XmlRoot(ElementName = "data")]
	public class Data
	{

		[XmlElement(ElementName = "record")]
		public List<Record> Record { get; set; }
	}
}

