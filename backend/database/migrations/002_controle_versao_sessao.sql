START TRANSACTION;
ALTER TABLE `user_accounts` ADD `SessionVersion` int NOT NULL DEFAULT 0;

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261206212502_ControleVersaoDaSessao', '10.0.12');

COMMIT;
