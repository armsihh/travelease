CREATE DATABASE TravelEase;
USE TravelEase;


CREATE TABLE Administrator 
(
    AdminID VARCHAR(5) PRIMARY KEY NOT NULL,
	AdminPassword VARCHAR (10),
    AdmFirstName VARCHAR(100) NOT NULL,
    AdmLastName VARCHAR(100) NOT NULL,
    AdmEmail VARCHAR(100) NOT NULL UNIQUE,   
    AdmHireDate DATE NOT NULL CHECK (AdmHireDate <= GETDATE()),    
    AdmContactNumber VARCHAR(20) NOT NULL CHECK (AdmContactNumber LIKE '03%')
);

CREATE TABLE Users 
(
    UserID VARCHAR(5) PRIMARY KEY NOT NULL,
    AdminID VARCHAR(5),
    UserName VARCHAR(100) NOT NULL,
    UserEmail VARCHAR(100) NOT NULL UNIQUE,        
    UserPassword VARCHAR(100) NOT NULL,           
    UserContactNumber VARCHAR(20) NOT NULL CHECK (UserContactNumber LIKE '03%'),
    UserRegistrationDate DATE NOT NULL CHECK (UserRegistrationDate <= GETDATE()),     
    RegistrationStatus VARCHAR(20) NOT NULL  CHECK (RegistrationStatus IN ('Approved', 'Pending', 'Rejected')),
    FOREIGN KEY (AdminID) REFERENCES Administrator (AdminID)
);

CREATE TABLE Traveler 
(
    TravelerID VARCHAR(5) PRIMARY KEY NOT NULL,
    TravFirstName VARCHAR(100) NOT NULL,
    TravLastName VARCHAR(100) NOT NULL,
    Address VARCHAR(200) NOT NULL,
    TravDOB DATE NOT NULL CHECK (TravDOB <= GETDATE()),  
    TravNationality VARCHAR(50) NOT NULL CHECK (TravNationality IN ('Pakistani', 'Indian', 'Bangladeshi', 'Afghan', 'Other')),
	FOREIGN KEY (TravelerID) REFERENCES Users(UserID),
);


CREATE TABLE TourOperator 
(
    TourOperatorID VARCHAR(5) PRIMARY KEY NOT NULL,
    OpName VARCHAR(100) NOT NULL,
    OpRating INT CHECK (OpRating BETWEEN 1 AND 5),
    OpResponseTime TIME CHECK (OpResponseTime >= '00:00:01' AND OpResponseTime <= '23:59:59'),
	FOREIGN KEY (TourOperatorID) REFERENCES Users(UserID)
);

CREATE TABLE ServiceProvider 
(
    ProviderID VARCHAR(5) PRIMARY KEY NOT NULL,
    ProviderName VARCHAR(100) NOT NULL,   
    ProviderRegion VARCHAR(100) NOT NULL  CHECK (ProviderRegion IN (
        'Islamabad', 'Lahore', 'Karachi', 'Peshawar', 'Quetta',
        'Multan', 'Faisalabad', 'Rawalpindi', 'Gilgit', 'Skardu', 'Other' )),
	FOREIGN KEY (ProviderID) REFERENCES Users(UserID)
);


CREATE TABLE LoginAudit (
    AuditID INT PRIMARY KEY NOT NULL ,
	UserID VARCHAR(5),
    LoginTime DATETIME NOT NULL,
    LogoutTime DATETIME NULL

);

CREATE TABLE UserLoginTemp (
    TempLoginID INT PRIMARY KEY IDENTITY,
    UserID VARCHAR(5),
);


CREATE TABLE InquiryTicket (
    InquiryID INT PRIMARY KEY NOT NULL,
    TravelerID VARCHAR(5) NOT NULL,
    TourOperatorID VARCHAR(5) NOT NULL,
    InqCreationTime DATETIME NOT NULL,
    InqComment TEXT NOT NULL,
    InqResponseTime DATETIME NULL,
	FOREIGN KEY (TravelerID) REFERENCES Traveler(TravelerID),
	FOREIGN KEY (TourOperatorID) REFERENCES TourOperator(TourOperatorID)
);


