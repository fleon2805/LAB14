# Instrucciones para Crear la Base de Datos

## Paso 1: Abrír SQL Server Management Studio
1. Abre **SQL Server Management Studio**
2. Ingresa al servidor: `LAB1502-020\SQLEXPRESS`
3. Autenticación: **Windows Authentication**
4. Haz clic en **Connect**

## Paso 2: Abrir el Script SQL
1. En SSMS, ve a **File** ? **Open** ? **File**
2. Navega a: `LAB14/Database/CrearBaseDatos.sql`
3. Selecciona y abre el archivo

## Paso 3: Ejecutar el Script
1. El script se abrirá en el editor de SSMS
2. Verifica que la conexión sea a `LAB1502-020\SQLEXPRESS`
3. Selecciona todo el contenido (Ctrl+A)
4. Ejecuta con **F5** o **Execute**

## Paso 4: Verificar que se creó la BD
En el **Object Explorer** (lado izquierdo):
1. Expande **Databases**
2. Deberías ver **LAB14DB** en la lista
3. Expande **LAB14DB**
4. Verifica que existan las tablas:
   - `dbo.Usuarios` (4 registros de prueba)
   - `dbo.Personas` (4 registros de prueba)

## Si hay errores:

### Error: "Cannot connect to server"
- Verifica que SQL Server está ejecutándose
- Usa el nombre correcto: `LAB1502-020\SQLEXPRESS`

### Error: "Database already exists"
- Ejecuta primero: `DROP DATABASE LAB14DB;`
- Luego ejecuta todo el script nuevamente

### Error: "Trusted_Connection failed"
- Verifica que uses **Windows Authentication** en la conexión
- No uses SQL Authentication

## Paso 5: Confirmar Datos de Prueba
Para verificar que los datos fueron insertados correctamente:

```sql
USE LAB14DB;
SELECT * FROM Usuarios;
SELECT * FROM Personas;
```

Deberías ver:
- **Usuarios:** 3 registros (leon, personas3, usuario1)
- **Personas:** 4 registros (Juan, María, Carlos, Ana)

## Listo!
La base de datos está configurada. Ahora puedes ejecutar la aplicación ASP.NET Core.
