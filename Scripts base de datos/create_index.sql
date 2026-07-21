use EjercicioChubb;
/*==============================================================
  Script Name : create_index.sql
  Description : Indices
  Author      : Ernesto Martinez Chavez
  Created On  : 2026-07-20
==============================================================*/
CREATE INDEX IX_Tasks_User
ON Tasks(UserId);
GO

CREATE INDEX IX_Tasks_Status
ON Tasks(Status);
GO

CREATE INDEX IX_Tasks_Priority
ON Tasks(Priority);
GO

CREATE INDEX IX_Tasks_DueDate
ON Tasks(DueDate);
GO

CREATE INDEX IX_Tasks_Filter
ON Tasks(UserId, Status, Priority, DueDate);
GO