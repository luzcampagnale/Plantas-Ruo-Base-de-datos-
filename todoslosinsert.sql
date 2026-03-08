---FORMULARIO INSERT
Insert into Elementos (Descripcion) values ('Arbusto');
Insert into Elementos (Descripcion) values ('Cactus');
Insert into Elementos (Descripcion) values ('Arbol');
Insert into Elementos (Descripcion) values ('Hierbas');
Insert into Elementos (Descripcion) values ('Matas');
Insert into Elementos (Descripcion) values ('Suculentas');
Insert into Elementos (Descripcion) values ('Aromatico');
Insert into Elementos (Descripcion) values ('Arboreo');
Insert into Elementos (Descripcion) values ('Subarbustivo');
Insert into Elementos (Descripcion) values ('Herbaceo');
Insert into Elementos (Descripcion) values ('Herbaceo trepador');
Insert into Elementos (Descripcion) values ('Palustre');
Insert into Elementos (Descripcion) values ('Acuatica');
Insert into Elementos (Descripcion) values ('Perenne');


select * from Plantas;
select * from Elementos;
delete from Elementos;

---------BORRAR PLANTAS-----
Delete  FROM Plantas Where  Nombre ='Molle rastrero' ;
delete from Plantas where Nombre ='Peludilla';
delete from Plantas where Nombre ='Jazmin';
delete from Plantas where Nombre ='Cedron';
delete from Plantas where Nombre ='flor de loto';
delete from Plantas where Nombre='orquidea';
------------
SELECT P.Nombre, P.Origen, P.Estacion, P.UrlImagen, E.Descripcion, P.ID_Tipo,P.Cantidad FROM Plantas P  INNER JOIN Elementos E ON P.ID_Tipo = E.ID;