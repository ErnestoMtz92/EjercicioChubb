/*==============================================================
  Script Name : create_sp_GetPendingTasks.sql
  Description : Script para crear el procedimiento almacenado para obtener informacion (Usuario, total pendientes, total vencidas
  Author      : Ernesto Martinez Chavez
  Created On  : 2026-07-20
==============================================================*/
CREATE OR ALTER PROCEDURE sp_GetPendingTasks
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        U.UserId,
        U.Name AS [User],

        COUNT(CASE
                WHEN T.Status = 1 THEN 1
              END) AS TotalPending,

        COUNT(CASE
                WHEN T.Status = 1
                 AND T.DueDate < CAST(GETDATE() AS DATE)
                THEN 1
              END) AS TotalOverdue

    FROM Users U
    LEFT JOIN Tasks T
        ON U.UserId = T.UserId

    GROUP BY
        U.UserId,
        U.Name

    ORDER BY
        U.Name;
END;
GO