# 🧪 GUÍA COMPLETA DE PRUEBAS - SISTEMA TALLER AUTOMOTRIZ

## 🚀 Configuración Inicial

**Base URL:** `http://localhost:5001`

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

#### 3.1 Crear Cliente
```http
POST http://localhost:5001/api/clientes
Authorization: Bearer {ADMIN_TOKEN}
Content-Type: application/json

```json
{
  "nombre": "Pedro",
  "apellido": "Martínez",
  "emailValue": "pedro.martinez@email.com",
  "contrasenia": "Clientes123",
  "telefono": "573001234567"
}
```

#### 3.2 Obtener Lista de Clientes
```http
GET http://localhost:5001/api/clientes
Authorization: Bearer {ADMIN_TOKEN}
```

#### 3.3 Obtener Cliente por ID
```http
GET http://localhost:5001/api/clientes/1
Authorization: Bearer {ADMIN_TOKEN}
```

#### 3.4 Buscar Cliente por Documento
```http
GET http://localhost:5001/api/clientes/buscar?documento=12345678
Authorization: Bearer {ADMIN_TOKEN}
```

---

### 4. 🚗 GESTIÓN DE VEHÍCULOS

#### 4.1 Crear Vehículo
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

#### 4.2 Obtener Lista de Vehículos
```http
GET http://localhost:5001/api/vehiculos
Authorization: Bearer {ADMIN_TOKEN}
```

#### 4.3 Buscar Vehículo por VIN
```http
GET http://localhost:5001/api/vehiculos/vin/1HGCM82633A999999
Authorization: Bearer {ADMIN_TOKEN}
```

#### 4.4 Buscar Vehículo por Placa (usando search)
```http
GET http://localhost:5001/api/vehiculos?search=XYZ789
Authorization: Bearer {ADMIN_TOKEN}
```

#### 4.5 Obtener Vehículo por ID
```http
GET http://localhost:5001/api/vehiculos/1
Authorization: Bearer {ADMIN_TOKEN}
```

---

### 5. 🔧 INVENTARIO DE REPUESTOS

#### 5.1 Crear Repuesto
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

#### 5.2 Obtener Lista de Repuestos
```http
GET http://localhost:5001/api/repuestos
Authorization: Bearer {ADMIN_TOKEN}
```

#### 5.3 Filtrar Repuestos con Stock Bajo
```http
GET http://localhost:5001/api/repuestos?stockBajo=true
Authorization: Bearer {ADMIN_TOKEN}
```

#### 5.4 Buscar Repuesto por Código
```http
GET http://localhost:5001/api/repuestos/codigo/FO-001
Authorization: Bearer {ADMIN_TOKEN}
```

#### 5.5 Actualizar Stock
```http
PATCH http://localhost:5001/api/repuestos/1/stock
Authorization: Bearer {ADMIN_TOKEN}
Content-Type: application/json

45
```

---

### 6. 📋 ÓRDENES DE SERVICIO

--#### 6.1 Crear Orden de Servicio
```http
POST http://localhost:5001/api/ordenesservicio
Authorization: Bearer {ADMIN_TOKEN}
Content-Type: application/json

{
  "clienteId": 1,
  "vehiculoId": 1,
  "tipoOrdenServicio": 1,
  "estado": 0,
  "descripcion": "Cambio de aceite y filtros",
  "fechaEstimadaEntrega": "2025-10-15T10:00:00Z",
  "montoEstimado": 150000.00,
  "observaciones": "Servicio de mantenimiento preventivo"
}
```

--#### 6.2 Obtener Lista de Órdenes
```http
GET http://localhost:5001/api/ordenes
Authorization: Bearer {ADMIN_TOKEN}
```

--#### 6.3 Filtrar Órdenes por Estado
```http
GET http://localhost:5001/api/ordenes?estado=Pendiente
Authorization: Bearer {ADMIN_TOKEN}
```

--#### 6.4 Obtener Orden por ID
```http
GET http://localhost:5001/api/ordenes/1
Authorization: Bearer {ADMIN_TOKEN}
```

--#### 6.5 Actualizar Estado de Orden
```http
PUT http://localhost:5001/api/ordenes/1/estado
Authorization: Bearer {ADMIN_TOKEN}
Content-Type: application/json

{
  "estado": "EnProceso",
  "observaciones": "Iniciando trabajo de mantenimiento"
}
```

--#### 6.6 Asignar Mecánico a Orden
```http
PUT http://localhost:5001/api/ordenes/1/asignar
Authorization: Bearer {ADMIN_TOKEN}
Content-Type: application/json

{
  "personalId": 2
}
```

--#### 6.7 Completar Orden
```http
PUT http://localhost:5001/api/ordenes/1/completar
Authorization: Bearer {ADMIN_TOKEN}
Content-Type: application/json

{
  "montoFinal": 145000.00,
  "observaciones": "Servicio completado satisfactoriamente"
}
```

---

### 7. 🧾 FACTURACIÓN

#### 7.1 Crear Factura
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

#### 7.2 Obtener Lista de Facturas
```http
GET http://localhost:5001/api/facturas
Authorization: Bearer {ADMIN_TOKEN}
```

#### 7.3 Obtener Factura por ID
```http
GET http://localhost:5001/api/facturas/1
Authorization: Bearer {ADMIN_TOKEN}
```

#### 7.4 Generar PDF de Factura
```http
GET http://localhost:5001/api/facturas/1/pdf
Authorization: Bearer {ADMIN_TOKEN}
```

---

### 8. 📊 AUDITORÍAS Y REPORTES

#### 8.1 Obtener Auditorías
```http
GET http://localhost:5001/api/auditorias
Authorization: Bearer {ADMIN_TOKEN}
```

#### 8.2 Filtrar Auditorías por Entidad
```http
GET http://localhost:5001/api/auditorias?entidad=Rol
Authorization: Bearer {ADMIN_TOKEN}
```

#### 8.3 Filtrar Auditorías por Fecha
```http
GET http://localhost:5001/api/auditorias?fechaInicio=2025-10-09&fechaFin=2025-10-10
Authorization: Bearer {ADMIN_TOKEN}
```

#### 8.4 Reporte de Órdenes por Período
```http
GET http://localhost:5001/api/reportes/ordenes?fechaInicio=2025-10-01&fechaFin=2025-10-31
Authorization: Bearer {ADMIN_TOKEN}
```

#### 8.5 Reporte de Inventario
```http
GET http://localhost:5001/api/reportes/inventario
Authorization: Bearer {ADMIN_TOKEN}
```

---

### 9. 🔒 PRUEBAS DE AUTORIZACIÓN

#### 9.1 Acceso Sin Token (debe fallar)
```http
GET http://localhost:5001/api/clientes
```
**Resultado esperado:** Status 401 Unauthorized

#### 9.2 Acceso con Token Inválido (debe fallar)
```http
GET http://localhost:5001/api/clientes
Authorization: Bearer invalid_token
```
**Resultado esperado:** Status 401 Unauthorized

#### 9.3 Acceso de Recepcionista a Endpoint de Admin (debe fallar)
```http
DELETE http://localhost:5001/api/usuarios/1
Authorization: Bearer {RECEPCIONISTA_TOKEN}
```
**Resultado esperado:** Status 403 Forbidden

---

### 10. 🧪 PRUEBAS DE VALIDACIÓN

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

**🎯 OBJETIVO:** Completar todas las pruebas sin errores y verificar que el sistema cumple con todos los requerimientos funcionales.