USE CatalogDB
GO

IF OBJECT_ID('sp_application_log_write') IS NOT NULL
	DROP PROCEDURE sp_application_log_write
GO

IF OBJECT_ID('sp_catalog_session_close') IS NOT NULL
	DROP PROCEDURE sp_catalog_session_close
GO

IF OBJECT_ID('sp_catalog_session_heartbeat') IS NOT NULL
	DROP PROCEDURE sp_catalog_session_heartbeat
GO

IF OBJECT_ID('sp_catalog_session_open') IS NOT NULL
	DROP PROCEDURE sp_catalog_session_open
GO

IF OBJECT_ID('sp_catalog_order_getbyid') IS NOT NULL
	DROP PROCEDURE sp_catalog_order_getbyid
GO

IF OBJECT_ID('sp_catalog_order_create') IS NOT NULL
	DROP PROCEDURE sp_catalog_order_create
GO

IF OBJECT_ID('sp_catalog_payment_getbycatalog') IS NOT NULL
	DROP PROCEDURE sp_catalog_payment_getbycatalog
GO

IF OBJECT_ID('sp_catalog_payment_add') IS NOT NULL
	DROP PROCEDURE sp_catalog_payment_add
GO

IF OBJECT_ID('sp_catalog_catalog_submitwithselection') IS NOT NULL
	DROP PROCEDURE sp_catalog_catalog_submitwithselection
GO

IF OBJECT_ID('sp_catalog_catalog_createwithproducts') IS NOT NULL
	DROP PROCEDURE sp_catalog_catalog_createwithproducts
GO

IF OBJECT_ID('sp_catalog_catalog_getsubmitted') IS NOT NULL
	DROP PROCEDURE sp_catalog_catalog_getsubmitted
GO

IF OBJECT_ID('sp_catalog_catalog_submit') IS NOT NULL
	DROP PROCEDURE sp_catalog_catalog_submit
GO

IF OBJECT_ID('sp_catalog_selection_getbycatalog') IS NOT NULL
	DROP PROCEDURE sp_catalog_selection_getbycatalog
GO

IF OBJECT_ID('sp_catalog_selection_save') IS NOT NULL
	DROP PROCEDURE sp_catalog_selection_save
GO

IF OBJECT_ID('sp_catalog_accesslog_create') IS NOT NULL
	DROP PROCEDURE sp_catalog_accesslog_create
GO

IF OBJECT_ID('sp_catalog_otp_markused') IS NOT NULL
	DROP PROCEDURE sp_catalog_otp_markused
GO

IF OBJECT_ID('sp_catalog_otp_verify') IS NOT NULL
	DROP PROCEDURE sp_catalog_otp_verify
GO

IF OBJECT_ID('sp_catalog_otp_generate') IS NOT NULL
	DROP PROCEDURE sp_catalog_otp_generate
GO

IF OBJECT_ID('sp_catalog_catalogproduct_getbycatalog') IS NOT NULL
	DROP PROCEDURE sp_catalog_catalogproduct_getbycatalog
GO

IF OBJECT_ID('sp_catalog_catalogproduct_add') IS NOT NULL
	DROP PROCEDURE sp_catalog_catalogproduct_add
GO

IF OBJECT_ID('sp_catalog_catalog_updatestatus') IS NOT NULL
	DROP PROCEDURE sp_catalog_catalog_updatestatus
GO

IF OBJECT_ID('sp_catalog_catalog_getbyid') IS NOT NULL
	DROP PROCEDURE sp_catalog_catalog_getbyid
GO

IF OBJECT_ID('sp_catalog_catalog_getbytoken') IS NOT NULL
	DROP PROCEDURE sp_catalog_catalog_getbytoken
GO

IF OBJECT_ID('sp_catalog_catalog_create') IS NOT NULL
	DROP PROCEDURE sp_catalog_catalog_create
GO

IF OBJECT_ID('sp_catalog_customer_getbyemail') IS NOT NULL
	DROP PROCEDURE sp_catalog_customer_getbyemail
GO

IF OBJECT_ID('sp_catalog_customer_create') IS NOT NULL
	DROP PROCEDURE sp_catalog_customer_create
GO

IF OBJECT_ID('sp_adminuser_changepassword') IS NOT NULL
	DROP PROCEDURE sp_adminuser_changepassword
GO

IF OBJECT_ID('sp_adminuser_getbyemail') IS NOT NULL
	DROP PROCEDURE sp_adminuser_getbyemail
GO

