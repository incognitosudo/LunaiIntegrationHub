USE LunaiOpsDB;
GO

-- View 1: Monthly appointment trend
CREATE OR ALTER VIEW dbo.v_AppointmentMonthly AS
SELECT
    DATEFROMPARTS(YEAR(AppointmentDate), MONTH(AppointmentDate), 1) AS MonthStart,
    COUNT(*) AS AppointmentCount,
    SUM(CASE WHEN Status = 'No-Show' THEN 1 ELSE 0 END) AS NoShowCount
FROM dbo.Appointments
GROUP BY DATEFROMPARTS(YEAR(AppointmentDate), MONTH(AppointmentDate), 1);
GO

-- View 2: Top diagnoses
CREATE OR ALTER VIEW dbo.v_TopDiagnoses AS
SELECT
    Diagnosis,
    COUNT(*) AS DiagnosisCount
FROM dbo.Appointments
GROUP BY Diagnosis;
GO

-- View 3: Gender breakdown
CREATE OR ALTER VIEW dbo.v_GenderCounts AS
SELECT
    Gender,
    COUNT(*) AS PatientCount
FROM dbo.Patients
GROUP BY Gender;
GO

-- View 4: Low stock items
CREATE OR ALTER VIEW dbo.v_InventoryLowStock AS
SELECT
    ItemID,
    ItemName,
    QuantityOnHand,
    ReorderPoint,
    CASE 
        WHEN QuantityOnHand <= ReorderPoint THEN 1 
        ELSE 0 
    END AS NeedsReorder
FROM dbo.InventoryItems
WHERE QuantityOnHand <= ReorderPoint;
GO
