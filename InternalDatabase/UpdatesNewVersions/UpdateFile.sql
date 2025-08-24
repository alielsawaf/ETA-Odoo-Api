ALTER TABLE "main"."Customers" ADD "Email" TEXT(0);
go
ALTER TABLE "main"."Orders" ADD "DateTimeIssued" TEXT(0);
go
ALTER TABLE "main"."Orders" ADD "ExtraInvoiceDiscount" TEXT default '0';
go
ALTER TABLE "main"."Orders" ADD "TotalDiscount" TEXT default '0';
go
CREATE TABLE
       "main"."SendSettings" ("Id" INTEGER NOT NULL,
       "RowStatus" INTEGER NOT NULL,
       "RegistrationTaxFlag" TEXT (0) ,
       "UserId" INTEGER,
       "AutoSendExcel" INTEGER NOT NULL,
       "CountOfSendOneRequst" INTEGER NOT NULL,
       "FoledPathExcel" TEXT (0) ,
       "AutoSendERP" INTEGER NOT NULL,
       "AutoSendType" INTEGER NOT NULL,
       "TokenSignatureType" INTEGER NOT NULL,
       "EachTimeForSendERP" INTEGER NOT NULL,
       "InvoiceId" TEXT (0) ,
       "Customer" TEXT (0) ,
       "CustomerFixed" INTEGER NOT NULL,
       "CustomerTaxRegistration" TEXT (0) ,
       "CustomerTaxRegistrationFixed" INTEGER NOT NULL,
       "Date" TEXT (0) ,
       "Currency" TEXT (0) ,
       "CurrencyFixed" INTEGER NOT NULL,
       "ExchangeRate" TEXT (0) ,
       "ExchangeRateFixed" INTEGER NOT NULL,
       "ItemName" TEXT (0) ,
       "ItemNameFixed" INTEGER NOT NULL,
       "ItemCode" TEXT (0) ,
       "ItemCodeFixed" INTEGER NOT NULL,
       "Qty" TEXT (0) ,
       "QtyFixed" INTEGER NOT NULL,
       "SalesPrice" TEXT (0) ,
       "SalesPriceFixed" INTEGER NOT NULL,
       "ExtraInvoiceDiscount" TEXT (0) ,
       "ExtraInvoiceDiscountFixed" INTEGER NOT NULL,
       "DiscountPercent" TEXT (0) ,
       "DiscountPercentFixed" INTEGER NOT NULL,
       "DiscountAmount" TEXT (0) ,
       "DiscountAmountFixed" INTEGER NOT NULL,
       "PaymentMethod" TEXT (0) ,
       "PaymentMethodFixed" INTEGER NOT NULL,
       "T1" TEXT (0) ,
       "T1Fixed" INTEGER NOT NULL,
       "T2" TEXT (0) ,
       "T2Fixed" INTEGER NOT NULL,
       "T4" TEXT (0) ,
       "T4Fixed" INTEGER NOT NULL,
       "T5" TEXT (0) ,
       "T5Fixed" INTEGER NOT NULL,
       "T6" TEXT (0) ,
       "T6Fixed" INTEGER NOT NULL,
       "T8" TEXT (0) ,
       "T8Fixed" INTEGER NOT NULL,
       "T4SubType" TEXT (0) ,
       "T4SubTypeFixed" INTEGER NOT NULL,
       "InvoiceType" TEXT (0) ,
       "InvoiceTypeFixed" INTEGER NOT NULL,
       "ItemId" TEXT (0) ,
       "ItemIdFixed" INTEGER NOT NULL,
       "PurchaseOrderReference" TEXT (0) ,
       "PurchaseOrderReferenceFixed" INTEGER NOT NULL,
       "PurchaseOrderDescription" TEXT (0) ,
       "PurchaseOrderDescriptionFixed" INTEGER NOT NULL,
       "SalesOrderReference" TEXT (0) ,
       "SalesOrderReferenceFixed" INTEGER NOT NULL,
       "SalesOrderDescription" TEXT (0) ,
       "SalesOrderDescriptionFixed" INTEGER NOT NULL,
       "ReferenceOldUUID" TEXT (0) ,
       "ReferenceOldUUIDFixed" INTEGER NOT NULL,
       PRIMARY KEY ("Id") ) ;
       go
 
ALTER TABLE "main"."OrderDetails" ADD "ProductName" TEXT(0);
go
ALTER TABLE "main"."OrderDetails" ADD "DiscountAfterTax" TEXT DEFAULT 0;
go
ALTER TABLE SendSettings ADD  TokenSignatureType INTEGER NOT NULL DEFAULT 0;
go
ALTER TABLE SendSettings ADD  CountOfSendOneRequst INTEGER NOT NULL DEFAULT 100;
go
ALTER TABLE "main"."Orders" ADD "BankName" TEXT default '';
go
ALTER TABLE "main"."Orders" ADD "BankAccountNo" TEXT default '';
go
ALTER TABLE "main"."Orders" ADD "BankAccountIBAN" TEXT default '';
go
ALTER TABLE "main"."Orders" ADD "SwiftCode" TEXT default '';
go
ALTER TABLE "main"."Orders" ADD "BankAddress" TEXT default '';
go
ALTER TABLE "main"."Orders" ADD "PaymentTerms" TEXT default '';
go

PRAGMA foreign_keys = false;

-- ----------------------------
-- Table structure for __EFMigrationsHistory
-- ----------------------------
DROP TABLE IF EXISTS "__EFMigrationsHistory";
CREATE TABLE "__EFMigrationsHistory" (
  "MigrationId" TEXT NOT NULL,
  "ProductVersion" TEXT NOT NULL,
  CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
);

-- ----------------------------
-- Records of __EFMigrationsHistory
-- ----------------------------
INSERT INTO "__EFMigrationsHistory" VALUES ('20240312050611_initilDB', '3.1.26');

PRAGMA foreign_keys = true;
go