IF OBJECT_ID('sp_system_log_write') IS NOT NULL
	DROP PROCEDURE sp_system_log_write
GO

IF EXISTS(SELECT * FROM [sys].[types] WHERE [is_table_type] = 1 AND [name] = N'CatalogOrderItemInputType') 
	DROP TYPE CatalogOrderItemInputType
GO

IF EXISTS(SELECT * FROM [sys].[types] WHERE [is_table_type] = 1 AND [name] = N'CatalogSelectionInputType') 
	DROP TYPE CatalogSelectionInputType 
GO

IF EXISTS(SELECT * FROM [sys].[types] WHERE [is_table_type] = 1 AND [name] = N'CatalogProductInputType') 
	DROP TYPE CatalogProductInputType 
GO

-- USER TABLE TYPE
CREATE TYPE CatalogProductInputType AS TABLE
(
    ProductId INT,
    VariantId INT NULL,
    DisplayOrder INT,

    ProductNameSnapshot NVARCHAR(250),
    VariantNameSnapshot NVARCHAR(200),
    SupplierNameSnapshot NVARCHAR(200),

    PriceSnapshot DECIMAL(18,2),
    CurrencyCodeSnapshot NVARCHAR(10),

    PrimaryImageUrl NVARCHAR(500),
    SummarySnapshot NVARCHAR(500)
)
GO

CREATE TYPE CatalogSelectionInputType AS TABLE
(
    CatalogProductId        INT,
    Quantity                INT,

    ProductNameSnapshot     NVARCHAR(250),
    VariantNameSnapshot     NVARCHAR(200),

    SelectedPrice           DECIMAL(18,2),
    CurrencyCode			NVARCHAR(10)
)
GO

CREATE TYPE CatalogOrderItemInputType AS TABLE
(
    CatalogSelectionId INT,

    ProductId INT,
    VariantId INT NULL,

    ProductNameSnapshot NVARCHAR(250),
    VariantNameSnapshot NVARCHAR(200),

    Quantity INT,

    SupplierPrice DECIMAL(18,2),
    CurrencyCode NVARCHAR(10)
)
GO

-- SP
CREATE PROCEDURE sp_system_log_write
(
    @LogLevel NVARCHAR(20),
    @ModuleName NVARCHAR(100),
    @EntityName NVARCHAR(100),
    @EntityId NVARCHAR(100),
    @ActionName NVARCHAR(100),
    @Message NVARCHAR(1000),
    @AdditionalData NVARCHAR(MAX) = NULL,
    @UserId INT = NULL,
    @UserEmail NVARCHAR(150) = NULL,
    @IPAddress NVARCHAR(100) = NULL
)
AS
BEGIN

	SET NOCOUNT ON

	INSERT INTO SystemLog
	(
		LogLevel,
		ModuleName,
		EntityName,
		EntityId,
		ActionName,
		Message,
		AdditionalData,
		UserId,
		UserEmail,
		IPAddress
	)
	VALUES
	(
		@LogLevel,
		@ModuleName,
		@EntityName,
		@EntityId,
		@ActionName,
		@Message,
		@AdditionalData,
		@UserId,
		@UserEmail,
		@IPAddress
	)

END
GO

CREATE PROCEDURE sp_adminuser_getbyemail
(
    @Email NVARCHAR(200)
)
AS
BEGIN

	SELECT	AdminUserId, Email, PasswordHash, FullName, IsActive
	FROM	AdminUser
	WHERE	Email = @Email

END
GO

CREATE PROCEDURE sp_adminuser_changepassword
(
    @AdminUserId INT,
    @PasswordHash NVARCHAR(500)
)
AS
BEGIN

	UPDATE	AdminUser
	SET		PasswordHash = @PasswordHash
	WHERE	AdminUserId = @AdminUserId AND
			IsActive = 1

END
GO

CREATE PROCEDURE sp_catalog_customer_create
(
    @CustomerType NVARCHAR(50),
    @CustomerName NVARCHAR(200),
    @PhoneNumber NVARCHAR(50),
    @Email NVARCHAR(150),
    @CompanyName NVARCHAR(200)
)
AS
BEGIN

	INSERT INTO Customer
	(
		CustomerType,
		CustomerName,
		PhoneNumber,
		Email,
		CompanyName
	)
	VALUES
	(
		@CustomerType,
		@CustomerName,
		@PhoneNumber,
		@Email,
		@CompanyName
	)

	SELECT SCOPE_IDENTITY() AS CustomerId

END
GO

