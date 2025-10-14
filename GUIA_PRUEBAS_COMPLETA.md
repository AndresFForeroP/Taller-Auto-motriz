# 🧪 GUÍA COMPLETA DE PRUEBAS - SISTEMA TALLER AUTOMOTRIZ

## 🚀 Configuración Inicial

**Base URL:** `http://localhost:5001`

## 📚 VALORES DE ENUMERACIONES

### 🔧 Tipos de Orden de Servicio (TipoOrdenServicio)
- `0` = MantenimientoPreventivo
- `1` = Reparacion  
- `2` = Diagnostico

### 📊 Estados de Orden de Servicio (EstadoOrdenServicio)
- `0` = Recibida
- `1` = EnProceso
- `2` = Pausada
- `3` = Completada
- `4` = Entregada
- `5` = Cancelada

### 🚗 Tipos de Vehículo (TipoVehiculo)
- `0` = AUTO
- `1` = MOTO
- `2` = OTRO

### 👥 Roles de Usuario
- `1` = Admin
- `2` = Mecanico
- `3` = Recepcionista

### 📄 Tipos de Documento (TipoDocumento)
- `0` = CC (Cédula de Ciudadanía)
- `1` = TI (Tarjeta de Identidad)
- `2` = CE (Cédula de Extranjería)
- `3` = NIT (Número de Identificación Tributaria)
- `4` = PASAPORTE
- `5` = PEP (Permiso Especial de Permanencia)
- `6` = OTRO

### 🔐 MATRIZ DE PERMISOS POR ROL

| **Operación** | **Admin** | **Mecánico** | **Recepcionista** |
|---------------|-----------|--------------|-------------------|
| **👥 CLIENTES** |
| GET (Consultar) | ✅ | ✅ | ✅ |
| POST (Crear) | ✅ | ❌ | ✅ |
| PUT (Actualizar) | ✅ | ❌ | ❌ |
| DELETE (Eliminar) | ✅ | ❌ | ❌ |
| **🚗 VEHÍCULOS** |
| GET (Consultar) | ✅ | ✅ | ✅ |
| POST (Crear) | ✅ | ❌ | ✅ |
| PUT (Actualizar) | ✅ | ❌ | ❌ |
| DELETE (Eliminar) | ✅ | ❌ | ❌ |
| **📋 ÓRDENES DE SERVICIO** |
| GET (Consultar) | ✅ | ✅ | ✅ |
| POST (Crear) | ✅ | ❌ | ✅ |
| PUT (Actualizar) | ✅ | ✅ | ❌ |
| PATCH (Cambiar Estado) | ✅ | ✅ | ❌ |
| DELETE (Eliminar) | ✅ | ❌ | ❌ |
| **🔧 REPUESTOS** |
| GET (Consultar) | ✅ | ✅ | ✅ |
| POST (Crear) | ✅ | ✅ | ✅ |
| PUT (Actualizar) | ✅ | ❌ | ✅ |
| PATCH (Stock/Ventas) | ✅ | ❌ | ✅ |
| DELETE (Eliminar) | ✅ | ❌ | ❌ |
| **🧾 FACTURAS** |
| GET (Consultar) | ✅ | ✅ | ✅ |
| POST (Crear) | ✅ | ✅ | ❌ |
| PUT (Actualizar) | ✅ | ❌ | ❌ |
| DELETE (Eliminar) | ✅ | ❌ | ❌ |
| **👤 USUARIOS/CLIENTES** |
| GET (Consultar) | ✅ | ✅ | ✅ |
| POST (Crear) | ✅ | ❌ | ✅ |
| PUT (Actualizar) | ✅ | ❌ | ✅ |
| DELETE (Eliminar) | ✅ | ❌ | ❌ |

## 📋 SECUENCIA DE PRUEBAS RECOMENDADA

### 1. 🔍 VERIFICACIÓN INICIAL DEL SISTEMA

#### 1.1 Health Check
```http
GET http://localhost:5001/health
```
**Resultado esperado:** Status 200, response con estado "healthy"

#### 1.2 Documentación OpenAPI
```http
GET http://localhost:5001/openapi/v1.json
```
**Resultado esperado:** Especificación completa de la API

