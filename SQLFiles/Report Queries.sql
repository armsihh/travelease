use TravelEase;

--#######REPORTS#######

--------------------------------------------------------------------
--1. Trip Booking and Revenue Report

-- 1. Total Bookings (Confirmed)
SELECT COUNT(*) AS TotalBookings
FROM Booking
WHERE 
    REPLACE(REPLACE(REPLACE(BookingStatus, CHAR(13), ''), CHAR(10), ''), ' ', '') = 'Confirmed';


select * from Booking

-- 2. Revenue by Trip Category
SELECT 
    TC.CategoryName, 
    SUM(B.TotalCost) AS Revenue
FROM Booking B
JOIN Trip T ON B.TripID = T.TripID
JOIN TripCategory TC ON T.CategoryID = TC.TripCatID
WHERE REPLACE(REPLACE(REPLACE(B.BookingStatus, CHAR(13), ''), CHAR(10), ''), ' ', '') = 'Confirmed'
GROUP BY TC.CategoryName;


-- 3. Revenue by Capacity Type (Solo vs Group)
SELECT 
    CASE 
        WHEN T.Capacity = 1 THEN 'Solo' 
        ELSE 'Group' 
    END AS CapacityType,
    SUM(B.TotalCost) AS Revenue
FROM Booking B
JOIN Trip T ON B.TripID = T.TripID
WHERE REPLACE(REPLACE(REPLACE(B.BookingStatus, CHAR(13), ''), CHAR(10), ''), ' ', '') = 'Confirmed'
GROUP BY 
    CASE 
        WHEN T.Capacity = 1 THEN 'Solo' 
        ELSE 'Group' 
    END;

	select * from trip

-- 4. Revenue by Duration
SELECT 
    DATEDIFF(DAY, T.TripStartDate, T.TripEndDate) + 1 AS DurationInDays,
    SUM(B.TotalCost) AS Revenue
FROM Booking B
JOIN Trip T ON B.TripID = T.TripID
WHERE REPLACE(REPLACE(REPLACE(B.BookingStatus, CHAR(13), ''), CHAR(10), ''), ' ', '') = 'Confirmed'
GROUP BY DATEDIFF(DAY, T.TripStartDate, T.TripEndDate) + 1;


-- 5. Cancellation Rate
SELECT 
    ROUND(
        CAST(SUM(CASE 
            WHEN REPLACE(REPLACE(REPLACE(BookingStatus, CHAR(13), ''), CHAR(10), ''), ' ', '') = 'Cancelled' 
            THEN 1 ELSE 0 END) AS FLOAT
        ) / COUNT(*) * 100, 2
    ) AS CancellationRatePercent
FROM Booking;

-- 6. Peak Booking Periods (Monthly)
SELECT 
    DATENAME(MONTH, BookingDate) AS Month,
    COUNT(*) AS Bookings
FROM Booking
WHERE REPLACE(REPLACE(REPLACE(BookingStatus, CHAR(13), ''), CHAR(10), ''), ' ', '') = 'Cancelled' 
GROUP BY DATENAME(MONTH, BookingDate), MONTH(BookingDate)
ORDER BY MONTH(BookingDate);

-- 7. Average Booking Value
SELECT 
    ROUND(AVG(TotalCost), 2) AS AverageBookingValue
FROM Booking
WHERE REPLACE(REPLACE(REPLACE(BookingStatus, CHAR(13), ''), CHAR(10), ''), ' ', '') = 'Confirmed';


--------------------------------------------------------------------
-- 2. Traveler Demographics and Preferences Report

-- 1. Age and Nationality Distribution
SELECT 
    lower(TravNationality) AS TravNationality,
    COUNT(*) AS TravelerCount,
    AVG(DATEDIFF(YEAR, TravDOB, GETDATE())) AS AvgAge
FROM Traveler
GROUP BY  lower(TravNationality);

-- 2. Preferred Trip Types (Categories) by Booking Frequency
SELECT 
    TC.CategoryName,
    COUNT(*) AS BookingCount
FROM Booking B
JOIN Trip T ON B.TripID = T.TripID
JOIN TripCategory TC ON T.CategoryID = TC.TripCatID
WHERE REPLACE(REPLACE(REPLACE(B.BookingStatus, CHAR(13), ''), CHAR(10), ''), ' ', '') = 'Confirmed'
GROUP BY TC.CategoryName
ORDER BY BookingCount DESC;

-- 3. Preferred Destinations by Booking Frequency
SELECT 
    D.DestCity,
    D.DestCountry,
    COUNT(*) AS BookingCount
