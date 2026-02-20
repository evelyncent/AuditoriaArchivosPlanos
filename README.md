============================================================
       SISTEMA DE AUDITORÍA DE ARCHIVOS PLANOS VS SQL
============================================================

Este sistema  compara montos  entre 
archivos planos (.txt, etc ) y los registros oficiales en la base 
de datos SQL Server.

------------------------------------------------------------
1. SCRIPTS DE CONFIGURACIÓN (SQL SERVER)
------------------------------------------------------------
Antes de ejecutar el programa, se deben crear los siguientes 
objetos en la base de datos:

A. Tabla de Resultados:

CREATE TABLE Auditoria_Resultados (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    FechaAuditoria DATETIME DEFAULT GETDATE(),
    Laboratorio VARCHAR(20) NOT NULL,
    ValorProcesado INT,
    Estado VARCHAR(10), 
    Detalle VARCHAR(MAX)
);

B. SP de Inicio (Fijo en el código):

CREATE PROCEDURE SP_ObtenerLaboratoriosActivos
AS
BEGIN
    SELECT CodLab FROM Laboratorios_Config WHERE Activo = 1;
END;


C. SP de Validación (Atributo de ejecución):

CREATE PROCEDURE SP_ValidarCierreHoy
    @codlab INT -- Parámetro enviado automáticamente por el programa C#
AS
BEGIN
    SET NOCOUNT ON;

    SELECT COUNT(*) 
    FROM Cierre_Item 
    WHERE cod_laboratorio = @codlab  
      AND ID_Cierre = (
          SELECT id_cierre 
          FROM cierre 
          WHERE cod_laboratorio = @codlab
            AND CONVERT(date, fecha) = CONVERT(date, GETDATE())
      );
END;
GO

------------------------------------------------------------
2. PARÁMETROS DE EJECUCIÓN (ORDEN OBLIGATORIO)
------------------------------------------------------------
El programa se ejecuta mediante terminal pasando 6 argumentos en orden:

[1] RUTA ARCHIVOS: Carpeta donde están los .txt a auditar.
[2] CONN STRING: Cadena de conexión (Server, Database, Auth).
[3] RUTA LOGS: Carpeta para el registro de errores técnicos.
[4] NOMBRE SP: El nombre del SP de validación (ej: "SP_ValidarCierreHoy").
[5] SEPARADOR: Carácter divisor en el archivo (ej: ";").
[6] COLUMNA: Índice de columna del valor a comparar (inicia en 0).

------------------------------------------------------------
3. EJEMPLO DE COMANDO (UNA SOLA LÍNEA)
------------------------------------------------------------
dotnet run "C:\MisArchivos" "Server=(localdb)\MSSQLLocalDB;Database=PruebaLocalAuditoria;Trusted_Connection=True" "C:\Logs" "SP_ValidarCierreHoy" ";" "4"

* Explicación:
  - Lee archivos en "C:\MisArchivos".
  - Se conecta a la DB local "PruebaLocalAuditoria".
  - Ejecuta el SP "SP_ValidarCierreHoy" para obtener el conteo oficial.
  - El valor a comparar está en la columna 5 (índice 4) del .txt.

------------------------------------------------------------
4. INTERPRETACIÓN DE RESULTADOS
------------------------------------------------------------
- [OK]: El valor coincide. Se registra en Auditoria_Resultados.
- [FALLO]: Los valores son distintos. Ver detalle en la DB.
- [ERROR]: Fallas de formato, red o SP inexistente. Ver Log.

------------------------------------------------------------

============================================================
