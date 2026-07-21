use EjercicioChubb;
/*==============================================================
  Script Name : alter_tasks.sql
  Description : Restriccion para no duplicar
  Author      : Ernesto Martinez Chavez
  Created On  : 2026-07-20
==============================================================*/
ALTER TABLE Tasks
ADD CONSTRAINT UQ_Task_User_Title
UNIQUE(UserId, Title);
GO