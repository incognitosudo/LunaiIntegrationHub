USE LunaiOpsDB;
GO

CREATE OR ALTER PROCEDURE dbo.sp_DataQualityChecks
AS
BEGIN
    SET NOCOUNT ON;

    -- 1️⃣ Appointments missing diagnosis
    SELECT 
        'AppointmentsMissingDiagnosis' AS CheckName,
        AppointmentID AS RecordId,
        'Diagnosis is blank' AS Issue
    FROM dbo.Appointments
    WHERE LTRIM(RTRIM(Diagnosis)) = '';

    -- 2️⃣ Appointments with invalid status
    SELECT 
        'AppointmentsInvalidStatus' AS CheckName,
        AppointmentID,
        CONCAT('Status=', Status) AS Issue
    FROM dbo.Appointments
    WHERE Status NOT IN ('Completed','No-Show','Cancelled');

    -- 3️⃣ Orphan appointments (patient missing)
    SELECT 
        'AppointmentsOrphanPatient' AS CheckName,
        a.AppointmentID,
        'PatientID not found' AS Issue
    FROM dbo.Appointments a
    LEFT JOIN dbo.Patients p 
        ON p.PatientID = a.PatientID
    WHERE p.PatientID IS NULL;

    -- 4️⃣ Negative inventory
    SELECT 
        'InventoryNegative' AS CheckName,
        ItemID,
        CONCAT('QuantityOnHand=', QuantityOnHand) AS Issue
    FROM dbo.InventoryItems
    WHERE QuantityOnHand < 0;

END
GO
