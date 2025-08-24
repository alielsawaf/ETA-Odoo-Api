
       go
     CREATE TABLE [Orders_new] (
	[Id] integer NOT NULL PRIMARY KEY AUTOINCREMENT, 
	[RowStatus] integer NOT NULL, 
	[RegistrationTaxFlag] text, 
	[UserId] integer, 
	[InvoiceId] text, 
	[UUId] text, 
	[SubmissionUUID] text, 
	[Date] text NOT NULL, 
	[CreationDate] text NOT NULL, 
	[Total] text NOT NULL, 
	[NetTotal] text NOT NULL, 
	[TotalTax] text NOT NULL, 
	[ExtraInvoiceDiscount] text NOT NULL, 
	[TotalDiscount] text NOT NULL, 
	[StoreId] text, 
	[DateTimeIssued] text, 
	[Status] integer NOT NULL, 
	[InvoiceType] integer NOT NULL, 
	[OrderType] integer NOT NULL, 
	[OrderSanded] integer NOT NULL, 
	[CustomerId] integer, 
	[Currency] text, 
	[ExchangeRate] text NOT NULL, 
	[PurchaseOrderDescription] text, 
	[PurchaseOrderReference] text, 
	[SalesOrderDescription] text, 
	[SalesOrderReference] text, 
	[PaymentMethod] text, 
	FOREIGN KEY ([CustomerId])
		REFERENCES [Customers] ([Id])
		ON UPDATE NO ACTION ON DELETE NO ACTION
)
GO
CREATE INDEX [IX_Orderss_CustomerId]
	ON [Orders] ([CustomerId])
GO

INSERT INTO [Orders_new] SELECT * FROM Orders	

go

PRAGMA foreign_keys = OFF; 

DROP TABLE Orders;
ALTER TABLE Orders_new RENAME TO Orders;

PRAGMA foreign_keys = ON;

go


CREATE TABLE [OrderDetails_new] (
	[Id] integer NOT NULL PRIMARY KEY AUTOINCREMENT, 
	[RowStatus] integer NOT NULL, 
	[RegistrationTaxFlag] text, 
	[UserId] integer, 
	[ProductId] integer NOT NULL, 
	[OrderId] integer NOT NULL, 
	[Qty] text NOT NULL, 
	[Price] text NOT NULL, 
	[DiscountPercentage] text NOT NULL, 
	[DiscountAmount] text NOT NULL, 
	[Total] text NOT NULL, 
	[Net] text NOT NULL, 
	FOREIGN KEY ([ProductId])
		REFERENCES [Products] ([Id])
		ON UPDATE NO ACTION ON DELETE NO ACTION, 
	FOREIGN KEY ([OrderId])
		REFERENCES [Orders] ([Id])
		ON UPDATE NO ACTION ON DELETE CASCADE
)
GO
CREATE INDEX [IX_OrderDetailss_ProductId]
	ON [OrderDetails] ([ProductId])
GO

INSERT INTO [OrderDetails_new] SELECT * FROM OrderDetails	

go

PRAGMA foreign_keys = OFF; 

DROP TABLE OrderDetails;
ALTER TABLE OrderDetails_new RENAME TO OrderDetails;

PRAGMA foreign_keys = ON;

go

CREATE TABLE [TaxableItem_new] (
	[Id] integer NOT NULL PRIMARY KEY AUTOINCREMENT, 
	[RowStatus] integer NOT NULL, 
	[RegistrationTaxFlag] text, 
	[UserId] integer, 
	[taxType] text, 
	[amount] text NOT NULL, 
	[subType] text, 
	[rate] text NOT NULL, 
	[OrderDetailId] integer, 
	FOREIGN KEY ([OrderDetailId])
		REFERENCES [OrderDetails] ([Id])
		ON UPDATE NO ACTION ON DELETE CASCADE
)
GO
CREATE INDEX [IX_TaxableItems_OrderDetailId]
	ON [TaxableItem] ([OrderDetailId])
	

GO

INSERT INTO [TaxableItem_new] SELECT * FROM TaxableItem	

go

PRAGMA foreign_keys = OFF; 

DROP TABLE TaxableItem;
ALTER TABLE TaxableItem_new RENAME TO TaxableItem;

PRAGMA foreign_keys = ON;