CREATE TABLE Destination (
    DestinationID INT PRIMARY KEY NOT NULL,
    DestCity VARCHAR(100) NOT NULL,
    DestCountry VARCHAR(100) NOT NULL,
    DestRegion VARCHAR(100) NOT NULL,
    DestRating INT NOT NULL CHECK (DestRating BETWEEN 1 AND 5) 
);


CREATE TABLE TripCategory (
    TripCatID INT PRIMARY KEY,
    CategoryName VARCHAR(100) NOT NULL UNIQUE,  
    AdminID VARCHAR(5) NOT NULL,
    CategoryDescription TEXT NOT NULL,
	FOREIGN KEY (AdminID) REFERENCES Administrator(AdminID)
);

CREATE TABLE Trip (
    TripID INT PRIMARY KEY NOT NULL,
    TripTitle VARCHAR(150) NOT NULL,
    TripDescription TEXT NOT NULL,
    TripStartDate DATE NOT NULL,
    TripEndDate DATE NOT NULL, 
    Capacity INT NOT NULL CHECK (Capacity > 0), 
	TripPrice DECIMAL(10,2) NOT NULL CHECK (TripPrice>0),
    DestinationID INT NOT NULL,
    OperatorID VARCHAR(5) NOT NULL,
    CategoryID INT NOT NULL,
    FOREIGN KEY (DestinationID) REFERENCES Destination(DestinationID),
    FOREIGN KEY (OperatorID) REFERENCES TourOperator(TourOperatorID),
    FOREIGN KEY (CategoryID) REFERENCES TripCategory(TripCatID)
);

CREATE TABLE Itinerary (
    ItineraryID INT identity(1,1) PRIMARY KEY,
    TripID INT NOT NULL,
    ItnDayNumber INT NOT NULL, 
    Activity TEXT NOT NULL,
	FOREIGN KEY (TripID) REFERENCES Trip(TripID),
);


CREATE TABLE Payment 
(
    PaymentID INT PRIMARY KEY NOT NULL,
    PaymentMethod VARCHAR(50) NOT NULL CHECK (PaymentMethod IN ('Credit Card', 'Bank Transfer', 'Cash', 'Mobile Wallet')),
    TransactionDate DATE NOT NULL  CHECK (TransactionDate <= GETDATE()),  
    PaymentAmount DECIMAL(10,2) NOT NULL  CHECK (PaymentAmount > 0),
    FraudFlag BIT NOT NULL,
    PaymentStatus VARCHAR(100) NOT NULL CHECK (PaymentStatus IN ('Completed', 'Pending', 'Failed', 'Refunded'))
);


CREATE TABLE Booking (
    BookingID INT PRIMARY KEY NOT NULL,
    TripID INT NOT NULL,
    TravelerID VARCHAR(5) NOT NULL,
    PaymentID INT NOT NULL, 
    BookingDate DATE NOT NULL CHECK (BookingDate <= GETDATE()),  
    RefundAmount INT DEFAULT 0 CHECK (RefundAmount >= 0),  
    TotalCost DECIMAL(10,2) NOT NULL  CHECK (TotalCost > 0),  
    BookingStatus VARCHAR(20) NOT NULL CHECK (BookingStatus IN ('Confirmed', 'Cancelled', 'Pending', 'Refunded')),
	FOREIGN KEY (TripID) REFERENCES Trip(TripID),
	FOREIGN KEY (TravelerID) REFERENCES Traveler(TravelerID),
	FOREIGN KEY (PaymentID) REFERENCES Payment(PaymentID)
);


CREATE TABLE SuccessfulBooking (
    SuccessfulBookingID INT PRIMARY KEY NOT NULL,
    TravelStatus VARCHAR(50) NOT NULL CHECK (TravelStatus IN ('Checked-In', 'Completed', 'In-Progress')),
    BookingCheckinDate DATE NOT NULL,
    BookingCheckoutDate DATE NOT NULL,
	FOREIGN KEY (SuccessfulBookingID) REFERENCES Booking(BookingID)
);