---

### 2. 🔐 AUTENTICACIÓN Y AUTORIZACIÓN

#### 2.1 Registro de Usuario Administrador
```http
POST http://localhost:5001/api/auth/register
Content-Type: application/json

{
  "nombre": "Juan",
  "apellido": "Pérez",
  "email": "admin@taller.com",
  "password": "Admin123!",
  "telefono": "+573001234567",
  "rolId": 1
}
```
**Resultado esperado:** Status 200, usuario creado con rol Admin

#### 2.2 Login Administrador
```http
POST http://localhost:5001/api/auth/login
Content-Type: application/json

{
  "email": "admin@taller.com",
  "password": "Admin123!"
}
```
**Resultado esperado:** Status 200, token JWT válido
**📝 IMPORTANTE:** Guardar el token para usar en siguientes requests

#### 2.3 Registro de Mecánico (con token Admin)
```http
POST http://localhost:5001/api/auth/register
Authorization: Bearer {ADMIN_TOKEN}
Content-Type: application/json

{
  "nombre": "Carlos",
  "apellido": "García",
  "email": "mecanico@taller.com",
  "password": "Mecanico123!",
  "telefono": "+573001234568",
  "rolId": 2
}
```

#### 2.4 Registro de Recepcionista (con token Admin)
```http
POST http://localhost:5001/api/auth/register
Authorization: Bearer {ADMIN_TOKEN}
Content-Type: application/json

{
  "nombre": "María",
  "apellido": "López",
  "email": "recepcionista@taller.com",
  "password": "Recepcionista123!",
  "telefono": "+573001234569",
  "rolId": 3
}
```

---

### 3. 👥 GESTIÓN DE CLIENTES

#### 3.1 Crear Cliente CON Documento (Admin o Recepcionista)
```http
POST http://localhost:5001/api/clientes
Authorization: Bearer {ADMIN_TOKEN}
Content-Type: application/json

{
  "nombre": "Pedro",
  "apellido": "Martínez",
  "email": "pedro.martinez@email.com",
  "telefono": "573001234567",
  "idDireccion": null,
  "idDocumento": null,
  "numeroDocumento": "12345678",
  "tipoDocumento": 0
}
```
**⚠️ PERMISOS:** Solo Admin y Recepcionista pueden crear clientes
**📝 NOTA:** Los campos `numeroDocumento` y `tipoDocumento` son opcionales pero recomendados

#### 3.1.1 Crear Cliente SIN Documento (Opcional)
```http
POST http://localhost:5001/api/clientes
Authorization: Bearer {ADMIN_TOKEN}
Content-Type: application/json

{
  "nombre": "Ana",
  "apellido": "García",
  "email": "ana.garcia@email.com",
  "telefono": "573001234568",
  "idDireccion": null,
  "idDocumento": null,
  "numeroDocumento": null,
  "tipoDocumento": null
}
```

#### 3.2 Obtener Lista de Clientes (Todos los roles)
```http
GET http://localhost:5001/api/clientes
Authorization: Bearer {ANY_TOKEN}
```
**✅ PERMISOS:** Todos los roles autenticados pueden consultar

#### 3.3 Obtener Cliente por ID (Todos los roles)
```http
GET http://localhost:5001/api/clientes/1
Authorization: Bearer {ANY_TOKEN}
```

#### 3.4 Buscar Cliente por Documento (Todos los roles)
```http
GET http://localhost:5001/api/clientes/buscar?documento=12345678
Authorization: Bearer {ANY_TOKEN}
```

#### 3.5 Actualizar Cliente/Usuario (Admin y Recepcionista)
```http
PUT http://localhost:5001/api/clientes/1
Authorization: Bearer {ADMIN_TOKEN}
Content-Type: application/json

{
  "nombre": "Pedro Actualizado",
  "apellido": "Martínez",
  "emailValue": "pedro.updated@email.com",
  "telefono": "573001234568"
}
```
**✅ PERMISOS:** Admin y Recepcionista pueden actualizar clientes/usuarios

