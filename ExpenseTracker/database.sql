CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
    `MigrationId` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `ProductVersion` varchar(32) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK___EFMigrationsHistory` PRIMARY KEY (`MigrationId`)
) CHARACTER SET=utf8mb4;

START TRANSACTION;

ALTER DATABASE CHARACTER SET utf8mb4;

CREATE TABLE `Categories` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Name` varchar(60) CHARACTER SET utf8mb4 NOT NULL,
    `NormalizedName` varchar(60) CHARACTER SET utf8mb4 NOT NULL,
    `Description` varchar(250) CHARACTER SET utf8mb4 NULL,
    `IsActive` tinyint(1) NOT NULL,
    `Version` int NOT NULL,
    CONSTRAINT `PK_Categories` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `Users` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `FullName` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
    `Email` varchar(191) CHARACTER SET utf8mb4 NOT NULL,
    `NormalizedEmail` varchar(191) CHARACTER SET utf8mb4 NOT NULL,
    `PasswordHash` longtext CHARACTER SET utf8mb4 NOT NULL,
    `Role` varchar(10) CHARACTER SET utf8mb4 NOT NULL,
    `IsActive` tinyint(1) NOT NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `UpdatedAt` datetime(6) NOT NULL,
    `Version` int NOT NULL,
    CONSTRAINT `PK_Users` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `Expenses` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Title` varchar(120) CHARACTER SET utf8mb4 NOT NULL,
    `Description` varchar(500) CHARACTER SET utf8mb4 NULL,
    `Amount` decimal(14,2) NOT NULL,
    `ExpenseDate` date NOT NULL,
    `PaymentMethod` varchar(30) CHARACTER SET utf8mb4 NOT NULL,
    `CategoryId` int NOT NULL,
    `UserId` int NOT NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `UpdatedAt` datetime(6) NOT NULL,
    `Version` int NOT NULL,
    CONSTRAINT `PK_Expenses` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_Expenses_Categories_CategoryId` FOREIGN KEY (`CategoryId`) REFERENCES `Categories` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_Expenses_Users_UserId` FOREIGN KEY (`UserId`) REFERENCES `Users` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `MonthlyBudgets` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Month` int NOT NULL,
    `Year` int NOT NULL,
    `Amount` decimal(14,2) NOT NULL,
    `UserId` int NOT NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `UpdatedAt` datetime(6) NOT NULL,
    `Version` int NOT NULL,
    CONSTRAINT `PK_MonthlyBudgets` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_MonthlyBudgets_Users_UserId` FOREIGN KEY (`UserId`) REFERENCES `Users` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE UNIQUE INDEX `IX_Categories_NormalizedName` ON `Categories` (`NormalizedName`);

CREATE INDEX `IX_Expenses_CategoryId` ON `Expenses` (`CategoryId`);

CREATE INDEX `IX_Expenses_UserId_ExpenseDate` ON `Expenses` (`UserId`, `ExpenseDate`);

CREATE UNIQUE INDEX `IX_MonthlyBudgets_UserId_Year_Month` ON `MonthlyBudgets` (`UserId`, `Year`, `Month`);

CREATE UNIQUE INDEX `IX_Users_NormalizedEmail` ON `Users` (`NormalizedEmail`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20260731030020_InitialCreate', '8.0.13');

COMMIT;

