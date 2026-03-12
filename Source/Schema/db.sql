USE CatalogDB
GO

IF OBJECT_ID('ApplicationLog') IS NOT NULL
	DROP TABLE ApplicationLog
GO

IF OBJECT_ID('CatalogSession') IS NOT NULL
	DROP TABLE CatalogSession
GO

IF OBJECT_ID('CatalogOrderItem') IS NOT NULL
	DROP TABLE CatalogOrderItem
GO

IF OBJECT_ID('CatalogOrder') IS NOT NULL
	DROP TABLE CatalogOrder
GO

IF OBJECT_ID('CatalogPayment') IS NOT NULL
	DROP TABLE CatalogPayment
GO

IF OBJECT_ID('CatalogSubmission') IS NOT NULL
	DROP TABLE CatalogSubmission
GO

IF OBJECT_ID('CatalogSelection') IS NOT NULL
	DROP TABLE CatalogSelection
GO

IF OBJECT_ID('CatalogOTP') IS NOT NULL
	DROP TABLE CatalogOTP
GO

IF OBJECT_ID('CatalogAccessLog') IS NOT NULL
	DROP TABLE CatalogAccessLog
GO

IF OBJECT_ID('CatalogProduct') IS NOT NULL
	DROP TABLE CatalogProduct
GO

IF OBJECT_ID('Catalog') IS NOT NULL
	DROP TABLE Catalog
GO

IF OBJECT_ID('Customer') IS NOT NULL
	DROP TABLE Customer
GO

IF OBJECT_ID('ProductTagMapping') IS NOT NULL
	DROP TABLE ProductTagMapping
GO

IF OBJECT_ID('ProductTag') IS NOT NULL
	DROP TABLE ProductTag
GO

IF OBJECT_ID('ProductRelation') IS NOT NULL
	DROP TABLE ProductRelation
GO

IF OBJECT_ID('ProductRelationType') IS NOT NULL
	DROP TABLE ProductRelationType
GO

IF OBJECT_ID('VariantAttribute') IS NOT NULL
	DROP TABLE VariantAttribute
GO

IF OBJECT_ID('ProductVariant') IS NOT NULL
	DROP TABLE ProductVariant
GO

IF OBJECT_ID('ProductAttribute') IS NOT NULL
	DROP TABLE ProductAttribute
GO

IF OBJECT_ID('ProductImage') IS NOT NULL
	DROP TABLE ProductImage
GO

IF OBJECT_ID('ProductMaster') IS NOT NULL
	DROP TABLE ProductMaster
GO

IF OBJECT_ID('CategoryAttribute') IS NOT NULL
	DROP TABLE CategoryAttribute
GO

IF OBJECT_ID('ProductCategory') IS NOT NULL
	DROP TABLE ProductCategory
GO

IF OBJECT_ID('ProductType') IS NOT NULL
	DROP TABLE ProductType
GO

IF OBJECT_ID('AttributeOption') IS NOT NULL
	DROP TABLE AttributeOption
GO

IF OBJECT_ID('AttributeMaster') IS NOT NULL
	DROP TABLE AttributeMaster
GO

IF OBJECT_ID('SupplierContact') IS NOT NULL
	DROP TABLE SupplierContact
GO

IF OBJECT_ID('Supplier') IS NOT NULL
	DROP TABLE Supplier
GO

IF OBJECT_ID('PaymentMode') IS NOT NULL
	DROP TABLE PaymentMode
GO

IF OBJECT_ID('Currency') IS NOT NULL
	DROP TABLE Currency
GO

IF OBJECT_ID('SystemLog') IS NOT NULL
	DROP TABLE SystemLog
GO

IF OBJECT_ID('AdminUser') IS NOT NULL
	DROP TABLE AdminUser
GO

CREATE TABLE AdminUser
(
    AdminUserId INT IDENTITY PRIMARY KEY,

    Email NVARCHAR(200) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(500) NOT NULL,
    FullName NVARCHAR(200),
    IsActive BIT DEFAULT 1,

    CreatedOn DATETIME2 DEFAULT GETUTCDATE()
)
GO

