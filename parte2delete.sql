UPDATE Plantas SET Nombre = @nombre,Origen = @origen,Estacion = @estacion,UrlImagen = @urlimagen, ID_Tipo = @ID_Tipo, Cantidad = @cantidad WHERE IdPlanta = @idPlanta;

SELECT P.Nombre,P.idPlanta ,P.Origen, P.Estacion, P.UrlImagen, E.Descripcion, P.ID_Tipo,P.Cantidad FROM Plantas P  inner JOIN Elementos E ON P.ID_Tipo = E.ID
DELETE FROM Plantas WHERE idPlanta =14 ;
delete from Plantas WHERE idPlanta=15;
delete from Plantas WHERE idPlanta =16;
delete from Plantas WHERE idPlanta = 17;
delete from Plantas WHERE idPlanta = 18;
delete from Plantas WHERE idPlanta = 25;
delete from Plantas WHERE idPlanta = 29;
delete from Plantas WHERE idPlanta=8;
delete from Plantas WHERE idPlanta = 4;
delete from Plantas WHERE idPlanta =20;
delete from Plantas WHERE idPlanta = 11;
