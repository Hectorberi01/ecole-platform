-- Base et utilisateurs SQL Server d'un service (à jouer une fois par service, en sysadmin).
-- Usage : sqlcmd -S <serveur> -U sa -C -v service=finance mdp_proprietaire="..." mdp_app="..." -i utilisateurs.sql
-- Mots de passe : secrets du cluster, jamais dans le dépôt.
--
-- $(service)_proprietaire : db_owner, utilisé par le job de migration (--migrer).
-- $(service)_app          : utilisateur du service, sans rôle fixe ; ses droits sont posés par les migrations
--                           (accès aux schémas, tables en ajout seul) et la RLS s'applique à lui.
SET NOCOUNT ON;

IF DB_ID(N'$(service)_db') IS NULL
    CREATE DATABASE [$(service)_db];
GO

IF SUSER_ID(N'$(service)_proprietaire') IS NULL
    CREATE LOGIN [$(service)_proprietaire] WITH PASSWORD = N'$(mdp_proprietaire)', CHECK_POLICY = ON;
IF SUSER_ID(N'$(service)_app') IS NULL
    CREATE LOGIN [$(service)_app] WITH PASSWORD = N'$(mdp_app)', CHECK_POLICY = ON;
GO

USE [$(service)_db];
GO

IF DATABASE_PRINCIPAL_ID(N'$(service)_proprietaire') IS NULL
    CREATE USER [$(service)_proprietaire] FOR LOGIN [$(service)_proprietaire];
ALTER ROLE db_owner ADD MEMBER [$(service)_proprietaire];
IF DATABASE_PRINCIPAL_ID(N'$(service)_app') IS NULL
    CREATE USER [$(service)_app] FOR LOGIN [$(service)_app] WITH DEFAULT_SCHEMA = dbo;
GO
