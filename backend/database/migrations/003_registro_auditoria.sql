START TRANSACTION;
CREATE TABLE `audit_records` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `ActorAccountId` int NOT NULL,
    `ActorRole` varchar(32) NOT NULL,
    `Action` varchar(10) NOT NULL,
    `Resource` varchar(180) NOT NULL,
    `TargetId` int NULL,
    `TraceId` varchar(64) NOT NULL,
    `OccurredAtUtc` datetime(6) NOT NULL,
    PRIMARY KEY (`Id`)
);

CREATE INDEX `IX_audit_records_ActorAccountId` ON `audit_records` (`ActorAccountId`);

CREATE INDEX `IX_audit_records_OccurredAtUtc` ON `audit_records` (`OccurredAtUtc`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261206214503_RegistroDeAuditoria', '10.0.12');

COMMIT;
