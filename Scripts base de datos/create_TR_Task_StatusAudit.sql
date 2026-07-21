/*==============================================================
  Script Name : create_TR_Task_StatusAudit.sql
  Description : Script para crear trigger para que registre en la tabla de Auditoria la actualizacion de la tarea
  Author      : Ernesto Martinez Chavez
  Created On  : 2026-07-20
==============================================================*/
CREATE OR ALTER TRIGGER TR_Task_StatusAudit
ON Tasks
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO TaskAudit
    (
        TaskId,
        OldStatus,
        NewStatus,
        ChangedDate,
        ChangedBy
    )
    SELECT
        D.TaskId,
        D.Status,
        I.Status,
        GETDATE(),
        SYSTEM_USER
    FROM deleted D
    INNER JOIN inserted I
        ON D.TaskId = I.TaskId
    WHERE D.Status <> I.Status;
END;
GO