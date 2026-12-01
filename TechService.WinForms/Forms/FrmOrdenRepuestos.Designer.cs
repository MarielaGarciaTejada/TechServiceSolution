namespace TechService.WinForms.Forms
{
    partial class FrmOrdenRepuestos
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
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            pnlSuperior = new Panel();
            btnCerrar = new Button();
            lblTitulo = new Label();
            pbxIcono = new PictureBox();
            lblOrden = new Label();
            cboOrdenes = new ComboBox();
            dgvRepuestos = new DataGridView();
            btnAgregar = new Button();
            btnEditar = new Button();
            btnEliminar = new Button();
            cboEstadoAprobacion = new ComboBox();
            lblEstado = new Label();
            lblArticulo = new Label();
            cboCatalogo = new ComboBox();
            lblCantidad = new Label();
            nudCantidad = new NumericUpDown();
            pnlFooter = new Panel();
            btnSiguiente = new Button();
            btnUltimo = new Button();
            btnAnterior = new Button();
            btnPrimero = new Button();
            lblOrdenesRepuestosTotales = new Label();
            lblPaginaActual = new Label();
            cbxRegistrosPorPagina = new ComboBox();
            lblShow = new Label();
            pnlSuperior.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbxIcono).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvRepuestos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            pnlFooter.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSuperior
            // 
            pnlSuperior.BackColor = Color.FromArgb(5, 8, 100);
            pnlSuperior.Controls.Add(btnCerrar);
            pnlSuperior.Controls.Add(lblTitulo);
            pnlSuperior.Controls.Add(pbxIcono);
            pnlSuperior.Dock = DockStyle.Top;
            pnlSuperior.Location = new Point(0, 0);
            pnlSuperior.Name = "pnlSuperior";
            pnlSuperior.Size = new Size(807, 34);
            pnlSuperior.TabIndex = 0;
            // 
            // btnCerrar
            // 
            btnCerrar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCerrar.BackColor = Color.FromArgb(5, 8, 100);
            btnCerrar.Cursor = Cursors.Hand;
            btnCerrar.FlatAppearance.BorderSize = 0;
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.Image = Properties.Resources.Cancelar;
            btnCerrar.Location = new Point(773, 2);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(30, 30);
            btnCerrar.TabIndex = 10;
            btnCerrar.UseVisualStyleBackColor = false;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.BackColor = Color.FromArgb(5, 8, 100);
            lblTitulo.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(42, 6);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(254, 21);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "Gestión de Repuestos por Orden";
            // 
            // pbxIcono
            // 
            pbxIcono.Image = Properties.Resources.OrdenRepuestos;
            pbxIcono.Location = new Point(8, 3);
            pbxIcono.Name = "pbxIcono";
            pbxIcono.Size = new Size(28, 28);
            pbxIcono.SizeMode = PictureBoxSizeMode.Zoom;
            pbxIcono.TabIndex = 0;
            pbxIcono.TabStop = false;
            // 
            // lblOrden
            // 
            lblOrden.AutoSize = true;
            lblOrden.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOrden.ForeColor = Color.Black;
            lblOrden.Location = new Point(20, 75);
            lblOrden.Name = "lblOrden";
            lblOrden.Size = new Size(110, 15);
            lblOrden.TabIndex = 1;
            lblOrden.Text = "Seleccionar orden:";
            // 
            // cboOrdenes
            // 
            cboOrdenes.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboOrdenes.DropDownStyle = ComboBoxStyle.DropDownList;
            cboOrdenes.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboOrdenes.FormattingEnabled = true;
            cboOrdenes.Location = new Point(150, 71);
            cboOrdenes.Name = "cboOrdenes";
            cboOrdenes.Size = new Size(350, 25);
            cboOrdenes.TabIndex = 2;
            cboOrdenes.SelectedIndexChanged += cboOrdenes_SelectedIndexChanged;
            // 
            // dgvRepuestos
            // 
            dgvRepuestos.AllowUserToAddRows = false;
            dgvRepuestos.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvRepuestos.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvRepuestos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvRepuestos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRepuestos.BackgroundColor = Color.White;
            dgvRepuestos.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dgvRepuestos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvRepuestos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvRepuestos.DefaultCellStyle = dataGridViewCellStyle3;
            dgvRepuestos.EnableHeadersVisualStyles = false;
            dgvRepuestos.GridColor = Color.FromArgb(226, 232, 240);
            dgvRepuestos.Location = new Point(20, 116);
            dgvRepuestos.MultiSelect = false;
            dgvRepuestos.Name = "dgvRepuestos";
            dgvRepuestos.ReadOnly = true;
            dgvRepuestos.RowHeadersVisible = false;
            dgvRepuestos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRepuestos.Size = new Size(760, 250);
            dgvRepuestos.TabIndex = 3;
            dgvRepuestos.CellContentClick += dgvRepuestos_CellContentClick;
            // 
            // btnAgregar
            // 
            btnAgregar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnAgregar.BackColor = Color.FromArgb(13, 110, 253);
            btnAgregar.Cursor = Cursors.Hand;
            btnAgregar.FlatAppearance.BorderSize = 0;
            btnAgregar.FlatStyle = FlatStyle.Flat;
            btnAgregar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAgregar.ForeColor = Color.White;
            btnAgregar.Location = new Point(20, 390);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(135, 32);
            btnAgregar.TabIndex = 4;
            btnAgregar.Text = "Agregar repuesto";
            btnAgregar.UseVisualStyleBackColor = false;
            // 
            // btnEditar
            // 
            btnEditar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnEditar.BackColor = Color.Gold;
            btnEditar.Cursor = Cursors.Hand;
            btnEditar.FlatAppearance.BorderSize = 0;
            btnEditar.FlatStyle = FlatStyle.Flat;
            btnEditar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEditar.ForeColor = Color.White;
            btnEditar.Location = new Point(197, 390);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(135, 32);
            btnEditar.TabIndex = 5;
            btnEditar.Text = "Editar repuesto";
            btnEditar.UseVisualStyleBackColor = false;
            // 
            // btnEliminar
            // 
            btnEliminar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnEliminar.BackColor = Color.Red;
            btnEliminar.Cursor = Cursors.Hand;
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(379, 390);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(135, 32);
            btnEliminar.TabIndex = 8;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            // 
            // cboEstadoAprobacion
            // 
            cboEstadoAprobacion.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            cboEstadoAprobacion.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEstadoAprobacion.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboEstadoAprobacion.FormattingEnabled = true;
            cboEstadoAprobacion.Location = new Point(20, 449);
            cboEstadoAprobacion.Name = "cboEstadoAprobacion";
            cboEstadoAprobacion.Size = new Size(220, 25);
            cboEstadoAprobacion.TabIndex = 9;
            cboEstadoAprobacion.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // lblEstado
            // 
            lblEstado.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEstado.ForeColor = Color.Black;
            lblEstado.Location = new Point(20, 430);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(46, 15);
            lblEstado.TabIndex = 10;
            lblEstado.Text = "Estado:";
            // 
            // lblArticulo
            // 
            lblArticulo.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblArticulo.AutoSize = true;
            lblArticulo.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblArticulo.ForeColor = Color.Black;
            lblArticulo.Location = new Point(270, 430);
            lblArticulo.Name = "lblArticulo";
            lblArticulo.Size = new Size(54, 15);
            lblArticulo.TabIndex = 11;
            lblArticulo.Text = "Artículo:";
            // 
            // cboCatalogo
            // 
            cboCatalogo.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            cboCatalogo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCatalogo.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboCatalogo.FormattingEnabled = true;
            cboCatalogo.Location = new Point(270, 449);
            cboCatalogo.Name = "cboCatalogo";
            cboCatalogo.Size = new Size(280, 25);
            cboCatalogo.TabIndex = 12;
            // 
            // lblCantidad
            // 
            lblCantidad.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblCantidad.AutoSize = true;
            lblCantidad.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCantidad.ForeColor = Color.Black;
            lblCantidad.Location = new Point(580, 430);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(58, 15);
            lblCantidad.TabIndex = 13;
            lblCantidad.Text = "Cantidad:";
            // 
            // nudCantidad
            // 
            nudCantidad.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            nudCantidad.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nudCantidad.Location = new Point(580, 449);
            nudCantidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(80, 24);
            nudCantidad.TabIndex = 14;
            nudCantidad.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.FromArgb(15, 23, 42);
            pnlFooter.Controls.Add(btnSiguiente);
            pnlFooter.Controls.Add(btnUltimo);
            pnlFooter.Controls.Add(btnAnterior);
            pnlFooter.Controls.Add(btnPrimero);
            pnlFooter.Controls.Add(lblOrdenesRepuestosTotales);
            pnlFooter.Controls.Add(lblPaginaActual);
            pnlFooter.Controls.Add(cbxRegistrosPorPagina);
            pnlFooter.Controls.Add(lblShow);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 513);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(807, 37);
            pnlFooter.TabIndex = 22;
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
            // 
            // lblOrdenesRepuestosTotales
            // 
            lblOrdenesRepuestosTotales.AutoSize = true;
            lblOrdenesRepuestosTotales.BackColor = Color.Transparent;
            lblOrdenesRepuestosTotales.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOrdenesRepuestosTotales.ForeColor = Color.White;
            lblOrdenesRepuestosTotales.Location = new Point(400, 10);
            lblOrdenesRepuestosTotales.Name = "lblOrdenesRepuestosTotales";
            lblOrdenesRepuestosTotales.Size = new Size(170, 15);
            lblOrdenesRepuestosTotales.TabIndex = 17;
            lblOrdenesRepuestosTotales.Text = "Ordenes Repuestos Totales: 0";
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
            // FrmOrdenRepuestos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(807, 550);
            Controls.Add(pnlFooter);
            Controls.Add(nudCantidad);
            Controls.Add(lblCantidad);
            Controls.Add(cboCatalogo);
            Controls.Add(lblArticulo);
            Controls.Add(lblEstado);
            Controls.Add(cboEstadoAprobacion);
            Controls.Add(btnEliminar);
            Controls.Add(btnEditar);
            Controls.Add(btnAgregar);
            Controls.Add(dgvRepuestos);
            Controls.Add(cboOrdenes);
            Controls.Add(lblOrden);
            Controls.Add(pnlSuperior);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmOrdenRepuestos";
            Text = "FrmOrdenRepuestos";
            Load += FrmOrdenRepuestos_Load;
            pnlSuperior.ResumeLayout(false);
            pnlSuperior.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbxIcono).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvRepuestos).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            pnlFooter.ResumeLayout(false);
            pnlFooter.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlSuperior;
        private PictureBox pbxIcono;
        private Label lblTitulo;
        private Label lblOrden;
        private ComboBox cboOrdenes;
        private DataGridView dgvRepuestos;
        private Button btnAgregar;
        private Button btnEditar;
        private Button btnEliminar;
        private ComboBox cboEstadoAprobacion;
        private Button btnCerrar;
        private Label lblEstado;
        private Label lblArticulo;
        private ComboBox cboCatalogo;
        private Label lblCantidad;
        private NumericUpDown nudCantidad;
        private Panel pnlFooter;
        private Button btnSiguiente;
        private Button btnUltimo;
        private Button btnAnterior;
        private Button btnPrimero;
        public Label lblOrdenesRepuestosTotales;
        public Label lblPaginaActual;
        private ComboBox cbxRegistrosPorPagina;
        public Label lblShow;
    }
}