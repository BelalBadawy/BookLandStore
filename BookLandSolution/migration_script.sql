BEGIN TRANSACTION;
CREATE TABLE [Banners] (
    [Id] int NOT NULL IDENTITY,
    [Title] nvarchar(200) NULL,
    [SubTitle] nvarchar(1000) NULL,
    [ImageName] nvarchar(50) NULL,
    [Priority] smallint NULL,
    [Link] nvarchar(100) NULL,
    [Position] nvarchar(50) NULL,
    [IsActive] bit NOT NULL DEFAULT CAST(1 AS bit),
    [SoftDeleted] bit NOT NULL,
    [DeletedBy] int NULL,
    [DeletedAt] datetime2 NULL,
    [CreatedBy] int NULL,
    [CreatedAt] datetime2 NOT NULL,
    [LastModifiedBy] int NULL,
    [LastModifiedAt] datetime2 NULL,
    [RowVersion] rowversion NOT NULL,
    CONSTRAINT [PK_Banners] PRIMARY KEY ([Id])
);

CREATE TABLE [LogUserActivities] (
    [Id] int NOT NULL IDENTITY,
    [UserId] int NOT NULL,
    [CreatedDate] datetime2 NOT NULL DEFAULT (GETDATE()),
    [UrlData] nvarchar(500) NOT NULL,
    [UserData] nvarchar(4000) NULL,
    [IPAddress] nvarchar(50) NOT NULL,
    [Browser] nvarchar(500) NOT NULL,
    [HttpMethod] nvarchar(10) NOT NULL,
    [ImpersonatedBy] int NULL,
    CONSTRAINT [PK_LogUserActivities] PRIMARY KEY ([Id])
);

CREATE INDEX [IX_Banners_SoftDeleted] ON [Banners] ([SoftDeleted]);

CREATE INDEX [IX_LogUserActivities_CreatedDate] ON [LogUserActivities] ([CreatedDate]);

CREATE INDEX [IX_LogUserActivities_UserId] ON [LogUserActivities] ([UserId]);

INSERT INTO [EFCore].[Migrations] ([MigrationId], [ProductVersion])
VALUES (N'20260213165234_AddLogUserActivity', N'10.0.2');

COMMIT;
GO