#### 3.6 Eliminar Cliente (Solo Admin)
```http
DELETE http://localhost:5001/api/clientes/1
Authorization: Bearer {ADMIN_TOKEN}
```
**⚠️ PERMISOS:** Solo Admin puede eliminar clientes

---

### 4. 🚗 GESTIÓN DE VEHÍCULOS

#### 4.1 Crear Vehículo (Admin o Recepcionista)
```http
POST http://localhost:5001/api/vehiculos
Authorization: Bearer {ADMIN_TOKEN}
Content-Type: application/json

{
  "marca": "Toyota",
  "modelo": "Corolla",
  "año": 2020,
  "vinValue": "1HGCM82633A999999",
  "color": "Blanco",
  "tipoVehiculo": 0,
  "numeroPlaca": "XYZ789",
  "motor": "1.8L",
  "transmision": "Manual",
  "combustible": "Gasolina",
  "kilometraje": 50000.0
}
```
**⚠️ PERMISOS:** Solo Admin y Recepcionista pueden crear vehículos

#### 4.2 Obtener Lista de Vehículos (Todos los roles)
```http
GET http://localhost:5001/api/vehiculos
Authorization: Bearer {ANY_TOKEN}
```
**✅ PERMISOS:** Todos los roles autenticados pueden consultar

#### 4.3 Buscar Vehículo por VIN (Todos los roles)
```http
GET http://localhost:5001/api/vehiculos/vin/1HGCM82633A999999
Authorization: Bearer {ANY_TOKEN}
```

#### 4.4 Buscar Vehículo por Placa (Todos los roles)
```http
GET http://localhost:5001/api/vehiculos?search=XYZ789
Authorization: Bearer {ANY_TOKEN}
```

#### 4.5 Obtener Vehículo por ID (Todos los roles)
```http
GET http://localhost:5001/api/vehiculos/1
Authorization: Bearer {ANY_TOKEN}
```

#### 4.6 Actualizar Vehículo (Solo Admin)
```http
PUT http://localhost:5001/api/vehiculos/1
Authorization: Bearer {ADMIN_TOKEN}
Content-Type: application/json

{
  "marca": "Toyota",
  "modelo": "Corolla",
  "año": 2021,
  "vinValue": "1HGCM82633A999999",
  "color": "Negro",
  "tipoVehiculo": 0,
  "numeroPlaca": "XYZ789",
  "motor": "1.8L",
  "transmision": "Manual",
  "combustible": "Gasolina",
  "kilometraje": 55000.0
}
```
**⚠️ PERMISOS:** Solo Admin puede actualizar vehículos

#### 4.7 Eliminar Vehículo (Solo Admin)
```http
DELETE http://localhost:5001/api/vehiculos/1
Authorization: Bearer {ADMIN_TOKEN}
```
**⚠️ PERMISOS:** Solo Admin puede eliminar vehículos

---

### 5. 🔧 INVENTARIO DE REPUESTOS

#### 5.1 Crear Repuesto (Admin y Mecánico)
```http
POST http://localhost:5001/api/repuestos
Authorization: Bearer {ADMIN_TOKEN}
Content-Type: application/json

{
  "nombre": "Filtro de Aceite",
  "codigoRepuesto": "FO-001",
  "descripcion": "Filtro de aceite para motor Toyota 1.8L",
  "precio": 25000.00,
  "stockMinimo": 10,
  "stockActual": 50,
  "marca": "Toyota",
  "modelo": "Corolla",
  "categoria": "Filtros"
}
```
**✅ PERMISOS:** Admin y Mecánico pueden crear repuestos

#### 5.2 Obtener Lista de Repuestos (Todos los roles)
```http
GET http://localhost:5001/api/repuestos
Authorization: Bearer {ANY_TOKEN}
```
**✅ PERMISOS:** Todos los roles autenticados pueden consultar

#### 5.3 Filtrar Repuestos con Stock Bajo (Todos los roles)
```http
GET http://localhost:5001/api/repuestos?stockBajo=true
Authorization: Bearer {ANY_TOKEN}
```

#### 5.4 Buscar Repuesto por Código (Todos los roles)
```http
GET http://localhost:5001/api/repuestos/codigo/FO-001
Authorization: Bearer {ANY_TOKEN}
```