CREATE TABLE SystemLog
(
    LogId               BIGINT IDENTITY PRIMARY KEY,

    LogLevel            NVARCHAR(20) NOT NULL,		-- Info / Warning / Error / Debug
    ModuleName          NVARCHAR(100) NOT NULL,		-- catalog / product / auth / system
    EntityName          NVARCHAR(100),				-- Catalog / OTP / Customer / Produc
    EntityId            NVARCHAR(100),				-- CatalogId / ProductId etc

    ActionName          NVARCHAR(100),				-- CatalogCreated / OTPGenerated / CatalogSubmitted

    Message             NVARCHAR(1000),
    AdditionalData      NVARCHAR(MAX),				-- JSON payload if required

    UserId              INT NULL,
    UserEmail           NVARCHAR(150) NULL,
    IPAddress           NVARCHAR(100) NULL,

    CreatedOn           DATETIME2 DEFAULT GETDATE()
)
GO

CREATE TABLE Currency
(
    CurrencyCode    NVARCHAR(10) PRIMARY KEY,
    CurrencyName    NVARCHAR(50) NOT NULL,
    Symbol          NVARCHAR(10),
    IsActive        BIT DEFAULT 1
)
GO

CREATE TABLE PaymentMode
(
    PaymentModeId INT IDENTITY PRIMARY KEY,
    ModeName NVARCHAR(50) NOT NULL,
    IsActive BIT DEFAULT 1
)
GO

CREATE TABLE Supplier
(
    SupplierId          INT IDENTITY PRIMARY KEY,
    SupplierCode        NVARCHAR(50) UNIQUE NOT NULL,
    SupplierName        NVARCHAR(200) NOT NULL,

    AddressLine1        NVARCHAR(250),
    AddressLine2        NVARCHAR(250),
    City                NVARCHAR(100),
    State               NVARCHAR(100),
    Country             NVARCHAR(100),
    PostalCode          NVARCHAR(20),

    Phone               NVARCHAR(50),
    Email               NVARCHAR(150),
    Website             NVARCHAR(200),

    IsActive            BIT NOT NULL DEFAULT 1,
    CreatedOn           DATETIME2 NOT NULL DEFAULT GETDATE()
)
GO

CREATE TABLE SupplierContact
(
    SupplierContactId   INT IDENTITY PRIMARY KEY,
    SupplierId          INT NOT NULL,

    ContactPerson       NVARCHAR(200),
    Designation         NVARCHAR(100),

    Phone               NVARCHAR(50),
    Email               NVARCHAR(150),

    IsPrimary           BIT DEFAULT 0,

    CONSTRAINT FK_SupplierContact_Supplier
        FOREIGN KEY (SupplierId)
        REFERENCES Supplier(SupplierId)
)
GO

CREATE TABLE AttributeMaster
(
    AttributeId     INT IDENTITY PRIMARY KEY,
    AttributeName   NVARCHAR(150) NOT NULL,

    DataType        NVARCHAR(50) NOT NULL,
    -- Text / Number / Decimal / Boolean / Lookup

    IsVariant       BIT NOT NULL DEFAULT 0,
    IsMultiSelect   BIT NOT NULL DEFAULT 0,

    Unit            NVARCHAR(50),   -- cm, kg, inch etc.

    IsActive        BIT NOT NULL DEFAULT 1
)
GO

CREATE TABLE AttributeOption
(
    AttributeOptionId   INT IDENTITY PRIMARY KEY,
    AttributeId         INT NOT NULL,

    OptionValue         NVARCHAR(150) NOT NULL,
    DisplayOrder        INT DEFAULT 0,

    IsActive            BIT DEFAULT 1,

    CONSTRAINT FK_AttributeOption_Attribute
        FOREIGN KEY (AttributeId)
        REFERENCES AttributeMaster(AttributeId)
)
GO

CREATE TABLE ProductType
(
    ProductTypeId   INT IDENTITY PRIMARY KEY,
    TypeName        NVARCHAR(150) NOT NULL,

    Description     NVARCHAR(500),

    DisplayOrder    INT DEFAULT 0,
    IsActive        BIT DEFAULT 1
)
GO

