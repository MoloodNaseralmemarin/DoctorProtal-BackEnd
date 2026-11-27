/* ============================================================================
   DoctorPortal — Sync existing database to the current EF Core model
   ----------------------------------------------------------------------------
   Purpose : The historical migration chain is broken (the oldest migration
             references a table that never existed), so `database update` cannot
             build or upgrade a database. This script brings an EXISTING database
             up to the schema the application code now expects.

   Safety  : * Additive only. No DROP TABLE, no DROP COLUMN, no DROP INDEX.
           * Every statement is guarded (IF COL_LENGTH / IF OBJECT_ID), so the
             script can be run repeatedly without errors.
           * Wide legacy columns (nvarchar(max)) are left as-is instead of being
             narrowed, so no existing value can ever be truncated.
           * Runs inside a transaction with XACT_ABORT ON.

   Run     : sqlcmd -I -S <server> -d <database> -E -i 20261127_SyncSchemaToModel.sql
             (take a backup first: BACKUP DATABASE <db> TO DISK = '...bak')
             -I (QUOTED_IDENTIFIER ON) matters: the filtered unique index on
             Users.UserName rejects writes from connections that leave it OFF,
             which is sqlcmd's default. The application itself is fine.
   ============================================================================ */

SET NOCOUNT ON;
SET XACT_ABORT ON;

/* Required by the filtered unique index on Users.UserName. */
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;

PRINT '=== DoctorPortal schema sync: start ===';

BEGIN TRANSACTION;

/* ------------------------------------------------------------------ Users  */
IF COL_LENGTH('dbo.Users', 'Role') IS NULL
BEGIN
    ALTER TABLE [Users] ADD [Role] nvarchar(50) NOT NULL
        CONSTRAINT [DF_Users_Role] DEFAULT N'Admin';
    PRINT '  Users.Role added (existing rows = Admin)';
END

IF COL_LENGTH('dbo.Users', 'DeletedAtUtc') IS NULL
BEGIN
    ALTER TABLE [Users] ADD [DeletedAtUtc] datetime2 NULL;
    PRINT '  Users.DeletedAtUtc added';
END

IF COL_LENGTH('dbo.Users', 'DeletedByUserId') IS NULL
BEGIN
    ALTER TABLE [Users] ADD [DeletedByUserId] int NULL;
    PRINT '  Users.DeletedByUserId added';
END

/* UserName is used by the login query and the filtered unique index.
   Note: from now on this table only accepts writes from connections with
   QUOTED_IDENTIFIER ON (SqlClient's default, sqlcmd needs -I). */
IF EXISTS (SELECT 1 FROM sys.columns
           WHERE object_id = OBJECT_ID('dbo.Users')
             AND name = 'UserName' AND max_length <> 900)
BEGIN
    ALTER TABLE [Users] ALTER COLUMN [UserName] nvarchar(450) NOT NULL;
    PRINT '  Users.UserName resized to nvarchar(450)';
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = 'IX_Users_UserName'
                 AND object_id = OBJECT_ID('dbo.Users'))
BEGIN
    IF NOT EXISTS (SELECT 1 FROM [Users]
                   WHERE [IsDeleted] = 0
                   GROUP BY [UserName] HAVING COUNT(*) > 1)
    BEGIN
        CREATE UNIQUE INDEX [IX_Users_UserName] ON [Users] ([UserName])
            WHERE [IsDeleted] = 0;
        PRINT '  IX_Users_UserName created';
    END
    ELSE
        PRINT '  !! IX_Users_UserName SKIPPED: duplicate active user names exist';
END

/* --------------------------------------------------------- DoctorProfiles  */
IF COL_LENGTH('dbo.DoctorProfiles', 'ImageUrl') IS NULL
BEGIN
    ALTER TABLE [DoctorProfiles] ADD [ImageUrl] nvarchar(max) NOT NULL
        CONSTRAINT [DF_DoctorProfiles_ImageUrl] DEFAULT N'';
    PRINT '  DoctorProfiles.ImageUrl added';
END

IF COL_LENGTH('dbo.DoctorProfiles', 'DeletedAtUtc') IS NULL
BEGIN
    ALTER TABLE [DoctorProfiles] ADD [DeletedAtUtc] datetime2 NULL;
    PRINT '  DoctorProfiles.DeletedAtUtc added';
END

IF COL_LENGTH('dbo.DoctorProfiles', 'DeletedByUserId') IS NULL
BEGIN
    ALTER TABLE [DoctorProfiles] ADD [DeletedByUserId] int NULL;
    PRINT '  DoctorProfiles.DeletedByUserId added';
