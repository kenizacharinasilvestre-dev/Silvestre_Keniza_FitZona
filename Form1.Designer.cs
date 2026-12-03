namespace GimnasioFitZona
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlEncabezado = new Panel();
            label1 = new Label();
            lblEncabezado = new Label();
            grpCliente = new GroupBox();
            nudEdad = new NumericUpDown();
            txtTelefono = new TextBox();
            txtNombre = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            grpPlan = new GroupBox();
            rbPremium = new RadioButton();
            rbEstandar = new RadioButton();
            rbBasico = new RadioButton();
            grpServicios = new GroupBox();
            chkSpinning = new CheckBox();
            chkCasillero = new CheckBox();
            chkEntrenador = new CheckBox();
            grpPago = new GroupBox();
            rbTransferencia = new RadioButton();
            rbTarjeta = new RadioButton();
            rbEfectivo = new RadioButton();
            pnlResumen = new Panel();
            lblTotal = new Label();
            lblRecargo = new Label();
            lblDescuento = new Label();
            lblSubtotal = new Label();
            pnlBotones = new Panel();
            btnSalir = new Button();
            btnLimpiar = new Button();
            btnCalcular = new Button();
            pnlEncabezado.SuspendLayout();
            grpCliente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudEdad).BeginInit();
            grpPlan.SuspendLayout();
            grpServicios.SuspendLayout();
            grpPago.SuspendLayout();
            pnlResumen.SuspendLayout();
            pnlBotones.SuspendLayout();
            SuspendLayout();
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.LightSeaGreen;
            pnlEncabezado.Controls.Add(label1);
            pnlEncabezado.Controls.Add(lblEncabezado);
            pnlEncabezado.Dock = DockStyle.Top;
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(979, 92);
            pnlEncabezado.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Variable Display", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(334, 46);
            label1.Name = "label1";
            label1.Size = new Size(281, 24);
            label1.TabIndex = 1;
            label1.Text = "Formulario de inscripcion mensual";
            // 
            // lblEncabezado
            // 
            lblEncabezado.AutoSize = true;
            lblEncabezado.Font = new Font("Segoe UI Variable Small Semibol", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEncabezado.ForeColor = SystemColors.ButtonFace;
            lblEncabezado.Location = new Point(334, 9);
            lblEncabezado.Name = "lblEncabezado";
            lblEncabezado.Size = new Size(282, 37);
            lblEncabezado.TabIndex = 0;
            lblEncabezado.Text = "GIMNASIO FITZONA";
            // 
            // grpCliente
            // 
            grpCliente.Controls.Add(nudEdad);
            grpCliente.Controls.Add(txtTelefono);
            grpCliente.Controls.Add(txtNombre);
            grpCliente.Controls.Add(label4);
            grpCliente.Controls.Add(label3);
            grpCliente.Controls.Add(label2);
            grpCliente.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpCliente.ForeColor = Color.LightSeaGreen;
            grpCliente.Location = new Point(12, 114);
            grpCliente.Name = "grpCliente";
            grpCliente.Size = new Size(937, 125);
            grpCliente.TabIndex = 1;
            grpCliente.TabStop = false;
            grpCliente.Text = "Datos del cliente";
            // 
            // nudEdad
            // 
            nudEdad.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nudEdad.Location = new Point(680, 78);
            nudEdad.Name = "nudEdad";
            nudEdad.Size = new Size(104, 27);
            nudEdad.TabIndex = 5;
            // 
            // txtTelefono
            // 
            txtTelefono.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTelefono.Location = new Point(157, 78);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(248, 27);
            txtTelefono.TabIndex = 4;
            // 
            // txtNombre
            // 
            txtNombre.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNombre.Location = new Point(157, 31);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(737, 27);
            txtNombre.TabIndex = 3;
            txtNombre.TextChanged += txtNombre_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Black;
            label4.Location = new Point(617, 78);
            label4.Name = "label4";
            label4.Size = new Size(46, 20);
            label4.TabIndex = 2;
            label4.Text = "Edad:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(10, 78);
            label3.Name = "label3";
            label3.Size = new Size(70, 20);
            label3.TabIndex = 1;
            label3.Text = "Telefono:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(10, 31);
            label2.Name = "label2";
            label2.Size = new Size(137, 20);
            label2.TabIndex = 0;
            label2.Text = "Nombre Completo:";
            // 
            // grpPlan
            // 
            grpPlan.Controls.Add(rbPremium);
            grpPlan.Controls.Add(rbEstandar);
            grpPlan.Controls.Add(rbBasico);
            grpPlan.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpPlan.ForeColor = Color.LightSeaGreen;
            grpPlan.Location = new Point(12, 260);
            grpPlan.Name = "grpPlan";
            grpPlan.Size = new Size(271, 135);
            grpPlan.TabIndex = 2;
            grpPlan.TabStop = false;
            grpPlan.Text = "Plan";
            // 
            // rbPremium
            // 
            rbPremium.AutoSize = true;
            rbPremium.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbPremium.ForeColor = Color.Black;
            rbPremium.Location = new Point(10, 98);
            rbPremium.Name = "rbPremium";
            rbPremium.Size = new Size(89, 24);
            rbPremium.TabIndex = 2;
            rbPremium.TabStop = true;
            rbPremium.Text = "Premium";
            rbPremium.UseVisualStyleBackColor = true;
            // 
            // rbEstandar
            // 
            rbEstandar.AutoSize = true;
            rbEstandar.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbEstandar.ForeColor = Color.Black;
            rbEstandar.Location = new Point(10, 68);
            rbEstandar.Name = "rbEstandar";
            rbEstandar.Size = new Size(87, 24);
            rbEstandar.TabIndex = 1;
            rbEstandar.TabStop = true;
            rbEstandar.Text = "Estandar";
            rbEstandar.UseVisualStyleBackColor = true;
            // 
            // rbBasico
            // 
            rbBasico.AutoSize = true;
            rbBasico.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbBasico.ForeColor = Color.Black;
            rbBasico.Location = new Point(10, 38);
            rbBasico.Name = "rbBasico";
            rbBasico.Size = new Size(73, 24);
            rbBasico.TabIndex = 0;
            rbBasico.TabStop = true;
            rbBasico.Text = "Basico";
            rbBasico.UseVisualStyleBackColor = true;
            // 
            // grpServicios
            // 
            grpServicios.Controls.Add(chkSpinning);
            grpServicios.Controls.Add(chkCasillero);
            grpServicios.Controls.Add(chkEntrenador);
            grpServicios.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpServicios.ForeColor = Color.LightSeaGreen;
            grpServicios.Location = new Point(319, 260);
            grpServicios.Name = "grpServicios";
            grpServicios.Size = new Size(271, 135);
            grpServicios.TabIndex = 3;
            grpServicios.TabStop = false;
            grpServicios.Text = "Servicios";
            // 
            // chkSpinning
            // 
            chkSpinning.AutoSize = true;
            chkSpinning.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkSpinning.ForeColor = Color.Black;
            chkSpinning.Location = new Point(6, 98);
            chkSpinning.Name = "chkSpinning";
            chkSpinning.Size = new Size(153, 24);
            chkSpinning.TabIndex = 2;
            chkSpinning.Text = "Clases de spinning";
            chkSpinning.UseVisualStyleBackColor = true;
            chkSpinning.CheckedChanged += checkBox3_CheckedChanged;
            // 
            // chkCasillero
            // 
            chkCasillero.AutoSize = true;
            chkCasillero.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkCasillero.ForeColor = Color.Black;
            chkCasillero.Location = new Point(6, 69);
            chkCasillero.Name = "chkCasillero";
            chkCasillero.Size = new Size(88, 24);
            chkCasillero.TabIndex = 1;
            chkCasillero.Text = "Casillero";
            chkCasillero.UseVisualStyleBackColor = true;
            // 
            // chkEntrenador
            // 
            chkEntrenador.AutoSize = true;
            chkEntrenador.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkEntrenador.ForeColor = Color.Black;
            chkEntrenador.Location = new Point(6, 39);
            chkEntrenador.Name = "chkEntrenador";
            chkEntrenador.Size = new Size(104, 24);
            chkEntrenador.TabIndex = 0;
            chkEntrenador.Text = "Entrenador";
            chkEntrenador.UseVisualStyleBackColor = true;
            // 
            // grpPago
            // 
            grpPago.Controls.Add(rbTransferencia);
            grpPago.Controls.Add(rbTarjeta);
            grpPago.Controls.Add(rbEfectivo);
            grpPago.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpPago.ForeColor = Color.LightSeaGreen;
            grpPago.Location = new Point(629, 260);
            grpPago.Name = "grpPago";
            grpPago.Size = new Size(271, 135);
            grpPago.TabIndex = 4;
            grpPago.TabStop = false;
            grpPago.Text = "Forma de pago";
            // 
            // rbTransferencia
            // 
            rbTransferencia.AutoSize = true;
            rbTransferencia.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbTransferencia.ForeColor = Color.Black;
            rbTransferencia.Location = new Point(15, 97);
            rbTransferencia.Name = "rbTransferencia";
            rbTransferencia.Size = new Size(117, 24);
            rbTransferencia.TabIndex = 2;
            rbTransferencia.TabStop = true;
            rbTransferencia.Text = "Transferencia";
            rbTransferencia.UseVisualStyleBackColor = true;
            // 
            // rbTarjeta
            // 
            rbTarjeta.AutoSize = true;
            rbTarjeta.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbTarjeta.ForeColor = Color.Black;
            rbTarjeta.Location = new Point(15, 68);
            rbTarjeta.Name = "rbTarjeta";
            rbTarjeta.Size = new Size(74, 24);
            rbTarjeta.TabIndex = 1;
            rbTarjeta.TabStop = true;
            rbTarjeta.Text = "Tarjeta";
            rbTarjeta.UseVisualStyleBackColor = true;
            // 
            // rbEfectivo
            // 
            rbEfectivo.AutoSize = true;
            rbEfectivo.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbEfectivo.ForeColor = Color.Black;
            rbEfectivo.Location = new Point(15, 39);
            rbEfectivo.Name = "rbEfectivo";
            rbEfectivo.Size = new Size(83, 24);
            rbEfectivo.TabIndex = 0;
            rbEfectivo.TabStop = true;
            rbEfectivo.Text = "Efectivo";
            rbEfectivo.UseVisualStyleBackColor = true;
            // 
            // pnlResumen
            // 
            pnlResumen.BackColor = Color.LightCyan;
            pnlResumen.Controls.Add(lblTotal);
            pnlResumen.Controls.Add(lblRecargo);
            pnlResumen.Controls.Add(lblDescuento);
            pnlResumen.Controls.Add(lblSubtotal);
            pnlResumen.Location = new Point(0, 417);
            pnlResumen.Name = "pnlResumen";
            pnlResumen.Size = new Size(979, 173);
            pnlResumen.TabIndex = 5;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.ForeColor = Color.LightSeaGreen;
            lblTotal.Location = new Point(22, 130);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(268, 28);
            lblTotal.TabIndex = 3;
            lblTotal.Text = "TOTAL A PAGAR:   RD$0.00";
            lblTotal.Click += lblTotal_Click;
            // 
            // lblRecargo
            // 
            lblRecargo.AutoSize = true;
            lblRecargo.Location = new Point(22, 94);
            lblRecargo.Name = "lblRecargo";
            lblRecargo.Size = new Size(202, 20);
            lblRecargo.TabIndex = 2;
            lblRecargo.Text = "Recargo:                   RD$ 0.00";
            // 
            // lblDescuento
            // 
            lblDescuento.AutoSize = true;
            lblDescuento.Location = new Point(22, 60);
            lblDescuento.Name = "lblDescuento";
            lblDescuento.Size = new Size(201, 20);
            lblDescuento.TabIndex = 1;
            lblDescuento.Text = "Descuento:               RD$ 0.00";
            // 
            // lblSubtotal
            // 
            lblSubtotal.AutoSize = true;
            lblSubtotal.Location = new Point(22, 25);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(203, 20);
            lblSubtotal.TabIndex = 0;
            lblSubtotal.Text = "Subtotal:                   RD$ 0.00";
            // 
            // pnlBotones
            // 
            pnlBotones.BackColor = Color.Azure;
            pnlBotones.Controls.Add(btnSalir);
            pnlBotones.Controls.Add(btnLimpiar);
            pnlBotones.Controls.Add(btnCalcular);
            pnlBotones.Dock = DockStyle.Bottom;
            pnlBotones.Location = new Point(0, 607);
            pnlBotones.Name = "pnlBotones";
            pnlBotones.Size = new Size(979, 103);
            pnlBotones.TabIndex = 6;
            // 
            // btnSalir
            // 
            btnSalir.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSalir.Location = new Point(644, 33);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(189, 42);
            btnSalir.TabIndex = 2;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpiar.Location = new Point(380, 33);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(189, 42);
            btnLimpiar.TabIndex = 1;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            // 
            // btnCalcular
            // 
            btnCalcular.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCalcular.ForeColor = Color.Black;
            btnCalcular.Location = new Point(94, 33);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(189, 42);
            btnCalcular.TabIndex = 0;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(979, 710);
            Controls.Add(pnlBotones);
            Controls.Add(pnlResumen);
            Controls.Add(grpPago);
            Controls.Add(grpServicios);
            Controls.Add(grpPlan);
            Controls.Add(grpCliente);
            Controls.Add(pnlEncabezado);
            Name = "Form1";
            Text = "Form1";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            grpCliente.ResumeLayout(false);
            grpCliente.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudEdad).EndInit();
            grpPlan.ResumeLayout(false);
            grpPlan.PerformLayout();
            grpServicios.ResumeLayout(false);
            grpServicios.PerformLayout();
            grpPago.ResumeLayout(false);
            grpPago.PerformLayout();
            pnlResumen.ResumeLayout(false);
            pnlResumen.PerformLayout();
            pnlBotones.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlEncabezado;
        private Label lblEncabezado;
        private Label label1;
        private GroupBox grpCliente;
        private Label label3;
        private Label label2;
        private NumericUpDown nudEdad;
        private TextBox txtTelefono;
        private TextBox txtNombre;
        private Label label4;
        private GroupBox grpPlan;
        private RadioButton rbPremium;
        private RadioButton rbEstandar;
        private RadioButton rbBasico;
        private GroupBox grpServicios;
        private CheckBox chkSpinning;
        private CheckBox chkCasillero;
        private CheckBox chkEntrenador;
        private GroupBox grpPago;
        private RadioButton rbTransferencia;
        private RadioButton rbTarjeta;
        private RadioButton rbEfectivo;
        private Panel pnlResumen;
        private Label lblSubtotal;
        private Label lblTotal;
        private Label lblRecargo;
        private Label lblDescuento;
        private Panel pnlBotones;
        private Button btnSalir;
        private Button btnLimpiar;
        private Button btnCalcular;
    }
}
