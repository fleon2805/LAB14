# Resumen de Cambios - LAB14

## ?? Cambios Realizados

### 1. **Modelos Creados**
   - `LAB14/Models/Usuario.cs` - Clase para mapear tabla Usuarios
   - `LAB14/Models/Persona.cs` - Clase para mapear tabla Personas

### 2. **Data Context**
   - `LAB14/Data/ApplicationDbContext.cs` - DbContext de Entity Framework Core para SQL Server

### 3. **Configuración**
   - ? `LAB14/appsettings.json` - Actualizado con conexión a SQL Server
   - ? `LAB14/LAB14.csproj` - Agregados paquetes:
     - `Microsoft.EntityFrameworkCore` v8.0.0
     - `Microsoft.EntityFrameworkCore.SqlServer` v8.0.0

### 4. **Program.cs - Principales Cambios**
   - ? Agregado DbContext registrado con SQL Server
   - ? Endpoint `/security/createToken` ahora valida contra BD
   - ? Nuevo endpoint `GET /api/personas` - Devuelve todas las personas (requiere auth)
   - ? Nuevo endpoint `GET /api/personas/{id}` - Devuelve una persona (requiere auth)
   - ? Nuevo endpoint `POST /api/personas` - Crea persona (solo Administrador)
   - ? Nuevo endpoint `GET /api/usuarios` - Devuelve usuarios (solo Administrador)

### 5. **Controladores**
   - ? `LAB14/Controllers/PersonasController.cs` - REST API completo para Personas
     - GET /api/personas
     - GET /api/personas/{id}
     - POST /api/personas
     - PUT /api/personas/{id}
     - DELETE /api/personas/{id}

### 6. **Base de Datos**
   - ? `LAB14/Database/CrearBaseDatos.sql` - Script para crear BD con:
     - Tabla Usuarios (3 registros de prueba)
     - Tabla Personas (4 registros de prueba)

### 7. **Documentación**
   - ? `LAB14/README.md` - Guía completa de uso
   - ? `LAB14/InstruccionesBD.md` - Pasos para crear BD
   - ? `LAB14/EjemplosEndpoints.http` - Ejemplos de pruebas

---

## ?? Flujo de Autenticación

```
1. POST /security/createToken
   ? Valida credenciales contra tabla Usuarios
   ? Si existe, genera JWT con rol del usuario
   ? Devuelve token
   
2. GET /api/personas
   ? Envía token en header Authorization: Bearer {token}
   ? Valida token y rol
   ? Devuelve datos de BD si autorizado
```

---

## ?? Usuarios de Prueba

| Usuario | Contraseña | Rol | Acceso |
|---------|-----------|-----|--------|
| leon | 123456 | Administrador | Todo |
| personas3 | 123456 | Vendedor | Lectura personas |
| usuario1 | pass123 | Vendedor | Lectura personas |

---

## ?? Tecnologías Utilizadas

- **.NET 8**
- **ASP.NET Core**
- **Entity Framework Core 8.0**
- **SQL Server (LocalDB/SQLEXPRESS)**
- **JWT (System.IdentityModel.Tokens.Jwt)**
- **Authentication & Authorization (AspNetCore)**

---

## ? Requisitos Completados

? Base de datos SQL Server con tabla Usuarios  
? Inserción de datos de prueba  
? Endpoint `/security/createToken` valida contra BD  
? Endpoints retornan datos de BD  
? Token generado con rol del usuario  
? Autorización basada en roles  
? Autenticación Windows con SQL Server  

---

## ?? Próximos Pasos

1. Ejecutar script SQL para crear BD
2. Ejecutar `dotnet run`
3. Probar endpoints en Swagger o Postman
4. Usar credenciales de prueba para generar tokens
