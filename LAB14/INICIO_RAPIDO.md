# ? Configuración Rápida

## ?? En 3 pasos

### 1?? Crear la Base de Datos
```
Abre: SQL Server Management Studio
Servidor: LAB1502-020\SQLEXPRESS
Autenticación: Windows
Archivo: LAB14/Database/CrearBaseDatos.sql
Ejecuta: F5
```

? Verifica en Object Explorer ? Databases ? LAB14DB

---

### 2?? Restaurar NuGet
```bash
cd LAB14
dotnet restore
```

---

### 3?? Ejecutar Aplicación
```bash
dotnet run
```

? Debería iniciar en `https://localhost:7xxx`

---

## ?? Pruebas Rápidas

### Generar Token
```bash
curl -X POST https://localhost:7xxx/security/createToken \
  -H "Content-Type: application/json" \
  -d '{"userName":"leon","password":"123456"}'
```

### Obtener Personas
```bash
curl -X GET https://localhost:7xxx/api/personas \
  -H "Authorization: Bearer {token_aqui}"
```

---

## ? Checklist

- [ ] SQL Server iniciado
- [ ] Base de datos LAB14DB creada
- [ ] Script SQL ejecutado
- [ ] dotnet restore ejecutado
- [ ] dotnet run sin errores
- [ ] Swagger disponible en /swagger
- [ ] Token generado correctamente
- [ ] Puedo acceder a /api/personas

---

## ?? Troubleshooting

| Problema | Solución |
|----------|----------|
| "Cannot connect to server" | Verifica SQL Server Management Studio pueda conectar |
| "Database already exists" | Ejecuta `DROP DATABASE LAB14DB;` en SSMS |
| "Connection string invalid" | Verifica `appsettings.json` |
| "Migration failed" | Borra carpeta `Migrations` si existe |
| "403 Unauthorized" | El token expiró, genera uno nuevo |
| "401 Unauthorized" | Usuario no existe en BD |

---

## ?? Documentación Completa

- `README.md` - Guía detallada de endpoints
- `CAMBIOS.md` - Resumen de cambios realizados
- `InstruccionesBD.md` - Pasos detallados de BD
- `ARQUITECTURA.md` - Diagrama y flujos
- `EjemplosEndpoints.http` - Ejemplos de prueba

---

## ?? Objetivos Completados

? Base de datos SQL Server con usuarios  
? Validación de credenciales contra BD  
? Generación de JWT con rol  
? Endpoints que devuelven datos de BD  
? Autorización basada en roles  
? Autenticación Windows para SQL Server  
? API REST completo para Personas  
? Documentación completa  

---

**¡Listo para usar!** ??