CREATE TABLE ProductCategory
(
    ProductCategoryId   INT IDENTITY PRIMARY KEY,
    ProductTypeId       INT NOT NULL,

    CategoryName        NVARCHAR(150) NOT NULL,
    Description         NVARCHAR(500),

    DisplayOrder        INT DEFAULT 0,
    IsActive            BIT DEFAULT 1,

    CONSTRAINT FK_ProductCategory_Type
        FOREIGN KEY (ProductTypeId)
        REFERENCES ProductType(ProductTypeId)
)
GO

CREATE TABLE CategoryAttribute
(
    CategoryAttributeId INT IDENTITY PRIMARY KEY,

    ProductCategoryId   INT NOT NULL,
    AttributeId         INT NOT NULL,

    IsRequired          BIT DEFAULT 0,
    DisplayOrder        INT DEFAULT 0,

    CONSTRAINT FK_CategoryAttribute_Category
        FOREIGN KEY (ProductCategoryId)
        REFERENCES ProductCategory(ProductCategoryId),

    CONSTRAINT FK_CategoryAttribute_Attribute
        FOREIGN KEY (AttributeId)
        REFERENCES AttributeMaster(AttributeId)
)
GO

CREATE TABLE ProductMaster
(
    ProductId           INT IDENTITY PRIMARY KEY,

    ProductName         NVARCHAR(250) NOT NULL,
    Summary             NVARCHAR(500),
    Description         NVARCHAR(MAX),

    SupplierId          INT,
    SupplierModelNo     NVARCHAR(100),
    InternalModelNo     NVARCHAR(100),

    ProductTypeId       INT NOT NULL,
    ProductCategoryId   INT NOT NULL,

    SupplierBasePrice   DECIMAL(18,2),
    SellingBasePrice    DECIMAL(18,2),

    IsActive            BIT DEFAULT 1,
    IsFeatured          BIT DEFAULT 0,

    CreatedOn           DATETIME2 DEFAULT GETDATE(),

    CONSTRAINT FK_Product_Supplier
        FOREIGN KEY (SupplierId)
        REFERENCES Supplier(SupplierId),

    CONSTRAINT FK_Product_Type
        FOREIGN KEY (ProductTypeId)
        REFERENCES ProductType(ProductTypeId),

    CONSTRAINT FK_Product_Category
        FOREIGN KEY (ProductCategoryId)
        REFERENCES ProductCategory(ProductCategoryId)
)
GO

CREATE TABLE ProductImage
(
    ProductImageId  INT IDENTITY PRIMARY KEY,
    ProductId       INT NOT NULL,

    ImageUrl        NVARCHAR(500) NOT NULL,
    IsPrimary       BIT DEFAULT 0,

    DisplayOrder    INT DEFAULT 0,

    CONSTRAINT FK_ProductImage_Product
        FOREIGN KEY (ProductId)
        REFERENCES ProductMaster(ProductId)
)
GO

CREATE TABLE ProductAttribute
(
    ProductAttributeId  INT IDENTITY PRIMARY KEY,
    ProductId           INT NOT NULL,
    AttributeId         INT NOT NULL,

    AttributeOptionId   INT NULL,

    ValueText           NVARCHAR(500),
    ValueNumber         DECIMAL(18,4),
    ValueBoolean        BIT,

    CONSTRAINT FK_ProductAttribute_Product
        FOREIGN KEY (ProductId)
        REFERENCES ProductMaster(ProductId),

    CONSTRAINT FK_ProductAttribute_Attribute
        FOREIGN KEY (AttributeId)
        REFERENCES AttributeMaster(AttributeId),

    CONSTRAINT FK_ProductAttribute_Option
        FOREIGN KEY (AttributeOptionId)
        REFERENCES AttributeOption(AttributeOptionId)
)
GO