CREATE PROCEDURE sp_catalog_customer_getbyemail
(
    @Email NVARCHAR(150)
)
AS
BEGIN

	SELECT	*
	FROM	Customer
	WHERE	Email = @Email AND
			IsActive = 1

END
GO

CREATE PROCEDURE sp_catalog_catalog_create
(
    @CatalogCode NVARCHAR(50),
    @CustomerId INT,
    @ValidTill DATETIME2,
    @AccessToken NVARCHAR(200)
)
AS
BEGIN

	INSERT INTO Catalog
	(
		CatalogCode,
		CustomerId,
		ValidTill,
		AccessToken
	)
	VALUES
	(
		@CatalogCode,
		@CustomerId,
		@ValidTill,
		@AccessToken
	)

	SELECT SCOPE_IDENTITY() AS CatalogId

END
GO

CREATE PROCEDURE sp_catalog_catalog_getbyid
(
    @CatalogId	INT
)
AS
BEGIN

	SELECT	*
	FROM	Catalog
	WHERE	CatalogId = @CatalogId

END
GO

CREATE PROCEDURE sp_catalog_catalog_getbytoken
(
    @AccessToken NVARCHAR(200)
)
AS
BEGIN

	SELECT	c.CatalogId, c.CatalogCode, c.ValidFrom, c.ValidTill, c.IsSubmitted,
			CASE 
				WHEN c.ValidTill IS NOT NULL AND c.ValidTill < GETUTCDATE()
				THEN 1
				ELSE 0
			END AS IsExpired, cust.CustomerName
	FROM	Catalog c
	JOIN Customer cust ON c.CustomerId = cust.CustomerId
	WHERE	c.AccessToken = @AccessToken

END
GO

CREATE PROCEDURE sp_catalog_catalog_updatestatus
(
    @CatalogId INT,
    @CatalogStatus NVARCHAR(50)
)
AS
BEGIN

	UPDATE	Catalog
	SET		CatalogStatus = @CatalogStatus
	WHERE	CatalogId = @CatalogId

END
GO

CREATE PROCEDURE sp_catalog_catalogproduct_add
(
    @CatalogId INT,
    @ProductId INT,
    @VariantId INT,
    @DisplayOrder INT,
    @ProductNameSnapshot NVARCHAR(250),
    @VariantNameSnapshot NVARCHAR(200),
    @SupplierNameSnapshot NVARCHAR(200),
    @PriceSnapshot DECIMAL(18,2),
    @PrimaryImageUrl NVARCHAR(500),
    @SummarySnapshot NVARCHAR(500)
)
AS
BEGIN

	INSERT INTO CatalogProduct
	(
		CatalogId,
		ProductId,
		VariantId,
		DisplayOrder,
		ProductNameSnapshot,
		VariantNameSnapshot,
		SupplierNameSnapshot,
		PriceSnapshot,
		PrimaryImageUrl,
		SummarySnapshot
	)
	VALUES
	(
		@CatalogId,
		@ProductId,
		@VariantId,
		@DisplayOrder,
		@ProductNameSnapshot,
		@VariantNameSnapshot,
		@SupplierNameSnapshot,
		@PriceSnapshot,
		@PrimaryImageUrl,
		@SummarySnapshot
	)

END
GO

CREATE PROCEDURE sp_catalog_catalogproduct_getbycatalog
(
    @CatalogId INT
)
AS
BEGIN

	SELECT	*
	FROM	CatalogProduct
	WHERE	CatalogId = @CatalogId
	ORDER BY DisplayOrder

END
GO

CREATE PROCEDURE sp_catalog_otp_generate
(
    @CatalogId INT,
    @Email NVARCHAR(150),
    @OTPCode NVARCHAR(10),
    @ExpiryTime DATETIME2
)
AS
BEGIN

	INSERT INTO CatalogOTP 
	(
		CatalogId,
		Email,
		OTPCode,
		ExpiryTime
	)
	VALUES
	(
		@CatalogId,
		@Email,
		@OTPCode,
		@ExpiryTime
	)

END
GO

CREATE PROCEDURE sp_catalog_otp_verify
(
    @CatalogId INT,
    @Email NVARCHAR(150),
    @OTPCode NVARCHAR(10)
)
AS
BEGIN

	SELECT	*
	FROM	CatalogOTP
	WHERE	CatalogId = @CatalogId AND
			Email = @Email AND 
			OTPCode = @OTPCode AND 
			IsUsed = 0 AND 
			ExpiryTime >= GETDATE()