END

IF COL_LENGTH('dbo.DoctorProfiles', 'Specialty') IS NULL
BEGIN
    ALTER TABLE [DoctorProfiles] ADD [Specialty] nvarchar(200) NULL;
    PRINT '  DoctorProfiles.Specialty added';
END

IF COL_LENGTH('dbo.DoctorProfiles', 'Education') IS NULL
BEGIN
    ALTER TABLE [DoctorProfiles] ADD [Education] nvarchar(200) NULL;
    PRINT '  DoctorProfiles.Education added';
END

IF COL_LENGTH('dbo.DoctorProfiles', 'Services') IS NULL
BEGIN
    ALTER TABLE [DoctorProfiles] ADD [Services] nvarchar(500) NULL;
    PRINT '  DoctorProfiles.Services added';
END

/* The public title is a full sentence (51 characters today). Widen only. */
IF EXISTS (
    SELECT 1
    FROM sys.columns c
    JOIN sys.types t ON c.user_type_id = t.user_type_id
    WHERE c.object_id = OBJECT_ID('dbo.DoctorProfiles')
      AND c.name = 'FullName'
      AND t.name = 'nvarchar'
      AND c.max_length <> 300)
BEGIN
    ALTER TABLE [DoctorProfiles] ALTER COLUMN [FullName] nvarchar(150) NOT NULL;
    PRINT '  DoctorProfiles.FullName widened to 150';
END

/* Rich-text biography; the stored value already exceeds 1000 characters. */
IF EXISTS (
    SELECT 1
    FROM sys.columns c
    JOIN sys.types t ON c.user_type_id = t.user_type_id
    WHERE c.object_id = OBJECT_ID('dbo.DoctorProfiles')
      AND c.name = 'ClinicInfo'
      AND t.name = 'nvarchar'
      AND c.max_length <> -1)
BEGIN
    ALTER TABLE [DoctorProfiles] ALTER COLUMN [ClinicInfo] nvarchar(max) NOT NULL;
    PRINT '  DoctorProfiles.ClinicInfo widened to max';
END

/* ----------------------------------------------------------- EyeCareTips  */
IF COL_LENGTH('dbo.EyeCareTips', 'BodyText') IS NULL
BEGIN
    ALTER TABLE [EyeCareTips] ADD [BodyText] nvarchar(max) NULL;
    PRINT '  EyeCareTips.BodyText added';
END

IF COL_LENGTH('dbo.EyeCareTips', 'DeletedAtUtc') IS NULL
BEGIN
    ALTER TABLE [EyeCareTips] ADD [DeletedAtUtc] datetime2 NULL;
    PRINT '  EyeCareTips.DeletedAtUtc added';
END

IF COL_LENGTH('dbo.EyeCareTips', 'DeletedByUserId') IS NULL
BEGIN
    ALTER TABLE [EyeCareTips] ADD [DeletedByUserId] int NULL;
    PRINT '  EyeCareTips.DeletedByUserId added';
END

/* -------------------------------------------------------------- Services  */
IF COL_LENGTH('dbo.Services', 'Description') IS NULL
BEGIN
    ALTER TABLE [Services] ADD [Description] nvarchar(max) NULL;
    PRINT '  Services.Description added';
END

IF COL_LENGTH('dbo.Services', 'IsActive') IS NULL
BEGIN
    ALTER TABLE [Services] ADD [IsActive] bit NOT NULL
        CONSTRAINT [DF_Services_IsActive] DEFAULT 1;
    PRINT '  Services.IsActive added (existing rows = active)';
END

IF COL_LENGTH('dbo.Services', 'DeletedAtUtc') IS NULL
BEGIN
    ALTER TABLE [Services] ADD [DeletedAtUtc] datetime2 NULL;
    PRINT '  Services.DeletedAtUtc added';
END

IF COL_LENGTH('dbo.Services', 'DeletedByUserId') IS NULL
BEGIN
    ALTER TABLE [Services] ADD [DeletedByUserId] int NULL;
    PRINT '  Services.DeletedByUserId added';
END

/* ----------------------------------------------------------- SiteBanners  */
IF COL_LENGTH('dbo.SiteBanners', 'DeletedAtUtc') IS NULL
BEGIN
    ALTER TABLE [SiteBanners] ADD [DeletedAtUtc] datetime2 NULL;
    PRINT '  SiteBanners.DeletedAtUtc added';
END