CREATE TABLE AbandonedBooking (
    AbandonedBookingID INT PRIMARY KEY NOT NULL,
    ReasonOfAbandonment TEXT NOT NULL,
    AbandonDate DATE NOT NULL CHECK (AbandonDate <= GETDATE()),
    PotentialRevenue DECIMAL(10,2) NOT NULL CHECK (PotentialRevenue >= 0),
    LaterCompleted BIT NOT NULL,
    Comments VARCHAR(100),
    FOREIGN KEY (AbandonedBookingID) REFERENCES Booking(BookingID)
);

CREATE TABLE DigitalTravelPass 
(
    DigitalPassID VARCHAR(10) PRIMARY KEY NOT NULL,
    BookingID INT NOT NULL,
    PassType VARCHAR(50) NOT NULL CHECK (PassType IN ('E-Ticket','Hotel Voucher','Activity Pass')),
    IssuedDate DATE NOT NULL CHECK (IssuedDate <= GETDATE()),
    ValidityPeriod INT NOT NULL CHECK (ValidityPeriod > 0),
    FOREIGN KEY (BookingID) REFERENCES Booking(BookingID)
);

CREATE TABLE Review 
(
    ReviewID INT PRIMARY KEY NOT NULL,
    TripID INT NOT NULL,
    AdminID VARCHAR(5) NOT NULL,
    TravelerID VARCHAR(5) NOT NULL,
    Moderated BIT NOT NULL,
    ReviewRating INT NOT NULL CHECK (ReviewRating BETWEEN 1 AND 5),
    ReviewDate DATE NOT NULL CHECK (ReviewDate <= GETDATE()),
    ReviewComment TEXT,
    FOREIGN KEY (TripID) REFERENCES Trip(TripID),
    FOREIGN KEY (AdminID) REFERENCES Administrator(AdminID),
    FOREIGN KEY (TravelerID) REFERENCES Traveler(TravelerID)
);

CREATE TABLE Service 
(
    ServiceID INT PRIMARY KEY NOT NULL,
    ServicePrice DECIMAL(10,2) NOT NULL CHECK (ServicePrice >= 0),
    ServiceDescription TEXT NOT NULL,
    Availability BIT NOT NULL,
	ServiceProviderID VARCHAR(5) NOT NULL,
    TourOperatorID VARCHAR(5) NOT NULL,
    ServiceRating INT NOT NULL CHECK (ServiceRating BETWEEN 1 AND 5),

    FOREIGN KEY (ServiceProviderID) REFERENCES ServiceProvider(ProviderID),
    FOREIGN KEY (TourOperatorID) REFERENCES TourOperator(TourOperatorID)
);


CREATE TABLE Hotel (
    HotelServiceID INT PRIMARY KEY NOT NULL,
    HotelName VARCHAR(100) NOT NULL,
    TotalRooms INT NOT NULL CHECK (TotalRooms > 0),
    AvailableRooms INT NOT NULL CHECK (AvailableRooms >= 0),
    HotelCheckinTime TIME NOT NULL,
    HotelCheckoutTime TIME NULL,
    FOREIGN KEY (HotelServiceID) REFERENCES Service(ServiceID)
);

CREATE TABLE Vehicle (
    VehicleID INT IDENTITY(1,1) PRIMARY KEY,
    VehicleReg VARCHAR(50) NOT NULL UNIQUE,
    VehicleType VARCHAR(50) NOT NULL CHECK ( VehicleType IN ('Car', 'Bus' , 'Plane')),
    TotalSeats INT NOT NULL CHECK (TotalSeats > 0),
    AvailableSeats INT NOT NULL CHECK (AvailableSeats >= 0)
);

CREATE TABLE Transport (
    TransportServiceID INT PRIMARY KEY NOT NULL,
	VehicleID INT,
    ExpectedArrivalTime TIME NOT NULL,
    DepartureTime TIME NOT NULL,
    ArrivalTime TIME NULL,
    FOREIGN KEY (TransportServiceID) REFERENCES Service(ServiceID),
	FOREIGN KEY (VehicleID) REFERENCES Vehicle(VehicleID)
);