CREATE TABLE ProductVariant
(
    VariantId       INT IDENTITY PRIMARY KEY,
    ProductId       INT NOT NULL,
	
    VariantName     NVARCHAR(200),
    SKU             NVARCHAR(100) NOT NULL,
    Barcode         NVARCHAR(100),

	CurrencyCode	NVARCHAR(10),
    SupplierPrice   DECIMAL(18,2),
    SellingPrice    DECIMAL(18,2),

    IsActive        BIT DEFAULT 1,

    CONSTRAINT FK_ProductVariant_Product
        FOREIGN KEY (ProductId)
        REFERENCES ProductMaster(ProductId),

	CONSTRAINT FK_ProductVariant_Currency
		FOREIGN KEY (CurrencyCode)
		REFERENCES Currency(CurrencyCode)
)
GO

CREATE TABLE VariantAttribute
(
    VariantAttributeId  INT IDENTITY PRIMARY KEY,

    VariantId           INT NOT NULL,
    AttributeId         INT NOT NULL,

    AttributeOptionId   INT NULL,

    ValueText           NVARCHAR(500),
    ValueNumber         DECIMAL(18,4),
    ValueBoolean        BIT,

    CONSTRAINT FK_VariantAttribute_Variant
        FOREIGN KEY (VariantId)
        REFERENCES ProductVariant(VariantId),

    CONSTRAINT FK_VariantAttribute_Attribute
        FOREIGN KEY (AttributeId)
        REFERENCES AttributeMaster(AttributeId),

    CONSTRAINT FK_VariantAttribute_Option
        FOREIGN KEY (AttributeOptionId)
        REFERENCES AttributeOption(AttributeOptionId)
)
GO

CREATE TABLE ProductRelationType
(
    RelationTypeId      INT IDENTITY PRIMARY KEY,
    RelationTypeName    NVARCHAR(100) NOT NULL,
    Description         NVARCHAR(300),
    IsActive            BIT DEFAULT 1
)
GO

CREATE TABLE ProductRelation
(
    ProductRelationId   INT IDENTITY PRIMARY KEY,

    ProductId           INT NOT NULL,
    RelatedProductId    INT NOT NULL,

    RelationTypeId      INT NOT NULL,

    IsBidirectional     BIT DEFAULT 0,

    DisplayOrder        INT DEFAULT 0,

    IsActive            BIT DEFAULT 1,

    CONSTRAINT FK_ProductRelation_Product
        FOREIGN KEY (ProductId)
        REFERENCES ProductMaster(ProductId),

    CONSTRAINT FK_ProductRelation_RelatedProduct
        FOREIGN KEY (RelatedProductId)
        REFERENCES ProductMaster(ProductId),

    CONSTRAINT FK_ProductRelation_Type
        FOREIGN KEY (RelationTypeId)
        REFERENCES ProductRelationType(RelationTypeId)
)
GO

CREATE TABLE ProductTag
(
    TagId           INT IDENTITY PRIMARY KEY,
    TagName         NVARCHAR(100) NOT NULL,
    Description     NVARCHAR(300),

    IsActive        BIT DEFAULT 1,

    CreatedOn       DATETIME2 DEFAULT GETDATE(),

    CONSTRAINT UQ_ProductTag_TagName UNIQUE(TagName)
)
GO

CREATE TABLE ProductTagMapping
(
    ProductTagMappingId     INT IDENTITY PRIMARY KEY,

    ProductId               INT NOT NULL,
    TagId                   INT NOT NULL,

    CONSTRAINT FK_ProductTagMapping_Product
        FOREIGN KEY (ProductId)
        REFERENCES ProductMaster(ProductId),

    CONSTRAINT FK_ProductTagMapping_Tag
        FOREIGN KEY (TagId)
        REFERENCES ProductTag(TagId),

    CONSTRAINT UQ_ProductTag UNIQUE(ProductId, TagId)
)
GO

CREATE TABLE Customer
(
    CustomerId      INT IDENTITY PRIMARY KEY,

    CustomerType    NVARCHAR(50) NOT NULL,    -- InteriorDesigner / Builder / Individual

    CustomerName    NVARCHAR(200) NOT NULL,
    PhoneNumber     NVARCHAR(50),
    Email           NVARCHAR(150),
    CompanyName     NVARCHAR(200),

    CreatedOn       DATETIME2 DEFAULT GETDATE(),
    IsActive        BIT DEFAULT 1
)
GO