#### 5.5 Actualizar Stock (Solo Admin)
```http
PATCH http://localhost:5001/api/repuestos/1/stock
Authorization: Bearer {ADMIN_TOKEN}
Content-Type: application/json

45
```
**⚠️ PERMISOS:** Solo Admin puede actualizar stock

#### 5.6 Actualizar Repuesto (Solo Admin)
```http
PUT http://localhost:5001/api/repuestos/1
Authorization: Bearer {ADMIN_TOKEN}
Content-Type: application/json

{
  "nombre": "Filtro de Aceite Premium",
  "codigoRepuesto": "FO-001",
  "descripcion": "Filtro de aceite premium para motor Toyota 1.8L",
  "precio": 28000.00,
  "stockMinimo": 10,
  "stockActual": 45,
  "marca": "Toyota",
  "modelo": "Corolla",
  "categoria": "Filtros"
}
```
**⚠️ PERMISOS:** Solo Admin puede actualizar repuestos

#### 5.7 Eliminar Repuesto (Solo Admin)
```http
DELETE http://localhost:5001/api/repuestos/1
Authorization: Bearer {ADMIN_TOKEN}
```
**⚠️ PERMISOS:** Solo Admin puede eliminar repuestos

---

### 6. 📋 ÓRDENES DE SERVICIO

#### 6.1 Crear Orden de Servicio (Admin y Recepcionista)
```http
POST http://localhost:5001/api/OrdenesServicio
Authorization: Bearer {ADMIN_TOKEN}
Content-Type: application/json

{
  "clienteId": 1,
  "vehiculoId": 1,
  "personalId": null,
  "tipoOrdenServicio": 0,
  "estado": 0,
  "descripcion": "Cambio de aceite y filtros",
  "fechaEstimadaEntrega": "2025-10-15T10:00:00Z",
  "montoEstimado": 150000.00,
  "observaciones": "Servicio de mantenimiento preventivo"
}
```
**✅ PERMISOS:** Admin y Recepcionista pueden crear órdenes
**Tipos de Orden:** 0=MantenimientoPreventivo, 1=Reparacion, 2=Diagnostico
**Estados:** 0=Recibida, 1=EnProceso, 2=Pausada, 3=Completada, 4=Entregada, 5=Cancelada

#### 6.2 Crear Orden de Servicio CON Personal (Admin y Recepcionista)
```http
POST http://localhost:5001/api/OrdenesServicio
Authorization: Bearer {ADMIN_TOKEN}
Content-Type: application/json

{
  "clienteId": 1,
  "vehiculoId": 1,
  "personalId": 2,
  "tipoOrdenServicio": 1,
  "estado": 0,
  "descripcion": "Reparación de motor",
  "fechaEstimadaEntrega": "2025-10-20T16:00:00Z",
  "montoEstimado": 500000.00,
  "observaciones": "Revisión completa del sistema de combustible"
}
```

#### 6.3 Obtener Lista de Órdenes (Todos los roles)
```http
GET http://localhost:5001/api/OrdenesServicio?page=1&pageSize=10
Authorization: Bearer {ANY_TOKEN}
```
**✅ PERMISOS:** Todos los roles autenticados pueden consultar

#### 6.4 Filtrar Órdenes por Estado (Todos los roles)
```http
GET http://localhost:5001/api/OrdenesServicio?page=1&pageSize=10&estado=0
Authorization: Bearer {ANY_TOKEN}
```

#### 6.5 Filtrar Órdenes por Cliente (Todos los roles)
```http
GET http://localhost:5001/api/OrdenesServicio?page=1&pageSize=10&clienteId=1
Authorization: Bearer {ANY_TOKEN}
```

#### 6.6 Obtener Orden por ID (Todos los roles)
```http
GET http://localhost:5001/api/OrdenesServicio/1
Authorization: Bearer {ANY_TOKEN}
```

#### 6.7 Obtener Órdenes por Cliente (Todos los roles)
```http
GET http://localhost:5001/api/OrdenesServicio/cliente/1
Authorization: Bearer {ANY_TOKEN}
```

