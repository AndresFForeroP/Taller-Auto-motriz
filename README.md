AutoTallerManager | Sistema de Gestión de Taller Automotriz (Backend)
🛠️ Descripción del Proyecto
AutoTallerManager es un sistema backend RESTful diseñado para la gestión integral de las operaciones de un taller automotriz. Implementado con ASP.NET Core, este servicio centraliza y automatiza procesos clave como la administración de clientes, vehículos, órdenes de servicio, inventario de repuestos y facturación.

El objetivo principal es optimizar el flujo de trabajo de mecánicos, recepcionistas y administradores, asegurando la trazabilidad completa y el control financiero de cada servicio.

👥 Integrantes del Equipo
Este proyecto fue desarrollado por:

Andres Forero (Líder del Proyecto)

Hadassa Galindo

Hector Mejia

Juan Crispin

🚀 Tecnologías Clave
Categoría

Tecnología / Patrón

Uso Principal

Framework

ASP.NET Core

Desarrollo de servicios web RESTful de alto rendimiento.

Base de Datos

MySQL

Persistencia de datos transaccional y relacional.

ORM

Entity Framework Core (EF Core)

Mapeo objeto-relacional y gestión de esquema (Migrations).

Arquitectura

Arquitectura Hexagonal (Ports & Adapters)

Separación de intereses y alta testabilidad.

Seguridad

JWT (JSON Web Tokens)

Autenticación de usuarios y asignación de roles.

Control de Tráfico

AspNetCoreRateLimit

Limitación de solicitudes para proteger rutas críticas.

Utilidades

AutoMapper

Mapeo eficiente entre Entidades de Dominio y DTOs.

Documentación

Swagger / OpenAPI

Documentación interactiva de la API.

🏗️ Arquitectura del Proyecto
El backend está estructurado siguiendo el patrón de Arquitectura Hexagonal, con cuatro capas bien diferenciadas que garantizan la independencia de la lógica de negocio respecto a la tecnología de la base de datos o la interfaz de usuario.

1. Capa de Dominio
Define las entidades esenciales y la lógica de negocio (reglas, validaciones):

Entidades: Cliente, Vehículo, OrdenServicio, Repuesto, DetalleOrden, Usuario, Factura.

Lógica: Validación de inventario, cálculo de fechas estimadas de entrega, y reglas de trazabilidad.

2. Capa de Aplicación
Contiene los DTOs (Data Transfer Objects) y los Casos de Uso (servicios de aplicación) que orquestan las operaciones complejas:

Casos de Uso: RegistrarClienteConVehiculo, CrearOrdenServicio, GenerarFactura.

Mapeo: Uso de AutoMapper para un mapeo limpio entre Entidades y DTOs.

3. Capa de Infraestructura
Implementa las interfaces definidas en el Dominio y la Aplicación, utilizando tecnología externa:

Persistencia: Uso de Entity Framework Core para la comunicación con MySQL.

Patrones: Implementación del Repository Pattern genérico y el Unit of Work (IUnitOfWork) para gestionar transacciones atómicas.

4. Capa de API
Expone la funcionalidad del sistema mediante controladores RESTful de ASP.NET Core:

Maneja los métodos HTTP (GET, POST, PUT, DELETE) y códigos de respuesta (200, 201, 400, 404, etc.).

Implementa la Paginación y el Rate Limiting.

Configura la Autenticación JWT y la Autorización basada en roles.

🔑 Autenticación y Autorización
La seguridad se gestiona mediante JSON Web Tokens (JWT) con políticas de autorización basadas en roles.

Roles del Sistema
Rol

Permisos Clave

Admin

Acceso total: gestión de usuarios, configuración general e informes.

Mecánico

Actualización de órdenes de servicio, registro de trabajo realizado, generación de facturas.

Recepcionista

Creación de órdenes, agendamiento de citas, consulta de clientes y vehículos.

Endpoints de Seguridad
El endpoint de login valida las credenciales y emite un token firmado que incluye los claims UserId, Email y Role.

✨ Funcionalidades y Características
Gestión de Clientes y Vehículos
Registro y edición de clientes (nombre, teléfono, correo).

Vinculación de múltiples vehículos a un cliente (marca, modelo, VIN, kilometraje).

Validaciones para prevenir el borrado de clientes o vehículos con órdenes de servicio activas.

Creación y Seguimiento de Órdenes de Servicio
Generación de órdenes con validaciones de disponibilidad del mecánico y stock de repuestos.

Actualización del estado de la orden (pendiente, en proceso, completada, cancelada).

Listados paginados y filtrables por estado, cliente o mecánico asignado.

Control de Inventario de Repuestos
CRUD de repuestos con stock actualizado en tiempo real.

Validación de stock automático al asignar repuestos a una orden.

Rate Limiting configurado en /api/repuestos (30 solicitudes/minuto).

Generación de Facturas
Cálculo automático del monto total (mano de obra + repuestos) al cerrar la orden.

Creación de facturas vinculadas a la orden de servicio.

Paginación Eficaz y Auditoría
Los listados (ej: clientes, órdenes) usan los parámetros pageNumber y pageSize.

Retorno del total de registros en el encabezado HTTP X-Total-Count.

Auditoría de Acciones: Registro de todas las operaciones clave (entidad afectada, acción, usuario responsable) para trazabilidad.

🔄 Control de Versiones (Gitflow)
Para la gestión del código y la colaboración del equipo, utilizaremos el modelo de ramificación Gitflow. Este modelo facilita el desarrollo paralelo, la integración y las liberaciones estables.

Las ramas principales que se utilizarán son:

main (Producción): Contiene el código completamente estable y listo para ser desplegado. Solo se realizan merges desde develop.

develop (Integración): Contiene el código integrado de todas las nuevas funcionalidades. Esta rama es la base para las nuevas versiones.

feature/*: Ramas creadas a partir de develop para desarrollar nuevas funcionalidades o historias de usuario.

release/*: Ramas creadas a partir de develop para preparar una nueva versión, permitiendo correcciones de último momento.

hotfix/*: Ramas creadas a partir de main para corregir errores críticos en producción.

⚙️ Configuración y Puesta en Marcha
Prerrequisitos
.NET SDK (versión compatible con ASP.NET Core)

Un servidor de base de datos MySQL en funcionamiento.

Pasos de Instalación
Clonar el Repositorio:

git clone [URL_DEL_REPOSITORIO]
cd AutoTallerManager

Configurar la Conexión a MySQL:

Asegúrate de que tu instancia de MySQL esté activa.

Actualiza la cadena de conexión en el archivo de configuración (appsettings.json o appsettings.Development.json) con tus credenciales.

Ejecutar Migraciones de EF Core:

Aplica las migraciones para crear el esquema de la base de datos:

dotnet ef database update

Restaurar Dependencias y Ejecutar:

dotnet restore
dotnet run

Acceso a la Documentación (Swagger)
Una vez ejecutado, puedes acceder a la documentación interactiva de la API para probar los endpoints:

URL: [URL_BASE]/swagger (típicamente http://localhost:5000/swagger)

Utiliza la sección de seguridad de Swagger para ingresar un Bearer JWT y probar las rutas protegidas.