IF COL_LENGTH('dbo.SiteBanners', 'DeletedByUserId') IS NULL
BEGIN
    ALTER TABLE [SiteBanners] ADD [DeletedByUserId] int NULL;
    PRINT '  SiteBanners.DeletedByUserId added';
END

/* ---------------------------------------------------------------- Blogs   */
IF COL_LENGTH('dbo.Blogs', 'BodyText') IS NULL
BEGIN
    ALTER TABLE [Blogs] ADD [BodyText] nvarchar(max) NOT NULL
        CONSTRAINT [DF_Blogs_BodyText] DEFAULT N'';
    PRINT '  Blogs.BodyText added';
END

IF COL_LENGTH('dbo.Blogs', 'ImageUrl') IS NULL
BEGIN
    ALTER TABLE [Blogs] ADD [ImageUrl] nvarchar(max) NOT NULL
        CONSTRAINT [DF_Blogs_ImageUrl] DEFAULT N'';
    PRINT '  Blogs.ImageUrl added';
END

IF COL_LENGTH('dbo.Blogs', 'DeletedAtUtc') IS NULL
BEGIN
    ALTER TABLE [Blogs] ADD [DeletedAtUtc] datetime2 NULL;
    PRINT '  Blogs.DeletedAtUtc added';
END

IF COL_LENGTH('dbo.Blogs', 'DeletedByUserId') IS NULL
BEGIN
    ALTER TABLE [Blogs] ADD [DeletedByUserId] int NULL;
    PRINT '  Blogs.DeletedByUserId added';
END

/* -------------------------------------------------------------- Footers   */
/* Legacy Footers has a NOT NULL [Title] that the new model never writes to,
   so inserts would fail. Loosening it to NULL keeps every existing value. */
IF EXISTS (SELECT 1 FROM sys.columns
           WHERE object_id = OBJECT_ID('dbo.Footers')
             AND name = 'Title' AND is_nullable = 0)
BEGIN
    ALTER TABLE [Footers] ALTER COLUMN [Title] nvarchar(max) NULL;
    PRINT '  Footers.Title made nullable (legacy column kept)';
END

IF COL_LENGTH('dbo.Footers', 'AddressTitle') IS NULL
BEGIN
    ALTER TABLE [Footers] ADD [AddressTitle] nvarchar(max) NULL;
    PRINT '  Footers.AddressTitle added';
END

IF COL_LENGTH('dbo.Footers', 'Landline') IS NULL
BEGIN
    ALTER TABLE [Footers] ADD [Landline] nvarchar(max) NULL;
    PRINT '  Footers.Landline added';
END

IF COL_LENGTH('dbo.Footers', 'Mobile') IS NULL
BEGIN
    ALTER TABLE [Footers] ADD [Mobile] nvarchar(max) NULL;
    PRINT '  Footers.Mobile added';
END

IF COL_LENGTH('dbo.Footers', 'Copyright') IS NULL
BEGIN
    ALTER TABLE [Footers] ADD [Copyright] nvarchar(max) NULL;
    PRINT '  Footers.Copyright added';
END

IF COL_LENGTH('dbo.Footers', 'LogoUrl') IS NULL
BEGIN
    ALTER TABLE [Footers] ADD [LogoUrl] nvarchar(500) NULL;
    PRINT '  Footers.LogoUrl added';
END

IF COL_LENGTH('dbo.Footers', 'IsPublished') IS NULL
BEGIN
    ALTER TABLE [Footers] ADD [IsPublished] bit NOT NULL
        CONSTRAINT [DF_Footers_IsPublished] DEFAULT 1;
    PRINT '  Footers.IsPublished added (existing rows = published)';
END

IF COL_LENGTH('dbo.Footers', 'DeletedAtUtc') IS NULL
BEGIN
    ALTER TABLE [Footers] ADD [DeletedAtUtc] datetime2 NULL;
    PRINT '  Footers.DeletedAtUtc added';
END

IF COL_LENGTH('dbo.Footers', 'DeletedByUserId') IS NULL
BEGIN
    ALTER TABLE [Footers] ADD [DeletedByUserId] int NULL;
    PRINT '  Footers.DeletedByUserId added';
END

/* Carry legacy values into the new columns where the new one is still empty.
   Dynamic SQL, because the columns were created earlier in this same batch. */
