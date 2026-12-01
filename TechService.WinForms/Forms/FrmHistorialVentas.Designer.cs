namespace TechService.WinForms.Forms
{
    partial class FrmHistorialVentas
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            pnlHeader = new Panel();
            btnCLose = new Button();
            lblTitulo = new Label();
            pbxIcono = new PictureBox();
            pnlFiltros = new Panel();
            btnLimpiar = new Button();
            btnBuscar = new Button();
            cbxEstado = new ComboBox();
            lblFiltroEstado = new Label();
            txtBuscar = new TextBox();
            lblBuscar = new Label();
            gbxVentas = new GroupBox();
            dgvVentas = new DataGridView();
            pnlFooter = new Panel();
            btnSiguiente = new Button();
            btnUltimo = new Button();
            btnAnterior = new Button();
            btnPrimero = new Button();
            lblVentasTotales = new Label();
            lblPaginaActual = new Label();
            cbxRegistrosPorPagina = new ComboBox();
            lblShow = new Label();
            colVentaId = new DataGridViewTextBoxColumn();
            colFechaVenta = new DataGridViewTextBoxColumn();
            colCliente = new DataGridViewTextBoxColumn();
            colMetodoPago = new DataGridViewTextBoxColumn();
            colArticulos = new DataGridViewTextBoxColumn();
            colCantidadItems = new DataGridViewTextBoxColumn();
            colSubtotal = new DataGridViewTextBoxColumn();
            colItbis = new DataGridViewTextBoxColumn();
            colTotalVenta = new DataGridViewTextBoxColumn();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbxIcono).BeginInit();
            pnlFiltros.SuspendLayout();
            gbxVentas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVentas).BeginInit();
            pnlFooter.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(5, 8, 100);
            pnlHeader.Controls.Add(btnCLose);
            pnlHeader.Controls.Add(lblTitulo);
            pnlHeader.Controls.Add(pbxIcono);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(984, 34);
            pnlHeader.TabIndex = 1;
            // 
            // btnCLose
            // 
            btnCLose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCLose.Cursor = Cursors.Hand;
            btnCLose.FlatAppearance.BorderSize = 0;
            btnCLose.FlatStyle = FlatStyle.Flat;
            btnCLose.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCLose.ForeColor = Color.White;
            btnCLose.Location = new Point(948, 3);
            btnCLose.Name = "btnCLose";
            btnCLose.Size = new Size(30, 28);
            btnCLose.TabIndex = 2;
            btnCLose.Text = "✕";
            btnCLose.UseVisualStyleBackColor = false;
            btnCLose.Click += btnCLose_Click;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(42, 6);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(153, 21);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "Historial de Ventas";
            // 
            // pbxIcono
            // 
            pbxIcono.Image = Properties.Resources.Ventas;
            pbxIcono.Location = new Point(8, 3);
            pbxIcono.Name = "pbxIcono";
            pbxIcono.Size = new Size(28, 28);
            pbxIcono.SizeMode = PictureBoxSizeMode.Zoom;
            pbxIcono.TabIndex = 0;
            pbxIcono.TabStop = false;
            // 
            // pnlFiltros
            // 
            pnlFiltros.BackColor = Color.White;
            pnlFiltros.Controls.Add(btnLimpiar);
            pnlFiltros.Controls.Add(btnBuscar);
            pnlFiltros.Controls.Add(cbxEstado);
            pnlFiltros.Controls.Add(lblFiltroEstado);
            pnlFiltros.Controls.Add(txtBuscar);
            pnlFiltros.Controls.Add(lblBuscar);
            pnlFiltros.Dock = DockStyle.Top;
            pnlFiltros.Location = new Point(0, 34);
            pnlFiltros.Name = "pnlFiltros";
            pnlFiltros.Size = new Size(984, 48);
            pnlFiltros.TabIndex = 2;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.FromArgb(100, 116, 139);
            btnLimpiar.Cursor = Cursors.Hand;
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.Location = new Point(745, 11);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(75, 26);
            btnLimpiar.TabIndex = 5;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = Color.FromArgb(13, 110, 253);
            btnBuscar.Cursor = Cursors.Hand;
            btnBuscar.FlatAppearance.BorderSize = 0;
            btnBuscar.FlatStyle = FlatStyle.Flat;
            btnBuscar.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBuscar.ForeColor = Color.White;
            btnBuscar.Location = new Point(655, 11);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(80, 26);
            btnBuscar.TabIndex = 4;
            btnBuscar.Text = "🔍 Filtrar";
            btnBuscar.UseVisualStyleBackColor = false;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // cbxEstado
            // 
            cbxEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxEstado.Font = new Font("Segoe UI", 9F);
            cbxEstado.FormattingEnabled = true;
            cbxEstado.Location = new Point(485, 12);
            cbxEstado.Name = "cbxEstado";
            cbxEstado.Size = new Size(155, 23);
            cbxEstado.TabIndex = 3;
            cbxEstado.SelectedIndexChanged += cbxEstado_SelectedIndexChanged;
            // 
            // lblFiltroEstado
            // 
            lblFiltroEstado.AutoSize = true;
            lblFiltroEstado.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblFiltroEstado.Location = new Point(390, 16);
            lblFiltroEstado.Name = "lblFiltroEstado";
            lblFiltroEstado.Size = new Size(84, 15);
            lblFiltroEstado.TabIndex = 2;
            lblFiltroEstado.Text = "Método Pago:";
            // 
            // txtBuscar
            // 
            txtBuscar.Font = new Font("Segoe UI", 9F);
            txtBuscar.Location = new Point(130, 12);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.PlaceholderText = "ID, cliente, método de pago o artículo...";
            txtBuscar.Size = new Size(245, 23);
            txtBuscar.TabIndex = 1;
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBuscar.Location = new Point(15, 16);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(104, 15);
            lblBuscar.TabIndex = 0;
            lblBuscar.Text = "Búsqueda Rápida:";
            // 
            // gbxVentas
            // 
            gbxVentas.Controls.Add(dgvVentas);
            gbxVentas.Dock = DockStyle.Fill;
            gbxVentas.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            gbxVentas.Location = new Point(0, 82);
            gbxVentas.Name = "gbxVentas";
            gbxVentas.Padding = new Padding(6);
            gbxVentas.Size = new Size(984, 479);
            gbxVentas.TabIndex = 3;
            gbxVentas.TabStop = false;
            gbxVentas.Text = "Ventas Registradas";
            // 
            // dgvVentas
            // 
            dgvVentas.AllowUserToAddRows = false;
            dgvVentas.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvVentas.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvVentas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVentas.BackgroundColor = Color.White;
            dgvVentas.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dgvVentas.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvVentas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVentas.Columns.AddRange(new DataGridViewColumn[] { colVentaId, colFechaVenta, colCliente, colMetodoPago, colArticulos, colCantidadItems, colSubtotal, colItbis, colTotalVenta });
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = SystemColors.Window;
            dataGridViewCellStyle8.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle8.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle8.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.False;
            dgvVentas.DefaultCellStyle = dataGridViewCellStyle8;
            dgvVentas.Dock = DockStyle.Fill;
            dgvVentas.EnableHeadersVisualStyles = false;
            dgvVentas.Location = new Point(6, 24);
            dgvVentas.MultiSelect = false;
            dgvVentas.Name = "dgvVentas";
            dgvVentas.ReadOnly = true;
            dgvVentas.RowHeadersVisible = false;
            dgvVentas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVentas.Size = new Size(972, 449);
            dgvVentas.TabIndex = 0;
            dgvVentas.CellDoubleClick += dgvVentas_CellDoubleClick;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.FromArgb(15, 23, 42);
            pnlFooter.Controls.Add(btnSiguiente);
            pnlFooter.Controls.Add(btnUltimo);
            pnlFooter.Controls.Add(btnAnterior);
            pnlFooter.Controls.Add(btnPrimero);
            pnlFooter.Controls.Add(lblVentasTotales);
            pnlFooter.Controls.Add(lblPaginaActual);
            pnlFooter.Controls.Add(cbxRegistrosPorPagina);
            pnlFooter.Controls.Add(lblShow);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 524);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(984, 37);
            pnlFooter.TabIndex = 21;
            // 
            // btnSiguiente
            // 
            btnSiguiente.Cursor = Cursors.Hand;
            btnSiguiente.FlatAppearance.BorderSize = 0;
            btnSiguiente.FlatStyle = FlatStyle.Flat;
            btnSiguiente.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSiguiente.ForeColor = Color.White;
            btnSiguiente.Location = new Point(214, 7);
            btnSiguiente.Name = "btnSiguiente";
            btnSiguiente.Size = new Size(23, 25);
            btnSiguiente.TabIndex = 21;
            btnSiguiente.Text = ">";
            btnSiguiente.UseVisualStyleBackColor = true;
            btnSiguiente.Click += btnSiguiente_Click;
            // 
            // btnUltimo
            // 
            btnUltimo.Cursor = Cursors.Hand;
            btnUltimo.FlatAppearance.BorderSize = 0;
            btnUltimo.FlatStyle = FlatStyle.Flat;
            btnUltimo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnUltimo.ForeColor = Color.White;
            btnUltimo.Location = new Point(237, 7);
            btnUltimo.Name = "btnUltimo";
            btnUltimo.Size = new Size(32, 25);
            btnUltimo.TabIndex = 20;
            btnUltimo.Text = ">>";
            btnUltimo.UseVisualStyleBackColor = true;
            btnUltimo.Click += btnUltimo_Click;
            // 
            // btnAnterior
            // 
            btnAnterior.Cursor = Cursors.Hand;
            btnAnterior.FlatAppearance.BorderSize = 0;
            btnAnterior.FlatStyle = FlatStyle.Flat;
            btnAnterior.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAnterior.ForeColor = Color.White;
            btnAnterior.Location = new Point(164, 7);
            btnAnterior.Name = "btnAnterior";
            btnAnterior.Size = new Size(23, 25);
            btnAnterior.TabIndex = 19;
            btnAnterior.Text = "<";
            btnAnterior.UseVisualStyleBackColor = true;
            btnAnterior.Click += btnAnterior_Click;
            // 
            // btnPrimero
            // 
            btnPrimero.Cursor = Cursors.Hand;
            btnPrimero.FlatAppearance.BorderSize = 0;
            btnPrimero.FlatStyle = FlatStyle.Flat;
            btnPrimero.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnPrimero.ForeColor = Color.White;
            btnPrimero.Location = new Point(132, 7);
            btnPrimero.Name = "btnPrimero";
            btnPrimero.Size = new Size(32, 25);
            btnPrimero.TabIndex = 18;
            btnPrimero.Text = "<<";
            btnPrimero.UseVisualStyleBackColor = true;
            btnPrimero.Click += btnPrimero_Click;
            // 
            // lblVentasTotales
            // 
            lblVentasTotales.AutoSize = true;
            lblVentasTotales.BackColor = Color.Transparent;
            lblVentasTotales.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblVentasTotales.ForeColor = Color.White;
            lblVentasTotales.Location = new Point(400, 10);
            lblVentasTotales.Name = "lblVentasTotales";
            lblVentasTotales.Size = new Size(99, 15);
            lblVentasTotales.TabIndex = 17;
            lblVentasTotales.Text = "Ventas Totales: 0";
            // 
            // lblPaginaActual
            // 
            lblPaginaActual.AutoSize = true;
            lblPaginaActual.BackColor = Color.Transparent;
            lblPaginaActual.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPaginaActual.ForeColor = Color.White;
            lblPaginaActual.Location = new Point(282, 10);
            lblPaginaActual.Name = "lblPaginaActual";
            lblPaginaActual.Size = new Size(80, 15);
            lblPaginaActual.TabIndex = 16;
            lblPaginaActual.Text = "Página 1 de 1";
            // 
            // cbxRegistrosPorPagina
            // 
            cbxRegistrosPorPagina.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxRegistrosPorPagina.FormattingEnabled = true;
            cbxRegistrosPorPagina.Location = new Point(53, 6);
            cbxRegistrosPorPagina.Name = "cbxRegistrosPorPagina";
            cbxRegistrosPorPagina.Size = new Size(65, 23);
            cbxRegistrosPorPagina.TabIndex = 15;
            cbxRegistrosPorPagina.SelectedIndexChanged += cbxRegistrosPorPagina_SelectedIndexChanged;
            // 
            // lblShow
            // 
            lblShow.AutoSize = true;
            lblShow.BackColor = Color.Transparent;
            lblShow.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblShow.ForeColor = Color.White;
            lblShow.Location = new Point(8, 10);
            lblShow.Name = "lblShow";
            lblShow.Size = new Size(38, 15);
            lblShow.TabIndex = 14;
            lblShow.Text = "Show";
            // 
            // colVentaId
            // 
            colVentaId.DataPropertyName = "VentaId";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colVentaId.DefaultCellStyle = dataGridViewCellStyle3;
            colVentaId.FillWeight = 55F;
            colVentaId.HeaderText = "ID Venta";
            colVentaId.Name = "colVentaId";
            colVentaId.ReadOnly = true;
            // 
            // colFechaVenta
            // 
            colFechaVenta.DataPropertyName = "FechaTexto";
            colFechaVenta.HeaderText = "Fecha";
            colFechaVenta.Name = "colFechaVenta";
            colFechaVenta.ReadOnly = true;
            // 
            // colCliente
            // 
            colCliente.DataPropertyName = "ClienteNombre";
            colCliente.FillWeight = 110F;
            colCliente.HeaderText = "Cliente";
            colCliente.Name = "colCliente";
            colCliente.ReadOnly = true;
            // 
            // colMetodoPago
            // 
            colMetodoPago.DataPropertyName = "MetodoPagoNombre";
            colMetodoPago.FillWeight = 90F;
            colMetodoPago.HeaderText = "Método de Pago";
            colMetodoPago.Name = "colMetodoPago";
            colMetodoPago.ReadOnly = true;
            // 
            // colArticulos
            // 
            colArticulos.DataPropertyName = "ArticulosResumen";
            colArticulos.FillWeight = 160F;
            colArticulos.HeaderText = "Artículos";
            colArticulos.Name = "colArticulos";
            colArticulos.ReadOnly = true;
            // 
            // colCantidadItems
            // 
            colCantidadItems.DataPropertyName = "CantidadTotal";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colCantidadItems.DefaultCellStyle = dataGridViewCellStyle4;
            colCantidadItems.FillWeight = 50F;
            colCantidadItems.HeaderText = "Cant.";
            colCantidadItems.Name = "colCantidadItems";
            colCantidadItems.ReadOnly = true;
            // 
            // colSubtotal
            // 
            colSubtotal.DataPropertyName = "Subtotal";
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle5.Format = "\"RD$\" #,##0.00";
            colSubtotal.DefaultCellStyle = dataGridViewCellStyle5;
            colSubtotal.FillWeight = 85F;
            colSubtotal.HeaderText = "Subtotal";
            colSubtotal.Name = "colSubtotal";
            colSubtotal.ReadOnly = true;
            // 
            // colItbis
            // 
            colItbis.DataPropertyName = "Itbis";
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle6.Format = "\"RD$\" #,##0.00";
            colItbis.DefaultCellStyle = dataGridViewCellStyle6;
            colItbis.FillWeight = 80F;
            colItbis.HeaderText = "ITBIS (18%)";
            colItbis.Name = "colItbis";
            colItbis.ReadOnly = true;
            // 
            // colTotalVenta
            // 
            colTotalVenta.DataPropertyName = "TotalVenta";
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle7.Format = "\"RD$\" #,##0.00";
            colTotalVenta.DefaultCellStyle = dataGridViewCellStyle7;
            colTotalVenta.FillWeight = 90F;
            colTotalVenta.HeaderText = "Total";
            colTotalVenta.Name = "colTotalVenta";
            colTotalVenta.ReadOnly = true;
            // 
            // FrmHistorialVentas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 561);
            Controls.Add(pnlFooter);
            Controls.Add(gbxVentas);
            Controls.Add(pnlFiltros);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmHistorialVentas";
            Text = "FrmHistorialVentas";
            Load += FrmHistorialVentas_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbxIcono).EndInit();
            pnlFiltros.ResumeLayout(false);
            pnlFiltros.PerformLayout();
            gbxVentas.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvVentas).EndInit();
            pnlFooter.ResumeLayout(false);
            pnlFooter.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Button btnCLose;
        private Label lblTitulo;
        private PictureBox pbxIcono;
        private Panel pnlFiltros;
        private Button btnLimpiar;
        private Button btnBuscar;
        private ComboBox cbxEstado;
        private Label lblFiltroEstado;
        private TextBox txtBuscar;
        private Label lblBuscar;
        private GroupBox gbxVentas;
        private DataGridView dgvVentas;
        private Panel pnlFooter;
        private Button btnSiguiente;
        private Button btnUltimo;
        private Button btnAnterior;
        private Button btnPrimero;
        public Label lblVentasTotales;
        public Label lblPaginaActual;
        private ComboBox cbxRegistrosPorPagina;
        public Label lblShow;
        private DataGridViewTextBoxColumn colVentaId;
        private DataGridViewTextBoxColumn colFechaVenta;
        private DataGridViewTextBoxColumn colCliente;
        private DataGridViewTextBoxColumn colMetodoPago;
        private DataGridViewTextBoxColumn colArticulos;
        private DataGridViewTextBoxColumn colCantidadItems;
        private DataGridViewTextBoxColumn colSubtotal;
        private DataGridViewTextBoxColumn colItbis;
        private DataGridViewTextBoxColumn colTotalVenta;
    }
}