CREATE TABLE Guide 
(
    GuideServiceID INT PRIMARY KEY NOT NULL,
    Languages VARCHAR(50) NOT NULL,
    YearsOfExperience INT NOT NULL CHECK (YearsOfExperience >= 0),
    AreaOfSpecialization VARCHAR(100) NOT NULL,
    HourlyRate DECIMAL(10,2) NOT NULL CHECK (HourlyRate >= 0),
    Certification VARCHAR(100),
    FOREIGN KEY (GuideServiceID) REFERENCES Service(ServiceID)
);

CREATE TABLE TripService 
(
    TripID INT NOT NULL,
    ServiceID INT NOT NULL,
	OperatorID VARCHAR(5) NOT NULL,
	RequestStatus VARCHAR(20) NOT NULL  CHECK (RequestStatus IN ('Approved', 'Pending', 'Rejected'))
    PRIMARY KEY (TripID, ServiceID),
    FOREIGN KEY (TripID) REFERENCES Trip(TripID),
    FOREIGN KEY (ServiceID) REFERENCES Service(ServiceID),
	FOREIGN KEY (OperatorID) REFERENCES TourOperator(TourOperatorID)
);

CREATE TABLE Preferences (
    Preference VARCHAR(100) PRIMARY KEY,
    PreferenceDescription TEXT 
);

CREATE TABLE TravellerPreferences (
    TravellerID VARCHAR(5) NOT NULL,
    Preference VARCHAR(100) NOT NULL,
    PRIMARY KEY (TravellerID, Preference),
    FOREIGN KEY (TravellerID) REFERENCES Traveler(TravelerID),
    FOREIGN KEY (Preference) REFERENCES Preferences(Preference)
);

CREATE TABLE MealPlan (
    MealPlanID INT IDENTITY(1,1) PRIMARY KEY,
    MealDayNumber INT NOT NULL CHECK (MealDayNumber > 0),
    MealType VARCHAR(50) NOT NULL CHECK (MealType IN ('Breakfast', 'Lunch', 'Dinner')),
    MealDescription TEXT,
    MealTime TIME NOT NULL
);

CREATE TABLE TripMeals (
    TripID INT NOT NULL,
    MealPlanID INT NOT NULL,
    PRIMARY KEY (TripID, MealPlanID),
    FOREIGN KEY (TripID) REFERENCES Trip(TripID),
    FOREIGN KEY (MealPlanID) REFERENCES MealPlan(MealPlanID)
);



--##############   INSERTION   ###############
BULK INSERT Administrator
FROM 'D:/uni/sem 4/DB PROJECT/CSVs/Administrator.csv'
WITH (
   firstrow = 2, 
    fieldterminator = ',', 
    rowterminator = '0x0a', 
    tablock,
    codepage = '65001' 	
);


-- Users
BULK INSERT Users
FROM 'D:/uni/sem 4/DB PROJECT/CSVs/Users.csv'
WITH (
    FIRSTROW = 2,
	FIELDTERMINATOR = ',',
	ROWTERMINATOR = '0x0a',
	TABLOCK,
	CODEPAGE = '65001'
);


-- Traveler
BULK INSERT Traveler
FROM 'D:/uni/sem 4/DB PROJECT/CSVs/Traveler.csv'
WITH (
    FIRSTROW = 2,
	FIELDTERMINATOR = ',',
	ROWTERMINATOR = '0x0a',
	TABLOCK,
	CODEPAGE = '65001'
);


-- TourOperator
BULK INSERT TourOperator
FROM 'D:/uni/sem 4/DB PROJECT/CSVs/TourOperator.csv'
WITH (
    FIRSTROW = 2,
	FIELDTERMINATOR = ',',
	ROWTERMINATOR = '0x0a',
	TABLOCK, 
	CODEPAGE = '65001'
);

-- ServiceProvider
BULK INSERT ServiceProvider
FROM 'D:/uni/sem 4/DB PROJECT/CSVs/ServiceProvider.csv'
WITH (
    FIRSTROW = 2,
	FIELDTERMINATOR = ',',
	ROWTERMINATOR = '0x0a',
	TABLOCK,
	CODEPAGE = '65001'
);

---- LoginAudit
--BULK INSERT LoginAudit
--FROM 'D:/uni/sem 4/DB PROJECT/CSVs/LoginAudit.csv'
--WITH (
--    FIRSTROW = 2,
--	FIELDTERMINATOR = ',',
--	ROWTERMINATOR = '0x0a',
--	TABLOCK, 
--	CODEPAGE = '65001'
--);

