USE LunaiOpsDB;
GO

-- Insert Patients
INSERT INTO dbo.Patients (FullName, Gender, DOB)
VALUES
('Ava Santos','Female','1989-06-11'),
('Noah Rivera','Male','1995-01-22'),
('Mika Tan','Other','2001-09-02'),
('Grace Collera','Female','1996-04-10');
GO

-- Insert Appointments
INSERT INTO dbo.Appointments (PatientID, AppointmentDate, Status, Diagnosis)
VALUES
(1, '2025-07-03', 'Completed', 'Hypertension'),
(1, '2025-08-14', 'No-Show',   'Anxiety'),
(2, '2025-08-18', 'Completed', 'Back Pain'),
(3, '2025-09-02', 'Cancelled', 'Neck Pain'),
(4, '2025-12-20', 'Completed', 'Sports Injury');
GO

-- Insert Inventory
INSERT INTO dbo.InventoryItems (ItemName, QuantityOnHand, ReorderPoint)
VALUES
('Disposable Face Cradle Covers', 120, 30),
('Massage Oil (Unscented)', 24, 10),
('Nitrile Gloves (M)', 6, 15),
('Alcohol Wipes', 2, 20);
GO
