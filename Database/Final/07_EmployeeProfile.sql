USE [FlightBooking_Final];
GO
SET XACT_ABORT ON;
IF DB_NAME()<>N'FlightBooking_Final' THROW 51270,'Wrong database.',1;
IF NOT EXISTS(SELECT 1 FROM sys.extended_properties WHERE class=0 AND name=N'BookingFlight.FinalDemo') THROW 51271,'Final marker missing.',1;
BEGIN TRANSACTION;
IF COL_LENGTH('dbo.EMPLOYEE','salary') IS NULL
    ALTER TABLE dbo.EMPLOYEE ADD salary decimal(18,2) NULL;
IF COL_LENGTH('dbo.EMPLOYEE','address') IS NULL
    ALTER TABLE dbo.EMPLOYEE ADD address nvarchar(255) NULL;
IF COL_LENGTH('dbo.EMPLOYEE','gender') IS NULL
    ALTER TABLE dbo.EMPLOYEE ADD gender nvarchar(10) NULL;
IF NOT EXISTS(SELECT 1 FROM sys.check_constraints WHERE parent_object_id=OBJECT_ID('dbo.EMPLOYEE') AND name='CK_EMPLOYEE_Salary')
    EXEC(N'ALTER TABLE dbo.EMPLOYEE WITH CHECK ADD CONSTRAINT CK_EMPLOYEE_Salary CHECK (salary IS NULL OR salary>=0)');
IF NOT EXISTS(SELECT 1 FROM sys.check_constraints WHERE parent_object_id=OBJECT_ID('dbo.EMPLOYEE') AND name='CK_EMPLOYEE_Gender')
    EXEC(N'ALTER TABLE dbo.EMPLOYEE WITH CHECK ADD CONSTRAINT CK_EMPLOYEE_Gender CHECK (gender IS NULL OR gender IN (N''Nam'',N''Nu'',N''Khác''))');
COMMIT;
GO
-- Legacy rows stay NULL; no salary, address or gender is fabricated.
