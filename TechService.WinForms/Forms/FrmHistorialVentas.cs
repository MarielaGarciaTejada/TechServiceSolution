using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TechService.Application.Dtos;
using TechService.WinForms.Services;

namespace TechService.WinForms.Forms
{
    public partial class FrmHistorialVentas : Form
    {
        private readonly TallerApiClient _apiClient = new();

        private List<VentaHistorialView> _listaVentasCompleta = new();
        private List<VentaHistorialView> _listaVentasFiltrada = new();
        private Dictionary<int, string> _catalogoNombres = new();

        private bool _inicializando = false;

        #region PAGINACION
        private int _paginaActual = 1;
        private int _registrosPorPagina = 10;
        private int _registrosTotales = 0;
        private int _paginasTotales = 1;
        #endregion

        public FrmHistorialVentas()
        {
            InitializeComponent();
            InicializarEventos();
        }

        private void InicializarEventos()
        {
            this.Load += async (s, e) => await FrmHistorialVentas_LoadAsync();
            btnCLose.Click += (s, e) => this.Close();

            btnBuscar.Click += (s, e) => AplicarFiltroYReiniciarPagina();
            btnLimpiar.Click += (s, e) => LimpiarFiltros();
            txtBuscar.TextChanged += (s, e) => AplicarFiltroYReiniciarPagina();
            cbxEstado.SelectedIndexChanged += (s, e) => AplicarFiltroYReiniciarPagina();

            cbxRegistrosPorPagina.SelectedIndexChanged += cbxRegistrosPorPagina_SelectedIndexChanged;
            btnPrimero.Click += btnPrimero_Click;
            btnAnterior.Click += btnAnterior_Click;
            btnSiguiente.Click += btnSiguiente_Click;
            btnUltimo.Click += btnUltimo_Click;

            dgvVentas.CellDoubleClick += dgvVentas_CellDoubleClick;
        }

        private async Task FrmHistorialVentas_LoadAsync()
        {
            _inicializando = true;
            ConfigurarGrid();
            CargarOpcionesRegistrosPorPagina();
            CargarComboMetodosPago();
            _inicializando = false;

            await CargarVentasDesdeApiAsync();
        }

        private void ConfigurarGrid()
        {
            dgvVentas.AutoGenerateColumns = false;
            dgvVentas.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);

            colVentaId.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colCantidadItems.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            colSubtotal.DefaultCellStyle.Format = "\"RD$\" #,##0.00";
            colSubtotal.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            colItbis.DefaultCellStyle.Format = "\"RD$\" #,##0.00";
            colItbis.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            colTotalVenta.DefaultCellStyle.Format = "\"RD$\" #,##0.00";
            colTotalVenta.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        private void CargarOpcionesRegistrosPorPagina()
        {
            cbxRegistrosPorPagina.Items.Clear();
            cbxRegistrosPorPagina.Items.Add("Todos");
            cbxRegistrosPorPagina.Items.Add("10");
            cbxRegistrosPorPagina.Items.Add("20");
            cbxRegistrosPorPagina.Items.Add("30");
            cbxRegistrosPorPagina.SelectedIndex = 1; // "10" por defecto
            _registrosPorPagina = 10;
        }

        private void CargarComboMetodosPago()
        {
            cbxEstado.Items.Clear();
            cbxEstado.Items.Add("Todos");
            cbxEstado.Items.Add("Efectivo");
            cbxEstado.Items.Add("Tarjeta");
            cbxEstado.Items.Add("Transferencia");
            cbxEstado.SelectedIndex = 0;
        }