CREATE TABLE Catalog
(
    CatalogId           INT IDENTITY PRIMARY KEY,

    CatalogCode         NVARCHAR(50) UNIQUE NOT NULL,
    CustomerId          INT NOT NULL,

	CatalogStatus		NVARCHAR(50), --Draft, Sent, Viewed, Submitted, xpired

    CreatedByUserId     INT NULL,   -- optional if you have user system

    CreatedOn           DATETIME2 DEFAULT GETDATE(),
    ValidFrom           DATETIME2 DEFAULT GETDATE(),
    ValidTill           DATETIME2 NULL,

    AccessToken         NVARCHAR(200) NOT NULL,    -- used to generate unique URL

    IsSubmitted         BIT DEFAULT 0,
    SubmittedOn         DATETIME2 NULL,

    CONSTRAINT FK_Catalog_Customer
        FOREIGN KEY (CustomerId)
        REFERENCES Customer(CustomerId)
)
GO

CREATE TABLE CatalogProduct
(
    CatalogProductId        INT IDENTITY PRIMARY KEY,

    CatalogId               INT NOT NULL,
    ProductId               INT NOT NULL,
    VariantId               INT NULL,

    DisplayOrder            INT DEFAULT 0,

    -- Snapshot Fields
    ProductNameSnapshot     NVARCHAR(250) NOT NULL,
    VariantNameSnapshot     NVARCHAR(200),
    SupplierNameSnapshot    NVARCHAR(200),
	CurrencyCodeSnapshot	NVARCHAR(10),
    PriceSnapshot           DECIMAL(18,2),
    PrimaryImageUrl         NVARCHAR(500),
    SummarySnapshot         NVARCHAR(500),

    CreatedOn               DATETIME2 DEFAULT GETDATE(),

    CONSTRAINT FK_CatalogProduct_Catalog
        FOREIGN KEY (CatalogId)
        REFERENCES Catalog(CatalogId),

    CONSTRAINT FK_CatalogProduct_Product
        FOREIGN KEY (ProductId)
        REFERENCES ProductMaster(ProductId),

    CONSTRAINT FK_CatalogProduct_Variant
        FOREIGN KEY (VariantId)
        REFERENCES ProductVariant(VariantId),

	CONSTRAINT FK_CatalogProduct_Currency
		FOREIGN KEY (CurrencyCodeSnapshot)
		REFERENCES Currency(CurrencyCode)
)
GO

CREATE TABLE CatalogAccessLog
(
    AccessLogId     INT IDENTITY PRIMARY KEY,

    CatalogId       INT NOT NULL,
    AccessTime      DATETIME2 DEFAULT GETDATE(),

    Email           NVARCHAR(150),
    IPAddress       NVARCHAR(100),

    CONSTRAINT FK_CatalogAccessLog_Catalog
        FOREIGN KEY (CatalogId)
        REFERENCES Catalog(CatalogId)
)
GO

CREATE TABLE CatalogOTP
(
    OTPId           INT IDENTITY PRIMARY KEY,

    CatalogId       INT NOT NULL,
    Email           NVARCHAR(150) NOT NULL,

    OTPCode         NVARCHAR(10) NOT NULL,

    CreatedOn       DATETIME2 DEFAULT GETDATE(),
    ExpiryTime      DATETIME2 NOT NULL,

    IsUsed          BIT DEFAULT 0,

    CONSTRAINT FK_CatalogOTP_Catalog
        FOREIGN KEY (CatalogId)
        REFERENCES Catalog(CatalogId)
)
GO

CREATE TABLE CatalogSelection
(
    SelectionId             INT IDENTITY PRIMARY KEY,

    CatalogId               INT NOT NULL,
    CatalogProductId        INT NOT NULL,

    Quantity                INT DEFAULT 1,
	CurrencyCode			NVARCHAR(10),
    ProductNameSnapshot     NVARCHAR(250),
    VariantNameSnapshot     NVARCHAR(200),

    SelectedPrice           DECIMAL(18,2),
    SelectedOn              DATETIME2 DEFAULT GETDATE(),

    CONSTRAINT FK_CatalogSelection_Catalog
        FOREIGN KEY (CatalogId)
        REFERENCES Catalog(CatalogId),

    CONSTRAINT FK_CatalogSelection_CatalogProduct
        FOREIGN KEY (CatalogProductId)
        REFERENCES CatalogProduct(CatalogProductId),

	CONSTRAINT FK_CatalogSelection_Currency
		FOREIGN KEY (CurrencyCode)
		REFERENCES Currency(CurrencyCode)
)
GO

