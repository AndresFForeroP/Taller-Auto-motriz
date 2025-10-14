# 🚗 **AutoTallerManager | Sistema de Gestión de Taller Automotriz (Backend)**

## Frontend:
--https://github.com/AndresFForeroP/Taller-Auto-motriz-web.git
---

## 🛠️ **Descripción del Proyecto**

**AutoTallerManager** es un sistema **backend RESTful** diseñado para la **gestión integral de las operaciones de un taller automotriz**.  
Implementado con **ASP.NET Core**, este servicio centraliza y automatiza procesos clave como la administración de **clientes, vehículos, órdenes de servicio, inventario de repuestos y facturación**.

El objetivo principal es **optimizar el flujo de trabajo** de mecánicos, recepcionistas y administradores, asegurando la **trazabilidad completa y el control financiero** de cada servicio.

---

## 👥 **Integrantes del Equipo**

Este proyecto fue desarrollado por:

- **Andres Forero** *(Líder del Proyecto)*
- **Hadassa Galindo**
- **Hector Mejia**
- **Juan Crispin**

---

## 🚀 **Tecnologías Clave**

| **Categoría** | **Tecnología / Patrón** | **Uso Principal** |
|----------------|--------------------------|-------------------|
| Framework | **ASP.NET Core** | Desarrollo de servicios web RESTful de alto rendimiento. |
| Base de Datos | **MySQL** | Persistencia de datos transaccional y relacional. |
| ORM | **Entity Framework Core (EF Core)** | Mapeo objeto-relacional y gestión de esquema (Migrations). |
| Arquitectura | **Arquitectura Hexagonal (Ports & Adapters)** | Separación de intereses y alta testabilidad. |
| Seguridad | **JWT (JSON Web Tokens)** | Autenticación de usuarios y asignación de roles. |
| Control de Tráfico | **AspNetCoreRateLimit** | Limitación de solicitudes para proteger rutas críticas. |
| Utilidades | **AutoMapper** | Mapeo eficiente entre Entidades de Dominio y DTOs. |
| Documentación | **Swagger / OpenAPI** | Documentación interactiva de la API. |

---

## 🏗️ **Arquitectura del Proyecto**

El backend está estructurado siguiendo el **patrón de Arquitectura Hexagonal**, con **cuatro capas bien diferenciadas** que garantizan la independencia de la lógica de negocio respecto a la base de datos o interfaz de usuario.

### 1️⃣ Capa de Dominio
Define las entidades esenciales y la lógica de negocio (reglas, validaciones):

- **Entidades:** Cliente, Vehículo, OrdenServicio, Repuesto, DetalleOrden, Usuario, Factura.  
- **Lógica:** Validación de inventario, cálculo de fechas estimadas de entrega y reglas de trazabilidad.

---

### 2️⃣ Capa de Aplicación
Contiene los **DTOs (Data Transfer Objects)** y los **Casos de Uso** que orquestan operaciones complejas:

- **Casos de Uso:** RegistrarClienteConVehiculo, CrearOrdenServicio, GenerarFactura.  
- **Mapeo:** Uso de **AutoMapper** para un mapeo limpio entre Entidades y DTOs.

---

### 3️⃣ Capa de Infraestructura
Implementa las interfaces definidas en el Dominio y la Aplicación:

- **Persistencia:** Uso de **Entity Framework Core** para comunicación con **MySQL**.  
- **Patrones:** Implementación del **Repository Pattern** genérico y el **Unit of Work (IUnitOfWork)** para gestionar transacciones atómicas.

---

### 4️⃣ Capa de API
Expone la funcionalidad del sistema mediante **controladores RESTful** de ASP.NET Core:

- Maneja los métodos HTTP (**GET, POST, PUT, DELETE**) y códigos de respuesta (200, 201, 400, 404, etc.).
- Implementa **paginación** y **rate limiting**.
- Configura la **autenticación JWT** y la **autorización basada en roles**.

