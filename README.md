# MAPP API – Backend (.NET 8 + MySQL)

[![Tests](https://img.shields.io/badge/tests-121%20passing-brightgreen)]()
[![Coverage](https://img.shields.io/badge/coverage-services-blue)]()

API backend para la gestión de **USMyA**, referentes afectivos, espacios, actividades, asistencias, notas de trayectoria y chats, construida con **ASP.NET Core 8**, **Entity Framework Core** y **MySQL**.

## 📊 Estado del Proyecto

- **Tests Unitarios:** 121 tests pasando ✅
- **CI/CD:** GitHub Actions pipeline activo
- **Cobertura:** Servicios principales cubiertos
- **Framework:** .NET 8.0
- **Base de Datos:** MySQL 8.0

Este documento explica:

- Arquitectura general del proyecto
- Entidades principales y relaciones de la base de datos
- Diagrama visual de la base de datos
- CI/CD y automatización
- Cómo configurar y levantar todo con **Docker** usando `docker compose up -d`
- Cómo ejecutar el proyecto localmente (sin Docker)
- Cómo ejecutar los tests

---

## 1. Arquitectura del proyecto

### 1.1. Diagrama de Clean Architecture

El proyecto sigue los principios de **Clean Architecture** con una clara separación de responsabilidades en capas, Grafico para visualizar las relaciones : 

```mermaid
graph TB
    subgraph "Capa de Presentación"
        Controllers[Controllers<br/>ActividadesController<br/>UsersController<br/>EspaciosController<br/>etc.]
        DTOs[DTOs<br/>Request/Response Objects]
    end
    
    subgraph "Capa de Aplicación"
        Services[Services<br/>ActividadService<br/>UserService<br/>EspacioService]
        Interfaces[Interfaces<br/>IActividadService<br/>IUserService<br/>IEspacioService]
        Validation[Validation<br/>Data Annotations<br/>FluentValidation]
    end
    
    subgraph "Capa de Dominio"
        Entities[Entities<br/>UserEntity<br/>ActividadEntity<br/>EspacioEntity]
        Enums[Enums<br/>UserRoleEnum<br/>EstadoEnum]
    end
    
    subgraph "Capa de Infraestructura"
        DbContext[ApplicationDbContext<br/>EF Core]
        Migrations[Migrations<br/>Database Migrations]
        Extensions[Extensions<br/>ServiceCollectionExtensions]
    end
    
    subgraph "Base de Datos"
        MySQL[(MySQL 8.0<br/>mappdb)]
    end
    
    Controllers --> DTOs
    Controllers --> Interfaces
    Services --> Interfaces
    Services --> Entities
    Services --> DbContext
    Services --> Validation
    DbContext --> Entities
    DbContext --> MySQL
    Migrations --> MySQL
    
    style Controllers fill:#e1f5ff
    style Services fill:#fff3e0
    style Entities fill:#f3e5f5
    style DbContext fill:#e8f5e9
```

**Responsabilidades por capa:**

1. **Presentación (Controllers + DTOs):**
   - Manejo de peticiones HTTP
   - Validación de entrada
   - Serialización JSON
   - Autenticación y autorización (atributos `[Authorize]`)

2. **Aplicación (Services + Interfaces):**
   - Lógica de negocio
   - Orquestación de operaciones
   - Mapeo entre DTOs y Entidades
   - Validaciones de reglas de negocio

3. **Dominio (Entities + Enums):**
   - Modelos de datos
   - Reglas de dominio
   - Enumeraciones y tipos de valor

4. **Infraestructura (DbContext + Migrations + Extensions):**
   - Acceso a datos (EF Core)
   - Configuración de persistencia
   - Migraciones de base de datos
   - Inyección de dependencias

---

Estructura relevante del repositorio:

- `mapp/` – Proyecto principal ASP.NET Core Web API
  - `Program.cs` – Punto de entrada. Configura servicios, autenticación JWT, Swagger y aplica migraciones EF al iniciar.
  - `appsettings.json` – Configuración por defecto (incluye cadena de conexión local a MySQL y configuración JWT).
  - `Data/`
    - `ApplicationDbContext.cs` – DbContext de EF Core, mapea entidades y relaciones.
    - `ApplicationDbContextFactory.cs` – Factory para herramientas de migraciones.
  - `Entities/` – Modelos de dominio y entidades de base de datos (USMyA, Usuarios, Espacios, Actividades, etc.).
  - `DTOs/` – Objetos de transferencia de datos usados por los controladores.
  - `Controllers/` – Controladores Web API para cada módulo (Usuarios, Espacios, Actividades, Asistencias, Chats, etc.).
  - `Extensions/ServiceCollectionExtensions.cs` – Extensiones para registrar servicios y DbContext.
  - `Migrations/` – Migraciones de EF Core ya generadas.
  - `Services/` – Implementaciones de lógica de negocio.
- `unit-test/` – Proyecto de tests unitarios (xUnit) para servicios.
- `Dockerfile` – Imagen Docker para construir y publicar la API.
- `docker-compose.yml` – Orquestación Docker (API + MySQL).

Tecnologías clave:

- **.NET 8** (ASP.NET Core Web API)
- **Entity Framework Core** con **Pomelo.EntityFrameworkCore.MySql**
- **MySQL 8** como base de datos
- **JWT** para autenticación
- **Swagger / OpenAPI** para documentación interactiva

---

## 2. Modelo de datos y relaciones

### 2.0. Diagrama Visual de la Base de Datos

```mermaid
erDiagram
    UserEntity ||--o{ ReferenteAfectivoEntity : "tiene"
    UserEntity ||--o{ UsmyaEntity : "crea"
    UserEntity ||--o{ AsistenciaEntity : "asiste"
    UserEntity ||--o{ IntegranteChatEntity : "participa"
    UserEntity ||--o{ MensajeEntity : "envia"
    UserEntity ||--o{ NotaTrayectoriaEntity : "escribe"
    
    ReferenteAfectivoEntity ||--|| UsmyaEntity : "vincula"
    ReferenteAfectivoEntity ||--o{ ReferenteUsmyaEntity : "relaciona"
    
    UsmyaEntity ||--o{ ReferenteUsmyaEntity : "tiene"
    UsmyaEntity ||--o{ EfectorUsmyaEntity : "tiene"
    UsmyaEntity ||--o{ NotaTrayectoriaEntity : "tiene"
    UsmyaEntity ||--o{ ChatEntity : "tiene"
    
    EspacioEntity ||--o{ ActividadEntity : "contiene"
    EspacioEntity ||--o{ EspacioPoblacion : "tiene"
    
    ActividadEntity ||--o{ AsistenciaEntity : "registra"
    
    ChatEntity ||--o{ IntegranteChatEntity : "incluye"
    ChatEntity ||--o{ MensajeEntity : "contiene"
    
    UserEntity {
        int Id PK
        string Email
        string PasswordHash
        string Nombre
        string Telefono
        enum Role
        bool IsApproved
        bool IsVerified
    }
    
    ReferenteAfectivoEntity {
        int Id PK
        int UserId FK
        string Nombre
        string Telefono
        enum Estado
    }
    
    UsmyaEntity {
        int Id PK
        int ReferenteId FK
        int CreadoPorUserId FK
        string Nombre
        string Dni
        string Telefono
        date FechaNacimiento
        enum Estado
    }
    
    EspacioEntity {
        int Id PK
        string Nombre
        string Direccion
        string TipoOrganizacion
        decimal Latitud
        decimal Longitud
    }
    
    ActividadEntity {
        int Id PK
        int EspacioId FK
        string NombreActividad
        string DiaSemana
        time Hora
        time HoraFin
        date Fecha
        bool EsFija
    }
    
    AsistenciaEntity {
        int Id PK
        int IdActividad FK
        int IdUser FK
        string Estado
        date Fecha
    }
    
    ChatEntity {
        int Id PK
        int IdUsmya FK
        enum Tipo
    }
    
    MensajeEntity {
        int Id PK
        int ChatId FK
        int IdEmisor FK
        string Descripcion
        date Fecha
        time Hora
    }
    
    NotaTrayectoriaEntity {
        int Id PK
        int IdActor FK
        int IdUsmya FK
        string Titulo
        string Observacion
        date Fecha
        time Hora
    }
    
    ReferenteUsmyaEntity {
        int Id PK
        int IdUsmya FK
        int IdReferente FK
    }
    
    EfectorUsmyaEntity {
        int Id PK
        int IdUsmya FK
        int IdEfector FK
    }
    
    EspacioPoblacion {
        int Id PK
        int EspacioId FK
        enum Poblacion
    }
    
    IntegranteChatEntity {
        int Id PK
        int ChatId FK
        int UserId FK
    }
```

### 2.1. Entidades principales y relaciones

A continuación se listan las entidades principales tal como están definidas en `ApplicationDbContext` y `Entities/`, y sus relaciones.

### 2.1. Entidades principales

En `ApplicationDbContext` se registran los siguientes DbSet:

- `Usuarios` → `UserEntity`
- `Referentes` → `ReferenteAfectivoEntity`
- `Usmyas` → `UsmyaEntity`
- `Events` → `EventEntity`
- `Espacios` → `EspacioEntity`
- `Actividades` → `ActividadEntity`
- `Asistencias` → `AsistenciaEntity`
- `EspacioPoblaciones` → `EspacioPoblacion`
- `ReferenteUsmyas` → `ReferenteUsmyaEntity`
- `EfectorUsmyas` → `EfectorUsmyaEntity`
- `NotasTrayectoria` → `NotaTrayectoriaEntity`
- `Chats` → `ChatEntity`
- `IntegrantesChat` → `IntegranteChatEntity`
- `Mensajes` → `MensajeEntity`

A grandes rasgos:

- **UserEntity**: usuarios del sistema (agentes, efectores, etc.) con rol (`UserRoleEnum`), datos personales básicos y flags de aprobación/verificación.
- **ReferenteAfectivoEntity**: referentes afectivos vinculados a una USMyA.
- **UsmyaEntity**: representa a la USMyA (persona joven acompañada). Tiene datos personales, estado de aprobación y referencias a quién la creó.
- **EspacioEntity / EspacioPoblacion**: espacios físicos u organizacionales donde se realizan actividades, y poblaciones vinculadas a esos espacios.
- **ActividadEntity**: actividades concretas (día, hora, responsable, lugar, etc.) asociadas a un espacio.
- **AsistenciaEntity**: registro de asistencias de usuarios a actividades.
- **ReferenteUsmyaEntity / EfectorUsmyaEntity**: relaciones entre USMyA y referentes afectivos o efectores.
- **NotaTrayectoriaEntity**: notas asociadas a la trayectoria de la USMyA.
- **ChatEntity / IntegranteChatEntity / MensajeEntity**: chats grupales o individuales y sus mensajes.

### 2.2. Relaciones principales (texto + diagrama ASCII)

#### Usuarios y Referentes / USMyA

- `ReferenteAfectivoEntity` tiene **uno** `UserEntity` asociado (1:1):

  - `ReferenteAfectivoEntity.UserId` → `UserEntity.Id`
  - Borrado en cascada: si se borra el usuario, se borra el referente afectivo.

- `UsmyaEntity` tiene **un** `ReferenteAfectivoEntity` (1:1):

  - `UsmyaEntity.ReferenteId` → `ReferenteAfectivoEntity.Id`
  - Borrado en cascada.

- `UsmyaEntity` tiene **un** `UserEntity` creador (`CreadoPorUser`) (N:1):

  - `UsmyaEntity.CreadoPorUserId` → `UserEntity.Id`
  - Un usuario puede haber creado muchas USMyAs.

**Diagrama simplificado:**

```text
UserEntity (Usuarios)
   │ 1
   │
   ├───< ReferenteAfectivoEntity (Referentes) 1:1 con User
   │        └───< UsmyaEntity (Usmyas) 1:1 Referente – Usmya
   │
   └───< UsmyaEntity (vía CreadoPorUserId) 1:N (Usuario crea muchas Usmyas)
```

#### Espacios, Poblaciones y Actividades

- `EspacioEntity` tiene muchas `ActividadEntity` (1:N):

  - `ActividadEntity.EspacioId` → `EspacioEntity.Id`

- `EspacioEntity` tiene muchas `EspacioPoblacion` (1:N):

  - `EspacioPoblacion.EspacioId` → `EspacioEntity.Id`
  - Índice único para (`EspacioId`, `Poblacion`) para evitar duplicados.

- `EspacioEntity.Coordenadas` se mapea como tipo de valor (owned type) con columnas `Latitud` y `Longitud` en la tabla.

**Diagrama simplificado:**

```text
EspacioEntity (Espacios)
   ├───< ActividadEntity (Actividades)
   │
   └───< EspacioPoblacion (EspacioPoblaciones)
```

#### Actividades y Asistencias

- `ActividadEntity` tiene muchas `AsistenciaEntity` (1:N):

  - `AsistenciaEntity.IdActividad` → `ActividadEntity.Id`

- `AsistenciaEntity` tiene un `UserEntity` (N:1):

  - `AsistenciaEntity.IdUser` → `UserEntity.Id`

- Índice en `AsistenciaEntity` sobre (`IdActividad`, `IdUser`) para evitar duplicados por usuario/actividad.

**Diagrama simplificado:**

```text
ActividadEntity (Actividades)
   └───< AsistenciaEntity (Asistencias)
                   │
                   └────────> UserEntity (Usuarios)
```

#### USMyA y Referentes / Efectores

- `ReferenteUsmyaEntity` relaciona una USMyA con un referente:

  - `ReferenteUsmyaEntity.IdUsmya` → `UsmyaEntity.Id`
  - `ReferenteUsmyaEntity.IdReferente` → `ReferenteAfectivoEntity.Id`
  - Índice único (`IdUsmya`, `IdReferente`) para evitar duplicados.

- `EfectorUsmyaEntity` relaciona una USMyA con un efector (futuro modelo `EfectorEntity`):

  - `EfectorUsmyaEntity.IdUsmya` → `UsmyaEntity.Id`
  - `EfectorUsmyaEntity.IdEfector` → (relación a definir con `EfectorEntity` según TODO en código)
  - Índice único (`IdEfector`, `IdUsmya`).

**Diagrama simplificado:**

```text
UsmyaEntity (Usmyas)
   ├───< ReferenteUsmyaEntity >───> ReferenteAfectivoEntity
   │
   └───< EfectorUsmyaEntity   >───> Efector (futuro)
```

#### Notas de trayectoria

- `NotaTrayectoriaEntity` (no se muestra código aquí, pero se registra como DbSet) suele estar asociada a una USMyA o entidad similar (revisar entidad para detalles exactos), permitiendo registrar notas y seguimientos.

#### Chats y Mensajes

- `ChatEntity` representa una conversación.
- `IntegranteChatEntity` vincula usuarios con chats (N:N):

  - `IntegranteChatEntity.ChatId` → `ChatEntity.Id`
  - `IntegranteChatEntity.UserId` → `UserEntity.Id`

- `MensajeEntity` pertenece a un `ChatEntity` y a un `UserEntity` emisor:

  - `MensajeEntity.ChatId` → `ChatEntity.Id`
  - `MensajeEntity.UserId` → `UserEntity.Id`

**Diagrama simplificado:**

```text
ChatEntity (Chats)
   ├───< IntegranteChatEntity (IntegrantesChat) >───> UserEntity
   │
   └───< MensajeEntity (Mensajes) >───> UserEntity (autor del mensaje)
```

---

## 3. Autenticación y seguridad

La API usa **JWT Bearer** para autenticación:

- Los tokens se envían en el header `Authorization: Bearer {token}`
- Configuración vía variables de entorno o `appsettings.json`
- Ver archivo `.env.example` para referencia de variables requeridas

---

## 3.1. Especificación de la API - Tabla de Endpoints

A continuación se documenta la API completa con todos los endpoints disponibles:

### 📋 Usuarios y Autenticación

| Endpoint | Método | Descripción | Request Body | Roles Permitidos | Notas |
|----------|--------|-------------|--------------|------------------|-------|
| `/api/users/register/agente` | POST | Registra un nuevo Agente | `RegisterAgenteDto` | Público | Requiere aprobación |
| `/api/users/register/efector` | POST | Registra un nuevo Efector | `RegisterEfectorDto` | Público | Requiere aprobación |
| `/api/users/register/referente` | POST | Registra un Referente Afectivo | `RegisterReferenteDto` | Público | Requiere aprobación |
| `/api/users/register/referente-usmya` | POST | Registra Referente + USMyA juntos | `ReferenteUsmyaRegistrationDto` | Público | Operación atómica |
| `/api/users/register/usmya` | POST | Registra un usuario USMyA | `RegisterUsmyaDto` | Público | - |
| `/api/users/verify` | POST | Verifica cuenta con código | `VerifyDto` | Público | - |
| `/api/users/login` | POST | Autenticación de usuario | `LoginDto` | Público | Retorna JWT token |
| `/api/users/all` | GET | Lista todos los usuarios | - | Admin | - |
| `/api/users/assign-role` | POST | Asigna rol a usuario | `AssignRoleDto` | Admin | - |
| `/api/users/{id}` | DELETE | Elimina usuario por ID | - | Admin | - |
| `/api/users/profile` | GET | Obtiene perfil del usuario autenticado | - | Autenticado | - |
| `/api/users/profile/update` | PUT | Actualiza perfil del usuario | `UpdateProfileDto` | Autenticado | Campos según rol |

### 🏢 Espacios

| Endpoint | Método | Descripción | Request Body | Roles Permitidos | Notas |
|----------|--------|-------------|--------------|------------------|-------|
| `/api/espacios` | GET | Lista todos los espacios | - | Todos | - |
| `/api/espacios/{id}` | GET | Obtiene espacio por ID | - | Todos | - |
| `/api/espacios` | POST | Crea nuevo espacio | `CreateEspacioDto` | Agente, Admin | - |
| `/api/espacios/{id}` | PUT | Actualiza espacio | `UpdateEspacioDto` | Agente, Admin | Actualización parcial |
| `/api/espacios/{id}?force=true` | DELETE | Elimina espacio | - | Admin | `force=true` elimina actividades |

### 📅 Actividades

| Endpoint | Método | Descripción | Request Body | Roles Permitidos | Notas |
|----------|--------|-------------|--------------|------------------|-------|
| `/api/actividades` | GET | Lista todas las actividades | - | Todos | - |
| `/api/actividades/{id}` | GET | Obtiene actividad por ID | - | Todos | - |
| `/api/actividades/espacio/{espacioId}` | GET | Actividades de un espacio | - | Todos | - |
| `/api/actividades` | POST | Crea nueva actividad | `CreateActividadDto` | Agente, Admin | - |
| `/api/actividades/{id}` | PUT | Actualiza actividad | `UpdateActividadDto` | Agente, Admin | Actualización parcial |
| `/api/actividades/{id}` | DELETE | Elimina actividad | - | Admin | - |

### ✅ Asistencias

| Endpoint | Método | Descripción | Request Body | Roles Permitidos | Notas |
|----------|--------|-------------|--------------|------------------|-------|
| `/api/asistencias` | GET | Lista todas las asistencias | - | Todos | - |
| `/api/asistencias/{id}` | GET | Obtiene asistencia por ID | - | Todos | - |
| `/api/asistencias/actividad/{actividadId}` | GET | Asistencias de una actividad | - | Todos | - |
| `/api/asistencias/user/{userId}` | GET | Asistencias de un usuario | - | Todos | - |
| `/api/asistencias` | POST | Registra nueva asistencia | `CreateAsistenciaDto` | Agente, Admin | - |
| `/api/asistencias/{id}` | PUT | Actualiza asistencia | `UpdateAsistenciaDto` | Agente, Admin | Cambiar estado |
| `/api/asistencias/{id}` | DELETE | Elimina asistencia | - | Admin | - |

### 💬 Chats

| Endpoint | Método | Descripción | Request Body | Roles Permitidos | Notas |
|----------|--------|-------------|--------------|------------------|-------|
| `/api/chats` | GET | Lista todos los chats | - | Todos | - |
| `/api/chats/{id}` | GET | Obtiene chat por ID | - | Todos | - |
| `/api/chats/usmya/{usmyaId}` | GET | Chats de una USMyA | - | Todos | - |
| `/api/chats/tipo/{tipo}` | GET | Chats por tipo (general/tratante) | - | Todos | - |
| `/api/chats/existe/{usmyaId}?tipo={tipo}` | GET | Verifica si existe chat | - | Todos | Evita duplicados |
| `/api/chats` | POST | Crea nuevo chat | `ChatRequest` | Agente, Admin | - |
| `/api/chats/{id}` | PUT | Actualiza chat | `ChatPartialRequest` | Agente, Admin | - |
| `/api/chats/{id}` | DELETE | Elimina chat | - | Admin | - |

### 📨 Mensajes

| Endpoint | Método | Descripción | Request Body | Roles Permitidos | Notas |
|----------|--------|-------------|--------------|------------------|-------|
| `/api/mensajes` | GET | Lista todos los mensajes | - | Todos | - |
| `/api/mensajes/{id}` | GET | Obtiene mensaje por ID | - | Todos | - |
| `/api/mensajes/chat/{chatId}` | GET | Mensajes de un chat | - | Todos | Ordenados por fecha |
| `/api/mensajes/emisor/{emisorId}` | GET | Mensajes de un emisor | - | Todos | - |
| `/api/mensajes/recientes/{chatId}?limit=10` | GET | Últimos N mensajes de un chat | - | Todos | Default: 10 |
| `/api/mensajes` | POST | Envía nuevo mensaje | `MensajeRequest` | Autenticado | - |
| `/api/mensajes/{id}` | PUT | Actualiza mensaje | `MensajePartialRequest` | Autor, Admin | Solo autor o admin |
| `/api/mensajes/{id}` | DELETE | Elimina mensaje | - | Autor, Admin | - |

### 👥 Integrantes de Chat

| Endpoint | Método | Descripción | Request Body | Roles Permitidos | Notas |
|----------|--------|-------------|--------------|------------------|-------|
| `/api/integrantes-chat` | GET | Lista todos los integrantes | - | Todos | - |
| `/api/integrantes-chat/{id}` | GET | Obtiene integrante por ID | - | Todos | - |
| `/api/integrantes-chat/chat/{chatId}` | GET | Integrantes de un chat | - | Todos | - |
| `/api/integrantes-chat/usuario/{userId}` | GET | Chats de un usuario | - | Todos | - |
| `/api/integrantes-chat` | POST | Agrega integrante a chat | `IntegranteChatRequest` | Agente, Admin | - |
| `/api/integrantes-chat/{id}` | DELETE | Elimina integrante de chat | - | Admin | - |

### 📝 Notas de Trayectoria

| Endpoint | Método | Descripción | Request Body | Roles Permitidos | Notas |
|----------|--------|-------------|--------------|------------------|-------|
| `/api/notas-trayectoria` | GET | Lista todas las notas | - | Todos | - |
| `/api/notas-trayectoria/{id}` | GET | Obtiene nota por ID | - | Todos | - |
| `/api/notas-trayectoria/usmya/{usmyaId}` | GET | Notas de una USMyA | - | Todos | - |
| `/api/notas-trayectoria/actor/{actorId}` | GET | Notas de un actor | - | Todos | - |
| `/api/notas-trayectoria/recientes/{usmyaId}?limit=5` | GET | Últimas N notas | - | Todos | Default: 5 |
| `/api/notas-trayectoria/rango-fechas/{usmyaId}?startDate=YYYY-MM-DD&endDate=YYYY-MM-DD` | GET | Notas por rango de fechas | - | Todos | Formato ISO |
| `/api/notas-trayectoria` | POST | Crea nueva nota | `NotaTrayectoriaRequest` | Agente, Efector, Admin | - |
| `/api/notas-trayectoria/{id}` | PUT | Actualiza nota | `NotaTrayectoriaPartialRequest` | Autor, Admin | - |
| `/api/notas-trayectoria/{id}` | DELETE | Elimina nota | - | Admin | - |

### 🔗 Referentes USMyA (Relaciones)

| Endpoint | Método | Descripción | Request Body | Roles Permitidos | Notas |
|----------|--------|-------------|--------------|------------------|-------|
| `/api/referente-usmya` | GET | Lista todas las relaciones | - | Todos | - |
| `/api/referente-usmya/{id}` | GET | Obtiene relación por ID | - | Todos | - |
| `/api/referente-usmya/usmya/{usmyaId}` | GET | Referentes de una USMyA | - | Todos | - |
| `/api/referente-usmya/referente/{referenteId}` | GET | USMyAs de un referente | - | Todos | - |
| `/api/referente-usmya` | POST | Crea nueva relación | `ReferenteUsmyaDto` | Agente, Admin | Evita duplicados |
| `/api/referente-usmya/{id}` | DELETE | Elimina relación | - | Admin | - |

### 🏥 Efectores USMyA (Relaciones)

| Endpoint | Método | Descripción | Request Body | Roles Permitidos | Notas |
|----------|--------|-------------|--------------|------------------|-------|
| `/api/efector-usmya` | GET | Lista todas las relaciones | - | Todos | - |
| `/api/efector-usmya/{id}` | GET | Obtiene relación por ID | - | Todos | - |
| `/api/efector-usmya/usmya/{usmyaId}` | GET | Efectores de una USMyA | - | Todos | - |
| `/api/efector-usmya/efector/{efectorId}` | GET | USMyAs de un efector | - | Todos | - |
| `/api/efector-usmya` | POST | Crea nueva relación | `EfectorUsmyaDto` | Agente, Admin | Evita duplicados |
| `/api/efector-usmya/{id}` | DELETE | Elimina relación | - | Admin | - |

### 📊 Convenciones de la API

**Códigos de respuesta HTTP :**
- `200 OK` - Operación exitosa (GET, PUT)
- `201 Created` - Recurso creado exitosamente (POST)
- `204 No Content` - Eliminación exitosa (DELETE)
- `400 Bad Request` - Error de validación o datos inválidos
- `401 Unauthorized` - No autenticado (falta token JWT)
- `403 Forbidden` - No autorizado (sin permisos de rol)
- `404 Not Found` - Recurso no encontrado
- `409 Conflict` - Conflicto (ej. duplicado)
- `500 Internal Server Error` - Error del servidor

**Autenticación:**
- Endpoints públicos: registro, login, verify
- Endpoints protegidos: requieren header `Authorization: Bearer {token}`

**Paginación:** 
- Actualmente no implementada, retorna todos los resultados
- Recomendación: Implementar `?page=1&limit=20` en endpoints de listado

---

A continuación se muestran capturas de la interfaz Swagger integrada en la API:

![Swagger Overview 1](./imagenes/swagger1.jpg)
*Vista general de los endpoints disponibles en Swagger*

![Swagger Overview 2](./imagenes/swagger2.jpg)
*Endpoints de autenticación y gestión de usuarios*

![Swagger Overview 3](./imagenes/swagger3.jpg)
*Endpoints de gestión de espacios y actividades*

![Swagger Overview 4](./imagenes/swagger4.jpg)
*Endpoints de gestión de asistencias*

![Swagger Overview 5](./imagenes/swagger5.jpg)
*Endpoints de chats y mensajería*

![Swagger Overview 6](./imagenes/swagger6.jpg)
*Endpoints de USMyA y referentes*

![Swagger Overview 7](./imagenes/swagger7.jpg)
*Schemas y modelos de datos*

![Swagger Success Response](./imagenes/swagger200.jpg)
*Ejemplo de respuesta exitosa (200) en Swagger*

---

## 4. Configuración de base de datos

### 4.1. Configuración con Variables de Entorno (Recomendado)

La aplicación prioriza **variables de entorno** sobre valores en `appsettings.json` para mayor seguridad.

**Variables de entorno soportadas:**

```bash
# Base de datos
DB_SERVER=localhost
DB_PORT=3306
DB_NAME=mappdb
DB_USER=mappuser
DB_PASSWORD=your_secure_password

# JWT
JWT_SECRET_KEY=your_secure_key_min_32_chars
JWT_ISSUER=mapp-issuer
JWT_AUDIENCE=mapp-audience

# ASP.NET Core
ASPNETCORE_ENVIRONMENT=Development
ConnectionStrings__DefaultConnection="Server=localhost;Port=3306;Database=mappdb;User=mappuser;Password=yourpass;"
```

### 4.2. Archivo appsettings.json (Solo valores por defecto)

**IMPORTANTE:** El archivo `appsettings.json` en el repositorio contiene valores de ejemplo. **NUNCA** commitear credenciales reales.

Archivo de referencia en `mapp/appsettings.json.example`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=3306;Database=mappdb;User=mappuser;Password=CHANGE_ME;"
  },
  "Jwt": {
    "Issuer": "mapp-issuer",
    "Audience": "mapp-audience",
    "Key": "CHANGE_THIS_TO_A_SECURE_RANDOM_KEY_AT_LEAST_32_CHARACTERS_LONG",
    "TokenName": "mapp",
    "ExpireHours": 24
  }
}
```

### 4.3. Configuración de EF Core

La cadena de conexión se lee desde `appsettings.json` o variables de entorno. En Docker se usa `ConnectionStrings__DefaultConnection` para apuntar al contenedor.

---

## 5. Levantar todo con Docker (API + MySQL)

Esta es la forma recomendada de levantar el proyecto sin tener que ejecutar migraciones manualmente.

### 5.1. Requisitos previos

- **Docker** y **Docker Compose** instalados.
- Puerto `8080` libre en tu máquina (para la API).
- Puerto `3306` libre (para MySQL) o ajusta los puertos en `docker-compose.yml`.

### 5.2. Archivos Docker relevantes

#### `Dockerfile`

Ubicado en la raíz del repo (`mapp/Dockerfile`).

Resumen de acciones:

1. Usa `mcr.microsoft.com/dotnet/sdk:8.0` para restaurar, compilar y publicar el proyecto `mapp/mapp.csproj`.
2. Publica en `/app/publish` en la imagen de build.
3. Usa `mcr.microsoft.com/dotnet/aspnet:8.0` como imagen final.
4. Copia los artefactos publicados a `/app`.
5. Expone el puerto `8080`.
6. Ejecuta `dotnet mapp.dll`.

#### `docker-compose.yml`

Ubicado también en la raíz (`mapp/docker-compose.yml`). Define:

- Servicio `db` (MySQL 8.0):
  - Usuario: `mappuser`
  - Password: `mapppassword`
  - Base: `mappdb`
  - Monta volumen `db_data` para persistencia.

- Servicio `api` (MAPP API):
  - `build: .` → construye desde el `Dockerfile`.
  - Depende de `db`.
  - Expone `8080:8080`.
  - Define `ConnectionStrings__DefaultConnection` apuntando a `Server=db;Port=3306;Database=mappdb;User=mappuser;Password=mapppassword;`.

### 5.3. Migraciones automáticas

Las migraciones de EF Core se aplican automáticamente al iniciar la API.

### 5.4. Comandos para levantar todo con Docker

Desde la raíz del proyecto (`mapp/`):

```bash
# Construir las imágenes (opcionalmente se hace implícito en el up)
docker compose build

# Levantar todo en segundo plano
docker compose up -d
```

![Docker Compose Up](./imagenes/compose_up.jpg)
*Ejecución del comando docker compose up -d*

![Docker Containers](./imagenes/cotenedores_docker.jpg)
*Contenedores Docker en ejecución (API + MySQL)*

Servicios resultantes:

- API: `http://localhost:8080`
- Swagger (si `ASPNETCORE_ENVIRONMENT=Development`): `http://localhost:8080/swagger`
- MySQL expuesto en tu host: `localhost:3306` (usuario `mappuser`, password `mapppassword`).

Para ver logs:

```bash
docker compose logs -f api
```

Para detener los servicios:

```bash
docker compose down
```

> Nota: Puedes añadir `-v` a `docker compose down -v` si quieres borrar también el volumen `db_data` y empezar con una base de datos limpia.

---

## 6. Ejecutar el proyecto localmente (sin Docker)

### 6.1. Requisitos previos

- **.NET SDK 8.0**
- **MySQL 8.x** instalado localmente
- Cadena de conexión válida en `mapp/appsettings.json` (por defecto apunta a `localhost:3306`).

### 6.2. Pasos

1. Crear la base de datos y usuario en MySQL (si no existen):

   ```sql
   CREATE DATABASE mappdb CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
   CREATE USER 'mappuser'@'%' IDENTIFIED BY 'mapppassword';
   GRANT ALL PRIVILEGES ON mappdb.* TO 'mappuser'@'%';
   FLUSH PRIVILEGES;
   ```

2. Asegurarse de que la cadena de conexión en `appsettings.json` coincide con el usuario/contraseña.

3. Ejecutar migraciones (en local puedes hacerlo manual si quieres):

   ```bash
   cd mapp
   dotnet ef database update
   ```

   > En tiempo de ejecución, la API también intentará aplicar migraciones (como en Docker), por lo que este paso es opcional si prefieres que se apliquen en el primer arranque.

4. Ejecutar la API:

   ```bash
   cd mapp
   dotnet run
   ```

5. Abrir en el navegador:

   - `https://localhost:5001` (o el puerto HTTPS que muestre la consola)
   - Swagger: `/swagger` (si está en entorno Development)

---

## 7. Tests

El proyecto incluye una suite completa de **121 tests unitarios** que cubren los servicios principales de la aplicación.

### 7.1. Cobertura de Tests

**Tests por servicio:**
- ✅ ActividadServiceTests: 17 tests
- ✅ AsistenciaServiceTests: 17 tests
- ✅ EspacioServiceTests: 15 tests
- ✅ EfectorUsmyaServiceTests: 15 tests
- ✅ ReferenteUsmyaServiceTests: 22 tests
- ✅ ChatServiceTests: 9 tests
- ✅ MensajesServiceTests: 8 tests
- ✅ IntegrantesChatServiceTests: 10 tests
- ✅ NotaTrayectoriaServiceTests: 8 tests

**Total: 121 tests unitarios** ✅

### 7.2. Ejecutar tests

Desde la raíz del repositorio:

```bash
# Ejecutar todos los tests
dotnet test

# Ejecutar tests con reporte detallado
dotnet test --logger "console;verbosity=detailed"

# Ejecutar tests de un archivo específico
dotnet test --filter "FullyQualifiedName~ActividadServiceTests"
```

![All Unit Tests](./imagenes/all_unit_test.jpg)
*Ejecución de todos los tests unitarios (121 tests pasando)*

![Example Test](./imagenes/example_test.jpg)
*Ejemplo de un test individual ejecutándose*

![Detailed Test Output](./imagenes/more_detailed_test.jpg)
*Salida detallada de la ejecución de tests*

Esto construirá las soluciones y ejecutará todos los tests definidos en `unit-test/unit-test.csproj`.

### 7.3. Framework de Tests

- **xUnit** como framework de testing
- **Entity Framework Core InMemory** para base de datos en memoria
- Tests aislados con bases de datos únicas por clase de test
- Cobertura de escenarios: casos exitosos, errores, validaciones, edge cases

---

## 8. CI/CD Pipeline

El proyecto cuenta con un pipeline de CI/CD automatizado usando **GitHub Actions**.

### 8.1. Configuración del Pipeline

**Archivo:** `.github/workflows/dotnet-ci.yml`

**Triggers:**
- Push a ramas `main` y `develop`
- Pull requests a ramas `main` y `develop`

**Jobs ejecutados:**
1. ✅ Checkout del código
2. ✅ Setup .NET 8.0
3. ✅ Restore de dependencias
4. ✅ Build en modo Release
5. ✅ Ejecución de 121 tests unitarios
6. ✅ Publicación de resultados de tests

### 8.2. Estado del Pipeline

Puedes ver el estado actual del pipeline en la pestaña **Actions** del repositorio de GitHub, o mediante el badge en la parte superior de este README.

### 8.3. Beneficios

- **Validación automática** de cada commit y pull request
- **Detección temprana** de errores y regresiones
- **Reporte visual** de resultados de tests
- **Integración continua** con el flujo de desarrollo

---

## 9. Extender el proyecto

Algunas ideas para extender el backend:

- **Agregar entidad EfectorEntity** y completar la relación en `EfectorUsmyaEntity` (actualmente tiene un TODO en `ApplicationDbContext`).
- **Más validaciones** en DTOs y servicios para reglas de negocio específicas.
- **Paginación, filtros y ordenamiento** en endpoints de listados.
- **Logs y métricas** con herramientas como Serilog o Prometheus.
- **Autorización por rol y políticas** más finas (por ejemplo, solo ciertos roles pueden crear USMyA o modificar espacios).
- **Aumentar cobertura de tests** para controllers y DTOs.

---

## 10. Resumen rápido

- 🚀 Backend MAPP es una API ASP.NET Core 8 con EF Core + MySQL
- ✅ **121 tests unitarios** con cobertura de servicios principales
- 🔄 **CI/CD Pipeline** automatizado con GitHub Actions
- 📊 **Diagrama ER** completo de la base de datos
- 🏗️ **Clean Architecture** con capas bien definidas
- 🔐 **Seguridad:** Autenticación JWT, variables de entorno, sin secretos en repo
- 📋 **API completa:** 60+ endpoints documentados
- 🐳 Con Docker: solo necesitas `docker compose up -d` para levantar **API + MySQL + migraciones** automáticamente
- 💻 En local: configura MySQL, ejecuta (opcionalmente) `dotnet ef database update` y corre `dotnet run`
- 📝 Documentación Swagger/OpenAPI integrada

---

## 11. Guía de Contribución y Convenciones

### Convenciones de Commits

Utilizamos **Conventional Commits**:

```
<tipo>: <descripción>
```

**Tipos:** `feat`, `fix`, `docs`, `refactor`, `test`, `chore`

**Ejemplo:** `feat: implementa login con JWT`

### Estándares de Código

El proyecto incluye `.editorconfig` con reglas de formateo para C#.

---

## 12. Seguridad y Buenas Prácticas

### IMPORTANTE: NO Commitear Secretos

- Usar variables de entorno o User Secrets para credenciales
- NUNCA commitear archivos `.env` o `appsettings.json` con datos reales
- Usar claves JWT de mínimo 256 bits (32 caracteres)

### Configuración de Secretos

Ver archivo `.env.example` para referencia de variables de entorno requeridas.


---

---

Este README sirve como guía de referencia para desarrollo, despliegue y comprensión del modelo de datos del proyecto MAPP API.

---

# Back End - Grupo Aldeas
## Quality ISAD - Instituto Superior "Cura Brochero"

### Contexto Académico
* **Materia :** Prácticas Profesionalizantes 2
* **Docente :** Ingeniera Karina Salto
* **Coordinador de la Carrera :** David Martinez
* **Desarrollador :** Jordan Isaac (Grupo Aldeas)

---
**Última actualización:** Diciembre 2025