-- InquiryTicket
BULK INSERT InquiryTicket
FROM 'D:/uni/sem 4/DB PROJECT/CSVs/InquiryTicket.csv'
WITH (
    FIRSTROW = 2,
	FIELDTERMINATOR = ',',
	ROWTERMINATOR = '0x0a', 
	TABLOCK,
	CODEPAGE = '65001'
);

-- Destination
BULK INSERT Destination
FROM 'D:/uni/sem 4/DB PROJECT/CSVs/Destination.csv'
WITH (
    FIRSTROW = 2, 
	FIELDTERMINATOR = ',',
	ROWTERMINATOR = '0x0a',
	TABLOCK,
	CODEPAGE = '65001'
);

-- TripCategory
BULK INSERT TripCategory
FROM 'D:/uni/sem 4/DB PROJECT/CSVs/TripCategory.csv'
WITH (
    FIRSTROW = 2,
	FIELDTERMINATOR = ',',
	ROWTERMINATOR = '0x0a',
	TABLOCK,
	CODEPAGE = '65001'
);

-- Trip
BULK INSERT Trip
FROM 'D:/uni/sem 4/DB PROJECT/CSVs/Trip.csv'
WITH (
    FIRSTROW = 2,
	FIELDTERMINATOR = ',',
	ROWTERMINATOR = '0x0a', 
	TABLOCK,
	CODEPAGE = '65001'
);

-- Itinerary
BULK INSERT Itinerary 
FROM 'D:/uni/sem 4/DB PROJECT/CSVs/Itinerary.csv'
WITH (
    FIRSTROW = 2,
	FIELDTERMINATOR = ',',
	ROWTERMINATOR = '0x0a',
	TABLOCK,
	CODEPAGE = '65001'
);

-- Payment
BULK INSERT Payment
FROM 'D:/uni/sem 4/DB PROJECT/CSVs/Payment.csv'
WITH (
    FIRSTROW = 2,
	FIELDTERMINATOR = ',',
	ROWTERMINATOR = '0x0a', 
	TABLOCK,
	CODEPAGE = '65001'
);

-- Booking
BULK INSERT Booking
FROM 'D:/uni/sem 4/DB PROJECT/CSVs/Bookings.csv'
WITH (
    FIRSTROW = 2,
	FIELDTERMINATOR = ',',
	ROWTERMINATOR = '0x0a',
	TABLOCK, 
	CODEPAGE = '65001'
);

-- SuccessfulBooking
BULK INSERT SuccessfulBooking
FROM 'D:/uni/sem 4/DB PROJECT/CSVs/SuccessfulBookings.csv'
WITH (
    FIRSTROW = 2,
	FIELDTERMINATOR = ',', 
	ROWTERMINATOR = '0x0a',
	TABLOCK,
	CODEPAGE = '65001'
);

-- AbandonedBooking
BULK INSERT AbandonedBooking
FROM 'D:/uni/sem 4/DB PROJECT/CSVs/AbandonedBookings.csv'
WITH (
    FIRSTROW = 2,
	FIELDTERMINATOR = ',', 
	ROWTERMINATOR = '0x0a',
	TABLOCK, 
	CODEPAGE = '65001'
);

-- DigitalTravelPass
BULK INSERT DigitalTravelPass
FROM 'D:/uni/sem 4/DB PROJECT/CSVs/DigitalTravelPass.csv'
WITH (
    FIRSTROW = 2, 
	FIELDTERMINATOR = ',', 
	ROWTERMINATOR = '0x0a',
	TABLOCK,
	CODEPAGE = '65001'
);

-- Review
BULK INSERT Review
FROM 'D:/uni/sem 4/DB PROJECT/CSVs/Review.csv'
WITH (
    FIRSTROW = 2,
	FIELDTERMINATOR = ',', 
	ROWTERMINATOR = '0x0a',
	TABLOCK,
	CODEPAGE = '65001'
);