        private async Task CargarVentasDesdeApiAsync()
        {
            try
            {
                // Cargar nombres del catálogo para mostrar los artículos vendidos
                try
                {
                    var catalogo = await _apiClient.ObtenerListaAsync<CatalogoItemDto>("api/catalogo");
                    if (IsDisposed || Disposing) return;

                    _catalogoNombres = (catalogo ?? new List<CatalogoItemDto>())
                        .GroupBy(c => c.ItemId)
                        .ToDictionary(g => g.Key, g => g.First().Nombre);
                }
                catch
                {
                    _catalogoNombres = new Dictionary<int, string>();
                }

                var ventas = await _apiClient.ObtenerListaAsync<VentaDto>("api/ventas");
                if (IsDisposed || Disposing) return;

                _listaVentasCompleta = (ventas ?? new List<VentaDto>())
                    .Select(v =>
                    {
                        var fecha = FormatearFechaLocal(v.FechaVenta);
                        var detalles = v.Detalles ?? new List<DetalleVentaDto>();
                        var resumenArticulos = detalles.Count == 0
                            ? "Sin detalles"
                            : string.Join(", ", detalles.Select(d =>
                            {
                                var nombre = _catalogoNombres.TryGetValue(d.ItemId, out var n)
                                    ? n
                                    : $"Ítem #{d.ItemId}";
                                return $"{nombre} (x{d.Cantidad})";
                            }));

                        var metodoNombre = !string.IsNullOrWhiteSpace(v.MetodoPagoNombre)
                            ? v.MetodoPagoNombre
                            : ObtenerNombreMetodoPago(v.MetodoPagoId);

                        return new VentaHistorialView
                        {
                            VentaId = v.VentaId,
                            ClienteNombre = string.IsNullOrWhiteSpace(v.ClienteNombre) ? "Cliente General" : v.ClienteNombre,
                            MetodoPagoNombre = metodoNombre,
                            FechaVenta = fecha,
                            FechaTexto = fecha.ToString("dd/MM/yyyy hh:mm tt"),
                            ArticulosResumen = resumenArticulos,
                            CantidadTotal = detalles.Sum(d => d.Cantidad),
                            Subtotal = v.Subtotal,
                            Itbis = v.Itbis,
                            TotalVenta = v.TotalVenta,
                            Detalles = detalles
                        };
                    })
                    .OrderByDescending(v => v.FechaVenta)
                    .ThenByDescending(v => v.VentaId)
                    .ToList();

                // Asegurar que cualquier método de pago devuelto por la API exista en el combo
                _inicializando = true;
                foreach (var metodo in _listaVentasCompleta.Select(v => v.MetodoPagoNombre).Distinct())
                {
                    if (!string.IsNullOrWhiteSpace(metodo) && !cbxEstado.Items.Contains(metodo))
                    {
                        cbxEstado.Items.Add(metodo);
                    }
                }
                _inicializando = false;

                _paginaActual = 1;
                CargarVentasEnGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error al cargar el historial de ventas: {ex.Message}",
                    "Error de Conexión",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private static DateTime FormatearFechaLocal(DateTime? fecha)
        {
            if (!fecha.HasValue) return DateTime.Now;
            var valor = fecha.Value;
            return valor.Kind == DateTimeKind.Utc
                ? valor.ToLocalTime()
                : DateTime.SpecifyKind(valor, DateTimeKind.Utc).ToLocalTime();
        }

        private static string ObtenerNombreMetodoPago(int metodoPagoId) => metodoPagoId switch
        {
            1 => "Efectivo",
            2 => "Tarjeta",
            3 => "Transferencia",
            _ => $"Método #{metodoPagoId}"
        };

        private void AplicarFiltroYReiniciarPagina()
        {
            if (_inicializando) return;
            _paginaActual = 1;
            CargarVentasEnGrid();
        }

        private void CargarVentasEnGrid()
        {
            string busqueda = txtBuscar.Text.Trim().ToLowerInvariant();
            string metodoSeleccionado = cbxEstado.SelectedItem?.ToString() ?? "Todos";

            _listaVentasFiltrada = _listaVentasCompleta.Where(v =>
            {
                bool coincideTexto = string.IsNullOrWhiteSpace(busqueda) ||
                    v.VentaId.ToString().Contains(busqueda) ||
                    v.ClienteNombre.ToLowerInvariant().Contains(busqueda) ||
                    v.MetodoPagoNombre.ToLowerInvariant().Contains(busqueda) ||
                    v.ArticulosResumen.ToLowerInvariant().Contains(busqueda) ||
                    v.FechaTexto.ToLowerInvariant().Contains(busqueda);

                bool coincideMetodo = metodoSeleccionado == "Todos" ||
                    string.Equals(v.MetodoPagoNombre, metodoSeleccionado, StringComparison.OrdinalIgnoreCase);

                return coincideTexto && coincideMetodo;
            }).ToList();

            _registrosTotales = _listaVentasFiltrada.Count;

            if (_registrosPorPagina == int.MaxValue || _registrosPorPagina <= 0)
            {
                _paginasTotales = 1;
            }
            else
            {
                _paginasTotales = (int)Math.Ceiling((double)_registrosTotales / _registrosPorPagina);
                if (_paginasTotales == 0) _paginasTotales = 1;
            }

            if (_paginaActual > _paginasTotales) _paginaActual = _paginasTotales;
            if (_paginaActual < 1) _paginaActual = 1;

            List<VentaHistorialView> datosPagina = _registrosPorPagina == int.MaxValue
                ? _listaVentasFiltrada
                : _listaVentasFiltrada
                    .Skip((_paginaActual - 1) * _registrosPorPagina)
                    .Take(_registrosPorPagina)
                    .ToList();

            dgvVentas.DataSource = null;
            dgvVentas.DataSource = datosPagina;

            ActualizarEtiquetasNavegacion();
            ActualizarControlesPaginacion();
        }

        private void ActualizarEtiquetasNavegacion()
        {
            decimal montoTotal = _listaVentasFiltrada.Sum(v => v.TotalVenta);
            lblPaginaActual.Text = $"Página {_paginaActual} de {_paginasTotales}";
            lblVentasTotales.Text = $"Ventas Totales: {_registrosTotales}   |   Monto Total: RD$ {montoTotal:N2}";
        }

        private void ActualizarControlesPaginacion()
        {
            btnPrimero.Enabled = _paginaActual > 1;
            btnAnterior.Enabled = _paginaActual > 1;
            btnSiguiente.Enabled = _paginaActual < _paginasTotales;
            btnUltimo.Enabled = _paginaActual < _paginasTotales;
        }

        private void LimpiarFiltros()
        {
            _inicializando = true;
            txtBuscar.Clear();
            if (cbxEstado.Items.Count > 0) cbxEstado.SelectedIndex = 0;
            _inicializando = false;

            _paginaActual = 1;
            CargarVentasEnGrid();
        }

        #region EVENTOS PAGINACION Y DETALLE
        private void cbxRegistrosPorPagina_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_inicializando || cbxRegistrosPorPagina.SelectedItem == null) return;

            string valor = cbxRegistrosPorPagina.SelectedItem.ToString()!;
            _registrosPorPagina = valor == "Todos" ? int.MaxValue : int.Parse(valor);
            _paginaActual = 1;
            CargarVentasEnGrid();
        }

