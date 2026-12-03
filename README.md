# 🛠️ TechServiceSolution

Sistema multiplataforma en **Clean Architecture (.NET 10 + Kotlin)** para la gestión de órdenes de reparación, control de inventario, punto de venta (POS), entregas con garantía y notificaciones en tiempo real con **SignalR**, acompañado de clientes **Blazor WebAssembly**, **Windows Forms** y **Android (Kotlin + Jetpack Compose)**.

![.NET](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![Blazor WASM](https://img.shields.io/badge/Blazor-WebAssembly-512BD4?logo=blazor&logoColor=white)
![Windows Forms](https://img.shields.io/badge/Desktop-Windows%20Forms-0078D4?logo=windows&logoColor=white)
![Android Kotlin](https://img.shields.io/badge/Android-Kotlin%20%2B%20Compose-3DDC84?logo=android&logoColor=white)
![SignalR](https://img.shields.io/badge/Real--Time-SignalR-10B981)
![Azure SQL](https://img.shields.io/badge/Azure-SQL%20Database-0078D4?logo=microsoftazure&logoColor=white)
![Build Solution](https://github.com/MarielaGarciaTejada/TechServiceSolution/actions/workflows/dotnet.yml/badge.svg)

---

## 👥 Integrantes

- **Mariela García Tejada**
- **Luis Enmanuel Burgos Rosa**

---

## 📖 Descripción

`TechServiceSolution` centraliza toda la operación de un taller de reparación electrónica y tienda de accesorios:

| Módulo | Descripción |
|---|---|
| 📋 **Órdenes de Reparación** | Recepción de equipos, checklist físico, código de tracking (`TS-XXXX-XXXX`), asignación de técnico por especialidad y cambio de estado en tiempo real |
| 📱 **App Móvil Técnicos (Android)** | Inicio de sesión de técnicos, listado filtrado de órdenes asignadas, actualización de estado en mesa y chat/historial en vivo con el cliente vía SignalR |
| 📡 **Seguimiento en Vivo** | Consulta pública por tracking en Blazor con progreso por etapas, aprobación de repuestos y chat en vivo vía SignalR |
| 🛒 **Punto de Venta (POS)** | Facturación de accesorios y tarifas con cálculo de subtotal, ITBIS (18%) y métodos de pago |
| 🛡️ **Entregas y Garantías** | Cierre y cobro final de órdenes reparadas con emisión automática de garantía y vencimiento |
| 📦 **Catálogo e Inventario** | Gestión de accesorios, repuestos internos, tarifas de servicio y alertas de stock bajo |
| 👨‍🔧 **Clientes, Técnicos y Usuarios** | Administración CRUD de clientes, técnicos con comisión/especialidad y cuentas por rol (`Admin`, `Vendedor`, `Tecnico`) |

El acceso a datos se realiza con **Entity Framework Core 10** sobre **Azure SQL Database**, el registro de eventos con **Serilog** y la documentación interactiva de la API con **Scalar**.

---

## 🧱 Estructura del proyecto (Clean Architecture)

```text
TechServiceSolution/
├── TechService.Infrastructure/         # DbContext, DataSeeder y entidades EF Core
├── TechService.Application/            # DTOs y servicios de negocio (IServiceResult)
├── TechService.Api/                    # Web API REST (Controladores, CORS, Serilog, Scalar)
├── TechService.Hub/                    # Microservicio SignalR (/hubs/reparacion)
├── TechService.BlazorClient/           # Cliente web Blazor WebAssembly (portal público + admin)
├── TechService.WinForms/               # Cliente de escritorio Windows Forms (mostrador / caja)
├── TechService.Android/                # Cliente móvil Android (Kotlin + Jetpack Compose + MVVM + SignalR)
├── TechService.Application.UnitTests/  # 54 pruebas unitarias .NET con xUnit y SQLite en memoria
├── .github/workflows/dotnet.yml        # Pipeline CI/CD en GitHub Actions (.NET + Android)
├── TechServiceDB.sql                   # Script SQL de la base de datos
└── TechServiceSolution.slnx            # Solución principal (.NET 10)
```

---

## 🛠️ Tecnologías

- **Backend:** .NET 10, ASP.NET Core Web API, Entity Framework Core 10, Serilog, Scalar OpenAPI
- **Tiempo Real:** ASP.NET Core SignalR (`ReparacionHub`)
- **Cliente Web:** Blazor WebAssembly (.NET 10), Bootstrap 5, Bootstrap Icons
- **Cliente Escritorio:** Windows Forms (`net10.0-windows`)
- **Cliente Móvil:** Android en **Kotlin**, Jetpack Compose (Material 3), MVVM, Retrofit + Gson, Coroutines, Navigation Compose y Microsoft SignalR Java/Android Client
- **Base de Datos:** Azure SQL Database / SQL Server
- **Pruebas:**
  - `.NET`: xUnit + `Microsoft.EntityFrameworkCore.Sqlite` (54 pruebas en memoria)
  - `Android`: JUnit 4 + `kotlinx-coroutines-test` (16 pruebas unitarias)
- **CI/CD:** GitHub Actions (`windows-latest` para .NET + `ubuntu-latest` para Android) → Azure App Service

---

## 🔗 Endpoints principales

Todos los endpoints están bajo `api/[controller]` y consumen/devuelven JSON:

| Recurso | Endpoints disponibles |
|---|---|
| `api/Clientes` | `GET`, `GET {id}`, `POST`, `PUT {id}`, `DELETE {id}` |
| `api/Tecnicos` | `GET`, `GET {id}`, `POST`, `PUT {id}`, `DELETE {id}` |
| `api/Usuarios` | `GET`, `GET roles`, `GET {id}`, `POST`, `POST login`, `PUT {id}`, `DELETE {id}` |
| `api/Catalogo` | `GET`, `GET {id}`, `GET stock-bajo`, `POST`, `PUT {id}`, `DELETE {id}` |
| `api/OrdenesReparacion` | `GET`, `GET {id}`, `GET tracking/{codigo}`, `GET tipos-equipo`, `POST`, `PUT {id}/estado` |
| `api/OrdenRepuestos` | `GET`, `GET {id}`, `GET orden/{ordenId}`, `POST`, `PUT {id}`, `DELETE {id}` |
| `api/HistorialOrdenEventos` | `GET orden/{ordenId}`, `POST`, `DELETE {id}` |
| `api/Ventas` | `GET`, `GET {id}`, `POST` |
| `api/EntregasGarantia` | `GET`, `GET {id}`, `GET orden/{ordenId}`, `POST`, `PUT {id}`, `DELETE {id}` |

La documentación interactiva está disponible en `/scalar/v1` (y la raíz `/` redirige automáticamente allí).

---

## 📱 App Móvil Android (`TechService.Android`)

Enfocada en el técnico de taller, organizada en 4 apartados principales:

1. **Login de Usuario:** autenticación contra `POST api/Usuarios/login` y gestión de sesión (`SessionManager`).
2. **Lista de Órdenes del Técnico:** consumo de `GET api/OrdenesReparacion` filtrado por `tecnicoId`, con buscador y filtros por estado.
3. **Detalle y Cambio de Estado:** ficha técnica del equipo (`GET api/OrdenesReparacion/{id}`) y cambio de etapa (`PUT api/OrdenesReparacion/{id}/estado`) sincronizado en vivo.
4. **Chat / Historial de la Orden:** historial persistido (`api/HistorialOrdenEventos`) y mensajería en tiempo real con el cliente Blazor mediante SignalR (`Orden-{codigoTracking}`).

---

## ⚙️ Configuración y ejecución local

### 📋 Requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download)
- Acceso a Azure SQL Database (o SQL Server / LocalDB local)
- Visual Studio 2022 / VS Code
- Android Studio (con JDK 21) para ejecutar `TechService.Android`

### 1. Clonar y compilar la solución .NET

```bash
git clone https://github.com/MarielaGarciaTejada/TechServiceSolution.git
cd TechServiceSolution
dotnet restore TechServiceSolution.slnx
dotnet build TechServiceSolution.slnx
```

### 2. Base de datos y cadena de conexión (`TechService.Api`)

- Puedes ejecutar [`TechServiceDB.sql`](./TechServiceDB.sql) o dejar que `DataSeeder` siembre los catálogos y datos iniciales al arrancar.
- Crea `TechService.Api/appsettings.json` tomando como base [`TechService.Api/appsettings.Example.json`](./TechService.Api/appsettings.Example.json) y configura tu cadena en `"AzureSqlConnection"` (o usa `dotnet user-secrets`).

### 3. Ejecutar pruebas unitarias (70 tests en total)

```bash
# Pruebas unitarias .NET (54 tests)
dotnet test TechServiceSolution.slnx

# Pruebas unitarias Android (16 tests JUnit)
cd TechService.Android
./gradlew testDebugUnitTest
```

### 4. Ejecutar los servicios y clientes

```bash
# Web API (https://localhost:7055 · Scalar en /scalar/v1)
dotnet run --project TechService.Api/TechService.Api.csproj

# Hub SignalR (/hubs/reparacion)
dotnet run --project TechService.Hub/TechService.Hub.csproj

# Cliente Web Blazor (https://localhost:7183)
dotnet run --project TechService.BlazorClient/TechService.BlazorClient.csproj

# Cliente Escritorio Windows Forms (solo Windows)
dotnet run --project TechService.WinForms/TechService.WinForms.csproj
```

Para la app móvil, abre la carpeta `TechService.Android/` en **Android Studio**, sincroniza Gradle y ejecuta en un emulador o dispositivo físico.

---

## 🌐 CORS y Tiempo Real

- **`TechService.Api`** habilita CORS mediante `TechServiceCorsPolicy` para los orígenes locales y los App Services de producción en Azure.
- **`TechService.Hub`** expone el hub `/hubs/reparacion` para salas por orden (`Orden-{codigoTracking}`), `SalaCaja` y `SalaTecnicos`.

---

## ☁️ Despliegue en Azure y CI/CD

- **API (`TechService.Api`):** Azure App Service (Windows) con `ConnectionStrings__AzureSqlConnection` en *Application Settings*.
- **Hub (`TechService.Hub`):** Azure App Service independiente para SignalR.
- **Cliente Blazor (`TechService.BlazorClient`):** Azure App Service (Windows) con `web.config` para enrutamiento SPA.
- **GitHub Actions ([`.github/workflows/dotnet.yml`](./.github/workflows/dotnet.yml)):** en cada `push` o `pull_request` ejecuta dos jobs en paralelo:
  - **`.NET` (`windows-latest`):** restaura, compila en `Release` los 7 proyectos, ejecuta las 54 pruebas xUnit, corre análisis en SonarCloud y publica `.NET test results`.
  - **`Android` (`ubuntu-latest`):** configura JDK 21, compila `TechService.Android`, ejecuta las pruebas unitarias JUnit (`./gradlew testDebugUnitTest`) y publica `Android JUnit test results`.

---

## 🔐 Seguridad

- Ninguna credencial ni archivo `appsettings.json` ni `local.properties` debe subirse al repositorio (protegidos por [`.gitignore`](./.gitignore)).
- En local: usar `appsettings.json` ignorado o `dotnet user-secrets`.
- En Azure: configurar cadenas de conexión y claves exclusivamente en *Configuration → Application settings*.
