-- =====================================================================
--  Car Rental Management System  (Group 2 project)  -  SQL Server script
--  The application runs this script automatically on first start-up.
--  You can also run it yourself in SQL Server Management Studio (SSMS).
--
--  13 related tables:
--  Roles, Users, CarCategories, Cars, Customers, Bookings, Rentals,
--  Returns, Payments, Maintenance, Insurance, AuditLog, Settings
--
--  Seed logins (passwords are stored as PBKDF2 hashes, never plain text):
--     Group4      / 6849          (Administrator)
--     agent       / Agent@123     (Booking Agent)
--     accountant  / Account@123   (Accountant)
-- =====================================================================
IF DB_ID(N'CarRentalMgmtDB') IS NULL
    CREATE DATABASE CarRentalMgmtDB;
GO

USE CarRentalMgmtDB;
GO

-- ---------------------------- TABLES ---------------------------------
IF OBJECT_ID(N'dbo.Roles', N'U') IS NULL
CREATE TABLE dbo.Roles (
    RoleID    INT           NOT NULL CONSTRAINT PK_Roles PRIMARY KEY,
    RoleName  NVARCHAR(30)  NOT NULL CONSTRAINT UQ_Roles_Name UNIQUE
);
GO

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
CREATE TABLE dbo.Users (
    UserID          INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
    Username        NVARCHAR(50)  NOT NULL CONSTRAINT UQ_Users_Username UNIQUE,
    PasswordHash    NVARCHAR(200) NOT NULL,
    FullName        NVARCHAR(100) NOT NULL,
    RoleID          INT           NOT NULL CONSTRAINT FK_Users_Roles FOREIGN KEY REFERENCES dbo.Roles(RoleID),
    IsActive        BIT           NOT NULL CONSTRAINT DF_Users_Active DEFAULT 1,
    FailedAttempts  INT           NOT NULL CONSTRAINT DF_Users_Failed DEFAULT 0,
    LockedUntil     DATETIME      NULL,
    LastLogin       DATETIME      NULL,
    CreatedAt       DATETIME      NOT NULL CONSTRAINT DF_Users_Created DEFAULT GETDATE()
);
GO

IF OBJECT_ID(N'dbo.CarCategories', N'U') IS NULL
CREATE TABLE dbo.CarCategories (
    CategoryID      INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CarCategories PRIMARY KEY,
    CategoryName    NVARCHAR(50)  NOT NULL CONSTRAINT UQ_CarCategories_Name UNIQUE,
    [Description]   NVARCHAR(200) NULL,
    DefaultDeposit  DECIMAL(10,2) NOT NULL CONSTRAINT DF_CarCategories_Dep DEFAULT 100
);
GO

IF OBJECT_ID(N'dbo.Cars', N'U') IS NULL
CREATE TABLE dbo.Cars (
    CarID        INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Cars PRIMARY KEY,
    PlateNumber  NVARCHAR(20)  NOT NULL CONSTRAINT UQ_Cars_Plate UNIQUE,
    CategoryID   INT           NOT NULL CONSTRAINT FK_Cars_Categories FOREIGN KEY REFERENCES dbo.CarCategories(CategoryID),
    Make         NVARCHAR(50)  NOT NULL,
    Model        NVARCHAR(50)  NOT NULL,
    [Year]       INT           NOT NULL CONSTRAINT CK_Cars_Year CHECK ([Year] BETWEEN 1990 AND 2100),
    DailyRate    DECIMAL(10,2) NOT NULL CONSTRAINT CK_Cars_Rate CHECK (DailyRate > 0),
    Mileage      INT           NOT NULL CONSTRAINT DF_Cars_Mileage DEFAULT 0,
    ImagePath    NVARCHAR(260) NULL,
    Status       NVARCHAR(20)  NOT NULL CONSTRAINT DF_Cars_Status DEFAULT N'Available'
                 CONSTRAINT CK_Cars_Status CHECK (Status IN (N'Available', N'Rented', N'Maintenance'))
);
GO