---

## 🔑 **Autenticación y Autorización**

La seguridad se gestiona mediante **JSON Web Tokens (JWT)** con políticas de autorización basadas en roles.

### 🎭 Roles del Sistema

| **Rol** | **Permisos Clave** |
|----------|--------------------|
| **Admin** | Acceso total: gestión de usuarios, configuración general e informes. |
| **Mecánico** | Actualización de órdenes, registro de trabajo realizado, generación de facturas. |
| **Recepcionista** | Creación de órdenes, agendamiento de citas, consulta de clientes y vehículos. |

📍 **Endpoints de Seguridad:**  
El endpoint de *login* valida las credenciales y emite un **token firmado** que incluye los claims `UserId`, `Email` y `Role`.

---

## ✨ **Funcionalidades y Características**

### 🧑‍🔧 Gestión de Clientes y Vehículos
- Registro y edición de clientes (nombre, teléfono, correo).
- Vinculación de múltiples vehículos a un cliente (marca, modelo, VIN, kilometraje).
- Validaciones para prevenir el borrado de clientes o vehículos con órdenes activas.

### 📋 Creación y Seguimiento de Órdenes de Servicio
- Generación de órdenes con validaciones de disponibilidad del mecánico y stock de repuestos.
- Actualización del estado de la orden (pendiente, en proceso, completada, cancelada).
- Listados paginados y filtrables por estado, cliente o mecánico asignado.

### ⚙️ Control de Inventario de Repuestos
- CRUD de repuestos con stock actualizado en tiempo real.
- Validación de stock automática al asignar repuestos a una orden.
- **Rate Limiting** configurado en `/api/repuestos` (30 solicitudes/minuto).

### 🧾 Generación de Facturas
- Cálculo automático del monto total (mano de obra + repuestos) al cerrar la orden.
- Creación de facturas vinculadas a la orden de servicio.

### 📊 Paginación Eficaz y Auditoría
- Los listados (clientes, órdenes) usan los parámetros `pageNumber` y `pageSize`.
- Retorno del total de registros en el encabezado HTTP `X-Total-Count`.
- **Auditoría de Acciones:** registro de operaciones clave (entidad afectada, acción, usuario responsable).

---

## 🔄 **Control de Versiones (Gitflow)**

Para la gestión del código y la colaboración del equipo se utiliza el modelo de ramificación **Gitflow**, que facilita el desarrollo paralelo, la integración y las liberaciones estables.

### 🌿 Ramas Principales

| **Rama** | **Uso** |
|-----------|----------|
| **main** | Producción: contiene el código estable listo para desplegar. |
| **develop** | Integración: contiene el código integrado de nuevas funcionalidades. |
| **feature/*** | Desarrollo de nuevas funcionalidades o historias de usuario. |
| **release/*** | Preparación de una nueva versión (ajustes finales). |
| **hotfix/*** | Correcciones críticas en producción. |

---

## ⚙️ **Configuración y Puesta en Marcha**

### 📦 Prerrequisitos
- **.NET SDK** (versión compatible con ASP.NET Core)
- **Servidor de base de datos MySQL** activo

---

### 🚧 Pasos de Instalación

#### 1️⃣ Clonar el Repositorio
```bash
git clone https://github.com/AndresFForeroP/Taller-Auto-motriz.git

Configurar la Conexión a MySQL:

Asegúrate de que tu instancia de MySQL esté activa.

Actualiza la cadena de conexión en el archivo de configuración (appsettings.json o appsettings.Development.json) con tus credenciales.

Ejecutar Migraciones de EF Core:

Aplica las migraciones para crear el esquema de la base de datos:

dotnet ef migrations add InitMig -p Infrastructure -s Api -o Data/Migrations
dotnet ef database update -p Infrastructure -s Api

Restaurar Dependencias y Ejecutar:

dotnet restore
dotnet run en la carpeta api
