using System;
using System.Windows.Forms;

namespace GimnasioFitZona
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            nudEdad.Minimum = 14;
            nudEdad.Maximum = 80;
            nudEdad.Value = 18;

            grpServicios.Enabled = false;
            pnlResumen.Visible = false;

            btnCalcular.Click += btnCalcular_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnSalir.Click += btnSalir_Click;

            rbBasico.CheckedChanged += Plan_CheckedChanged;
            rbEstandar.CheckedChanged += Plan_CheckedChanged;
            rbPremium.CheckedChanged += Plan_CheckedChanged;
        }

        private void Plan_CheckedChanged(object sender, EventArgs e)
        {
            bool hayPlanSeleccionado =
                rbBasico.Checked ||
                rbEstandar.Checked ||
                rbPremium.Checked;

            grpServicios.Enabled = hayPlanSeleccionado;

            if (!hayPlanSeleccionado)
            {
                chkEntrenador.Checked = false;
                chkCasillero.Checked = false;
                chkSpinning.Checked = false;
            }
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show(
                    "Debe ingresar el nombre del cliente.",
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtNombre.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                MessageBox.Show(
                    "Debe ingresar el teléfono del cliente.",
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtTelefono.Focus();
                return;
            }

            if (!rbBasico.Checked &&
                !rbEstandar.Checked &&
                !rbPremium.Checked)
            {
                MessageBox.Show(
                    "Debe seleccionar un plan.",
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (!rbEfectivo.Checked &&
                !rbTarjeta.Checked &&
                !rbTransferencia.Checked)
            {
                MessageBox.Show(
                    "Debe seleccionar una forma de pago.",
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            decimal precioPlan = 0;

            if (rbBasico.Checked)
            {
                precioPlan = 1200;
            }
            else if (rbEstandar.Checked)
            {
                precioPlan = 1800;
            }
            else if (rbPremium.Checked)
            {
                precioPlan = 2500;
            }

            decimal precioServicios = 0;

            if (chkEntrenador.Checked)
            {
                precioServicios += 1000;
            }

            if (chkCasillero.Checked)
            {
                precioServicios += 300;
            }

            if (chkSpinning.Checked)
            {
                precioServicios += 500;
            }

            decimal subtotal = precioPlan + precioServicios;
            decimal descuento = 0;
            decimal recargo = 0;

            if (rbEfectivo.Checked)
            {
                descuento = subtotal * 0.05m;
            }
            else if (rbTarjeta.Checked)
            {
                recargo = subtotal * 0.03m;
            }

            decimal total = subtotal - descuento + recargo;

            lblSubtotal.Text = "Subtotal: RD$ " + subtotal.ToString("N2");

            lblDescuento.Text = "Descuento: RD$ " + descuento.ToString("N2");

            lblRecargo.Text = "Recargo: RD$ " + recargo.ToString("N2");

            lblTotal.Text = "TOTAL A PAGAR: RD$ " + total.ToString("N2");

            pnlResumen.Visible = true;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtTelefono.Clear();

            nudEdad.Value = 18;

            rbBasico.Checked = false;
            rbEstandar.Checked = false;
            rbPremium.Checked = false;

            chkEntrenador.Checked = false;
            chkCasillero.Checked = false;
            chkSpinning.Checked = false;

            rbEfectivo.Checked = false;
            rbTarjeta.Checked = false;
            rbTransferencia.Checked = false;

            grpServicios.Enabled = false;

            pnlResumen.Visible = false;

            lblSubtotal.Text = "Subtotal: RD$ 0.00";
            lblDescuento.Text = "Descuento: RD$ 0.00";
            lblRecargo.Text = "Recargo: RD$ 0.00";
            lblTotal.Text = "TOTAL A PAGAR: RD$ 0.00";

            txtNombre.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de que desea salir del programa?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
        private void txtNombre_TextChanged(object sender, EventArgs e)
        {
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void lblTotal_Click(object sender, EventArgs e)
        {
        }
    }
}