
use EjercicioChubb;
/*==============================================================
  Script Name : create_tasks.sql
  Description : script que crea la tabla de tareas para el ejercicio de CHUBB
  Author      : Ernesto Martinez Chavez
  Created On  : 2026-07-20
==============================================================*/
CREATE TABLE Tasks
(
    TaskId INT IDENTITY(1,1) PRIMARY KEY,

    Title NVARCHAR(200) NOT NULL,

    Description NVARCHAR(500) NULL,

    Priority TINYINT NOT NULL,

    CreatedDate DATETIME2 NOT NULL
        CONSTRAINT DF_Tasks_CreatedDate
        DEFAULT(GETDATE()),

    StartDate DATETIME2 NULL,

    EndDate DATETIME2 NULL,

    DueDate DATETIME2 NOT NULL,

    Status TINYINT NOT NULL,

    UserId INT NOT NULL,

    CONSTRAINT FK_Tasks_Users
        FOREIGN KEY(UserId)
        REFERENCES Users(UserId)
);
GO