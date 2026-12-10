IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
CREATE TABLE [Group] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Group] PRIMARY KEY ([Id])
);

CREATE TABLE [Studenci] (
    [Id] int NOT NULL IDENTITY,
    [FirstName] nvarchar(max) NOT NULL,
    [LastName] nvarchar(max) NOT NULL,
    [Comments] nvarchar(max) NOT NULL,
    [Technology] nvarchar(max) NOT NULL,
    [Physics] nvarchar(max) NOT NULL,
    [PolishLang] nvarchar(max) NOT NULL,
    [ForeignLang] nvarchar(max) NOT NULL,
    [Activities] bit NOT NULL,
    [GroupId] int NOT NULL,
    CONSTRAINT [PK_Studenci] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Studenci_Group_GroupId] FOREIGN KEY ([GroupId]) REFERENCES [Group] ([Id]) ON DELETE CASCADE
);

CREATE INDEX [IX_Studenci_GroupId] ON [Studenci] ([GroupId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261119105514_Init', N'10.0.15');

COMMIT;
GO

BEGIN TRANSACTION;
DROP TABLE [Studenci];

DECLARE @var nvarchar(max);
SELECT @var = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Group]') AND [c].[name] = N'Name');
IF @var IS NOT NULL EXEC(N'ALTER TABLE [Group] DROP CONSTRAINT ' + @var + ';');
ALTER TABLE [Group] ALTER COLUMN [Name] nvarchar(50) NOT NULL;

CREATE TABLE [Student] (
    [Id] int NOT NULL IDENTITY,
    [FirstName] nvarchar(50) NOT NULL,
    [LastName] nvarchar(max) NOT NULL,
    [Comments] nvarchar(max) NOT NULL,
    [Activities] bit NOT NULL,
    [GroupId] int NOT NULL,
    CONSTRAINT [PK_Student] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Student_Group_GroupId] FOREIGN KEY ([GroupId]) REFERENCES [Group] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [Rating] (
    [Id] int NOT NULL IDENTITY,
    [Rate] int NOT NULL,
    [StudentId] int NOT NULL,
    [SubjectId] int NOT NULL,
    CONSTRAINT [PK_Rating] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Rating_Student_StudentId] FOREIGN KEY ([StudentId]) REFERENCES [Student] ([Id]) ON DELETE CASCADE
);

CREATE INDEX [IX_Rating_StudentId] ON [Rating] ([StudentId]);

CREATE INDEX [IX_Student_GroupId] ON [Student] ([GroupId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261120131457_SetFirstNameLengthAndRequired', N'10.0.15');

COMMIT;
GO

BEGIN TRANSACTION;
DECLARE @var1 nvarchar(max);
SELECT @var1 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Student]') AND [c].[name] = N'LastName');
IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [Student] DROP CONSTRAINT ' + @var1 + ';');
ALTER TABLE [Student] ALTER COLUMN [LastName] nvarchar(50) NOT NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261120131759_SetLastNameLengthAndRequired', N'10.0.15');

COMMIT;
GO