END
GO

CREATE PROCEDURE sp_catalog_otp_markused
(
    @OTPId INT
)
AS
BEGIN

	UPDATE	CatalogOTP
	SET		IsUsed = 1
	WHERE	OTPId = @OTPId

END
GO

CREATE PROCEDURE sp_catalog_accesslog_create
(
    @CatalogId INT,
    @Email NVARCHAR(150),
    @IPAddress NVARCHAR(100)
)
AS
BEGIN

	INSERT INTO CatalogAccessLog
	(
		CatalogId,
		Email,
		IPAddress
	)
	VALUES
	(
		@CatalogId,
		@Email,
		@IPAddress
	)

END
GO

CREATE PROCEDURE sp_catalog_selection_save
(
    @CatalogId INT,
    @CatalogProductId INT,
    @Quantity INT,
    @ProductNameSnapshot NVARCHAR(250),
    @VariantNameSnapshot NVARCHAR(200),
    @SelectedPrice DECIMAL(18,2)
)
AS
BEGIN

	INSERT INTO CatalogSelection
	(
		CatalogId,
		CatalogProductId,
		Quantity,
		ProductNameSnapshot,
		VariantNameSnapshot,
		SelectedPrice
	)
	VALUES
	(
		@CatalogId,
		@CatalogProductId,
		@Quantity,
		@ProductNameSnapshot,
		@VariantNameSnapshot,
		@SelectedPrice
	)

END
GO

CREATE PROCEDURE sp_catalog_selection_getbycatalog
(
    @CatalogId INT
)
AS
BEGIN

	SELECT	*
	FROM	CatalogSelection
	WHERE	CatalogId = @CatalogId

END
GO

CREATE PROCEDURE sp_catalog_catalog_submit
(
    @CatalogId INT,
    @SubmittedByEmail NVARCHAR(150),
    @TotalProducts INT,
    @EstimatedTotalCost DECIMAL(18,2)
)
AS
BEGIN

	INSERT INTO CatalogSubmission
	(
		CatalogId,
		SubmittedByEmail,
		TotalProducts,
		EstimatedTotalCost
	)
	VALUES
	(
		@CatalogId,
		@SubmittedByEmail,
		@TotalProducts,
		@EstimatedTotalCost
	)

	UPDATE	Catalog
	SET		IsSubmitted = 1,
			SubmittedOn = GETDATE()
	WHERE	CatalogId = @CatalogId

END
GO

CREATE PROCEDURE sp_catalog_catalog_getsubmitted
(
    @CatalogId INT
)
AS
BEGIN

	SELECT	C.*, CS.SubmittedByEmail, CS.SubmittedOn, CS.TotalProducts,
			CS.EstimatedTotalCost
	FROM	Catalog C
	JOIN CatalogSubmission CS ON C.CatalogId = CS.CatalogId
	WHERE	C.CatalogId = @CatalogId

END
GO

CREATE PROCEDURE sp_catalog_catalog_createwithproducts
(
    @CatalogCode NVARCHAR(50),
    @CustomerId INT,
    @ValidTill DATETIME2,
    @CreatedByUserId INT,
    @Products CatalogProductInputType READONLY
)
AS
BEGIN

SET NOCOUNT ON

BEGIN TRY

    BEGIN TRANSACTION

    DECLARE @CatalogId INT
    DECLARE @AccessToken NVARCHAR(200)

    SET @AccessToken = REPLACE(NEWID(),'-','')

    INSERT INTO Catalog
    (
        CatalogCode,
        CustomerId,
        CreatedByUserId,
        ValidTill,
        AccessToken,
        CatalogStatus
    )
    VALUES
    (
        @CatalogCode,
        @CustomerId,
        @CreatedByUserId,
        @ValidTill,
        @AccessToken,
        'Sent'
    )

    SET @CatalogId = SCOPE_IDENTITY()

    INSERT INTO CatalogProduct
	(
		CatalogId,
		ProductId,
		VariantId,
		DisplayOrder,
		ProductNameSnapshot,
		VariantNameSnapshot,
		SupplierNameSnapshot,
		PriceSnapshot,
		CurrencyCodeSnapshot,
		PrimaryImageUrl,
		SummarySnapshot
	)
	SELECT
		@CatalogId,
		ProductId,
		VariantId,
		DisplayOrder,
		ProductNameSnapshot,
		VariantNameSnapshot,
		SupplierNameSnapshot,
		PriceSnapshot,
		CurrencyCodeSnapshot,
		PrimaryImageUrl,
		SummarySnapshot
	FROM	@Products

    COMMIT TRANSACTION

    SELECT
        @CatalogId AS CatalogId,
        @AccessToken AS AccessToken

