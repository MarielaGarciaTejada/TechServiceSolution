using Microsoft.EntityFrameworkCore;
using TechService.Infrastructure.Models;

namespace TechService.Infrastructure.Data;

/// <summary>
/// Inserta catálogos y datos de prueba si las tablas están vacías.
/// Se ejecuta automáticamente al iniciar la aplicación.
/// </summary>
public static class DataSeeder
{
    public static async Task SeedAsync(TechServiceDbContext db)
    {
        // ── CATÁLOGOS BASE ───────────────────────────────────────────────
        if (!await db.Estados.AnyAsync())
        {
            db.Estados.AddRange(
                new() { Nombre = "Recibido" },
                new() { Nombre = "RevisionPlaca" },
                new() { Nombre = "EsperandoAprobacion" },
                new() { Nombre = "CambioPieza" },
                new() { Nombre = "PruebasEncendido" },
                new() { Nombre = "Reparado" },
                new() { Nombre = "Entregado" }
            );
            await db.SaveChangesAsync();
        }

        if (!await db.Prioridades.AnyAsync())
        {
            db.Prioridades.AddRange(
                new() { Nombre = "Normal" },
                new() { Nombre = "Express24h" },
                new() { Nombre = "Garantia" }
            );
            await db.SaveChangesAsync();
        }

        if (!await db.TiposEquipos.AnyAsync())
        {
            db.TiposEquipos.AddRange(
                new() { Nombre = "Celular" },
                new() { Nombre = "Laptop" },
                new() { Nombre = "Consola" },
                new() { Nombre = "Tablet" },
                new() { Nombre = "Universal" }
            );
            await db.SaveChangesAsync();
        }

        if (!await db.MetodosPagos.AnyAsync())
        {
            db.MetodosPagos.AddRange(
                new() { Nombre = "Efectivo" },
                new() { Nombre = "Tarjeta" },
                new() { Nombre = "Transferencia" }
            );
            await db.SaveChangesAsync();
        }

        if (!await db.EstadosAprobacions.AnyAsync())
        {
            db.EstadosAprobacions.AddRange(
                new() { Nombre = "PendienteCliente" },
                new() { Nombre = "Aprobado" },
                new() { Nombre = "Rechazado" }
            );
            await db.SaveChangesAsync();
        }

        if (!await db.TiposItems.AnyAsync())
        {
            db.TiposItems.AddRange(
                new() { Nombre = "AccesorioPOS" },
                new() { Nombre = "RepuestoInterno" },
                new() { Nombre = "TarifaServicio" }
            );
            await db.SaveChangesAsync();
        }

        // Catálogo de Roles
        if (!await db.Roles.AnyAsync())
        {
            db.Roles.AddRange(
                new() { Nombre = "Admin", Descripcion = "Acceso total al sistema, gestión de usuarios, roles y reportes" },
                new() { Nombre = "Vendedor", Descripcion = "Recepción de equipos en ventanilla, entrega de garantías y facturación POS" },
                new() { Nombre = "Tecnico", Descripcion = "Acceso a la App Android para diagnóstico en mesa y cambio de estados" }
            );
            await db.SaveChangesAsync();
        }

        // ── TÉCNICOS ─────────────────────────────────────────────────────
        if (!await db.Tecnicos.AnyAsync())
        {
            var tecnicos = new List<Tecnico>
            {
                new() { Nombre = "Carlos Mendoza", Especialidad = "Celulares y Microsoldadura", PorcentajeComision = 25, Activo = true },
                new() { Nombre = "Laura Ramirez",  Especialidad = "Laptops y Consolas",         PorcentajeComision = 20, Activo = true },
                new() { Nombre = "Jorge Pereira",  Especialidad = "Consolas",                   PorcentajeComision = 15, Activo = true },
            };
            db.Tecnicos.AddRange(tecnicos);
            await db.SaveChangesAsync();
        }

        // ── USUARIOS (LOGIN WINFORMS Y ANDROID) ──────────────────────────
        if (!await db.Usuarios.AnyAsync())
        {
            var rolAdmin = await db.Roles.FirstAsync(r => r.Nombre == "Admin");
            var rolVendedor = await db.Roles.FirstAsync(r => r.Nombre == "Vendedor");
            var rolTecnico = await db.Roles.FirstAsync(r => r.Nombre == "Tecnico");

            var primerTecnico = await db.Tecnicos.FirstOrDefaultAsync(t => t.Nombre == "Carlos Mendoza");

            db.Usuarios.AddRange(
                new()
                {
                    NombreUsuario = "admin",
                    Contrasena = "admin123",
                    NombreCompleto = "Mariela García",
                    Email = "admin@techservice.com",
                    Telefono = "809-555-0100",
                    RolId = rolAdmin.RolId,
                    TecnicoId = null,
                    Activo = true
                },
                new()
                {
                    NombreUsuario = "vendedor1",
                    Contrasena = "ventas123",
                    NombreCompleto = "Laura Gómez",
                    Email = "caja@techservice.com",
                    Telefono = "809-555-0101",
                    RolId = rolVendedor.RolId,
                    TecnicoId = null,
                    Activo = true
                },
                new()
                {
                    NombreUsuario = "tecnico1",
                    Contrasena = "taller123",
                    NombreCompleto = "Carlos Mendoza",
                    Email = "carlos@techservice.com",
                    Telefono = "809-555-0102",
                    RolId = rolTecnico.RolId,
                    TecnicoId = primerTecnico?.TecnicoId,
                    Activo = true
                }
            );
            await db.SaveChangesAsync();
        }

        // Cargar referencias de catálogos para asociar IDs correctos
        var estadoRecibido = await db.Estados.FirstAsync(e => e.Nombre == "Recibido");
        var estadoRevision = await db.Estados.FirstAsync(e => e.Nombre == "RevisionPlaca");
        var estadoReparado = await db.Estados.FirstAsync(e => e.Nombre == "Reparado");
        var estadoEntregado = await db.Estados.FirstAsync(e => e.Nombre == "Entregado");

        var prioridadNormal = await db.Prioridades.FirstAsync(p => p.Nombre == "Normal");
        var prioridadExpress = await db.Prioridades.FirstAsync(p => p.Nombre == "Express24h");

        var tipoCelular = await db.TiposEquipos.FirstAsync(t => t.Nombre == "Celular");
        var tipoLaptop = await db.TiposEquipos.FirstAsync(t => t.Nombre == "Laptop");
        var tipoConsola = await db.TiposEquipos.FirstAsync(t => t.Nombre == "Consola");
        var tipoUniversal = await db.TiposEquipos.FirstAsync(t => t.Nombre == "Universal");

        var tipoAccesorio = await db.TiposItems.FirstAsync(t => t.Nombre == "AccesorioPOS");
        var tipoRepuesto = await db.TiposItems.FirstAsync(t => t.Nombre == "RepuestoInterno");
        var tipoServicio = await db.TiposItems.FirstAsync(t => t.Nombre == "TarifaServicio");

        var estadoPendiente = await db.EstadosAprobacions.FirstAsync(e => e.Nombre == "PendienteCliente");
        var estadoAprobado = await db.EstadosAprobacions.FirstAsync(e => e.Nombre == "Aprobado");
        var estadoRechazado = await db.EstadosAprobacions.FirstAsync(e => e.Nombre == "Rechazado");

        var metodoEfectivo = await db.MetodosPagos.FirstAsync(m => m.Nombre == "Efectivo");
        var metodoTarjeta = await db.MetodosPagos.FirstAsync(m => m.Nombre == "Tarjeta");
        var metodoTransferencia = await db.MetodosPagos.FirstAsync(m => m.Nombre == "Transferencia");

        var listaTecnicos = await db.Tecnicos.OrderBy(t => t.TecnicoId).ToListAsync();
        var tecnicoCelulares = listaTecnicos.FirstOrDefault(t => t.Nombre == "Carlos Mendoza") ?? listaTecnicos[0];
        var tecnicoLaptops = listaTecnicos.FirstOrDefault(t => t.Nombre == "Laura Ramirez") ?? listaTecnicos[1 % listaTecnicos.Count];
        var tecnicoConsolas = listaTecnicos.FirstOrDefault(t => t.Nombre == "Jorge Pereira") ?? listaTecnicos[2 % listaTecnicos.Count];

        // ── CLIENTES ──────────────────────────────────────────────────────
        if (!await db.Clientes.AnyAsync())
        {
            db.Clientes.AddRange(
                new() { Nombre = "Maria Lopez",   DocumentoIdentidad = "001-1234567-8", Telefono = "809-555-0101", Email = "maria.lopez@email.com" },
                new() { Nombre = "Pedro Garcia",  DocumentoIdentidad = "002-9876543-1", Telefono = "809-555-0202", Email = "pedro.garcia@email.com" },
                new() { Nombre = "Ana Fernandez", DocumentoIdentidad = "003-1111222-3", Telefono = "849-555-0303", Email = "ana.fernandez@email.com" }
            );
            await db.SaveChangesAsync();
        }

        var clientes = await db.Clientes.OrderBy(c => c.ClienteId).ToListAsync();
        var cliente0 = clientes[0];
        var cliente1 = clientes[1 % clientes.Count];
        var cliente2 = clientes[2 % clientes.Count];

        // ── CATÁLOGO DE ITEMS (Precios en RD$) ────────────────────────────
        if (!await db.CatalogoItems.AnyAsync())
        {
            db.CatalogoItems.AddRange(
                new() { CodigoSku = "ACC-CARG-65W",   Nombre = "Cargador Rápido USB-C 65W GaN",       TipoItemId = tipoAccesorio.TipoItemId, TipoEquipoId = tipoUniversal.TipoEquipoId, Precio = 1850.00m, Stock = 15, StockMinimoAlerta = 3 },
                new() { CodigoSku = "ACC-MICA-IP15",  Nombre = "Mica de Vidrio Privacidad iPhone 15", TipoItemId = tipoAccesorio.TipoItemId, TipoEquipoId = tipoCelular.TipoEquipoId,   Precio = 450.00m,  Stock = 2,  StockMinimoAlerta = 5 },
                new() { CodigoSku = "REP-BAT-IP13",   Nombre = "Batería Original iPhone 13",          TipoItemId = tipoRepuesto.TipoItemId,  TipoEquipoId = tipoCelular.TipoEquipoId,   Precio = 3200.00m, Stock = 8,  StockMinimoAlerta = 2 },
                new() { CodigoSku = "REP-HDMI-PS5",   Nombre = "Puerto HDMI OEM PlayStation 5",       TipoItemId = tipoRepuesto.TipoItemId,  TipoEquipoId = tipoConsola.TipoEquipoId,   Precio = 2500.00m, Stock = 10, StockMinimoAlerta = 2 },
                new() { CodigoSku = "SRV-MAN-LAPTOP", Nombre = "Mantenimiento Térmico y Pasta",       TipoItemId = tipoServicio.TipoItemId,  TipoEquipoId = tipoLaptop.TipoEquipoId,    Precio = 1500.00m, Stock = 99, StockMinimoAlerta = 1 },
                new() { CodigoSku = "SRV-MICROSOLD",  Nombre = "Diagnóstico y Reballing de Placa",    TipoItemId = tipoServicio.TipoItemId,  TipoEquipoId = tipoUniversal.TipoEquipoId, Precio = 4500.00m, Stock = 99, StockMinimoAlerta = 1 }
            );
            await db.SaveChangesAsync();
        }

        var items = await db.CatalogoItems.OrderBy(i => i.ItemId).ToListAsync();
        CatalogoItem ObtenerItem(string sku, int fallbackIndex) =>
            items.FirstOrDefault(i => i.CodigoSku == sku) ?? items[fallbackIndex % items.Count];

        var itemCargador = ObtenerItem("ACC-CARG-65W", 0);
        var itemMica = ObtenerItem("ACC-MICA-IP15", 1);
        var itemBateria = ObtenerItem("REP-BAT-IP13", 2);
        var itemHdmi = ObtenerItem("REP-HDMI-PS5", 3);
        var itemMantLaptop = ObtenerItem("SRV-MAN-LAPTOP", 4);
        var itemMicrosold = ObtenerItem("SRV-MICROSOLD", 5);

        // ── ÓRDENES DE REPARACIÓN ─────────────────────────────────────────
        var ordenesSemilla = new List<OrdenesReparacion>
        {
            new()
            {
                CodigoTracking             = "TS-2026-0001",
                ClienteId                  = cliente0.ClienteId,
                TecnicoId                  = tecnicoCelulares.TecnicoId,
                TipoEquipoId               = tipoCelular.TipoEquipoId,
                EstadoId                   = estadoRevision.EstadoId,
                PrioridadId                = prioridadExpress.PrioridadId,
                MarcaModelo                = "iPhone 13 Pro",
                NumeroSerieImei            = "354678901234567",
                PinDesbloqueo              = "1234",
                IngresoEnciende            = true,
                IngresoPantallaRota        = false,
                IngresoMojado              = false,
                IngresoDejaCargador        = true,
                FalloReportado             = "No carga la batería, dura menos de 1 hora.",
                FechaIngreso               = DateTime.UtcNow.AddDays(-3),
                FechaEntregaEstimada       = DateTime.UtcNow.AddDays(2),
                CheckRevisionPlaca         = true,
                CheckCambioPieza           = false,
                CheckPruebasEncendido      = false,
                ObservacionTecnico         = "Batería degradada al 61%. Se recomienda cambio.",
                CostoManoObra              = 1200.00m,
                PresupuestoAprobadoCliente = true,
            },
            new()
            {
                CodigoTracking             = "TS-2026-0002",
                ClienteId                  = cliente1.ClienteId,
                TecnicoId                  = tecnicoLaptops.TecnicoId,
                TipoEquipoId               = tipoLaptop.TipoEquipoId,
                EstadoId                   = estadoRecibido.EstadoId,
                PrioridadId                = prioridadNormal.PrioridadId,
                MarcaModelo                = "Dell Inspiron 15",
                NumeroSerieImei            = "DLLXYZ9988776",
                IngresoEnciende            = false,
                IngresoPantallaRota        = false,
                IngresoMojado              = false,
                IngresoDejaCargador        = false,
                FalloReportado             = "No enciende, posible fallo de memoria o placa.",
                FechaIngreso               = DateTime.UtcNow.AddDays(-1),
                FechaEntregaEstimada       = DateTime.UtcNow.AddDays(5),
                CostoManoObra              = 1500.00m,
                PresupuestoAprobadoCliente = false,
            },
            new()
            {
                CodigoTracking             = "TS-2026-0003",
                ClienteId                  = cliente2.ClienteId,
                TecnicoId                  = tecnicoCelulares.TecnicoId,
                TipoEquipoId               = tipoCelular.TipoEquipoId,
                EstadoId                   = estadoReparado.EstadoId,
                PrioridadId                = prioridadNormal.PrioridadId,
                MarcaModelo                = "Samsung Galaxy S21",
                NumeroSerieImei            = "352099001234568",
                IngresoEnciende            = true,
                IngresoPantallaRota        = true,
                IngresoMojado              = false,
                IngresoDejaCargador        = false,
                FalloReportado             = "Pantalla rota, táctil responde pero no da imagen.",
                FechaIngreso               = DateTime.UtcNow.AddDays(-7),
                FechaEntregaEstimada       = DateTime.UtcNow.AddDays(-1),
                CheckRevisionPlaca         = true,
                CheckCambioPieza           = true,
                CheckPruebasEncendido      = true,
                ObservacionTecnico         = "Pantalla reemplazada exitosamente. Pruebas superadas.",
                CostoManoObra              = 1000.00m,
                PresupuestoAprobadoCliente = true,
            },
            new()
            {
                CodigoTracking             = "TS-2026-0004",
                ClienteId                  = cliente1.ClienteId,
                TecnicoId                  = tecnicoConsolas.TecnicoId,
                TipoEquipoId               = tipoConsola.TipoEquipoId,
                EstadoId                   = estadoRevision.EstadoId,
                PrioridadId                = prioridadNormal.PrioridadId,
                MarcaModelo                = "PlayStation 5 Slim",
                NumeroSerieImei            = "PS5-2026-88441",
                IngresoEnciende            = true,
                IngresoPantallaRota        = false,
                IngresoMojado              = false,
                IngresoDejaCargador        = false,
                FalloReportado             = "Puerto HDMI flojo, no da señal en el televisor.",
                FechaIngreso               = DateTime.UtcNow.AddDays(-2),
                FechaEntregaEstimada       = DateTime.UtcNow.AddDays(3),
                CheckRevisionPlaca         = true,
                CheckCambioPieza           = false,
                CheckPruebasEncendido      = false,
                ObservacionTecnico         = "Se requiere reemplazo de puerto HDMI en placa.",
                CostoManoObra              = 1800.00m,
                PresupuestoAprobadoCliente = true,
            },
            // Órdenes ya entregadas para poblar Entregas y Garantías
            new()
            {
                CodigoTracking             = "TS-2026-0005",
                ClienteId                  = cliente0.ClienteId,
                TecnicoId                  = tecnicoLaptops.TecnicoId,
                TipoEquipoId               = tipoLaptop.TipoEquipoId,
                EstadoId                   = estadoEntregado.EstadoId,
                PrioridadId                = prioridadNormal.PrioridadId,
                MarcaModelo                = "MacBook Air M1",
                NumeroSerieImei            = "C02MBA1202605",
                IngresoEnciende            = true,
                IngresoPantallaRota        = false,
                IngresoMojado              = false,
                IngresoDejaCargador        = true,
                FalloReportado             = "Se calienta mucho y se apaga al usar programas pesados.",
                FechaIngreso               = DateTime.UtcNow.AddDays(-12),
                FechaEntregaEstimada       = DateTime.UtcNow.AddDays(-8),
                CheckRevisionPlaca         = true,
                CheckCambioPieza           = true,
                CheckPruebasEncendido      = true,
                ObservacionTecnico         = "Mantenimiento térmico y cambio de pasta completado.",
                CostoManoObra              = 1500.00m,
                PresupuestoAprobadoCliente = true,
            },
            new()
            {
                CodigoTracking             = "TS-2026-0006",
                ClienteId                  = cliente1.ClienteId,
                TecnicoId                  = tecnicoCelulares.TecnicoId,
                TipoEquipoId               = tipoCelular.TipoEquipoId,
                EstadoId                   = estadoEntregado.EstadoId,
                PrioridadId                = prioridadExpress.PrioridadId,
                MarcaModelo                = "iPhone 14",
                NumeroSerieImei            = "358812009988776",
                IngresoEnciende            = true,
                IngresoPantallaRota        = false,
                IngresoMojado              = false,
                IngresoDejaCargador        = false,
                FalloReportado             = "Batería inflada y reinicios aleatorios.",
                FechaIngreso               = DateTime.UtcNow.AddDays(-10),
                FechaEntregaEstimada       = DateTime.UtcNow.AddDays(-6),
                CheckRevisionPlaca         = true,
                CheckCambioPieza           = true,
                CheckPruebasEncendido      = true,
                ObservacionTecnico         = "Batería nueva instalada y pruebas de carga aprobadas.",
                CostoManoObra              = 1200.00m,
                PresupuestoAprobadoCliente = true,
            },
            new()
            {
                CodigoTracking             = "TS-2026-0007",
                ClienteId                  = cliente2.ClienteId,
                TecnicoId                  = tecnicoConsolas.TecnicoId,
                TipoEquipoId               = tipoConsola.TipoEquipoId,
                EstadoId                   = estadoEntregado.EstadoId,
                PrioridadId                = prioridadNormal.PrioridadId,
                MarcaModelo                = "Nintendo Switch OLED",
                NumeroSerieImei            = "XTJ10044556677",
                IngresoEnciende            = true,
                IngresoPantallaRota        = false,
                IngresoMojado              = false,
                IngresoDejaCargador        = true,
                FalloReportado             = "No proyecta video al conectar en el dock.",
                FechaIngreso               = DateTime.UtcNow.AddDays(-6),
                FechaEntregaEstimada       = DateTime.UtcNow.AddDays(-2),
                CheckRevisionPlaca         = true,
                CheckCambioPieza           = true,
                CheckPruebasEncendido      = true,
                ObservacionTecnico         = "Conector de video reemplazado y probado en televisor.",
                CostoManoObra              = 1000.00m,
                PresupuestoAprobadoCliente = true,
            },
        };

        var trackingsSemilla = ordenesSemilla
            .Select(o => o.CodigoTracking)
            .ToList();

        var trackingsExistentes = (await db.OrdenesReparacions
            .Select(o => o.CodigoTracking)
            .ToListAsync())
            .ToHashSet();

        var ordenesNuevas = ordenesSemilla
            .Where(o => !trackingsExistentes.Contains(o.CodigoTracking))
            .ToList();

        if (ordenesNuevas.Count > 0)
        {
            db.OrdenesReparacions.AddRange(ordenesNuevas);
            await db.SaveChangesAsync();
        }

        var ordenesPorTracking = await db.OrdenesReparacions
            .Where(o => trackingsSemilla.Contains(o.CodigoTracking))
            .ToDictionaryAsync(o => o.CodigoTracking);

        // ── HISTORIAL DE EVENTOS (SIGNALR / TRAZABILIDAD) ─────────────────
        var eventosPorTracking = new Dictionary<string, List<HistorialOrdenEvento>>
        {
            ["TS-2026-0001"] =
            [
                new() { Origen = "Sistema",        Autor = "Sistema",        Mensaje = "Orden creada con estado Recibido.",                 FechaHora = DateTime.UtcNow.AddDays(-3) },
                new() { Origen = "TecnicoAndroid", Autor = "Carlos Mendoza", Mensaje = "Inicio de diagnóstico. Batería degradada.",         FechaHora = DateTime.UtcNow.AddDays(-2) },
                new() { Origen = "TecnicoAndroid", Autor = "Carlos Mendoza", Mensaje = "Cambio a estado En Revisión de Placa.",             FechaHora = DateTime.UtcNow.AddDays(-1) },
            ],
            ["TS-2026-0002"] =
            [
                new() { Origen = "CajaWinForms",   Autor = "Laura Gómez",    Mensaje = "Orden ingresada en ventanilla.",                    FechaHora = DateTime.UtcNow.AddDays(-1) },
            ],
            ["TS-2026-0003"] =
            [
                new() { Origen = "Sistema",        Autor = "Sistema",        Mensaje = "Orden creada con estado Recibido.",                 FechaHora = DateTime.UtcNow.AddDays(-7) },
                new() { Origen = "TecnicoAndroid", Autor = "Carlos Mendoza", Mensaje = "Pantalla reemplazada. Pruebas OK.",                 FechaHora = DateTime.UtcNow.AddDays(-2) },
                new() { Origen = "Sistema",        Autor = "Sistema",        Mensaje = "Estado actualizado a Reparado.",                    FechaHora = DateTime.UtcNow.AddDays(-1) },
            ],
            ["TS-2026-0004"] =
            [
                new() { Origen = "Sistema",        Autor = "Sistema",        Mensaje = "Orden creada con estado Recibido.",                 FechaHora = DateTime.UtcNow.AddDays(-2) },
                new() { Origen = "TecnicoAndroid", Autor = "Jorge Pereira",  Mensaje = "Diagnóstico completado: puerto HDMI dañado.",       FechaHora = DateTime.UtcNow.AddDays(-1) },
            ],
            ["TS-2026-0005"] =
            [
                new() { Origen = "CajaWinForms",   Autor = "Laura Gómez",    Mensaje = "Orden ingresada en ventanilla.",                    FechaHora = DateTime.UtcNow.AddDays(-12) },
                new() { Origen = "TecnicoAndroid", Autor = "Laura Ramirez",  Mensaje = "Mantenimiento térmico realizado. Pruebas OK.",      FechaHora = DateTime.UtcNow.AddDays(-9) },
                new() { Origen = "CajaWinForms",   Autor = "Laura Gómez",    Mensaje = "Equipo entregado con garantía de 90 días.",         FechaHora = DateTime.UtcNow.AddDays(-8) },
            ],
            ["TS-2026-0006"] =
            [
                new() { Origen = "CajaWinForms",   Autor = "Laura Gómez",    Mensaje = "Orden ingresada en ventanilla.",                    FechaHora = DateTime.UtcNow.AddDays(-10) },
                new() { Origen = "TecnicoAndroid", Autor = "Carlos Mendoza", Mensaje = "Batería reemplazada y calibrada.",                  FechaHora = DateTime.UtcNow.AddDays(-7) },
                new() { Origen = "CajaWinForms",   Autor = "Laura Gómez",    Mensaje = "Equipo entregado con garantía de 60 días.",         FechaHora = DateTime.UtcNow.AddDays(-6) },
            ],
            ["TS-2026-0007"] =
            [
                new() { Origen = "CajaWinForms",   Autor = "Laura Gómez",    Mensaje = "Orden ingresada en ventanilla.",                    FechaHora = DateTime.UtcNow.AddDays(-6) },
                new() { Origen = "TecnicoAndroid", Autor = "Jorge Pereira",  Mensaje = "Conector de video reemplazado. Pruebas OK.",        FechaHora = DateTime.UtcNow.AddDays(-3) },
                new() { Origen = "CajaWinForms",   Autor = "Laura Gómez",    Mensaje = "Equipo entregado con garantía de 30 días.",         FechaHora = DateTime.UtcNow.AddDays(-2) },
            ],
        };

        var eventosParaInsertar = new List<HistorialOrdenEvento>();
        foreach (var (tracking, listaEventos) in eventosPorTracking)
        {
            if (!ordenesPorTracking.TryGetValue(tracking, out var orden)) continue;
            if (await db.HistorialOrdenEventos.AnyAsync(e => e.OrdenId == orden.OrdenId)) continue;

            foreach (var ev in listaEventos)
            {
                ev.OrdenId = orden.OrdenId;
                eventosParaInsertar.Add(ev);
            }
        }

        if (eventosParaInsertar.Count > 0)
        {
            db.HistorialOrdenEventos.AddRange(eventosParaInsertar);
            await db.SaveChangesAsync();
        }

        // ── REPUESTOS CONSUMIDOS POR ORDEN ─────────────────────────────────
        var repuestosSemilla = new List<(string Tracking, CatalogoItem Item, int Cantidad, int EstadoAprobacionId)>
        {
            ("TS-2026-0001", itemBateria,    1, estadoAprobado.EstadoAprobacionId),
            ("TS-2026-0002", itemMicrosold,  1, estadoRechazado.EstadoAprobacionId),
            ("TS-2026-0004", itemHdmi,       1, estadoPendiente.EstadoAprobacionId),
            ("TS-2026-0005", itemMantLaptop, 1, estadoAprobado.EstadoAprobacionId),
            ("TS-2026-0006", itemBateria,    1, estadoAprobado.EstadoAprobacionId),
            ("TS-2026-0007", itemHdmi,       1, estadoAprobado.EstadoAprobacionId),
        };

        var repuestosParaInsertar = new List<OrdenRepuesto>();
        foreach (var (tracking, item, cantidad, estadoAprobId) in repuestosSemilla)
        {
            if (!ordenesPorTracking.TryGetValue(tracking, out var orden)) continue;

            bool yaExiste = await db.OrdenRepuestos
                .AnyAsync(r => r.OrdenId == orden.OrdenId && r.ItemId == item.ItemId);

            if (!yaExiste)
            {
                repuestosParaInsertar.Add(new OrdenRepuesto
                {
                    OrdenId            = orden.OrdenId,
                    ItemId             = item.ItemId,
                    Cantidad           = cantidad,
                    PrecioUnitario     = item.Precio,
                    EstadoAprobacionId = estadoAprobId,
                });
            }
        }

        if (repuestosParaInsertar.Count > 0)
        {
            db.OrdenRepuestos.AddRange(repuestosParaInsertar);
            await db.SaveChangesAsync();
        }

        // ── ENTREGAS Y GARANTÍAS (MÍNIMO 3 REGISTROS) ──────────────────────
        var entregasSemilla = new List<(string Tracking, int MetodoPagoId, DateTime FechaEntrega, int DiasGarantia, decimal ManoObra, decimal Repuesto, string Observacion)>
        {
            (
                "TS-2026-0005",
                metodoTransferencia.MetodoPagoId,
                DateTime.UtcNow.AddDays(-8),
                90,
                1500.00m,
                itemMantLaptop.Precio,
                "Mantenimiento térmico completado. Equipo entregado funcionando a temperatura óptima."
            ),
            (
                "TS-2026-0006",
                metodoTarjeta.MetodoPagoId,
                DateTime.UtcNow.AddDays(-6),
                60,
                1200.00m,
                itemBateria.Precio,
                "Cambio de batería realizado y probado al 100% de salud. Garantía de 60 días."
            ),
            (
                "TS-2026-0007",
                metodoEfectivo.MetodoPagoId,
                DateTime.UtcNow.AddDays(-2),
                30,
                1000.00m,
                itemHdmi.Precio,
                "Conector de video reemplazado y verificado en TV. Cliente conforme con la entrega."
            ),
        };

        var entregasParaInsertar = new List<EntregasGarantia>();
        foreach (var (tracking, metodoId, fechaEntrega, diasGarantia, manoObra, repuesto, obs) in entregasSemilla)
        {
            if (!ordenesPorTracking.TryGetValue(tracking, out var orden)) continue;
            if (await db.EntregasGarantia.AnyAsync(e => e.OrdenId == orden.OrdenId)) continue;

            entregasParaInsertar.Add(new EntregasGarantia
            {
                OrdenId          = orden.OrdenId,
                MetodoPagoId     = metodoId,
                FechaEntrega     = fechaEntrega,
                DiaGarantia      = diasGarantia,
                TotalManoObra    = manoObra,
                TotalRepuesto    = repuesto,
                TotalCobrado     = manoObra + repuesto,
                ObservacionFinal = obs,
            });
        }

        if (entregasParaInsertar.Count > 0)
        {
            db.EntregasGarantia.AddRange(entregasParaInsertar);
            await db.SaveChangesAsync();
        }

        // ── VENTAS DE MOSTRADOR POS (MÍNIMO 3 REGISTROS) ───────────────────
        var ventasSemilla = new List<(Cliente Cliente, int MetodoPagoId, DateTime FechaVenta, List<(CatalogoItem Item, int Cantidad)> Lineas)>
        {
            (
                cliente0,
                metodoEfectivo.MetodoPagoId,
                DateTime.UtcNow.AddDays(-5),
                [(itemCargador, 1)]
            ),
            (
                cliente1,
                metodoTarjeta.MetodoPagoId,
                DateTime.UtcNow.AddDays(-3),
                [(itemMica, 2), (itemCargador, 1)]
            ),
            (
                cliente2,
                metodoTransferencia.MetodoPagoId,
                DateTime.UtcNow.AddDays(-1),
                [(itemMantLaptop, 1), (itemMica, 1)]
            ),
        };

        int ventasActuales = await db.Ventas.CountAsync();
        for (int i = ventasActuales; i < ventasSemilla.Count; i++)
        {
            var (clienteVenta, metodoId, fechaVenta, lineas) = ventasSemilla[i];
            decimal subtotal = lineas.Sum(l => l.Item.Precio * l.Cantidad);
            decimal itbis = Math.Round(subtotal * 0.18m, 2);

            var venta = new Venta
            {
                ClienteId    = clienteVenta.ClienteId,
                MetodoPagoId = metodoId,
                FechaVenta   = fechaVenta,
                Subtotal     = subtotal,
                Itbis        = itbis,
                TotalVenta   = subtotal + itbis,
            };
            db.Ventas.Add(venta);
            await db.SaveChangesAsync();

            var detalles = lineas.Select(l => new DetalleVenta
            {
                VentaId        = venta.VentaId,
                ItemId         = l.Item.ItemId,
                Cantidad       = l.Cantidad,
                PrecioUnitario = l.Item.Precio,
            }).ToList();

            db.DetalleVentas.AddRange(detalles);
            await db.SaveChangesAsync();
        }
    }
}
