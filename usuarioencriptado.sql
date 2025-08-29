 CREATE DATABASE usuariosencryptt;
 GO
 
-- Usar la base de datos
 USE usuariosencrypt;
 GO
 
-- Tabla de Roles
 CREATE TABLE Roles (
 	Id_rol INT PRIMARY KEY IDENTITY,
 	Nombre NVARCHAR(50) UNIQUE NOT NULL
 );
 GO

 
 
 
-- Tabla de Usuarios con relación a Roles
 CREATE TABLE Usuarios (
 	Id_usuario INT PRIMARY KEY IDENTITY,
 	Nombre NVARCHAR(100),
 	Email NVARCHAR(100) UNIQUE,
 	clave NVARCHAR(255),
 	RolId INT,
 	FOREIGN KEY (RolId) REFERENCES Roles(Id_rol)
 );
 GO
 
 
-- Insertar roles en la tabla Roles
 INSERT INTO Roles (Nombre)
 VALUES ('Administrador'), ('Empleado');
 
select Id_rol,Nombre from Roles;
 select * from Usuarios;