END TRY
BEGIN CATCH

    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION

    THROW

END CATCH

END
GO

CREATE PROCEDURE sp_catalog_catalog_submitwithselection
(
    @CatalogId INT,
    @SubmittedByEmail NVARCHAR(150),
    @Selections CatalogSelectionInputType READONLY
)
AS
BEGIN

SET NOCOUNT ON

BEGIN TRY

    BEGIN TRANSACTION

    ------------------------------------------------
    -- Insert Selections
    ------------------------------------------------

    INSERT INTO CatalogSelection
	(
		CatalogId,
		CatalogProductId,
		Quantity,
		ProductNameSnapshot,
		VariantNameSnapshot,
		SelectedPrice,
		CurrencyCode
	)
	SELECT
		@CatalogId,
		CatalogProductId,
		Quantity,
		ProductNameSnapshot,
		VariantNameSnapshot,
		SelectedPrice,
		CurrencyCode
	FROM	@Selections

    ------------------------------------------------
    -- Calculate totals
    ------------------------------------------------

    DECLARE @TotalProducts INT
    DECLARE @TotalCost DECIMAL(18,2)

    SELECT	@TotalProducts = COUNT(*),
			@TotalCost = SUM(Quantity * SelectedPrice)
    FROM	@Selections

    ------------------------------------------------
    -- Insert Submission
    ------------------------------------------------

    INSERT INTO CatalogSubmission
    (
        CatalogId,
        SubmittedByEmail,
        TotalProducts,
        EstimatedTotalCost
    )
    VALUES
    (
        @CatalogId,
        @SubmittedByEmail,
        @TotalProducts,
        @TotalCost
    )

    ------------------------------------------------
    -- Lock catalog
    ------------------------------------------------

    UPDATE	Catalog
    SET		IsSubmitted = 1,
			SubmittedOn = GETDATE(),
			CatalogStatus = 'Submitted'
    WHERE	CatalogId = @CatalogId

    COMMIT TRANSACTION

END TRY
BEGIN CATCH

    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION

    THROW

END CATCH

END
GO

CREATE PROCEDURE sp_catalog_payment_add
(
    @CatalogId INT,
    @PaymentDate DATE,
    @Amount DECIMAL(18,2),
    @CurrencyCode NVARCHAR(10),
    @PaymentModeId INT,
    @IsTokenPayment BIT,
    @Notes NVARCHAR(500)
)
AS
BEGIN

	INSERT INTO CatalogPayment
	(
		CatalogId,
		PaymentDate,
		Amount,
		CurrencyCode,
		PaymentModeId,
		IsTokenPayment,
		Notes
	)
	VALUES
	(
		@CatalogId,
		@PaymentDate,
		@Amount,
		@CurrencyCode,
		@PaymentModeId,
		@IsTokenPayment,
		@Notes
	)

END
GO

CREATE PROCEDURE sp_catalog_payment_getbycatalog
(
    @CatalogId INT
)
AS
BEGIN

	SELECT	CP.PaymentId, CP.PaymentDate, CP.Amount, C.CurrencyName,
			PM.ModeName, CP.IsTokenPayment, CP.Notes
	FROM	CatalogPayment CP
	JOIN Currency C ON CP.CurrencyCode = C.CurrencyCode
	JOIN PaymentMode PM ON CP.PaymentModeId = PM.PaymentModeId
	WHERE	CP.CatalogId = @CatalogId
	ORDER BY CP.PaymentDate

END
GO