FROM Booking B
JOIN Trip T ON B.TripID = T.TripID
JOIN Destination D ON T.DestinationID = D.DestinationID
WHERE REPLACE(REPLACE(REPLACE(B.BookingStatus, CHAR(13), ''), CHAR(10), ''), ' ', '') = 'Confirmed'
GROUP BY D.DestCity, D.DestCountry
ORDER BY BookingCount DESC;

-- 4. Spending Habits: Average budget per traveler
SELECT 
    T.TravelerID,
    TravFirstName AS TravelerName,
    COUNT(B.BookingID) AS TotalBookings,
    SUM(B.TotalCost) AS TotalSpent,
    ROUND(AVG(B.TotalCost), 2) AS AvgBookingValue
FROM Traveler T
JOIN Booking B ON T.TravelerID = B.TravelerID
WHERE REPLACE(REPLACE(REPLACE(B.BookingStatus, CHAR(13), ''), CHAR(10), ''), ' ', '') = 'Confirmed'
GROUP BY T.TravelerID, TravFirstName
ORDER BY TotalSpent DESC;

--------------------------------------------------------------------
-- 3. Tour Operator Performance Report

-- 1. Average Operator Rating (from Review table)
SELECT 
    topee.TourOperatorID,
    topee.OpName,
    ROUND(AVG(R.ReviewRating), 2) AS AvgReviewRating
FROM TourOperator topee
JOIN Trip T ON T.OperatorID = topee.TourOperatorID
JOIN Review R ON R.TripID = T.TripID
GROUP BY topee.TourOperatorID, topee.OpName;

-- 2. Revenue per Operator (from Confirmed Bookings)
SELECT 
    tope.TourOperatorID,
    tope.OpName,
    SUM(B.TotalCost) AS TotalRevenue
FROM TourOperator tope
JOIN Trip T ON T.OperatorID = tope.TourOperatorID
JOIN Booking B ON B.TripID = T.TripID
WHERE REPLACE(REPLACE(REPLACE(B.BookingStatus, CHAR(13), ''), CHAR(10), ''), ' ', '') = 'Confirmed'
GROUP BY tope.TourOperatorID, tope.OpName;

-- 3. Average Response Time (in minutes) for Inquiries
SELECT 
    tope.TourOperatorID,
    tope.OpName,
    ROUND(AVG(DATEDIFF(MINUTE, I.InqCreationTime, I.InqResponseTime)), 2) AS AvgResponseTimeMinutes
FROM TourOperator tope
JOIN InquiryTicket I ON tope.TourOperatorID = I.TourOperatorID
WHERE I.InqResponseTime IS NOT NULL
GROUP BY tope.TourOperatorID, tope.OpName;

--------------------------------------------------------------------
-- 4. Service Provider Efficiency Report

-- 1. Hotel Occupancy Rate = (TotalRooms - AvailableRooms) / TotalRooms * 100
SELECT 
    H.HotelName,
    H.TotalRooms,
    H.AvailableRooms,
    ROUND(CAST((H.TotalRooms - H.AvailableRooms) AS FLOAT) / H.TotalRooms * 100, 2) AS OccupancyRatePercent
FROM Hotel H;

-- 2. Guide Ratings (from Service table for Guide-linked services)
SELECT 
    SP.ProviderName,
    ROUND(AVG(S.ServiceRating), 2) AS AvgGuideRating,
    COUNT(*) AS TotalGuideServices
FROM Guide G
JOIN Service S ON G.GuideServiceID = S.ServiceID
JOIN ServiceProvider SP ON S.ServiceProviderID = SP.ProviderID
GROUP BY SP.ProviderName;

-- 3. Transport On-Time Performance = % of ArrivalTime ≤ ExpectedArrivalTime
SELECT 
    SP.ProviderName,
    COUNT(*) AS TotalTrips,
    SUM(CASE WHEN T.ArrivalTime IS NOT NULL AND T.ArrivalTime <= T.ExpectedArrivalTime THEN 1 ELSE 0 END) AS OnTimeTrips,
    ROUND(
        CAST(SUM(CASE WHEN T.ArrivalTime IS NOT NULL AND T.ArrivalTime <= T.ExpectedArrivalTime THEN 1 ELSE 0 END) AS FLOAT) 
        / NULLIF(COUNT(*), 0) * 100, 2
    ) AS OnTimePerformancePercent
FROM Transport T
JOIN Service S ON T.TransportServiceID = S.ServiceID
JOIN ServiceProvider SP ON S.ServiceProviderID = SP.ProviderID
GROUP BY SP.ProviderName;

--------------------------------------------------------------------
-- 5. Destination Popularity Report

-- 1. Most-Booked Destinations (City & Region)
SELECT 
    D.DestCity,
    D.DestRegion,
    COUNT(*) AS BookingCount
