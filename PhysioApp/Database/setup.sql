-- Creates PhysioDb, the tables (only if missing) and sample data. Safe after EF migrations too.
IF DB_ID('PhysioDb') IS NULL CREATE DATABASE PhysioDb;
GO
USE PhysioDb;
GO
IF OBJECT_ID('Patients') IS NULL
CREATE TABLE Patients(
  Id int IDENTITY PRIMARY KEY, Name nvarchar(100) NOT NULL, Gender nvarchar(max) NOT NULL,
  ContactNo nvarchar(max) NOT NULL, Address nvarchar(250) NULL, Occupation nvarchar(100) NULL);
IF OBJECT_ID('Visits') IS NULL
BEGIN
CREATE TABLE Visits(
  Id int IDENTITY PRIMARY KEY,
  PatientId int NOT NULL REFERENCES Patients(Id) ON DELETE CASCADE,
  VisitDate date NOT NULL, Age int NOT NULL, HeightCm decimal(5,1) NULL, WeightKg decimal(5,1) NULL,
  Complaints nvarchar(max) NOT NULL, OtherComplaint nvarchar(max) NULL, History nvarchar(max) NULL,
  Findings nvarchar(max) NULL, Diagnosis nvarchar(max) NULL, Treatments nvarchar(max) NOT NULL,
  OtherTreatment nvarchar(max) NULL, Prescription nvarchar(max) NOT NULL, HomeExercise nvarchar(max) NULL,
  Advice nvarchar(max) NULL, PainMarks nvarchar(max) NULL, PainScale int NULL, FunctionalGoals nvarchar(max) NULL,
  ReviewSessions int NULL, ReviewWeeks int NULL, FollowUpDays int NULL,
  OncePerWeek bit NOT NULL, AsAdvised bit NOT NULL, NextVisitDate date NULL);
CREATE INDEX IX_Visits_PatientId ON Visits(PatientId);
END
GO
IF COL_LENGTH('Visits','FormType') IS NULL
  ALTER TABLE Visits ADD FormType nvarchar(max) NOT NULL DEFAULT 'Assessment';
GO
IF NOT EXISTS (SELECT 1 FROM Patients)
BEGIN
SET IDENTITY_INSERT Patients ON;
INSERT Patients(Id,Name,Gender,ContactNo,Address,Occupation) VALUES
(1,N'Sample Patient A',N'Male','9000000001',N'Durgapur',N'Teacher'),
(2,N'Sample Patient B',N'Female','9000000002',N'Durgapur',N'Homemaker'),
(3,N'Sample Patient C',N'Male','9000000003',N'Asansol',N'Student');
SET IDENTITY_INSERT Patients OFF;
INSERT Visits(PatientId,VisitDate,Age,HeightCm,WeightKg,Complaints,Diagnosis,Treatments,Prescription,PainMarks,PainScale,ReviewWeeks,FollowUpDays,OncePerWeek,AsAdvised,NextVisitDate) VALUES
(1,'2026-12-01',42,170,74,'["Low Back Pain"]',N'Mechanical low back pain','["Manual Therapy","Therapeutic Exercises"]','["Core strengthening"]','[[300,180]]',6,NULL,7,0,0,'2026-12-08'),
(2,'2026-12-05',55,158,68,'["Knee Pain"]',N'Knee osteoarthritis','["Physiotherapy with Modalities"]','["Quadriceps sets"]','[[82,315]]',5,2,NULL,0,0,'2026-12-19'),
(3,'2026-12-10',21,175,66,'["Sports Injury","Shoulder Pain"]',N'Rotator cuff strain','["Dry Needling","Postural Correction"]','["Pendulum exercise"]','[[60,100]]',4,NULL,NULL,1,0,'2026-12-17');
UPDATE Visits SET FormType='Prescription' WHERE PatientId=3;
END
GO