        private void btnPrimero_Click(object? sender, EventArgs e)
        {
            if (_paginaActual > 1)
            {
                _paginaActual = 1;
                CargarVentasEnGrid();
            }
        }

        private void btnAnterior_Click(object? sender, EventArgs e)
        {
            if (_paginaActual > 1)
            {
                _paginaActual--;
                CargarVentasEnGrid();
            }
        }

        private void btnSiguiente_Click(object? sender, EventArgs e)
        {
            if (_paginaActual < _paginasTotales)
            {
                _paginaActual++;
                CargarVentasEnGrid();
            }
        }

        private void btnUltimo_Click(object? sender, EventArgs e)
        {
            if (_paginaActual < _paginasTotales)
            {
                _paginaActual = _paginasTotales;
                CargarVentasEnGrid();
            }
        }

        private void dgvVentas_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvVentas.Rows[e.RowIndex].DataBoundItem is not VentaHistorialView venta) return;

            var sb = new StringBuilder();
            sb.AppendLine($"Venta #: {venta.VentaId}");
            sb.AppendLine($"Fecha: {venta.FechaTexto}");
            sb.AppendLine($"Cliente: {venta.ClienteNombre}");
            sb.AppendLine($"Método de Pago: {venta.MetodoPagoNombre}");
            sb.AppendLine();
            sb.AppendLine("Artículos vendidos:");

            if (venta.Detalles.Count == 0)
            {
                sb.AppendLine("  • Sin detalles registrados");
            }
            else
            {
                foreach (var d in venta.Detalles)
                {
                    var nombre = _catalogoNombres.TryGetValue(d.ItemId, out var n) ? n : $"Ítem #{d.ItemId}";
                    sb.AppendLine($"  • {nombre} — {d.Cantidad} x RD$ {d.PrecioUnitario:N2} = RD$ {d.Subtotal:N2}");
                }
            }

            sb.AppendLine();
            sb.AppendLine($"Subtotal: RD$ {venta.Subtotal:N2}");
            sb.AppendLine($"ITBIS (18%): RD$ {venta.Itbis:N2}");
            sb.AppendLine($"Total: RD$ {venta.TotalVenta:N2}");

            MessageBox.Show(sb.ToString(), $"Detalle de Venta #{venta.VentaId}", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        #endregion

        private sealed class VentaHistorialView
        {
            public int VentaId { get; set; }
            public string ClienteNombre { get; set; } = string.Empty;
            public string MetodoPagoNombre { get; set; } = string.Empty;
            public DateTime FechaVenta { get; set; }
            public string FechaTexto { get; set; } = string.Empty;
            public string ArticulosResumen { get; set; } = string.Empty;
            public int CantidadTotal { get; set; }
            public decimal Subtotal { get; set; }
            public decimal Itbis { get; set; }
            public decimal TotalVenta { get; set; }
            public List<DetalleVentaDto> Detalles { get; set; } = new();
        }
    }
}