FROM Booking B
JOIN Trip T ON B.TripID = T.TripID
JOIN Destination D ON T.DestinationID = D.DestinationID
WHERE REPLACE(REPLACE(REPLACE(B.BookingStatus, CHAR(13), ''), CHAR(10), ''), ' ', '') = 'Confirmed'
GROUP BY D.DestCity, D.DestRegion
ORDER BY BookingCount DESC;

-- 2. Seasonal Trends (Bookings grouped by month and destination)
SELECT 
    DATENAME(MONTH, B.BookingDate) AS BookingMonth,
    D.DestCity,
    COUNT(*) AS MonthlyBookings
FROM Booking B
JOIN Trip T ON B.TripID = T.TripID
JOIN Destination D ON T.DestinationID = D.DestinationID
WHERE REPLACE(REPLACE(REPLACE(B.BookingStatus, CHAR(13), ''), CHAR(10), ''), ' ', '') = 'Confirmed'
GROUP BY DATENAME(MONTH, B.BookingDate), MONTH(B.BookingDate), D.DestCity
ORDER BY MONTH(B.BookingDate), MonthlyBookings DESC;

-- 3. Traveler Satisfaction Score (Average Review Rating per Destination)
SELECT 
    D.DestCity,
    D.DestRegion,
    ROUND(AVG(R.ReviewRating), 2) AS AvgSatisfactionScore
FROM Review R
JOIN Trip T ON R.TripID = T.TripID
JOIN Destination D ON T.DestinationID = D.DestinationID
GROUP BY D.DestCity, D.DestRegion
ORDER BY AvgSatisfactionScore DESC;

-- 4. Emerging Destinations (Growth in bookings between two recent years)
SELECT 
    D.DestCity,
    D.DestRegion,
    COUNT(CASE WHEN YEAR(B.BookingDate) = YEAR(GETDATE()) - 1 THEN 1 END) AS BookingsLastYear,
    COUNT(CASE WHEN YEAR(B.BookingDate) = YEAR(GETDATE()) THEN 1 END) AS BookingsThisYear,
    COUNT(CASE WHEN YEAR(B.BookingDate) = YEAR(GETDATE()) THEN 1 END) -
    COUNT(CASE WHEN YEAR(B.BookingDate) = YEAR(GETDATE()) - 1 THEN 1 END) AS BookingGrowth
FROM Booking B
JOIN Trip T ON B.TripID = T.TripID
JOIN Destination D ON T.DestinationID = D.DestinationID
WHERE REPLACE(REPLACE(REPLACE(B.BookingStatus, CHAR(13), ''), CHAR(10), ''), ' ', '') = 'Confirmed'
GROUP BY D.DestCity, D.DestRegion
HAVING COUNT(CASE WHEN YEAR(B.BookingDate) = YEAR(GETDATE()) - 1 THEN 1 END) > 0
ORDER BY BookingGrowth DESC;

--------------------------------------------------------------------
-- 6. Abandoned Booking Analysis Report

-- 1. Abandonment Rate = Abandoned / (Abandoned + Confirmed + Completed)
SELECT 
    ROUND(
        CAST((SELECT COUNT(*) FROM AbandonedBooking) AS FLOAT) /
        NULLIF(
            (SELECT COUNT(*) FROM AbandonedBooking) +
            (SELECT COUNT(*) FROM Booking WHERE REPLACE(REPLACE(REPLACE(BookingStatus, CHAR(13), ''), CHAR(10), ''), ' ', '') IN ('Confirmed', 'Completed')),
            0
        ) * 100, 2
    ) AS AbandonmentRatePercent;

-- 2. Common Reasons for Abandonment
SELECT 
    CAST(ReasonOfAbandonment AS VARCHAR(MAX)) AS ReasonText,
    COUNT(*) AS Occurrences
FROM AbandonedBooking
GROUP BY CAST(ReasonOfAbandonment AS VARCHAR(MAX))
ORDER BY Occurrences DESC;


-- 3. Recovery Rate = LaterCompleted = 1 / Total Abandoned
SELECT 
    ROUND(
        CAST(SUM(CASE WHEN LaterCompleted = 1 THEN 1 ELSE 0 END) AS FLOAT) / COUNT(*) * 100, 2
    ) AS RecoveryRatePercent
FROM AbandonedBooking;

-- 4. Potential Revenue Loss from Abandoned Carts
SELECT 
    SUM(PotentialRevenue) AS TotalPotentialRevenueLoss,
    ROUND(AVG(PotentialRevenue), 2) AS AvgPotentialLossPerBooking
FROM AbandonedBooking;


--------------------------------------------------------------------
-- 7. Platform Growth Report