IF OBJECT_ID(N'dbo.Customers', N'U') IS NULL
CREATE TABLE dbo.Customers (
    CustomerID       INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Customers PRIMARY KEY,
    FullName         NVARCHAR(100) NOT NULL,
    Phone            NVARCHAR(30)  NOT NULL,
    Email            NVARCHAR(100) NULL,
    [Address]        NVARCHAR(200) NULL,
    IDNumber         NVARCHAR(30)  NOT NULL CONSTRAINT UQ_Customers_ID UNIQUE,
    LicenceNumber    NVARCHAR(30)  NOT NULL CONSTRAINT UQ_Customers_Licence UNIQUE,
    LicenceExpiry    DATE          NOT NULL,
    IsBlacklisted    BIT           NOT NULL CONSTRAINT DF_Customers_Black DEFAULT 0,
    BlacklistReason  NVARCHAR(200) NULL,
    CreatedAt        DATETIME      NOT NULL CONSTRAINT DF_Customers_Created DEFAULT GETDATE()
);
GO

IF OBJECT_ID(N'dbo.Bookings', N'U') IS NULL
CREATE TABLE dbo.Bookings (
    BookingID    INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Bookings PRIMARY KEY,
    CustomerID   INT NOT NULL CONSTRAINT FK_Bookings_Customers FOREIGN KEY REFERENCES dbo.Customers(CustomerID),
    CarID        INT NOT NULL CONSTRAINT FK_Bookings_Cars FOREIGN KEY REFERENCES dbo.Cars(CarID),
    PickupDate   DATE NOT NULL,
    ReturnDate   DATE NOT NULL,
    TotalDays    INT  NOT NULL,
    DailyRate    DECIMAL(10,2) NOT NULL,
    TotalAmount  DECIMAL(10,2) NOT NULL,
    Status       NVARCHAR(20)  NOT NULL
                 CONSTRAINT CK_Bookings_Status CHECK (Status IN (N'Pending', N'Confirmed', N'Issued', N'Completed', N'Cancelled')),
    Notes        NVARCHAR(200) NULL,
    CreatedBy    INT NOT NULL CONSTRAINT FK_Bookings_Users FOREIGN KEY REFERENCES dbo.Users(UserID),
    CreatedAt    DATETIME NOT NULL CONSTRAINT DF_Bookings_Created DEFAULT GETDATE(),
    CONSTRAINT CK_Bookings_Dates CHECK (ReturnDate >= PickupDate)
);
GO

IF OBJECT_ID(N'dbo.Rentals', N'U') IS NULL
CREATE TABLE dbo.Rentals (
    RentalID       INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Rentals PRIMARY KEY,
    BookingID      INT NOT NULL CONSTRAINT UQ_Rentals_Booking UNIQUE
                   CONSTRAINT FK_Rentals_Bookings FOREIGN KEY REFERENCES dbo.Bookings(BookingID),
    IssueDate      DATETIME NOT NULL,
    FuelOut        NVARCHAR(10) NOT NULL,
    MileageOut     INT NOT NULL,
    DepositAmount  DECIMAL(10,2) NOT NULL CONSTRAINT DF_Rentals_Dep DEFAULT 0,
    IssuedBy       INT NOT NULL CONSTRAINT FK_Rentals_Users FOREIGN KEY REFERENCES dbo.Users(UserID),
    Status         NVARCHAR(10) NOT NULL CONSTRAINT DF_Rentals_Status DEFAULT N'Active'
                   CONSTRAINT CK_Rentals_Status CHECK (Status IN (N'Active', N'Closed'))
);
GO

