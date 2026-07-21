use EjercicioChubb;
/*==============================================================
  Script Name : create_TaskAudit.sql
  Description : Script para crear la tabla de auditoria
  Author      : Ernesto Martinez Chavez
  Created On  : 2026-07-20
==============================================================*/
CREATE TABLE TaskAudit
(
    AuditId INT IDENTITY(1,1) PRIMARY KEY,

    TaskId INT NOT NULL,

    OldStatus TINYINT NOT NULL,

    NewStatus TINYINT NOT NULL,

    ChangedDate DATETIME2 NOT NULL
        CONSTRAINT DF_TaskAudit_ChangedDate
        DEFAULT(GETDATE()),

    ChangedBy NVARCHAR(100) NULL,

    CONSTRAINT FK_TaskAudit_Task
        FOREIGN KEY(TaskId)
        REFERENCES Tasks(TaskId)
);
GO