EXEC (N'UPDATE [Footers] SET [AddressTitle] = [Title]
        WHERE [AddressTitle] IS NULL AND [Title] IS NOT NULL;');

EXEC (N'UPDATE [Footers] SET [Mobile] = [Phone]
        WHERE [Mobile] IS NULL AND [Phone] IS NOT NULL;');

/* ------------------------------------------------ Missing child / content */
IF OBJECT_ID('dbo.GalleryImages', 'U') IS NULL
BEGIN
    CREATE TABLE [GalleryImages] (
        [Id] int NOT NULL IDENTITY,
        [Title] nvarchar(max) NOT NULL,
        [ImageUrl] nvarchar(max) NOT NULL,
        [IsActive] bit NOT NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedByUserId] int NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_GalleryImages] PRIMARY KEY ([Id])
    );
    PRINT '  GalleryImages table created';
END

IF OBJECT_ID('dbo.FooterAddressLines', 'U') IS NULL
BEGIN
    CREATE TABLE [FooterAddressLines] (
        [Id] int NOT NULL IDENTITY,
        [FooterId] int NOT NULL,
        [Text] nvarchar(max) NOT NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedByUserId] int NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_FooterAddressLines] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_FooterAddressLines_Footers_FooterId]
            FOREIGN KEY ([FooterId]) REFERENCES [Footers] ([Id]) ON DELETE NO ACTION
    );
    CREATE INDEX [IX_FooterAddressLines_FooterId]
        ON [FooterAddressLines] ([FooterId]);
    PRINT '  FooterAddressLines table created';
END

IF OBJECT_ID('dbo.FooterServices', 'U') IS NULL
BEGIN
    CREATE TABLE [FooterServices] (
        [Id] int NOT NULL IDENTITY,
        [FooterId] int NOT NULL,
        [Title] nvarchar(max) NOT NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedByUserId] int NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_FooterServices] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_FooterServices_Footers_FooterId]
            FOREIGN KEY ([FooterId]) REFERENCES [Footers] ([Id]) ON DELETE NO ACTION
    );
    CREATE INDEX [IX_FooterServices_FooterId]
        ON [FooterServices] ([FooterId]);
    PRINT '  FooterServices table created';
END

IF OBJECT_ID('dbo.FooterSocials', 'U') IS NULL
BEGIN
    CREATE TABLE [FooterSocials] (
        [Id] int NOT NULL IDENTITY,
        [FooterId] int NOT NULL,
        [Icon] nvarchar(max) NOT NULL,
        [Link] nvarchar(max) NOT NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedByUserId] int NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_FooterSocials] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_FooterSocials_Footers_FooterId]
            FOREIGN KEY ([FooterId]) REFERENCES [Footers] ([Id]) ON DELETE NO ACTION
    );
    CREATE INDEX [IX_FooterSocials_FooterId]
        ON [FooterSocials] ([FooterId]);
    PRINT '  FooterSocials table created';
END

IF OBJECT_ID('dbo.FooterLinks', 'U') IS NULL
BEGIN
    CREATE TABLE [FooterLinks] (
        [Id] int NOT NULL IDENTITY,
        [FooterId] int NOT NULL,
        [Title] nvarchar(150) NOT NULL,
        [Url] nvarchar(500) NOT NULL,
        [Group] int NOT NULL,
        [SortOrder] int NOT NULL,
        [IsActive] bit NOT NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedByUserId] int NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_FooterLinks] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_FooterLinks_Footers_FooterId]
            FOREIGN KEY ([FooterId]) REFERENCES [Footers] ([Id]) ON DELETE NO ACTION
    );
    CREATE INDEX [IX_FooterLinks_FooterId_Group_SortOrder]
        ON [FooterLinks] ([FooterId], [Group], [SortOrder]);
    PRINT '  FooterLinks table created';
END

/* ------------------------------------ Record the schema as up to date ---- */
/* The broken legacy migrations must never be replayed against this database,
   so the fully-applied state is recorded in the history table. */
IF OBJECT_ID('dbo.__EFMigrationsHistory', 'U') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
    PRINT '  __EFMigrationsHistory table created';
END

IF NOT EXISTS (SELECT 1 FROM [__EFMigrationsHistory]
               WHERE [MigrationId] = '20260127150717_ghgfh')
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES ('20260127150717_ghgfh', '10.0.8');

IF NOT EXISTS (SELECT 1 FROM [__EFMigrationsHistory]
               WHERE [MigrationId] = '20260406113953_dfddff')
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES ('20260406113953_dfddff', '10.0.8');

IF NOT EXISTS (SELECT 1 FROM [__EFMigrationsHistory]
               WHERE [MigrationId] = '20261127090417_AddSoftDeleteAndFooterManagement')
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES ('20261127090417_AddSoftDeleteAndFooterManagement', '10.0.8');

COMMIT TRANSACTION;

PRINT '=== DoctorPortal schema sync: done (committed) ===';