CREATE TABLE CatalogSubmission
(
    SubmissionId            INT IDENTITY PRIMARY KEY,

    CatalogId               INT NOT NULL,

    SubmittedByEmail        NVARCHAR(150),
    SubmittedOn             DATETIME2 DEFAULT GETDATE(),

    TotalProducts           INT,
    EstimatedTotalCost      DECIMAL(18,2),

    CONSTRAINT FK_CatalogSubmission_Catalog
        FOREIGN KEY (CatalogId)
        REFERENCES Catalog(CatalogId)
)
GO

CREATE TABLE CatalogPayment
(
    PaymentId           INT IDENTITY PRIMARY KEY,
    CatalogId           INT NOT NULL,

    PaymentDate         DATE NOT NULL,

    Amount              DECIMAL(18,2) NOT NULL,
    CurrencyCode        NVARCHAR(10) NOT NULL,
    PaymentModeId       INT NOT NULL,
    IsTokenPayment      BIT DEFAULT 0,

    Notes               NVARCHAR(500),
    CreatedOn           DATETIME2 DEFAULT GETDATE(),

    CONSTRAINT FK_CatalogPayment_Catalog
        FOREIGN KEY (CatalogId)
        REFERENCES Catalog(CatalogId),

    CONSTRAINT FK_CatalogPayment_Mode
        FOREIGN KEY (PaymentModeId)
        REFERENCES PaymentMode(PaymentModeId),

    CONSTRAINT FK_CatalogPayment_Currency
        FOREIGN KEY (CurrencyCode)
        REFERENCES Currency(CurrencyCode)
)
GO

CREATE TABLE CatalogOrder
(
    OrderId             INT IDENTITY PRIMARY KEY,
    CatalogId           INT NOT NULL,

    OrderNumber         NVARCHAR(50) UNIQUE NOT NULL,

    SupplierId          INT NOT NULL,
    OrderDate           DATE NOT NULL,

    CurrencyCode        NVARCHAR(10) NOT NULL,
    TotalAmount         DECIMAL(18,2),

    OrderStatus         NVARCHAR(50) DEFAULT 'Pending',	--Pending, SupplierOrdered, SupplierConfirmed, InProduction, Shipped, Delivered, Cancelled
    Notes               NVARCHAR(500),

    CreatedOn           DATETIME2 DEFAULT GETDATE(),

    CONSTRAINT FK_CatalogOrder_Catalog
        FOREIGN KEY (CatalogId)
        REFERENCES Catalog(CatalogId),

    CONSTRAINT FK_CatalogOrder_Supplier
        FOREIGN KEY (SupplierId)
        REFERENCES Supplier(SupplierId),

    CONSTRAINT FK_CatalogOrder_Currency
        FOREIGN KEY (CurrencyCode)
        REFERENCES Currency(CurrencyCode)
)
GO

CREATE TABLE CatalogOrderItem
(
    OrderItemId             INT IDENTITY PRIMARY KEY,

    OrderId                 INT NOT NULL,
    CatalogSelectionId      INT NOT NULL,
    ProductId               INT NOT NULL,
    VariantId               INT NULL,

    ProductNameSnapshot     NVARCHAR(250),
    VariantNameSnapshot     NVARCHAR(200),

    Quantity                INT NOT NULL,
    SupplierPrice           DECIMAL(18,2),
    CurrencyCode            NVARCHAR(10),
    LineTotal               DECIMAL(18,2),

    CONSTRAINT FK_CatalogOrderItem_Order
        FOREIGN KEY (OrderId)
        REFERENCES CatalogOrder(OrderId),

    CONSTRAINT FK_CatalogOrderItem_Selection
        FOREIGN KEY (CatalogSelectionId)
        REFERENCES CatalogSelection(SelectionId),

    CONSTRAINT FK_CatalogOrderItem_Product
        FOREIGN KEY (ProductId)
        REFERENCES ProductMaster(ProductId),

    CONSTRAINT FK_CatalogOrderItem_Variant
        FOREIGN KEY (VariantId)
        REFERENCES ProductVariant(VariantId),

    CONSTRAINT FK_CatalogOrderItem_Currency
        FOREIGN KEY (CurrencyCode)
        REFERENCES Currency(CurrencyCode)
)
GO

