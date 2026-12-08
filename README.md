# 🛠️ TechServiceSolution

Sistema multiplataforma en **Clean Architecture (.NET 10 + Kotlin)** para la gestión de órdenes de reparación, control de inventario, punto de venta (POS), entregas con garantía y notificaciones en tiempo real con **SignalR**, acompañado de clientes **Blazor WebAssembly**, **Windows Forms** y **Android (Kotlin)**.

![.NET](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![Blazor WASM](https://img.shields.io/badge/Blazor-WebAssembly-512BD4?logo=blazor&logoColor=white)
![Windows Forms](https://img.shields.io/badge/Desktop-Windows%20Forms-0078D4?logo=windows&logoColor=white)
![Android Kotlin](https://img.shields.io/badge/Android-Kotlin%20%2B%20Compose-3DDC84?logo=android&logoColor=white)
![SignalR](https://img.shields.io/badge/Real--Time-SignalR-10B981)
![Azure SQL](https://img.shields.io/badge/Azure-SQL%20Database-0078D4?logo=microsoftazure&logoColor=white)
![Build Solution](https://github.com/MarielaGarciaTejada/TechServiceSolution/actions/workflows/dotnet.yml/badge.svg)
[![Quality gate status](https://sonarcloud.io/api/project_badges/measure?project=TesisEnel_UASD_TechServiceSolution_2026_03&metric=alert_status)](https://sonarcloud.io/summary/new_code?id=TesisEnel_UASD_TechServiceSolution_2026_03)

---

## 👥 Integrantes

- **Mariela García Tejada**
- **Luis Enmanuel Burgos Rosa**

---

## 📖 Descripción

`TechServiceSolution` centraliza toda la operación de un taller de reparación electrónica y tienda de accesorios:

| Módulo | Descripción |
|---|---|
| 📋 **Órdenes de Reparación** | Recepción de equipos en WinForms y Blazor con checklist físico, código de tracking (`TS-XXXX-XXXX`), asignación de técnico por especialidad y cambio de estado en tiempo real |
| 📱 **App Móvil Técnicos (Android)** | Inicio de sesión de técnicos, listado filtrado de órdenes asignadas, actualización de estado en mesa y chat/historial en vivo con el cliente vía SignalR |
| 📡 **Seguimiento en Vivo** | Consulta pública por tracking en Blazor con progreso por etapas, aprobación de repuestos y reparación, e interacción en chat en vivo vía SignalR |
| 🛒 **Punto de Venta (POS)** | Facturación de accesorios y tarifas con cálculo de subtotal, ITBIS (18%) y métodos de pago |
| 🛡️ **Entregas y Garantías** | Cierre y cobro final de órdenes reparadas con emisión automática de garantía y vencimiento |
| 📊 **Dashboard Consolidado** | Indicadores en tiempo real en WinForms y Blazor: órdenes activas, equipos reparados, clientes, alertas de stock bajo e **Ingresos Totales** (Ventas POS + Entregas/Reparaciones) |
| 📦 **Catálogo e Inventario** | Gestión de accesorios, repuestos internos, tarifas de servicio y alertas de stock bajo |
| 👨‍🔧 **Clientes, Técnicos y Usuarios** | Administración CRUD de clientes, técnicos con comisión/especialidad y cuentas por rol (`Admin`, `Vendedor`, `Tecnico`) vinculadas a cada técnico |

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
├── docs/capturas/                      # Capturas de pantalla y evidencias de pruebas e integración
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
- **Pruebas (80 tests automatizados):**
  - `.NET`: xUnit + `Microsoft.EntityFrameworkCore.Sqlite` (**54 pruebas** en memoria)
  - `Android`: JUnit 4 + `kotlinx-coroutines-test` (**26 pruebas** unitarias)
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
3. **Detalle y Cambio de Estado:** ficha técnica del equipo (`GET api/OrdenesReparacion/{id}`), repuestos asignados y cambio de etapa (`PUT api/OrdenesReparacion/{id}/estado`) sincronizado en vivo.
4. **Chat / Historial de la Orden:** historial persistido (`api/HistorialOrdenEventos`) y mensajería en tiempo real con el cliente Blazor mediante SignalR (`Orden-{codigoTracking}`).

---

## 📸 Evidencias de Interfaz e Integración (WinForms · Android · Blazor)

Las siguientes capturas documentan la interfaz de los tres clientes y una **prueba real de punta a punta** sobre la orden **`TS-2026-4094`** (*Sony PlayStation 5 Slim* — Cliente: *Mercede Tejada* — Técnico asignado: *Jorge Pereira*), verificando la sincronización en vivo por **SignalR** y **Azure SQL Database**.

### 1. Portales de Inicio, Autenticación y Menús por Rol

| 🌐 Portal Público del Cliente (Blazor) | 🛡️ Panel Administrativo (Blazor) |
|---|---|
| <img src="docs/capturas/0_Inicio_Del_Cliente_Blazor.png" width="480" alt="Inicio Cliente Blazor" /> | <img src="docs/capturas/1_Inicio_Admin_Blazor.png" width="480" alt="Inicio Admin Blazor" /> |

| 💻 Inicio de Sesión (WinForms) | 📱 Inicio de Sesión Técnico (Android) |
|---|---|
| <img src="docs/capturas/0_Login_Winforms.png" width="520" alt="Login WinForms" /> | <img src="docs/capturas/0_Login_App_Android.jpeg" width="230" alt="Login App Android" /> |

| 🧑‍💼 Menú Administrador (WinForms) | 🧾 Menú Vendedor / Técnico (WinForms) |
|---|---|
| <img src="docs/capturas/Menu_Admin_Windows.png" width="480" alt="Menú Admin WinForms" /> | <img src="docs/capturas/Menu_Vendedor_Windows.png" width="480" alt="Menú Vendedor WinForms" /> |

<details>
<summary><strong>👥 Ver gestión de Usuarios y Roles vinculados a Técnicos (WinForms)</strong></summary>
<br />
<img src="docs/capturas/1_Usuarios_Winforms.png" width="760" alt="Gestión de Usuarios en WinForms" />
</details>

---

### 2. Flujo Completo en Tiempo Real (`TS-2026-4094`)

#### Paso 1 — Recepción en WinForms y aparición inmediata en Android
La orden se registra desde **WinForms (`Recepción`)** filtrando y asignando al técnico por especialidad (*Consola → Jorge Pereira*), y aparece de inmediato en **Mis Órdenes** del técnico en la app **Android**.

| 💻 Recepción de Orden (WinForms) | 📱 Mis Órdenes del Técnico (Android) |
|---|---|
| <img src="docs/capturas/2_Recepcion_Winforms.png" width="540" alt="Recepción de Orden en WinForms" /> | <img src="docs/capturas/2_Mis_Ordenes_Android.jpeg" width="230" alt="Mis Órdenes en Android" /> |

---

#### Paso 2 — Seguimiento en Blazor y asignación de repuesto en WinForms
El cliente consulta **`TS-2026-4094`** en **Blazor (`/tracking`)** con conexión activa **SignalR**, y desde **WinForms (`Orden Repuestos`)** se asigna el repuesto *Puerto HDMI OEM PlayStation 5* (`RD$ 2,500.00`) en estado `PendienteCliente`.

| 🌐 Seguimiento Inicial Conectado en Vivo (Blazor) | 💻 Asignación de Repuesto `PendienteCliente` (WinForms) |
|---|---|
| <img src="docs/capturas/3_Tracking_Inicio_Blazor.png" width="480" alt="Seguimiento Inicial en Blazor" /> | <img src="docs/capturas/5_Orden_Repuestos_Winforms.png" width="480" alt="Orden Repuestos en WinForms" /> |

---

#### Paso 3 — Solicitud de aprobación y Chat en Vivo (Android ↔ Blazor)
El técnico visualiza el repuesto en Android, actualiza la orden a *Esperando Aprobación del Cliente* y escribe al cliente por el chat en vivo. En **Blazor**, el cliente recibe el mensaje al instante y aprueba el repuesto (`RD$ 2,500.00`), quedando registrado y visible en ambos clientes.

| 📱 Detalle y Estado *Esperando Aprobación* (Android) | 🌐 Mensaje del Técnico y Botón *Aprobar* (Blazor) |
|---|---|
| <img src="docs/capturas/3_Detalle_Orden_Esperando_Aprobacion_Android.jpeg" width="230" alt="Detalle Esperando Aprobación Android" /> | <img src="docs/capturas/4_Esperando_Aprobacion_Blazor.png" width="540" alt="Esperando Aprobación Blazor" /> |

| 🌐 Repuesto Aprobado y Aviso en Chat (Blazor) | 📱 Respuesta del Cliente en Vivo (Android) |
|---|---|
| <img src="docs/capturas/6_Aprobacion_Blazor.png" width="540" alt="Aprobación del Cliente en Blazor" /> | <img src="docs/capturas/4_Chat_1_Android.jpeg" width="230" alt="Chat en Vivo Android 1" /> |

---

#### Paso 4 — Inicio de reparación (`CambioPieza`) sincronizado en vivo
Tras recibir la aprobación, el técnico cambia el estado a *Cambio de Pieza / En Reparación* y confirma en el chat desde **Android**; **Blazor** actualiza automáticamente el estado y la conversación por SignalR.

| 📱 Cambio de Estado a *Cambio de Pieza* (Android) | 📱 Confirmación en Chat (Android) |
|---|---|
| <img src="docs/capturas/5_Estado_Reparando_Android.jpeg" width="230" alt="Estado Cambio de Pieza Android" /> | <img src="docs/capturas/5_Chat_2_Reparando_Android.jpeg" width="230" alt="Chat Reparando Android" /> |

**Vista sincronizada en Blazor (`/tracking`):**

<img src="docs/capturas/7_Reparacion_Blazor.png" width="760" alt="Estado CambioPieza y Chat en Blazor" />

---

#### Paso 5 — Pruebas de calidad y Equipo Reparado (`PruebasEncendido` → `Reparado`)
El técnico avanza la orden por *Pruebas de Encendido y Calidad* hasta *Reparado (Listo para Entrega)*. En **Blazor**, las 4 etapas visuales (`1. Recibido → 2. En Taller → 3. Pruebas → 4. Listo`) se completan en tiempo real.

| 📱 Pruebas de Encendido (Android) | 📱 Reparado / Listo (Android) | 📱 Filtro *Reparado* (Android) |
|---|---|---|
| <img src="docs/capturas/7_Estado_Pruebas_Android.jpeg" width="210" alt="Estado Pruebas Android" /> | <img src="docs/capturas/8_Estado_Listo_Android.jpeg" width="210" alt="Estado Listo Android" /> | <img src="docs/capturas/9_Estado_Reparado_Android.jpeg" width="210" alt="Lista Filtrada Reparado Android" /> |

**Etapas completadas en vivo en Blazor (`/tracking`):**

<img src="docs/capturas/8_Listo_Blazor.png" width="760" alt="Etapas Completadas y Estado Reparado en Blazor" />

---

#### Paso 6 — Entrega, cobro y garantía (WinForms → Blazor y Android)
En **WinForms (`Entregas/Garantías`)** se registra el cobro total (`RD$ 4,000.00`: `RD$ 1,500.00` mano de obra + `RD$ 2,500.00` repuesto) y los días de garantía. La orden pasa automáticamente a **`Entregado`** en **Blazor** y **Android**.

**Registro de Entrega y Garantía en WinForms:**

<img src="docs/capturas/9_Entrega_Garantia_Winforms.png" width="760" alt="Entrega y Garantía en WinForms" />

| 🌐 Estado Final *Entregado* (Blazor) | 📱 Estado Final *Entregado* (Android) |
|---|---|
| <img src="docs/capturas/10_Estado_Entregado_Blazor.png" width="540" alt="Estado Entregado Blazor" /> | <img src="docs/capturas/10_Entregado_Pagado_Android.jpeg" width="230" alt="Estado Entregado Android" /> |

---

#### Paso 7 — Historial completo y Dashboards sincronizados (WinForms ↔ Blazor)
Toda la trazabilidad de eventos queda almacenada en Azure SQL, y los **Dashboards** de escritorio y web reflejan los mismos indicadores y los **Ingresos Totales** consolidados.

**Historial completo de la orden en WinForms (`Historial Y Reportes`):**

<img src="docs/capturas/11_Historial_Orden_Winforms.png" width="760" alt="Historial de Orden en WinForms" />

| 💻 Dashboard General (WinForms) | 🌐 Dashboard General (Blazor) |
|---|---|
| <img src="docs/capturas/12_Dashboard_Winforms.png" width="480" alt="Dashboard WinForms" /> | <img src="docs/capturas/13_Dashboard_Blazor.png" width="480" alt="Dashboard Blazor" /> |

---

### 3. Evidencia de Pruebas Unitarias y Pipeline CI/CD (GitHub Actions)

| 🧪 Pruebas Unitarias .NET — 54/54 Aprobadas (xUnit) | 🤖 Pruebas Unitarias Android — 26/26 Aprobadas (JUnit 4) |
|---|---|
| <img src="docs/capturas/Test_1.png" width="480" alt="Resultados 54 pruebas unitarias .NET en GitHub Actions" /> | <img src="docs/capturas/Test_2_App_Android.png" width="480" alt="Resultados 26 pruebas unitarias Android en GitHub Actions" /> |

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

### 3. Ejecutar pruebas unitarias (80 tests en total)

```bash
# Pruebas unitarias .NET (54 tests)
dotnet test TechServiceSolution.slnx

# Pruebas unitarias Android (26 tests JUnit)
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
  - **`Android` (`ubuntu-latest`):** configura JDK 21, compila `TechService.Android`, ejecuta las 26 pruebas unitarias JUnit (`./gradlew testDebugUnitTest`) y publica `Android JUnit test results`.

- **Calidad de código (SonarCloud):** [Ver análisis público en SonarCloud](https://sonarcloud.io/summary/new_code?id=TesisEnel_UASD_TechServiceSolution_2026_03)

[![Quality gate](https://sonarcloud.io/api/project_badges/quality_gate?project=TesisEnel_UASD_TechServiceSolution_2026_03)](https://sonarcloud.io/summary/new_code?id=TesisEnel_UASD_TechServiceSolution_2026_03)

---

## 🔐 Seguridad

- Ninguna credencial ni archivo `appsettings.json` ni `local.properties` debe subirse al repositorio (protegidos por [`.gitignore`](./.gitignore)).
- En local: usar `appsettings.json` ignorado o `dotnet user-secrets`.
- En Azure: configurar cadenas de conexión y claves exclusivamente en *Configuration → Application settings*.