IF OBJECT_ID(N'dbo.Returns', N'U') IS NULL
CREATE TABLE dbo.Returns (
    ReturnID         INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Returns PRIMARY KEY,
    RentalID         INT NOT NULL CONSTRAINT UQ_Returns_Rental UNIQUE
                     CONSTRAINT FK_Returns_Rentals FOREIGN KEY REFERENCES dbo.Rentals(RentalID),
    ReturnDate       DATETIME NOT NULL,
    FuelIn           NVARCHAR(10) NOT NULL,
    MileageIn        INT NOT NULL,
    LateDays         INT NOT NULL CONSTRAINT DF_Returns_Late DEFAULT 0,
    LateCharge       DECIMAL(10,2) NOT NULL CONSTRAINT DF_Returns_LateC DEFAULT 0,
    DamageCharge     DECIMAL(10,2) NOT NULL CONSTRAINT DF_Returns_Dmg DEFAULT 0,
    DamageNotes      NVARCHAR(200) NULL,
    FuelCharge       DECIMAL(10,2) NOT NULL CONSTRAINT DF_Returns_Fuel DEFAULT 0,
    RentalBalance    DECIMAL(10,2) NOT NULL CONSTRAINT DF_Returns_Bal DEFAULT 0,
    TotalDue         DECIMAL(10,2) NOT NULL CONSTRAINT DF_Returns_Due DEFAULT 0,
    DepositApplied   DECIMAL(10,2) NOT NULL CONSTRAINT DF_Returns_Applied DEFAULT 0,
    DepositRefund    DECIMAL(10,2) NOT NULL CONSTRAINT DF_Returns_Refund DEFAULT 0,
    AmountCollected  DECIMAL(10,2) NOT NULL CONSTRAINT DF_Returns_Coll DEFAULT 0,
    ReceivedBy       INT NOT NULL CONSTRAINT FK_Returns_Users FOREIGN KEY REFERENCES dbo.Users(UserID)
);
GO

IF OBJECT_ID(N'dbo.Payments', N'U') IS NULL
CREATE TABLE dbo.Payments (
    PaymentID    INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Payments PRIMARY KEY,
    BookingID    INT NOT NULL CONSTRAINT FK_Payments_Bookings FOREIGN KEY REFERENCES dbo.Bookings(BookingID),
    RentalID     INT NULL CONSTRAINT FK_Payments_Rentals FOREIGN KEY REFERENCES dbo.Rentals(RentalID),
    PaymentType  NVARCHAR(20) NOT NULL
                 CONSTRAINT CK_Payments_Type CHECK (PaymentType IN (N'Rental Payment', N'Deposit', N'Deposit Applied', N'Final Settlement', N'Deposit Refund')),
    Amount       DECIMAL(10,2) NOT NULL CONSTRAINT CK_Payments_Amount CHECK (Amount > 0),
    Method       NVARCHAR(20) NOT NULL,
    PaymentDate  DATETIME NOT NULL CONSTRAINT DF_Payments_Date DEFAULT GETDATE(),
    ReceivedBy   INT NOT NULL CONSTRAINT FK_Payments_Users FOREIGN KEY REFERENCES dbo.Users(UserID),
    Notes        NVARCHAR(200) NULL
);
GO

IF OBJECT_ID(N'dbo.Maintenance', N'U') IS NULL
CREATE TABLE dbo.Maintenance (
    MaintenanceID    INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Maintenance PRIMARY KEY,
    CarID            INT NOT NULL CONSTRAINT FK_Maintenance_Cars FOREIGN KEY REFERENCES dbo.Cars(CarID),
    ServiceType      NVARCHAR(50) NOT NULL,
    ServiceDate      DATE NOT NULL,
    Cost             DECIMAL(10,2) NOT NULL CONSTRAINT DF_Maintenance_Cost DEFAULT 0,
    NextServiceDate  DATE NULL,
    Status           NVARCHAR(20) NOT NULL
                     CONSTRAINT CK_Maintenance_Status CHECK (Status IN (N'Scheduled', N'In Progress', N'Completed')),
    Notes            NVARCHAR(200) NULL
);
GO

IF OBJECT_ID(N'dbo.Insurance', N'U') IS NULL
CREATE TABLE dbo.Insurance (
    InsuranceID   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Insurance PRIMARY KEY,
    CarID         INT NOT NULL CONSTRAINT FK_Insurance_Cars FOREIGN KEY REFERENCES dbo.Cars(CarID),
    Provider      NVARCHAR(80) NOT NULL,
    PolicyNumber  NVARCHAR(40) NOT NULL CONSTRAINT UQ_Insurance_Policy UNIQUE,
    StartDate     DATE NOT NULL,
    ExpiryDate    DATE NOT NULL,
    Premium       DECIMAL(10,2) NOT NULL CONSTRAINT DF_Insurance_Prem DEFAULT 0,
    CONSTRAINT CK_Insurance_Dates CHECK (ExpiryDate > StartDate)
);
GO

