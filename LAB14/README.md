# LAB14 - Configuración de Base de Datos y Autenticación JWT

## Instrucciones de Configuración

### 1. Crear la Base de Datos

Ejecuta el script SQL en SQL Server Management Studio con autenticación de Windows:

```sql
-- Abre el archivo: LAB14/Database/CrearBaseDatos.sql
-- Ejecuta todo el contenido en SSMS
```

**Conexión a usar:**
- Server: `LAB1502-020\SQLEXPRESS`
- Autenticación: Windows
- Base de datos: `LAB14DB` (se creará automáticamente)

### 2. Restaurar paquetes NuGet

```bash
dotnet restore
```

### 3. Ejecutar la aplicación

```bash
dotnet run
```

La aplicación estará disponible en: `https://localhost:7xxx`

---

## Endpoints Disponibles

### 1. Crear Token (POST)
**URL:** `/security/createToken`
**Auth:** No requiere
**Body:**
```json
{
  "userName": "leon",
  "password": "123456"
}
```
**Respuesta:**
```json
{
  "token": "eyJhbGciOiJIUzUxMiIsInR5cCI6IkpXVCJ9..."
}
```

**Usuarios disponibles:**
- `leon` / `123456` (Rol: Administrador)
- `personas3` / `123456` (Rol: Vendedor)
- `usuario1` / `pass123` (Rol: Vendedor)

---

### 2. Obtener todas las Personas (GET)
**URL:** `/api/personas`
**Auth:** Requiere JWT
**Roles:** Todos los autenticados

---

### 3. Obtener una Persona por ID (GET)
**URL:** `/api/personas/{id}`
**Auth:** Requiere JWT
**Roles:** Todos los autenticados

---

### 4. Crear Persona (POST)
**URL:** `/api/personas`
**Auth:** Requiere JWT
**Roles:** Solo Administrador
**Body:**
```json
{
  "nombre": "Pedro",
  "apellido": "García",
  "email": "pedro@example.com",
  "edad": 32
}
```

---

### 5. Actualizar Persona (PUT)
**URL:** `/api/personas/{id}`
**Auth:** Requiere JWT
**Roles:** Solo Administrador

---

### 6. Eliminar Persona (DELETE)
**URL:** `/api/personas/{id}`
**Auth:** Requiere JWT
**Roles:** Solo Administrador

---

### 7. Obtener todos los Usuarios (GET)
**URL:** `/api/usuarios`
**Auth:** Requiere JWT
**Roles:** Solo Administrador
**Respuesta:** Lista de usuarios (sin contraseñas)

---

## Estructura de la Base de Datos

### Tabla: Usuarios
```sql
- UserId (INT, PK, Identity)
- UserName (NVARCHAR(100), Unique)
- Password (NVARCHAR(100))
- Email (NVARCHAR(100))
- Rol (NVARCHAR(50))
- FechaCreacion (DATETIME)
```

### Tabla: Personas
```sql
- PersonaId (INT, PK, Identity)
- Nombre (NVARCHAR(100))
- Apellido (NVARCHAR(100))
- Email (NVARCHAR(100))
- Edad (INT)
- FechaCreacion (DATETIME)
```

---

## Datos de Prueba

### Usuarios
| UserName | Password | Email | Rol |
|----------|----------|-------|-----|
| leon | 123456 | leon@example.com | Administrador |
| personas3 | 123456 | personas3@example.com | Vendedor |
| usuario1 | pass123 | usuario1@example.com | Vendedor |

### Personas
| Nombre | Apellido | Email | Edad |
|--------|----------|-------|------|
| Juan | García | juan@example.com | 30 |
| María | López | maria@example.com | 28 |
| Carlos | Rodríguez | carlos@example.com | 35 |
| Ana | Martínez | ana@example.com | 26 |

---

## Flujo de Autenticación

1. **Enviar credenciales** a `/security/createToken`
2. **Validar contra BD** (buscar usuario y contraseña)
3. **Generar JWT** con rol y datos del usuario
4. **Usar token** en header: `Authorization: Bearer {token}`
5. **Acceder a endpoints protegidos**

---

## Consideraciones Importantes

- **Las contraseñas no están hasheadas** (para propósitos educativos)
- El token expira en **5 minutos**
- La base de datos debe existir antes de ejecutar la aplicación
- Se usa autenticación de Windows para SQL Server