#### 6.8 Actualizar Orden de Servicio (Admin y Mecánico)
```http
PUT http://localhost:5001/api/OrdenesServicio/1
Authorization: Bearer {ADMIN_TOKEN}
Content-Type: application/json

{
  "clienteId": 1,
  "vehiculoId": 1,
  "personalId": 2,
  "tipoOrdenServicio": 1,
  "estado": 1,
  "descripcion": "Cambio de aceite y filtros - ACTUALIZADO",
  "fechaEstimadaEntrega": "2025-10-16T14:00:00Z",
  "montoEstimado": 180000.00,
  "observaciones": "Cliente solicita aceite premium"
}
```
**⚠️ PERMISOS:** Admin y Mecánico pueden actualizar órdenes (Recepcionista NO)

#### 6.9 Eliminar Orden de Servicio (Solo Admin)
```http
DELETE http://localhost:5001/api/OrdenesServicio/1
Authorization: Bearer {ADMIN_TOKEN}
```
**⚠️ PERMISOS:** Solo Admin puede eliminar órdenes

---

### 7. 🧾 FACTURACIÓN

#### 7.1 Crear Factura (Admin y Mecánico)
```http
POST http://localhost:5001/api/facturas
Authorization: Bearer {ADMIN_TOKEN}
Content-Type: application/json

{
  "ordenServicioId": 1,
  "numero": "FACT-001",
  "montoTotal": 145000.00,
  "iva": 27550.00,
  "observaciones": "Servicio de mantenimiento completo"
}
```
**✅ PERMISOS:** Admin y Mecánico pueden crear facturas

#### 7.2 Obtener Lista de Facturas (Todos los roles)
```http
GET http://localhost:5001/api/facturas
Authorization: Bearer {ANY_TOKEN}
```
**✅ PERMISOS:** Todos los roles autenticados pueden consultar

#### 7.3 Obtener Factura por ID (Todos los roles)
```http
GET http://localhost:5001/api/facturas/1
Authorization: Bearer {ANY_TOKEN}
```

#### 7.4 Buscar Factura por Número (Todos los roles)
```http
GET http://localhost:5001/api/facturas/numero/FACT-001
Authorization: Bearer {ANY_TOKEN}
```

#### 7.5 Actualizar Factura (Solo Admin)
```http
PUT http://localhost:5001/api/facturas/1
Authorization: Bearer {ADMIN_TOKEN}
Content-Type: application/json

{
  "ordenServicioId": 1,
  "numero": "FACT-001",
  "montoTotal": 155000.00,
  "iva": 29450.00,
  "observaciones": "Servicio de mantenimiento completo - ACTUALIZADO"
}
```
**⚠️ PERMISOS:** Solo Admin puede actualizar facturas

#### 7.6 Eliminar Factura (Solo Admin)
```http
DELETE http://localhost:5001/api/facturas/1
Authorization: Bearer {ADMIN_TOKEN}
```
**⚠️ PERMISOS:** Solo Admin puede eliminar facturas

---

### 8. 👤 GESTIÓN DE USUARIOS (via Clientes)

> **📝 NOTA:** La gestión de "usuarios" del frontend se realiza a través del endpoint de Clientes, ya que los clientes son los usuarios finales del sistema.

#### 8.1 Ver sección 3 - GESTIÓN DE CLIENTES
Los endpoints de gestión de usuarios están en la sección de Clientes:
- **GET /api/clientes** - Consultar usuarios/clientes (Todos los roles)
- **POST /api/clientes** - Crear usuarios/clientes (Admin y Recepcionista)  
- **PUT /api/clientes/{id}** - Actualizar usuarios/clientes (Admin y Recepcionista)
- **DELETE /api/clientes/{id}** - Eliminar usuarios/clientes (Solo Admin)

**✅ ACTUALIZACIÓN:** Los Recepcionistas ahora pueden editar clientes/usuarios

---

### 9. �📊 AUDITORÍAS Y REPORTES