IF OBJECT_ID(N'dbo.AuditLog', N'U') IS NULL
CREATE TABLE dbo.AuditLog (
    LogID    INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_AuditLog PRIMARY KEY,
    UserID   INT NULL CONSTRAINT FK_AuditLog_Users FOREIGN KEY REFERENCES dbo.Users(UserID),
    Action   NVARCHAR(50)  NOT NULL,
    Details  NVARCHAR(300) NULL,
    LogDate  DATETIME NOT NULL CONSTRAINT DF_AuditLog_Date DEFAULT GETDATE()
);
GO

IF OBJECT_ID(N'dbo.Settings', N'U') IS NULL
CREATE TABLE dbo.Settings (
    SettingKey    NVARCHAR(50)  NOT NULL CONSTRAINT PK_Settings PRIMARY KEY,
    SettingValue  NVARCHAR(100) NOT NULL
);
GO

-- --------------------------- SAMPLE DATA -----------------------------
IF NOT EXISTS (SELECT 1 FROM dbo.Roles)
INSERT INTO dbo.Roles (RoleID, RoleName) VALUES (1, N'Administrator'), (2, N'Booking Agent'), (3, N'Accountant');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Settings)
INSERT INTO dbo.Settings (SettingKey, SettingValue) VALUES
 (N'CompanyName',             N'Group 2 Car Rental'),
 (N'CompanyPhone',            N'+252 61 5550000'),
 (N'CompanyAddress',          N'Main Street, City Center'),
 (N'LateFeeMultiplier',       N'1.5'),
 (N'FuelChargePerQuarter',    N'5'),
 (N'InsuranceReminderDays',   N'30'),
 (N'MaintenanceReminderDays', N'14');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Users)
INSERT INTO dbo.Users (Username, PasswordHash, FullName, RoleID) VALUES
 (N'Group4',     N'PBKDF2$100000$5VXurGJVKYNGEaX0y2Arpw==$SCxRfrK0aBBxC/Gn4Iv5w7G0Gzc54vX0bPqyl9DyqiE=', N'System Administrator', 1),
 (N'agent',      N'PBKDF2$100000$9N57FOb6LLIk+bFyfSd2eA==$uDcgY+IJU/8X/rE3KIMQfdOLb1ta2dOQjKNQ3vFmGzg=', N'Hodan Warsame', 2),
 (N'accountant', N'PBKDF2$100000$olL41m814rCAEbNz+AeIYA==$YzFHH2djBWTRuViuWVsZppiHvHYOpeqyXunKcsS77q4=', N'Abdi Nur', 3);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.CarCategories)
INSERT INTO dbo.CarCategories (CategoryName, [Description], DefaultDeposit) VALUES
 (N'Sedan',  N'Comfortable city cars',          100),
 (N'SUV',    N'Family and off-road vehicles',   300),
 (N'Pickup', N'Double-cab work vehicles',       200),
 (N'Luxury', N'Premium executive cars',         300);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Cars)
INSERT INTO dbo.Cars (PlateNumber, CategoryID, Make, Model, [Year], DailyRate, Mileage, ImagePath, Status) VALUES
 (N'SOM-1001', 1, N'Toyota',  N'Corolla',     2022,  40.00, 38200, N'Images\Cars\corolla.png',     N'Available'),
 (N'SOM-1002', 1, N'Hyundai', N'Elantra',     2021,  35.00, 52100, N'Images\Cars\elantra.png',     N'Rented'),
 (N'SOM-1003', 2, N'Toyota',  N'Land Cruiser',2020, 100.00, 74500, N'Images\Cars\landcruiser.png', N'Available'),
 (N'SOM-1004', 2, N'Kia',     N'Sportage',    2021,  50.00, 41800, N'Images\Cars\sportage.png',    N'Available'),
 (N'SOM-1005', 3, N'Ford',    N'Ranger',      2019,  70.00, 88900, N'Images\Cars\ranger.png',      N'Rented'),
 (N'SOM-1006', 4, N'BMW',     N'3 Series',    2022,  80.00, 29700, N'Images\Cars\bmw.png',         N'Available');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Customers)