CREATE PROCEDURE sp_catalog_order_create
(
    @CatalogId INT,
    @SupplierId INT,
    @OrderNumber NVARCHAR(50),
    @OrderDate DATE,
    @CurrencyCode NVARCHAR(10),

    @Items CatalogOrderItemInputType READONLY
)
AS
BEGIN

	SET NOCOUNT ON

	BEGIN TRY

		BEGIN TRANSACTION

		DECLARE @OrderId INT
		DECLARE @TotalAmount DECIMAL(18,2)

		------------------------------------------------
		-- Create Order
		------------------------------------------------

		INSERT INTO CatalogOrder
		(
			CatalogId,
			OrderNumber,
			SupplierId,
			OrderDate,
			CurrencyCode
		)
		VALUES
		(
			@CatalogId,
			@OrderNumber,
			@SupplierId,
			@OrderDate,
			@CurrencyCode
		)

		SET @OrderId = SCOPE_IDENTITY()

		------------------------------------------------
		-- Insert Order Items
		------------------------------------------------

		INSERT INTO CatalogOrderItem
		(
			OrderId,
			CatalogSelectionId,
			ProductId,
			VariantId,
			ProductNameSnapshot,
			VariantNameSnapshot,
			Quantity,
			SupplierPrice,
			CurrencyCode,
			LineTotal
		)
		SELECT
			@OrderId,
			CatalogSelectionId,
			ProductId,
			VariantId,
			ProductNameSnapshot,
			VariantNameSnapshot,
			Quantity,
			SupplierPrice,
			CurrencyCode,
			Quantity * SupplierPrice
		FROM	@Items

		------------------------------------------------
		-- Calculate Order Total
		------------------------------------------------

		SELECT	@TotalAmount = SUM(LineTotal)
		FROM	CatalogOrderItem
		WHERE	OrderId = @OrderId

		UPDATE	CatalogOrder
		SET		TotalAmount = @TotalAmount
		WHERE	OrderId = @OrderId

		COMMIT TRANSACTION

		SELECT	@OrderId AS OrderId

	END TRY
	BEGIN CATCH
		IF @@TRANCOUNT > 0
			ROLLBACK TRANSACTION

		THROW
	END CATCH
END
GO

CREATE PROCEDURE sp_catalog_order_getbyid
(
    @OrderId INT
)
AS
BEGIN
	SELECT	*
	FROM	CatalogOrder
	WHERE	OrderId = @OrderId

	SELECT	*
	FROM	CatalogOrderItem
	WHERE	OrderId = @OrderId
END
GO

CREATE PROCEDURE sp_catalog_session_open
(
    @CatalogId INT,
    @SessionToken NVARCHAR(200),
    @IPAddress NVARCHAR(50),
    @UserAgent NVARCHAR(500)
)
AS
BEGIN

	DECLARE @ActiveSessionCount INT

	SELECT @ActiveSessionCount = COUNT(*)
	FROM CatalogSession
	WHERE CatalogId = @CatalogId
	AND IsClosed = 0
	AND LastHeartbeat > DATEADD(MINUTE,-10,GETUTCDATE())

	IF @ActiveSessionCount > 0
	BEGIN
		RAISERROR('Catalog already opened in another session',16,1)
		RETURN
	END

	INSERT INTO CatalogSession
	(
		SessionId,
		CatalogId,
		SessionToken,
		LastHeartbeat,
		IPAddress,
		UserAgent
	)
	VALUES
	(
		NEWID(),
		@CatalogId,
		@SessionToken,
		GETUTCDATE(),
		@IPAddress,
		@UserAgent
	)

END
GO

CREATE PROCEDURE sp_catalog_session_heartbeat
(
    @SessionToken NVARCHAR(200)
)
AS
BEGIN

	UPDATE	CatalogSession
	SET		LastHeartbeat = GETUTCDATE()
	WHERE	SessionToken = @SessionToken AND
			IsClosed = 0

END
GO

CREATE PROCEDURE sp_catalog_session_close
(
    @SessionToken NVARCHAR(200)
)
AS
BEGIN

	UPDATE	CatalogSession
	SET		IsClosed = 1
	WHERE	SessionToken = @SessionToken

END
GO

CREATE PROCEDURE sp_application_log_write
(
    @LogLevel NVARCHAR(20),
    @ModuleName NVARCHAR(100),
    @EntityName NVARCHAR(100),
    @EntityId NVARCHAR(100),
    @ActionName NVARCHAR(100),
    @Message NVARCHAR(1000),
    @AdditionalData NVARCHAR(MAX) = NULL,
    @UserId INT = NULL,
    @UserEmail NVARCHAR(150) = NULL,
    @IPAddress NVARCHAR(100) = NULL
)
AS
BEGIN

	SET NOCOUNT ON

	INSERT INTO ApplicationLog
	(
		LogLevel,
		ModuleName,
		EntityName,
		EntityId,
		ActionName,
		Message,
		AdditionalData,
		UserId,
		UserEmail,
		IPAddress
	)
	VALUES
	(
		@LogLevel,
		@ModuleName,
		@EntityName,
		@EntityId,
		@ActionName,
		@Message,
		@AdditionalData,
		@UserId,
		@UserEmail,
		@IPAddress
	)

END
GO