#### 9.1 Obtener Auditorías (Solo Admin)
```http
GET http://localhost:5001/api/auditorias
Authorization: Bearer {ADMIN_TOKEN}
```
**⚠️ PERMISOS:** Solo Admin puede consultar auditorías

#### 9.2 Filtrar Auditorías por Entidad (Solo Admin)
```http
GET http://localhost:5001/api/auditorias?entidad=Rol
Authorization: Bearer {ADMIN_TOKEN}
```

#### 9.3 Filtrar Auditorías por Fecha (Solo Admin)
```http
GET http://localhost:5001/api/auditorias?fechaInicio=2025-10-09&fechaFin=2025-10-10
Authorization: Bearer {ADMIN_TOKEN}
```

#### 9.4 Reporte de Órdenes por Período (Solo Admin)
```http
GET http://localhost:5001/api/reportes/ordenes?fechaInicio=2025-10-01&fechaFin=2025-10-31
Authorization: Bearer {ADMIN_TOKEN}
```

#### 9.5 Reporte de Inventario (Solo Admin)
```http
GET http://localhost:5001/api/reportes/inventario
Authorization: Bearer {ADMIN_TOKEN}
```

---

### 10. 🔒 PRUEBAS DE AUTORIZACIÓN

#### 10.1 Acceso Sin Token (deb
GET http://localhost:5001/api/clientes
Authorization: Bearer invalid_token
```e fallar)
```http
GET http://localhost:5001/api/clientes
```
**Resultado esperado:** Status 401 Unauthorized

#### 10.2 Acceso con Token Inválido (debe fallar)
```http
GET http://localhost:5001/api/clientes
Authorization: Bearer invalid_token
```
**Resultado esperado:** Status 401 Unauthorized

#### 10.3 Recepcionista intentando eliminar cliente (debe fallar)
```http
DELETE http://localhost:5001/api/clientes/1
Authorization: Bearer {RECEPCIONISTA_TOKEN}
```
**Resultado esperado:** Status 403 Forbidden

#### 10.4 Recepcionista intentando actualizar orden (debe fallar)
```http
PUT http://localhost:5001/api/OrdenesServicio/1
Authorization: Bearer {RECEPCIONISTA_TOKEN}
Content-Type: application/json
rear cliente (debe fallar)
```http
POST http://localhost:5001/api/clientes
Authorization: Bearer {MECANICO
{
  "estado": 1
}
```
**Resultado esperado:** Status 403 Forbidden

#### 10.5 Mecánico intentando crear cliente (debe fallar)
```http
POST http://localhost:5001/api/clientes
Authorization: Bearer {MECANICO_TOKEN}
Content-Type: application/json

{
  "nombre": "Test",
  "apellido": "User",
  "emailValue": "test@example.com"
}
```
**Resultado esperado:** Status 403 Forbidden

#### 10.6 Mecánico intentando actualizar usuario (debe fallar)
```http
PUT http://localhost:5001/api/usuarios/1
Authorization: Bearer {MECANICO_TOKEN}
Content-Type: application/json

{
  "nombre": "Intento No Autorizado"
}
```
**Resultado esperado:** Status 403 Forbidden

---

### 11. 🧪 PRUEBAS DE VALIDACIÓN

#### 10.1 Crear Cliente con Datos Inválidos
```http
POST http://localhost:5001/api/clientes
Authorization: Bearer {ADMIN_TOKEN}
Content-Type: application/json

{
  "nombre": "",
  "email": "email_invalido"
}
```
**Resultado esperado:** Status 400 Bad Request con errores de validación

#### 10.2 Crear Repuesto con Stock Negativo
```http
POST http://localhost:5001/api/repuestos
Authorization: Bearer {ADMIN_TOKEN}
Content-Type: application/json

{
  "nombre": "Repuesto Test",
  "precio": -100,
  "stockActual": -5
}
```
**Resultado esperado:** Status 400 Bad Request

---

## 📈 MÉTRICAS DE ÉXITO

Para cada endpoint, verificar:

✅ **Status Code correcto**
✅ **Estructura de respuesta válida**
✅ **Datos persistidos en la base de datos**
✅ **Auditorías generadas automáticamente**
✅ **Validaciones funcionando correctamente**
✅ **Autorización aplicada según el rol**