INSERT INTO dbo.Customers (FullName, Phone, Email, [Address], IDNumber, LicenceNumber, LicenceExpiry, IsBlacklisted, BlacklistReason) VALUES
 (N'Ahmed Hassan',  N'+252 61 5551001', N'ahmed.hassan@example.com',  N'12 Main Street, City Center',  N'ID-100231', N'DL-780101', DATEADD(YEAR, 3, CAST(GETDATE() AS DATE)), 0, NULL),
 (N'Fatuma Ali',    N'+252 61 5551002', N'fatuma.ali@example.com',    N'45 Market Road, North District', N'ID-100232', N'DL-780102', DATEADD(YEAR, 2, CAST(GETDATE() AS DATE)), 0, NULL),
 (N'Mohamed Yusuf', N'+252 61 5551003', N'mohamed.yusuf@example.com', N'8 Airport Road',                N'ID-100233', N'DL-780103', DATEADD(DAY, 20, CAST(GETDATE() AS DATE)), 0, NULL),
 (N'Amina Farah',   N'+252 61 5551004', N'amina.farah@example.com',   N'27 Garden Avenue',             N'ID-100234', N'DL-780104', DATEADD(YEAR, 4, CAST(GETDATE() AS DATE)), 0, NULL),
 (N'Ibrahim Osman', N'+252 61 5551005', N'ibrahim.osman@example.com', N'3 Harbor Street',              N'ID-100235', N'DL-780105', DATEADD(YEAR, 1, CAST(GETDATE() AS DATE)), 1, N'Damaged a car and refused to pay'),
 (N'Khadija Abdi',  N'+252 61 5551006', N'khadija.abdi@example.com',  N'19 University Road',           N'ID-100236', N'DL-780106', DATEADD(YEAR, 5, CAST(GETDATE() AS DATE)), 0, NULL);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Bookings)
