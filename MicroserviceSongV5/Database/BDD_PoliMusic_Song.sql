/* ============================================================
   BDD_PoliMusic_Song - script corregido e idempotente
   ------------------------------------------------------------
   IMPORTANTE: ejecutar conectado como "sa" o como un login con
   rol sysadmin. "usr_polimusic" es el login de la aplicacion:
   NO tiene permiso para crear bases de datos.
   ============================================================ */

USE [master];
GO

-- Si el login actual no es administrador, detener el script de inmediato
-- (evita que se ejecuten los PRINT y aparezcan mensajes de exito falsos).
IF IS_SRVROLEMEMBER(N'sysadmin') = 0
BEGIN
    ;THROW 50000, N'Permiso denegado: conectate como sa o como un administrador (sysadmin) y vuelve a ejecutar el script.', 1;
END;
GO

-- 1) Login de la aplicacion (se conserva si ya existe).
IF NOT EXISTS (SELECT 1 FROM sys.server_principals WHERE name = N'usr_polimusic' AND type = 'S')
BEGIN
    CREATE LOGIN [usr_polimusic]
        WITH PASSWORD = N'Politecnica1',
             DEFAULT_DATABASE = [master],
             CHECK_EXPIRATION = OFF,
             CHECK_POLICY = OFF;
    PRINT 'Login usr_polimusic created.';
END
ELSE
BEGIN
    PRINT 'Login usr_polimusic already exists.';
END;
GO

-- 2) Base de datos.
IF DB_ID(N'BDD_PoliMusic_Song') IS NULL
BEGIN
    BEGIN TRY
        CREATE DATABASE [BDD_PoliMusic_Song];
        PRINT 'Database BDD_PoliMusic_Song created.';
    END TRY
    BEGIN CATCH
        PRINT 'ERROR creating database: ' + ERROR_MESSAGE();
        THROW;
    END CATCH;
END
ELSE
BEGIN
    PRINT 'Database BDD_PoliMusic_Song already exists.';
END;
GO

-- Si la base no llego a crearse, no seguir ejecutando en master.
IF DB_ID(N'BDD_PoliMusic_Song') IS NULL
BEGIN
    ;THROW 50000, N'La base BDD_PoliMusic_Song no existe. Revisa el error anterior.', 1;
END;
GO

USE [BDD_PoliMusic_Song];
GO

-- 3) Usuario de base de datos para el login de la aplicacion.
IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = N'usr_polimusic')
BEGIN
    CREATE USER [usr_polimusic] FOR LOGIN [usr_polimusic] WITH DEFAULT_SCHEMA = [dbo];
    PRINT 'Database user usr_polimusic created.';
END
ELSE
BEGIN
    PRINT 'Database user usr_polimusic already exists.';
END;
GO

-- 4) Permisos: db_owner sobre BDD_PoliMusic_Song.
IF NOT EXISTS (
    SELECT 1
    FROM sys.database_role_members rm
    JOIN sys.database_principals r ON r.principal_id = rm.role_principal_id
    JOIN sys.database_principals m ON m.principal_id = rm.member_principal_id
    WHERE r.name = N'db_owner' AND m.name = N'usr_polimusic'
)
BEGIN
    ALTER ROLE [db_owner] ADD MEMBER [usr_polimusic];
    PRINT 'User usr_polimusic added to db_owner role.';
END
ELSE
BEGIN
    PRINT 'User usr_polimusic is already a member of db_owner role.';
END;
GO

-- 5) Tabla TBL_SONG.
IF OBJECT_ID(N'dbo.TBL_SONG', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TBL_SONG](
        [ID_SONG] [int] IDENTITY(1,1) NOT NULL,
        [SONG_NAME] [varchar](50) NOT NULL,
        [SONG_PATH] [varchar](255) NOT NULL,
        [PLAYS] [int] NULL,
        CONSTRAINT [PK_TBL_SONG] PRIMARY KEY CLUSTERED ([ID_SONG] ASC)
    ) ON [PRIMARY];
    PRINT 'Table TBL_SONG created.';
END
ELSE
BEGIN
    PRINT 'Table TBL_SONG already exists.';
END;
GO

-- 6) Datos de ejemplo (solo si la tabla esta vacia).
IF NOT EXISTS (SELECT 1 FROM dbo.TBL_SONG)
BEGIN
    INSERT INTO dbo.TBL_SONG (SONG_NAME, SONG_PATH) VALUES ('Adventure', '../songFiles/bensound-adventure.mp3');
    INSERT INTO dbo.TBL_SONG (SONG_NAME, SONG_PATH) VALUES ('Buddy', '../songFiles/bensound-buddy.mp3');
    INSERT INTO dbo.TBL_SONG (SONG_NAME, SONG_PATH) VALUES ('Dance', '../songFiles/bensound-dance.mp3');
    INSERT INTO dbo.TBL_SONG (SONG_NAME, SONG_PATH) VALUES ('Dreams', '../songFiles/bensound-dreams.mp3');
    INSERT INTO dbo.TBL_SONG (SONG_NAME, SONG_PATH) VALUES ('Energy', '../songFiles/bensound-energy.mp3');
    INSERT INTO dbo.TBL_SONG (SONG_NAME, SONG_PATH) VALUES ('Nombre.ApellidoEstudiante', '../songFiles/fake-music.mp3');
    PRINT 'Sample songs inserted.';
END;
GO

SELECT COUNT(*) AS SongCount FROM dbo.TBL_SONG;
GO
