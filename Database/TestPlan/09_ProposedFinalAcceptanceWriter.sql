:ON ERROR EXIT
-- PROPOSAL ONLY. Run only after approval and creation of a distinct local Windows user.
-- Does not create an OS user or persist any password.
USE master;
GO
SET XACT_ABORT ON;
IF CONVERT(nvarchar(128),SERVERPROPERTY('ServerName'))<>N'$(EXPECTED_SERVER)' THROW 51482,'Wrong server.',1;
IF N'$(SECURITY_APPROVAL)'<>N'APPROVE_FINAL_ACCEPTANCE_WRITER' THROW 51483,'Writer security approval missing.',1;
IF DB_ID(N'FlightBooking_FinalAcceptance_ManagementTests') IS NULL THROW 51486,'Test database missing.',1;
IF NOT EXISTS(SELECT 1 FROM FlightBooking_FinalAcceptance_ManagementTests.sys.extended_properties WHERE class=0 AND name=N'BookingFlight.TestOnly' AND CONVERT(nvarchar(128),value)=N'FinalAcceptance-20261128-v1') THROW 51486,'Test-only marker missing.',1;
IF (SELECT COUNT(*) FROM FlightBooking_FinalAcceptance_ManagementTests.sys.tables)<>12
 OR (SELECT COUNT(*) FROM FlightBooking_FinalAcceptance_ManagementTests.sys.columns c JOIN FlightBooking_FinalAcceptance_ManagementTests.sys.tables t ON t.object_id=c.object_id)<>89
 THROW 51487,'Review schema/grant list before provisioning.',1;
DECLARE @login sysname=N'$(WRITER_LOGIN)';
IF @login NOT LIKE CONVERT(nvarchar(128),SERVERPROPERTY('MachineName'))+N'\%' OR @login=ORIGINAL_LOGIN() THROW 51484,'Use a distinct local Windows writer.',1;
IF SUSER_ID(@login) IS NOT NULL THROW 51485,'Existing login must be audited; do not overwrite.',1;
BEGIN TRY
 BEGIN TRANSACTION;
 EXEC(N'CREATE LOGIN '+QUOTENAME(@login)+N' FROM WINDOWS');
 IF NOT EXISTS(SELECT 1 FROM sys.server_principals WHERE name=@login AND type='U') THROW 51489,'An individual Windows user is required, not a group.',1;
 EXEC(N'GRANT VIEW SERVER PERFORMANCE STATE TO '+QUOTENAME(@login));
 DECLARE @sql nvarchar(max)=N'USE [FlightBooking_FinalAcceptance_ManagementTests]; CREATE USER '+QUOTENAME(@login)+N' FOR LOGIN '+QUOTENAME(@login)+N'; GRANT CONNECT,VIEW DEFINITION TO '+QUOTENAME(@login)+N';';
 SELECT @sql=@sql+N'GRANT SELECT,INSERT,UPDATE,DELETE ON OBJECT::dbo.'+QUOTENAME(name)+N' TO '+QUOTENAME(@login)+N';'
 FROM FlightBooking_FinalAcceptance_ManagementTests.sys.tables WHERE schema_id=1 ORDER BY name;
 EXEC(@sql);
 COMMIT TRANSACTION;
END TRY
BEGIN CATCH
 IF XACT_STATE()<>0 ROLLBACK TRANSACTION;
 THROW;
END CATCH;
-- No grants/users on Final, FlightBookingDB or the older test database.
-- No sysadmin/dbcreator/db_owner/CONTROL/ALTER grant. Session metadata visibility
-- is required for exclusive_use, not a permission to write any other database.
-- Verify all 16 gates using the real Windows writer process before any DML.