INSERT INTO dbo.Bookings (CustomerID, CarID, PickupDate, ReturnDate, TotalDays, DailyRate, TotalAmount, Status, Notes, CreatedBy) VALUES
 (1, 5, DATEADD(DAY,  -3, CAST(GETDATE() AS DATE)), DATEADD(DAY,   2, CAST(GETDATE() AS DATE)), 5,  70.00, 350.00, N'Issued',    NULL, 2),   -- 1 active
 (2, 3, DATEADD(DAY,   5, CAST(GETDATE() AS DATE)), DATEADD(DAY,   9, CAST(GETDATE() AS DATE)), 4, 100.00, 400.00, N'Pending',   NULL, 2),   -- 2
 (3, 1, DATEADD(DAY, -12, CAST(GETDATE() AS DATE)), DATEADD(DAY,  -9, CAST(GETDATE() AS DATE)), 3,  40.00, 120.00, N'Completed', NULL, 2),   -- 3
 (4, 2, DATEADD(DAY, -20, CAST(GETDATE() AS DATE)), DATEADD(DAY, -15, CAST(GETDATE() AS DATE)), 5,  35.00, 175.00, N'Completed', NULL, 2),   -- 4
 (5, 6, DATEADD(DAY, -35, CAST(GETDATE() AS DATE)), DATEADD(DAY, -31, CAST(GETDATE() AS DATE)), 4,  80.00, 320.00, N'Completed', NULL, 2),   -- 5
 (6, 4, DATEADD(DAY, -12, CAST(GETDATE() AS DATE)), DATEADD(DAY, -10, CAST(GETDATE() AS DATE)), 2,  50.00, 100.00, N'Cancelled', N'Customer changed plans', 2), -- 6
 (1, 4, DATEADD(DAY,   2, CAST(GETDATE() AS DATE)), DATEADD(DAY,   6, CAST(GETDATE() AS DATE)), 4,  50.00, 200.00, N'Confirmed', NULL, 2),   -- 7
 (2, 1, DATEADD(DAY, -50, CAST(GETDATE() AS DATE)), DATEADD(DAY, -46, CAST(GETDATE() AS DATE)), 4,  40.00, 160.00, N'Completed', NULL, 2),   -- 8
 (3, 2, DATEADD(DAY,  -6, CAST(GETDATE() AS DATE)), DATEADD(DAY,  -1, CAST(GETDATE() AS DATE)), 5,  35.00, 175.00, N'Issued',    NULL, 2);   -- 9 overdue
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Rentals)
INSERT INTO dbo.Rentals (BookingID, IssueDate, FuelOut, MileageOut, DepositAmount, IssuedBy, Status) VALUES
 (1, DATEADD(HOUR, 9, CAST(DATEADD(DAY,  -3, CAST(GETDATE() AS DATE)) AS DATETIME)), N'Full', 88500, 200.00, 2, N'Active'),   -- 1
 (3, DATEADD(HOUR, 9, CAST(DATEADD(DAY, -12, CAST(GETDATE() AS DATE)) AS DATETIME)), N'Full', 37900, 100.00, 2, N'Closed'),   -- 2
 (4, DATEADD(HOUR, 9, CAST(DATEADD(DAY, -20, CAST(GETDATE() AS DATE)) AS DATETIME)), N'3/4',  51600, 100.00, 2, N'Closed'),   -- 3
 (5, DATEADD(HOUR, 9, CAST(DATEADD(DAY, -35, CAST(GETDATE() AS DATE)) AS DATETIME)), N'Full', 29000, 300.00, 2, N'Closed'),   -- 4
 (8, DATEADD(HOUR, 9, CAST(DATEADD(DAY, -50, CAST(GETDATE() AS DATE)) AS DATETIME)), N'Full', 37300, 100.00, 2, N'Closed'),   -- 5
 (9, DATEADD(HOUR, 9, CAST(DATEADD(DAY,  -6, CAST(GETDATE() AS DATE)) AS DATETIME)), N'1/2',  51800, 100.00, 2, N'Active');   -- 6
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Returns)
INSERT INTO dbo.Returns (RentalID, ReturnDate, FuelIn, MileageIn, LateDays, LateCharge, DamageCharge, DamageNotes, FuelCharge,
                         RentalBalance, TotalDue, DepositApplied, DepositRefund, AmountCollected, ReceivedBy) VALUES
 (2, DATEADD(HOUR, 17, CAST(DATEADD(DAY,  -9, CAST(GETDATE() AS DATE)) AS DATETIME)), N'Full', 38200, 0,   0.00,   0.00, NULL, 0.00, 0.00,   0.00,   0.00, 100.00, 0.00, 2),
 (3, DATEADD(HOUR, 17, CAST(DATEADD(DAY, -15, CAST(GETDATE() AS DATE)) AS DATETIME)), N'3/4',  52100, 0,   0.00,   0.00, NULL, 0.00, 0.00,   0.00,   0.00, 100.00, 0.00, 2),
 (4, DATEADD(HOUR, 17, CAST(DATEADD(DAY, -30, CAST(GETDATE() AS DATE)) AS DATETIME)), N'Full', 29700, 1, 120.00, 150.00, N'Rear bumper damage', 0.00, 0.00, 270.00, 270.00,  30.00, 0.00, 2),
 (5, DATEADD(HOUR, 17, CAST(DATEADD(DAY, -46, CAST(GETDATE() AS DATE)) AS DATETIME)), N'Full', 37900, 0,   0.00,   0.00, NULL, 0.00, 0.00,   0.00,   0.00, 100.00, 0.00, 2);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Payments)
