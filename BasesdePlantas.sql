Create Database BaseRuoPlantas
GO
USE BaseRuoPlantas
GO
Create Table Elementos(
ID  int identity (1,1) primary key,
Descripcion varchar (500) not null
)

create table Plantas(
Nombre varchar (50),
Estacion varchar (70),
Origen varchar  (50),
UrlImagen varchar (500),
ID_uso int null,
ID_Tipo int null
)
ALTER TABLE PLANTAS
ADD CONSTRAINT FK_PLANTAS_TIPO
FOREIGN KEY (ID_Uso) REFERENCES ELEMENTOS(Id);

ALTER TABLE PLANTAS
ADD CONSTRAINT FK_PLANTAS_USO
FOREIGN KEY (ID_Tipo) REFERENCES ELEMENTOS(Id);

ALTER TABLE PLANTAS
add idPlanta int identity(1,1) primary key;

Select  Nombre, Origen ,UrlImagen, Estacion from Plantas;
SELECT name FROM sys.databases;

SELECT 
    name AS NombreConstraint,
    type_desc
FROM sys.objects
WHERE parent_object_id = OBJECT_ID('Plantas');

SELECT 
    name
FROM sys.foreign_keys
WHERE parent_object_id = OBJECT_ID('Plantas');

ALTER TABLE Plantas
DROP CONSTRAINT FK_PLANTAS_USO;

ALTER TABLE Plantas
DROP COLUMN Id_Elementos;
select * from Plantas;
delete  FROM Elementos;
DELETE FROM Plantas;
Delete  FROM Plantas Where  Nombre ='rosa'; 



SELECT P.Nombre, P.Origen, P.Estacion, P.UrlImagen, E.Descripcion, P.ID_Tipo,P.Cantidad FROM Plantas P  inner JOIN Elementos E ON P.ID_Tipo = E.ID;
SELECT * FROM Plantas;
Select * from Elementos;
Select   Descripcion, ID from Elementos;

UPDATE Plantas
Set ID_Tipo=1
WHERE Nombre = 'Tabaco del monte'
Select * from Plantas;
UPDATE Plantas
Set ID_Tipo=2
WHERE Nombre='Lavanda';

DELETE  FROM Elementos;

SELECT  Id_Elementos from Plantas;

Alter table Plantas 
add Cantidad int null;
--- 

select *FROM Plantas; 
select *  FROM Elementos;

  
  
  Alter table Plantas
  add Cantidad int ;
  

  ---- Importante en actualizacion de la App---
  Alter table Plantas
  add Activo bit  not null default 1;


Alter table Plantas
Add Id_Elementos int;

ALTER TABLE Plantas
ADD CONSTRAINT FK_Plantas_Elementos
FOREIGN KEY (Id_Elementos)
REFERENCES Elementos (Id)

SELECT * FROM Plantas 
Select * from Elementos

SELECT P.Nombre, P.Origen, P.Estacion, P.UrlImagen,
       E.Descripcion, P.Id_Elementos, P.Cantidad
FROM Plantas P
INNER JOIN Elementos E ON P.Id_Elementos = E.ID;