using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using TechService.Application.Dtos;
using TechService.WinForms.Models;
using TechService.WinForms.Services;

namespace TechService.WinForms.Forms
{
    public partial class FrmDashboard : Form
    {
        private readonly TallerApiClient _apiClient = new();
        private static readonly CultureInfo CulturaRd = new("es-DO");

        public FrmDashboard()
        {
            InitializeComponent();
            InicializarEventos();
        }

        private void InicializarEventos()
        {
            this.Load += async (s, e) => await CargarDatosDashboardAsync();
            btnActualizar.Click += async (s, e) => await CargarDatosDashboardAsync();
        }

        public async Task CargarDatosDashboardAsync()
        {
            try
            {
                btnActualizar.Enabled = false;
                btnActualizar.Text = "Cargando...";

                // Cargar Órdenes
                var ordenes = await _apiClient.ObtenerListaAsync<OrdenDto>("api/ordenesreparacion");
                int totalOrdenesActivas = 0;
                int totalReparados = 0;

                if (ordenes != null)
                {
                    totalOrdenesActivas = ordenes.Count(o => !string.Equals(o.EstadoNombre, "Entregado", StringComparison.OrdinalIgnoreCase));
                    totalReparados = ordenes.Count(o => string.Equals(o.EstadoNombre, "Reparado", StringComparison.OrdinalIgnoreCase));

                    var ultimasOrdenes = ordenes
                        .OrderByDescending(o => o.FechaIngreso)
                        .Take(15)
                        .Select(o => new
                        {
                            o.CodigoTracking,
                            ClienteNombre = o.ClienteNombre ?? "Cliente General",
                            MarcaModelo = o.MarcaModelo ?? "Equipo",
                            EstadoNombre = o.EstadoNombre ?? "Recibido",
                            TecnicoNombre = o.TecnicoNombre ?? "Sin Asignar",
                            FechaIngresoTexto = (o.FechaIngreso ?? DateTime.Now).ToString("dd/MM/yyyy hh:mm tt")
                        })
                        .ToList();

                    dgvUltimasOrdenes.DataSource = null;
                    dgvUltimasOrdenes.DataSource = ultimasOrdenes;
                }

                lblKpiOrdenesActivas.Text = totalOrdenesActivas.ToString();
                lblKpiReparados.Text = totalReparados.ToString();

                // Cargar Clientes
                var clientes = await _apiClient.ObtenerListaAsync<ClienteView>("api/clientes");
                lblKpiClientes.Text = (clientes?.Count ?? 0).ToString();

                // Cargar Ingresos Totales (Ventas POS + Entregas/Reparaciones)
                var ventas = await _apiClient.ObtenerListaAsync<VentaDto>("api/ventas");
                var entregas = await _apiClient.ObtenerListaAsync<EntregaGarantiaDto>("api/entregasgarantia");
                decimal sumaVentas = ventas?.Sum(v => v.TotalVenta) ?? 0;
                decimal sumaEntregas = entregas?.Sum(e => e.TotalCobrado) ?? 0;
                lblKpiVentas.Text = string.Format(CulturaRd, "RD$ {0:N2}", sumaVentas + sumaEntregas);

                // Cargar Alertas de Stock Bajo
                var catalogo = await _apiClient.ObtenerListaAsync<CatalogoItemDto>("api/catalogo");
                if (catalogo != null)
                {
                    var bajoStock = catalogo
                        .Where(i => i.Stock <= i.StockMinimoAlerta)
                        .OrderBy(i => i.Stock)
                        .Select(i => new
                        {
                            i.CodigoSku,
                            i.Nombre,
                            i.Stock,
                            i.StockMinimoAlerta
                        })
                        .ToList();

                    dgvStockBajo.DataSource = null;
                    dgvStockBajo.DataSource = bajoStock;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[Dashboard Error] {ex.Message}");
            }
            finally
            {
                btnActualizar.Enabled = true;
                btnActualizar.Text = "🔄 Actualizar Datos";
            }
        }
    }
}