-- 1. New User Registrations by Month & Role (Travelers, Tour Operators, Service Providers)
SELECT 
    DATENAME(MONTH, U.UserRegistrationDate) AS RegistrationMonth,
    COUNT(DISTINCT CASE WHEN T.TravelerID IS NOT NULL THEN U.UserID END) AS NewTravelers,
    COUNT(DISTINCT CASE WHEN TOpr.TourOperatorID IS NOT NULL THEN U.UserID END) AS NewTourOperators,
    COUNT(DISTINCT CASE WHEN SP.ProviderID IS NOT NULL THEN U.UserID END) AS NewServiceProviders
FROM Users U
LEFT JOIN Traveler T ON U.UserID = T.TravelerID
LEFT JOIN TourOperator TOpr ON U.UserID = TOpr.TourOperatorID
LEFT JOIN ServiceProvider SP ON U.UserID = SP.ProviderID
GROUP BY DATENAME(MONTH, U.UserRegistrationDate), MONTH(U.UserRegistrationDate)
ORDER BY MONTH(U.UserRegistrationDate);

-- 2. Active Users Monthly (those who booked or handled inquiries)
SELECT 
    DATENAME(MONTH, B.BookingDate) AS Month,
    COUNT(DISTINCT B.TravelerID) AS ActiveTravelers,
    COUNT(DISTINCT T.OperatorID) AS ActiveTourOperators
FROM Booking B
JOIN Trip T ON B.TripID = T.TripID
WHERE REPLACE(REPLACE(REPLACE(B.BookingStatus, CHAR(13), ''), CHAR(10), ''), ' ', '') IN ('Confirmed', 'Completed')
GROUP BY DATENAME(MONTH, B.BookingDate), MONTH(B.BookingDate)
ORDER BY MONTH(B.BookingDate);

-- 3. Partnership Growth: New Hotels and Operators joining monthly
SELECT 
    DATENAME(MONTH, U.UserRegistrationDate) AS Month,
    COUNT(DISTINCT CASE WHEN H.HotelServiceID IS NOT NULL THEN H.HotelServiceID END) AS NewHotels,
    COUNT(DISTINCT CASE WHEN TOpr.TourOperatorID IS NOT NULL THEN TOpr.TourOperatorID END) AS NewTourOperators
FROM Users U
LEFT JOIN TourOperator TOpr ON U.UserID = TOpr.TourOperatorID
LEFT JOIN Service S ON TOpr.TourOperatorID = S.TourOperatorID
LEFT JOIN Hotel H ON S.ServiceID = H.HotelServiceID
GROUP BY DATENAME(MONTH, U.UserRegistrationDate), MONTH(U.UserRegistrationDate)
ORDER BY MONTH(U.UserRegistrationDate);

--4a First Trip Month per Destination
SELECT 
    D.DestinationID,
    D.DestCity,
    D.DestRegion,
    FORMAT(MIN(T.TripStartDate), 'yyyy-MM') AS FirstTripMonth
FROM Trip T
JOIN Destination D ON T.DestinationID = D.DestinationID
GROUP BY D.DestinationID, D.DestCity, D.DestRegion
ORDER BY FirstTripMonth;


-- part 2   Number of New Destinations Added Each Month
SELECT 
    FirstTripMonth,
    COUNT(*) AS NewDestinations
FROM (
    SELECT 
        D.DestinationID,
        FORMAT(MIN(T.TripStartDate), 'yyyy-MM') AS FirstTripMonth
    FROM Trip T
    JOIN Destination D ON T.DestinationID = D.DestinationID
    GROUP BY D.DestinationID
) AS MonthlyExpansion
GROUP BY FirstTripMonth
ORDER BY FirstTripMonth;


-- 8. Payment Transaction and Fraud Report


-- 1. Payment Success and Failure Rate
SELECT 
    PaymentStatus,
    COUNT(*) AS TransactionCount,
    ROUND(COUNT() * 100.0 / SUM(COUNT()) OVER (), 2) AS Percentage
FROM Payment
GROUP BY PaymentStatus;

-- 2. Chargeback Rate = Refunded Transactions / Total Transactions
SELECT 
    COUNT(*) AS TotalTransactions,
    SUM(CASE WHEN PaymentStatus = 'Refunded' THEN 1 ELSE 0 END) AS RefundedTransactions,
    ROUND(
        CAST(SUM(CASE WHEN PaymentStatus = 'Refunded' THEN 1 ELSE 0 END) AS FLOAT) 
        / COUNT(*) * 100, 2
    ) AS ChargebackRatePercent
FROM Payment;

-- 3. Fraud Flag Summary
SELECT 
    FraudFlag,
    COUNT(*) AS Transactions,
    ROUND(COUNT() * 100.0 / SUM(COUNT()) OVER (), 2) AS Percentage
FROM Payment
GROUP BY FraudFlag;