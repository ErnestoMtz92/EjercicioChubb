
use EjercicioChubb;
/*==============================================================
  Script Name : create_users.sql
  Description : script que crea la tabla de usuarios para el ejercicio de CHUBB
  Author      : Ernesto Martinez Chavez
  Created On  : 2026-07-20
==============================================================*/
CREATE TABLE Users
(
    UserId INT IDENTITY(1,1) PRIMARY KEY,

    Name NVARCHAR(100) NOT NULL,

    Email NVARCHAR(150) NOT NULL UNIQUE,

    CreatedDate DATETIME2 NOT NULL
        CONSTRAINT DF_Users_CreatedDate
        DEFAULT(GETDATE())
);
GO