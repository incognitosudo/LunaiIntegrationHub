USE LunaiOpsDB;
GO

-- Patients table
CREATE TABLE dbo.Patients (
    PatientID        INT IDENTITY(1,1) PRIMARY KEY,
    FullName         NVARCHAR(100) NOT NULL,
    Gender           NVARCHAR(10) NOT NULL,
    DOB              DATE NULL,
    CreatedUtc       DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),

    CONSTRAINT CK_Patients_Gender 
        CHECK (Gender IN ('Male','Female','Other'))
);
GO

-- Appointments table
CREATE TABLE dbo.Appointments (
    AppointmentID     INT IDENTITY(1,1) PRIMARY KEY,
    PatientID         INT NOT NULL,
    AppointmentDate   DATE NOT NULL,
    Status            NVARCHAR(15) NOT NULL,
    Diagnosis         NVARCHAR(250) NOT NULL,
    CreatedUtc        DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),

    CONSTRAINT FK_Appointments_Patients 
        FOREIGN KEY (PatientID)
        REFERENCES dbo.Patients(PatientID),

    CONSTRAINT CK_Appointments_Status 
        CHECK (Status IN ('Completed','No-Show','Cancelled')),

    CONSTRAINT CK_Appointments_Date 
        CHECK (
            AppointmentDate >= '2000-01-01' 
            AND AppointmentDate <= DATEADD(YEAR, 2, GETDATE())
        )
);
GO