-- Service
BULK INSERT Service
FROM 'D:/uni/sem 4/DB PROJECT/CSVs/Services.csv'
WITH (
    FIRSTROW = 2,
	FIELDTERMINATOR = ',',
	ROWTERMINATOR = '0x0a', 
	TABLOCK,
	CODEPAGE = '65001'
);

-- Hotel
BULK INSERT Hotel
FROM 'D:/uni/sem 4/DB PROJECT/CSVs/HotelServices.csv'
WITH (
    FIRSTROW = 2,
	FIELDTERMINATOR = ',',
	ROWTERMINATOR = '0x0a',
	TABLOCK,
	CODEPAGE = '65001'
);

-- Guide
BULK INSERT Guide
FROM 'D:/uni/sem 4/DB PROJECT/CSVs/GuideServices.csv'
WITH (
    FIRSTROW = 2, 
	FIELDTERMINATOR = ',',
	ROWTERMINATOR = '0x0a',
	TABLOCK,
	CODEPAGE = '65001'
);

-- Transport
BULK INSERT Transport
FROM 'D:/uni/sem 4/DB PROJECT/CSVs/TransportServiceUpdated.csv'
WITH (
    FIRSTROW = 2,
	FIELDTERMINATOR = ',',
	ROWTERMINATOR = '0x0a',
	TABLOCK,
	CODEPAGE = '65001'
);

-- Vehicle
BULK INSERT Vehicle
FROM 'D:/uni/sem 4/DB PROJECT/CSVs/Vehicle.csv'
WITH (
    FIRSTROW = 2, 
	FIELDTERMINATOR = ',',
	ROWTERMINATOR = '0x0a',
	TABLOCK,
	CODEPAGE = '65001'
);

-- TripService
BULK INSERT TripService
FROM 'D:/uni/sem 4/DB PROJECT/CSVs/TripServiceUpdated.csv'
WITH (
    FIRSTROW = 2,
	FIELDTERMINATOR = ',', 
	ROWTERMINATOR = '0x0a',
	TABLOCK,
	CODEPAGE = '65001'
);

-- Preferences
BULK INSERT Preferences
FROM 'D:/uni/sem 4/DB PROJECT/CSVs/Preferences.csv'
WITH (
    FIRSTROW = 2,
	FIELDTERMINATOR = ',',
	ROWTERMINATOR = '0x0a', 
	TABLOCK,
	CODEPAGE = '65001'
);

-- TravellerPreferences
BULK INSERT TravellerPreferences
FROM 'D:/uni/sem 4/DB PROJECT/CSVs/TravellerPreferences.csv'
WITH (
    FIRSTROW = 2, 
	FIELDTERMINATOR = ',', 
	ROWTERMINATOR = '0x0a',
	TABLOCK,
	CODEPAGE = '65001'
);

-- MealPlan
BULK INSERT MealPlan
FROM 'D:/uni/sem 4/DB PROJECT/CSVs/MealPlan.csv'
WITH (
      FIRSTROW = 2, 
	  FIELDTERMINATOR = ',', 
	  ROWTERMINATOR = '0x0a',
	  TABLOCK,
	  CODEPAGE = '65001'
);

-- TripMeals
BULK INSERT TripMeals
FROM 'D:/uni/sem 4/DB PROJECT/CSVs/TripMeals.csv'
WITH (
    FIRSTROW = 2,
	FIELDTERMINATOR = ',',
	ROWTERMINATOR = '0x0a',
	TABLOCK,
	CODEPAGE = '65001'
);

UPDATE Users
SET RegistrationStatus = LTRIM(RTRIM(REPLACE(REPLACE(RegistrationStatus, CHAR(13), ''), CHAR(10), '')))
WHERE RegistrationStatus IS NOT NULL;


--Trigger for login audit
CREATE or ALTER TRIGGER trigger1
ON UserLoginTemp
AFTER INSERT
AS
BEGIN
    INSERT INTO LoginAudit (AuditID,UserID, LoginTime)
    SELECT 
        ISNULL((SELECT MAX(AuditID) FROM LoginAudit), 0) + 
        ROW_NUMBER() OVER (ORDER BY (SELECT NULL)),  -- To handle multiple inserts
		UserID,
        GETDATE()
    FROM inserted;
END;