CREATE TABLE CatalogSession
(
    SessionId UNIQUEIDENTIFIER PRIMARY KEY,
    CatalogId INT NOT NULL,
    SessionToken NVARCHAR(200) NOT NULL,
    CreatedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    LastHeartbeat DATETIME2 NOT NULL,
    IPAddress NVARCHAR(50),
    UserAgent NVARCHAR(500),
    IsClosed BIT DEFAULT 0
)
GO

CREATE TABLE ApplicationLog
(
    LogId               BIGINT IDENTITY PRIMARY KEY,
    LogLevel            NVARCHAR(20) NOT NULL,  -- Info / Warning / Error / Debug

    ModuleName          NVARCHAR(100) NOT NULL,	-- catalog / product / auth / application
    EntityName          NVARCHAR(100),		    -- Catalog / OTP / Customer / Product
    EntityId            NVARCHAR(100),			-- CatalogId / ProductId etc

    ActionName          NVARCHAR(100),			-- CatalogCreated / OTPGenerated / CatalogSubmitted
    Message             NVARCHAR(1000),
    AdditionalData      NVARCHAR(MAX),			-- JSON payload if required

    UserId              INT NULL,
    UserEmail           NVARCHAR(150) NULL,
    IPAddress           NVARCHAR(100) NULL,
    CreatedOn           DATETIME2 DEFAULT GETDATE()
)
GO

--INDEXES
CREATE INDEX IX_SystemLog_Module ON SystemLog(ModuleName)
GO

CREATE INDEX IX_SystemLog_Entity ON SystemLog(EntityName, EntityId)
GO

CREATE INDEX IX_SystemLog_CreatedOn ON SystemLog(CreatedOn)
GO

CREATE INDEX IX_Product_Category ON ProductMaster(ProductCategoryId)
GO

CREATE INDEX IX_ProductVariant_Product ON ProductVariant(ProductId)
GO

CREATE INDEX IX_VariantAttribute_Variant ON VariantAttribute(VariantId)
GO

CREATE INDEX IX_ProductAttribute_Product ON ProductAttribute(ProductId)
GO

CREATE INDEX IX_ProductRelation_Product ON ProductRelation(ProductId)
GO

CREATE INDEX IX_ProductRelation_RelatedProduct ON ProductRelation(RelatedProductId)
GO

CREATE INDEX IX_ProductTagMapping_Product ON ProductTagMapping(ProductId)
GO

CREATE INDEX IX_ProductTagMapping_Tag ON ProductTagMapping(TagId)
GO

CREATE INDEX IX_ApplicationLog_Module ON ApplicationLog(ModuleName)
GO

CREATE INDEX IX_ApplicationLog_Entity ON ApplicationLog(EntityName, EntityId)
GO

CREATE INDEX IX_ApplicationLog_CreatedOn ON ApplicationLog(CreatedOn)
GO

CREATE INDEX IX_CatalogPayment_Catalog ON CatalogPayment(CatalogId)
GO

CREATE INDEX IX_CatalogPayment_Date ON CatalogPayment(PaymentDate)
GO

CREATE INDEX IX_CatalogOrder_Catalog ON CatalogOrder(CatalogId)
GO

CREATE INDEX IX_CatalogOrderItem_Order ON CatalogOrderItem(OrderId)
GO

CREATE INDEX IX_CatalogOrderItem_Product ON CatalogOrderItem(ProductId)
GO

INSERT INTO Currency VALUES ('USD','US Dollar','$',1);
INSERT INTO Currency VALUES ('RMB','Chinese Yuan','¥',1);
INSERT INTO Currency VALUES ('INR','Indian Rupee','₹',1);