INSERT INTO dbo.Payments (BookingID, RentalID, PaymentType, Amount, Method, PaymentDate, ReceivedBy, Notes) VALUES
 (1, 1, N'Rental Payment',  150.00, N'Cash',          DATEADD(DAY,  -3, GETDATE()), 2, N'Advance payment'),
 (1, 1, N'Deposit',         200.00, N'Cash',          DATEADD(DAY,  -3, GETDATE()), 2, NULL),
 (3, 2, N'Rental Payment',  120.00, N'Cash',          DATEADD(DAY, -12, GETDATE()), 3, NULL),
 (3, 2, N'Deposit',         100.00, N'Cash',          DATEADD(DAY, -12, GETDATE()), 2, NULL),
 (3, 2, N'Deposit Refund',  100.00, N'Cash',          DATEADD(DAY,  -9, GETDATE()), 3, N'Deposit returned'),
 (4, 3, N'Rental Payment',  175.00, N'Card',          DATEADD(DAY, -20, GETDATE()), 3, NULL),
 (4, 3, N'Deposit',         100.00, N'Card',          DATEADD(DAY, -20, GETDATE()), 2, NULL),
 (4, 3, N'Deposit Refund',  100.00, N'Card',          DATEADD(DAY, -15, GETDATE()), 3, N'Deposit returned'),
 (5, 4, N'Rental Payment',  320.00, N'Card',          DATEADD(DAY, -35, GETDATE()), 3, NULL),
 (5, 4, N'Deposit',         300.00, N'Card',          DATEADD(DAY, -35, GETDATE()), 2, NULL),
 (5, 4, N'Deposit Applied', 270.00, N'Deposit',       DATEADD(DAY, -30, GETDATE()), 3, N'Late return + damage'),
 (5, 4, N'Deposit Refund',   30.00, N'Card',          DATEADD(DAY, -30, GETDATE()), 3, N'Balance of deposit'),
 (8, 5, N'Rental Payment',  160.00, N'Mobile Money',  DATEADD(DAY, -50, GETDATE()), 3, NULL),
 (8, 5, N'Deposit',         100.00, N'Mobile Money',  DATEADD(DAY, -50, GETDATE()), 2, NULL),
 (8, 5, N'Deposit Refund',  100.00, N'Mobile Money',  DATEADD(DAY, -46, GETDATE()), 3, N'Deposit returned'),
 (9, 6, N'Rental Payment',  100.00, N'Cash',          DATEADD(DAY,  -6, GETDATE()), 2, N'Part payment'),
 (9, 6, N'Deposit',         100.00, N'Cash',          DATEADD(DAY,  -6, GETDATE()), 2, NULL);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Insurance)
INSERT INTO dbo.Insurance (CarID, Provider, PolicyNumber, StartDate, ExpiryDate, Premium) VALUES
 (1, N'National Insurance', N'POL-2026-0001', DATEADD(DAY, -335, CAST(GETDATE() AS DATE)), DATEADD(DAY,  30, CAST(GETDATE() AS DATE)),  420.00),
 (2, N'National Insurance', N'POL-2026-0002', DATEADD(DAY, -300, CAST(GETDATE() AS DATE)), DATEADD(DAY,  65, CAST(GETDATE() AS DATE)),  400.00),
 (3, N'Horn Takaful',       N'POL-2026-0003', DATEADD(DAY, -360, CAST(GETDATE() AS DATE)), DATEADD(DAY,   5, CAST(GETDATE() AS DATE)),  780.00),
 (4, N'Horn Takaful',       N'POL-2026-0004', DATEADD(DAY, -100, CAST(GETDATE() AS DATE)), DATEADD(DAY, 265, CAST(GETDATE() AS DATE)),  520.00),
 (5, N'National Insurance', N'POL-2025-0105', DATEADD(DAY, -400, CAST(GETDATE() AS DATE)), DATEADD(DAY,  -2, CAST(GETDATE() AS DATE)),  610.00),
 (6, N'Horn Takaful',       N'POL-2026-0006', DATEADD(DAY,  -60, CAST(GETDATE() AS DATE)), DATEADD(DAY, 305, CAST(GETDATE() AS DATE)),  900.00);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Maintenance)
INSERT INTO dbo.Maintenance (CarID, ServiceType, ServiceDate, Cost, NextServiceDate, Status, Notes) VALUES
 (1, N'Oil Change',      DATEADD(DAY, -80, CAST(GETDATE() AS DATE)),  45.00, DATEADD(DAY,  10, CAST(GETDATE() AS DATE)), N'Completed', N'Every 5,000 km'),
 (2, N'General Service', DATEADD(DAY, -60, CAST(GETDATE() AS DATE)), 120.00, DATEADD(DAY, 120, CAST(GETDATE() AS DATE)), N'Completed', NULL),
 (3, N'Tyres',           DATEADD(DAY, -30, CAST(GETDATE() AS DATE)), 480.00, NULL,                                       N'Completed', N'Four new tyres'),
 (4, N'Brakes',          DATEADD(DAY,   4, CAST(GETDATE() AS DATE)),  90.00, NULL,                                       N'Scheduled', N'Front brake pads'),
 (6, N'Inspection',      DATEADD(DAY, -20, CAST(GETDATE() AS DATE)),  60.00, DATEADD(DAY, 160, CAST(GETDATE() AS DATE)), N'Completed', NULL);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.AuditLog)
INSERT INTO dbo.AuditLog (UserID, Action, Details) VALUES (1, N'System', N'Database created with sample data');
GO
