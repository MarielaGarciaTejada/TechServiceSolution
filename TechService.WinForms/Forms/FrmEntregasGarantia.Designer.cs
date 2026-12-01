namespace TechService.WinForms.Forms
{
    partial class FrmEntregasGarantia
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
            DataGridViewCellStyle headerCellStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle alternatingRowStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle defaultCellStyle = new DataGridViewCellStyle();
            pnlTop = new Panel();
            pbxIcono = new PictureBox();
            btnCLose = new Button();
            lblTitulo = new Label();
            lblTracking = new Label();
            txtTracking = new TextBox();
            btnBuscar = new Button();
            lblOrden = new Label();
            comboBox1 = new ComboBox();
            lblClienteT = new Label();
            lblCliente = new Label();
            lblEquipoT = new Label();
            lblEquipo = new Label();
            lblManoObraT = new Label();
            lblManoObra = new Label();
            lblRepuestosT = new Label();
            lblRepuestos = new Label();
            lblTotalT = new Label();
            lblTotal = new Label();
            lblMetodoT = new Label();
            cmbMetodoPago = new ComboBox();
            lblGarantiaT = new Label();
            txtObservacion = new TextBox();
            lblObservacion = new Label();
            nudDiasGarantia = new NumericUpDown();
            btnConfirmar = new Button();
            btnLimpiar = new Button();
            dgvEntregas = new DataGridView();
            pnlFooter = new Panel();
            btnSiguiente = new Button();
            btnUltimo = new Button();
            btnAnterior = new Button();
            btnPrimero = new Button();
            lblEntregasTotales = new Label();
            lblPaginaActual = new Label();
            cbxRegistrosPorPagina = new ComboBox();
            lblShow = new Label();
            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbxIcono).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudDiasGarantia).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvEntregas).BeginInit();
            pnlFooter.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.FromArgb(5, 8, 100);
            pnlTop.Controls.Add(btnCLose);
            pnlTop.Controls.Add(lblTitulo);
            pnlTop.Controls.Add(pbxIcono);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(805, 34);
            pnlTop.TabIndex = 0;
            // 
            // pbxIcono
            // 
            pbxIcono.Image = Properties.Resources.EntregasGarantia;
            pbxIcono.Location = new Point(8, 3);
            pbxIcono.Name = "pbxIcono";
            pbxIcono.Size = new Size(28, 28);
            pbxIcono.SizeMode = PictureBoxSizeMode.Zoom;
            pbxIcono.TabIndex = 0;
            pbxIcono.TabStop = false;
            // 
            // btnCLose
            // 
            btnCLose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCLose.BackColor = Color.FromArgb(5, 8, 100);
            btnCLose.Cursor = Cursors.Hand;
            btnCLose.FlatAppearance.BorderSize = 0;
            btnCLose.FlatStyle = FlatStyle.Flat;
            btnCLose.Image = Properties.Resources.Cancelar;
            btnCLose.Location = new Point(771, 2);
            btnCLose.Name = "btnCLose";
            btnCLose.Size = new Size(30, 30);
            btnCLose.TabIndex = 2;
            btnCLose.UseVisualStyleBackColor = false;
            btnCLose.Click += btnCLose_Click;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.BackColor = Color.FromArgb(5, 8, 100);
            lblTitulo.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(42, 6);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(165, 21);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "Entregas y Garantías";
            lblTitulo.Click += label1_Click;
            // 
            // lblTracking
            // 
            lblTracking.AutoSize = true;
            lblTracking.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTracking.ForeColor = Color.Black;
            lblTracking.Location = new Point(20, 70);
            lblTracking.Name = "lblTracking";
            lblTracking.Size = new Size(57, 15);
            lblTracking.TabIndex = 1;
            lblTracking.Text = "Tracking:";
            lblTracking.Click += lblTracking_Click;
            // 
            // txtTracking
            // 
            txtTracking.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTracking.Location = new Point(100, 66);
            txtTracking.Name = "txtTracking";
            txtTracking.Size = new Size(200, 24);
            txtTracking.TabIndex = 2;
            txtTracking.TextChanged += txtTracking_TextChanged;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = Color.FromArgb(13, 110, 253);
            btnBuscar.Cursor = Cursors.Hand;
            btnBuscar.FlatAppearance.BorderSize = 0;
            btnBuscar.FlatStyle = FlatStyle.Flat;
            btnBuscar.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBuscar.ForeColor = Color.White;
            btnBuscar.Location = new Point(310, 64);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(90, 28);
            btnBuscar.TabIndex = 3;
            btnBuscar.Text = "🔍 Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            // 
            // lblOrden
            // 
            lblOrden.AutoSize = true;
            lblOrden.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOrden.ForeColor = Color.Black;
            lblOrden.Location = new Point(20, 110);
            lblOrden.Name = "lblOrden";
            lblOrden.Size = new Size(98, 15);
            lblOrden.TabIndex = 4;
            lblOrden.Text = "Orden reparada:";
            // 
            // comboBox1
            // 
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(130, 106);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(300, 24);
            comboBox1.TabIndex = 5;
            // 
            // lblClienteT
            // 
            lblClienteT.AutoSize = true;
            lblClienteT.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblClienteT.ForeColor = Color.Black;
            lblClienteT.Location = new Point(20, 150);
            lblClienteT.Name = "lblClienteT";
            lblClienteT.Size = new Size(49, 15);
            lblClienteT.TabIndex = 6;
            lblClienteT.Text = "Cliente:";
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCliente.ForeColor = Color.FromArgb(15, 23, 42);
            lblCliente.Location = new Point(130, 150);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(12, 17);
            lblCliente.TabIndex = 7;
            lblCliente.Text = "-";
            lblCliente.Click += label2_Click;
            // 
            // lblEquipoT
            // 
            lblEquipoT.AutoSize = true;
            lblEquipoT.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEquipoT.ForeColor = Color.Black;
            lblEquipoT.Location = new Point(20, 180);
            lblEquipoT.Name = "lblEquipoT";
            lblEquipoT.Size = new Size(49, 15);
            lblEquipoT.TabIndex = 9;
            lblEquipoT.Text = "Equipo:";
            // 
            // lblEquipo
            // 
            lblEquipo.AutoSize = true;
            lblEquipo.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEquipo.ForeColor = Color.FromArgb(15, 23, 42);
            lblEquipo.Location = new Point(130, 180);
            lblEquipo.Name = "lblEquipo";
            lblEquipo.Size = new Size(12, 17);
            lblEquipo.TabIndex = 10;
            lblEquipo.Text = "-";
            // 
            // lblManoObraT
            // 
            lblManoObraT.AutoSize = true;
            lblManoObraT.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblManoObraT.ForeColor = Color.Black;
            lblManoObraT.Location = new Point(20, 210);
            lblManoObraT.Name = "lblManoObraT";
            lblManoObraT.Size = new Size(88, 15);
            lblManoObraT.TabIndex = 11;
            lblManoObraT.Text = "Mano de obra:";
            // 
            // lblManoObra
            // 
            lblManoObra.AutoSize = true;
            lblManoObra.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblManoObra.ForeColor = Color.FromArgb(15, 23, 42);
            lblManoObra.Location = new Point(130, 210);
            lblManoObra.Name = "lblManoObra";
            lblManoObra.Size = new Size(32, 17);
            lblManoObra.TabIndex = 12;
            lblManoObra.Text = "0.00";
            // 
            // lblRepuestosT
            // 
            lblRepuestosT.AutoSize = true;
            lblRepuestosT.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRepuestosT.ForeColor = Color.Black;
            lblRepuestosT.Location = new Point(20, 240);
            lblRepuestosT.Name = "lblRepuestosT";
            lblRepuestosT.Size = new Size(129, 15);
            lblRepuestosT.TabIndex = 13;
            lblRepuestosT.Text = "Repuestos aprobados:";
            // 
            // lblRepuestos
            // 
            lblRepuestos.AutoSize = true;
            lblRepuestos.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRepuestos.ForeColor = Color.FromArgb(15, 23, 42);
            lblRepuestos.Location = new Point(180, 240);
            lblRepuestos.Name = "lblRepuestos";
            lblRepuestos.Size = new Size(32, 17);
            lblRepuestos.TabIndex = 14;
            lblRepuestos.Text = "0.00";
            // 
            // lblTotalT
            // 
            lblTotalT.AutoSize = true;
            lblTotalT.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalT.ForeColor = Color.Black;
            lblTotalT.Location = new Point(20, 270);
            lblTotalT.Name = "lblTotalT";
            lblTotalT.Size = new Size(86, 15);
            lblTotalT.TabIndex = 15;
            lblTotalT.Text = "Total a cobrar:";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.ForeColor = Color.FromArgb(16, 185, 129);
            lblTotal.Location = new Point(180, 269);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(36, 19);
            lblTotal.TabIndex = 16;
            lblTotal.Text = "0.00";
            // 
            // lblMetodoT
            // 
            lblMetodoT.AutoSize = true;
            lblMetodoT.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMetodoT.ForeColor = Color.Black;
            lblMetodoT.Location = new Point(450, 110);
            lblMetodoT.Name = "lblMetodoT";
            lblMetodoT.Size = new Size(103, 15);
            lblMetodoT.TabIndex = 17;
            lblMetodoT.Text = "Método de pago:";
            // 
            // cmbMetodoPago
            // 
            cmbMetodoPago.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMetodoPago.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbMetodoPago.FormattingEnabled = true;
            cmbMetodoPago.Location = new Point(570, 106);
            cmbMetodoPago.Name = "cmbMetodoPago";
            cmbMetodoPago.Size = new Size(180, 24);
            cmbMetodoPago.TabIndex = 18;
            // 
            // lblGarantiaT
            // 
            lblGarantiaT.AutoSize = true;
            lblGarantiaT.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGarantiaT.ForeColor = Color.Black;
            lblGarantiaT.Location = new Point(450, 150);
            lblGarantiaT.Name = "lblGarantiaT";
            lblGarantiaT.Size = new Size(98, 15);
            lblGarantiaT.TabIndex = 19;
            lblGarantiaT.Text = "Días de garantía:";
            // 
            // txtObservacion
            // 
            txtObservacion.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtObservacion.Location = new Point(20, 315);
            txtObservacion.Multiline = true;
            txtObservacion.Name = "txtObservacion";
            txtObservacion.Size = new Size(420, 68);
            txtObservacion.TabIndex = 20;
            txtObservacion.TextChanged += txtObservacion_TextChanged;
            // 
            // lblObservacion
            // 
            lblObservacion.AutoSize = true;
            lblObservacion.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblObservacion.ForeColor = Color.Black;
            lblObservacion.Location = new Point(20, 295);
            lblObservacion.Name = "lblObservacion";
            lblObservacion.Size = new Size(107, 15);
            lblObservacion.TabIndex = 21;
            lblObservacion.Text = "Observación final:";
            // 
            // nudDiasGarantia
            // 
            nudDiasGarantia.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nudDiasGarantia.Location = new Point(570, 146);
            nudDiasGarantia.Maximum = new decimal(new int[] { 365, 0, 0, 0 });
            nudDiasGarantia.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudDiasGarantia.Name = "nudDiasGarantia";
            nudDiasGarantia.Size = new Size(120, 24);
            nudDiasGarantia.TabIndex = 22;
            nudDiasGarantia.Value = new decimal(new int[] { 30, 0, 0, 0 });
            // 
            // btnConfirmar
            // 
            btnConfirmar.BackColor = Color.ForestGreen;
            btnConfirmar.Cursor = Cursors.Hand;
            btnConfirmar.FlatAppearance.BorderSize = 0;
            btnConfirmar.FlatStyle = FlatStyle.Flat;
            btnConfirmar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnConfirmar.ForeColor = Color.White;
            btnConfirmar.Location = new Point(20, 398);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(120, 30);
            btnConfirmar.TabIndex = 23;
            btnConfirmar.Text = "Confirmar";
            btnConfirmar.UseVisualStyleBackColor = false;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.FromArgb(100, 116, 139);
            btnLimpiar.Cursor = Cursors.Hand;
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.Location = new Point(161, 398);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(110, 30);
            btnLimpiar.TabIndex = 24;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            // 
            // dgvEntregas
            // 
            dgvEntregas.AllowUserToAddRows = false;
            dgvEntregas.AllowUserToDeleteRows = false;
            alternatingRowStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgvEntregas.AlternatingRowsDefaultCellStyle = alternatingRowStyle;
            dgvEntregas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvEntregas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEntregas.BackgroundColor = Color.White;
            dgvEntregas.BorderStyle = BorderStyle.None;
            headerCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerCellStyle.BackColor = Color.FromArgb(15, 23, 42);
            headerCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            headerCellStyle.ForeColor = Color.White;
            dgvEntregas.ColumnHeadersDefaultCellStyle = headerCellStyle;
            dgvEntregas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            defaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            defaultCellStyle.BackColor = Color.White;
            defaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            defaultCellStyle.ForeColor = Color.FromArgb(15, 23, 42);
            defaultCellStyle.SelectionBackColor = SystemColors.Highlight;
            defaultCellStyle.SelectionForeColor = SystemColors.HighlightText;
            dgvEntregas.DefaultCellStyle = defaultCellStyle;
            dgvEntregas.EnableHeadersVisualStyles = false;
            dgvEntregas.GridColor = Color.FromArgb(226, 232, 240);
            dgvEntregas.Location = new Point(20, 445);
            dgvEntregas.MultiSelect = false;
            dgvEntregas.Name = "dgvEntregas";
            dgvEntregas.ReadOnly = true;
            dgvEntregas.RowHeadersVisible = false;
            dgvEntregas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEntregas.Size = new Size(760, 100);
            dgvEntregas.TabIndex = 25;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.FromArgb(15, 23, 42);
            pnlFooter.Controls.Add(btnSiguiente);
            pnlFooter.Controls.Add(btnUltimo);
            pnlFooter.Controls.Add(btnAnterior);
            pnlFooter.Controls.Add(btnPrimero);
            pnlFooter.Controls.Add(lblEntregasTotales);
            pnlFooter.Controls.Add(lblPaginaActual);
            pnlFooter.Controls.Add(cbxRegistrosPorPagina);
            pnlFooter.Controls.Add(lblShow);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 553);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(805, 37);
            pnlFooter.TabIndex = 26;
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
            // lblEntregasTotales
            // 
            lblEntregasTotales.AutoSize = true;
            lblEntregasTotales.BackColor = Color.Transparent;
            lblEntregasTotales.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEntregasTotales.ForeColor = Color.White;
            lblEntregasTotales.Location = new Point(400, 10);
            lblEntregasTotales.Name = "lblEntregasTotales";
            lblEntregasTotales.Size = new Size(115, 15);
            lblEntregasTotales.TabIndex = 17;
            lblEntregasTotales.Text = "Total de Entregas: 0";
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
            // FrmEntregasGarantia
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(805, 590);
            Controls.Add(pnlFooter);
            Controls.Add(dgvEntregas);
            Controls.Add(btnLimpiar);
            Controls.Add(btnConfirmar);
            Controls.Add(nudDiasGarantia);
            Controls.Add(lblObservacion);
            Controls.Add(txtObservacion);
            Controls.Add(lblGarantiaT);
            Controls.Add(cmbMetodoPago);
            Controls.Add(lblMetodoT);
            Controls.Add(lblTotal);
            Controls.Add(lblTotalT);
            Controls.Add(lblRepuestos);
            Controls.Add(lblRepuestosT);
            Controls.Add(lblManoObra);
            Controls.Add(lblManoObraT);
            Controls.Add(lblEquipo);
            Controls.Add(lblEquipoT);
            Controls.Add(lblCliente);
            Controls.Add(lblClienteT);
            Controls.Add(comboBox1);
            Controls.Add(lblOrden);
            Controls.Add(btnBuscar);
            Controls.Add(txtTracking);
            Controls.Add(lblTracking);
            Controls.Add(pnlTop);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmEntregasGarantia";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Entregas y Garantías";
            Load += FrmEntregasGarantia_Load;
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbxIcono).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudDiasGarantia).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvEntregas).EndInit();
            pnlFooter.ResumeLayout(false);
            pnlFooter.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlTop;
        private PictureBox pbxIcono;
        private Label lblTitulo;
        private Button btnCLose;
        private Label lblTracking;
        private TextBox txtTracking;
        private Button btnBuscar;
        private Label lblOrden;
        private ComboBox comboBox1;
        private Label lblClienteT;
        private Label lblCliente;
        private Label lblEquipoT;
        private Label lblEquipo;
        private Label lblManoObraT;
        private Label lblManoObra;
        private Label lblRepuestosT;
        private Label lblRepuestos;
        private Label lblTotalT;
        private Label lblTotal;
        private Label lblMetodoT;
        private ComboBox cmbMetodoPago;
        private Label lblGarantiaT;
        private TextBox txtObservacion;
        private Label lblObservacion;
        private NumericUpDown nudDiasGarantia;
        private Button btnConfirmar;
        private Button btnLimpiar;
        private DataGridView dgvEntregas;
        private Panel pnlFooter;
        private Button btnSiguiente;
        private Button btnUltimo;
        private Button btnAnterior;
        private Button btnPrimero;
        public Label lblEntregasTotales;
        public Label lblPaginaActual;
        private ComboBox cbxRegistrosPorPagina;
        public Label lblShow;
    }
}