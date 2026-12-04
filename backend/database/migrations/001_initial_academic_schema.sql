CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
    `MigrationId` varchar(150) NOT NULL,
    `ProductVersion` varchar(32) NOT NULL,
    PRIMARY KEY (`MigrationId`)
);

START TRANSACTION;
CREATE TABLE `disciplines` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Name` varchar(100) NOT NULL,
    `Code` varchar(20) NOT NULL,
    `Description` varchar(500) NULL,
    PRIMARY KEY (`Id`)
);

CREATE TABLE `people` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `FullName` varchar(160) NOT NULL,
    `Email` varchar(254) NOT NULL,
    `Cpf` varchar(11) NOT NULL,
    `IsActive` tinyint(1) NOT NULL,
    `CreatedAtUtc` datetime(6) NOT NULL,
    `person_type` varchar(13) NOT NULL,
    `StaffNumber` varchar(32) NULL,
    `EnrollmentNumber` varchar(32) NULL,
    PRIMARY KEY (`Id`)
);

CREATE TABLE `school_classes` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Name` varchar(80) NOT NULL,
    `AcademicYear` int NOT NULL,
    `DisciplineId` int NOT NULL,
    `ProfessorId` int NOT NULL,
    `IsActive` tinyint(1) NOT NULL,
    PRIMARY KEY (`Id`),
    CONSTRAINT `FK_school_classes_disciplines_DisciplineId` FOREIGN KEY (`DisciplineId`) REFERENCES `disciplines` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_school_classes_people_ProfessorId` FOREIGN KEY (`ProfessorId`) REFERENCES `people` (`Id`) ON DELETE RESTRICT
);

CREATE TABLE `user_accounts` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Email` varchar(254) NOT NULL,
    `PasswordHash` varchar(500) NOT NULL,
    `Role` varchar(32) NOT NULL,
    `ProfessorId` int NULL,
    `IsActive` tinyint(1) NOT NULL,
    `CreatedAtUtc` datetime(6) NOT NULL,
    PRIMARY KEY (`Id`),
    CONSTRAINT `FK_user_accounts_people_ProfessorId` FOREIGN KEY (`ProfessorId`) REFERENCES `people` (`Id`) ON DELETE RESTRICT
);

CREATE TABLE `enrollments` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `StudentId` int NOT NULL,
    `SchoolClassId` int NOT NULL,
    `EnrolledAtUtc` datetime(6) NOT NULL,
    PRIMARY KEY (`Id`),
    CONSTRAINT `FK_enrollments_people_StudentId` FOREIGN KEY (`StudentId`) REFERENCES `people` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_enrollments_school_classes_SchoolClassId` FOREIGN KEY (`SchoolClassId`) REFERENCES `school_classes` (`Id`) ON DELETE RESTRICT
);

CREATE TABLE `grades` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `EnrollmentId` int NOT NULL,
    `ProfessorId` int NULL,
    `AssessmentName` varchar(100) NOT NULL,
    `Value` decimal(4,2) NOT NULL,
    `RecordedAtUtc` datetime(6) NOT NULL,
    PRIMARY KEY (`Id`),
    CONSTRAINT `FK_grades_enrollments_EnrollmentId` FOREIGN KEY (`EnrollmentId`) REFERENCES `enrollments` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_grades_people_ProfessorId` FOREIGN KEY (`ProfessorId`) REFERENCES `people` (`Id`) ON DELETE RESTRICT
);

CREATE UNIQUE INDEX `IX_disciplines_Code` ON `disciplines` (`Code`);

CREATE UNIQUE INDEX `IX_disciplines_Name` ON `disciplines` (`Name`);

CREATE INDEX `IX_enrollments_SchoolClassId` ON `enrollments` (`SchoolClassId`);

CREATE UNIQUE INDEX `IX_enrollments_StudentId_SchoolClassId` ON `enrollments` (`StudentId`, `SchoolClassId`);

CREATE UNIQUE INDEX `IX_grades_EnrollmentId_AssessmentName` ON `grades` (`EnrollmentId`, `AssessmentName`);

CREATE INDEX `IX_grades_ProfessorId` ON `grades` (`ProfessorId`);

CREATE UNIQUE INDEX `IX_people_Cpf` ON `people` (`Cpf`);

CREATE UNIQUE INDEX `IX_people_Email` ON `people` (`Email`);

CREATE UNIQUE INDEX `IX_people_EnrollmentNumber` ON `people` (`EnrollmentNumber`);

CREATE UNIQUE INDEX `IX_people_StaffNumber` ON `people` (`StaffNumber`);

CREATE INDEX `IX_school_classes_DisciplineId` ON `school_classes` (`DisciplineId`);

CREATE UNIQUE INDEX `IX_school_classes_Name_AcademicYear_DisciplineId` ON `school_classes` (`Name`, `AcademicYear`, `DisciplineId`);

CREATE INDEX `IX_school_classes_ProfessorId` ON `school_classes` (`ProfessorId`);

CREATE UNIQUE INDEX `IX_user_accounts_Email` ON `user_accounts` (`Email`);

CREATE UNIQUE INDEX `IX_user_accounts_ProfessorId` ON `user_accounts` (`ProfessorId`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261126191732_InitialAcademicSchema', '10.0.12');

COMMIT;