---

## 🔄 INSTRUCCIONES PARA INSOMNIA

1. **Importar Colección:** Usar el archivo `insomnia-tests.json`
2. **Configurar Environment:** Base URL = `http://localhost:5001`
3. **Ejecutar en Orden:** Seguir la secuencia numerada
4. **Guardar Tokens:** Copiar los tokens JWT de las respuestas de login
5. **Variables de Entorno:** Actualizar los tokens en el environment

---

## 🐛 TROUBLESHOOTING

- **API no responde:** Verificar que esté corriendo en puerto 5001
- **Error 401:** Verificar que el token JWT sea válido y no haya expirado
- **Error 400:** Revisar la estructura JSON y tipos de datos
- **Error 500:** Verificar logs de la aplicación y conexión a base de datos

---

## ✅ PRUEBAS RÁPIDAS DE VERIFICACIÓN

### Verificar que el sistema está funcionando correctamente:

```bash
# 1. Verificar health de la API
curl http://localhost:5001/health

# 2. Crear un cliente de prueba
curl -X POST "http://localhost:5001/api/Clientes" \
  -H "Content-Type: application/json" \
  -d '{
    "nombre": "Cliente",
    "apellido": "Prueba",
    "emailValue": "prueba@test.com",
    "contrasenia": "Test123!",
    "telefono": "3001234567"
  }'

# 3. Crear un vehículo de prueba
curl -X POST "http://localhost:5001/api/Vehiculos" \
  -H "Content-Type: application/json" \
  -d '{
    "marca": "Honda",
    "modelo": "Civic",
    "año": 2021,
    "vinValue": "1HGCM82633A111111",
    "color": "Azul",
    "tipoVehiculo": 0,
    "numeroPlaca": "DEF456",
    "motor": "2.0L",
    "transmision": "Automática",
    "combustible": "Gasolina"
  }'

# 4. Crear orden de servicio SIN personal
curl -X POST "http://localhost:5001/api/OrdenesServicio" \
  -H "Content-Type: application/json" \
  -d '{
    "clienteId": 1,
    "vehiculoId": 1,
    "personalId": null,
    "tipoOrdenServicio": 0,
    "estado": 0,
    "descripcion": "Mantenimiento preventivo",
    "montoEstimado": 200000,
    "observaciones": "Servicio completo"
  }'

# 5. Verificar que la orden se creó
curl "http://localhost:5001/api/OrdenesServicio" | jq '.'
```

---

## � ESTADO ACTUAL DEL PROYECTO

### ✅ FUNCIONALIDADES IMPLEMENTADAS
- **Clean Architecture:** Proyecto .NET 9.0 con 4 capas bien definidas
- **Base de datos:** PostgreSQL 16 en puerto 5433 con migraciones aplicadas
- **CQRS:** Implementación completa con MediatR para todos los endpoints
- **Autorización:** Sistema de roles (Admin, Mecánico, Recepcionista) implementado
- **API funcionando:** Todos los endpoints operativos en http://localhost:5001
- **Facturación:** Sistema completo de facturas con CRUD
- **Gestión completa:** Clientes, Vehículos, Repuestos, Órdenes de Servicio

### ⚠️ MATRIZ DE PERMISOS IMPLEMENTADA

| Operación | Admin | Mecánico | Recepcionista |
|-----------|-------|----------|---------------|
| **Consultas (GET)** | ✅ | ✅ | ✅ |
| **Crear Clientes** | ✅ | ❌ | ✅ |
| **Crear Vehículos** | ✅ | ❌ | ✅ |
| **Crear Órdenes** | ✅ | ❌ | ✅ |
| **Actualizar Órdenes** | ✅ | ✅ | ❌ |
| **Crear Facturas** | ✅ | ✅ | ❌ |
| **Crear Repuestos** | ✅ | ✅ | ❌ |
| **Eliminar/Actualizar** | ✅ | ❌ | ❌ |

### 🎯 OBJETIVO DE PRUEBAS
Completar todas las pruebas sin errores y verificar que el sistema cumple con todos los requerimientos funcionales y de seguridad.