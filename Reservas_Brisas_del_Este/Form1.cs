using System.Runtime.InteropServices.Marshalling;
using System.Text.RegularExpressions;
namespace Reservas_Brisas_del_Este
{
    public partial class frmReservas : Form
    {
        private int contadorReservas = 0;
        private decimal acumuladoIngresos = 0m;
        public frmReservas()
        {
            InitializeComponent();
        }
        private decimal ObtenerTarifa()
        {
            switch (cboTipo.Text)
            {
                case "Sencilla": return 2000m;
                case "Doble": return 3200m;
                case "Suite": return 5500m;
                default: return 0m;
            }
        }

        private bool ValidarCampos(out int habitacion, out int noches)
        {
            errorProvider1.Clear();
            bool valido = true;

            string huesped = txtHuesped.Text.Trim();
            if (huesped.Length == 0 || !Regex.IsMatch(huesped, @"^[\p{L} ]+$"))
            {
                errorProvider1.SetError(txtHuesped, "Escriba un nombre válido, sin números ni símbolos.");
                valido = false;
            }

            string tel = txtTelefono.Text.Trim();
            if (!Regex.IsMatch(tel, @"^[\d-]+$") || tel.Replace("-", "").Length != 10)
            {
                errorProvider1.SetError(txtTelefono, "El teléfono debe tener 10 dígitos.");
                valido = false;
            }

            if (!int.TryParse(txtHabitacion.Text.Trim(), out habitacion) || habitacion < 101 || habitacion > 120)
            {
                errorProvider1.SetError(txtHabitacion, "La habitación debe estar entre 101 y 120.");
                valido = false;
            }

            if (cboTipo.SelectedIndex == -1)
            {
                errorProvider1.SetError(cboTipo, "Seleccione un tipo de habitación.");
                valido = false;
            }

            if (!int.TryParse(txtNoches.Text.Trim(), out noches) || noches < 1 || noches > 30)
            {
                errorProvider1.SetError(txtNoches, "Las noches deben ser un entero entre 1 y 30.");
                valido = false;
            }

            return valido;
        }
        private void btnRegistrar_Click(object sender, EventArgs e)
        {

            if (!ValidarCampos(out int habitacion, out int noches))
            {
                MessageBox.Show("Hay campos inválidos.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (noches > 15)
            {
                DialogResult r = MessageBox.Show(
                    "La estadía es de más de 15 noches y requiere confirmación del gerente.\n¿Desea continuar?",
                    "Advertencia", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (r == DialogResult.No) return;
            }


            decimal importe = ObtenerTarifa() * noches;
            if (noches >= 5) importe *= 0.90m;
            decimal itbis = importe * 0.18m;
            decimal total = importe + itbis;

            lblImporte.Text = $"Importe: RD$ {importe:N2}";
            lblItbis.Text = $"ITBIS: RD$ {itbis:N2}";
            lblTotal.Text = $"Total: RD$ {total:N2}";


            contadorReservas++;
            acumuladoIngresos += total;
            lblReservas.Text = $"Reservas: {contadorReservas}  Ingresos: RD$ {acumuladoIngresos:N2}";


            btnRegistrar.Enabled = false;

            MessageBox.Show($"Reserva registrada.\nHabitación: {habitacion}\nTotal: RD$ {total:N2}",
                "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void btnNuevaReserva_Click(object sender, EventArgs e)
        {
            txtHuesped.Clear();
            txtTelefono.Clear();
            txtHabitacion.Clear();
            txtNoches.Clear();
            cboTipo.SelectedIndex = -1;

            errorProvider1.Clear();

            lblImporte.Text = "Importe:";
            lblItbis.Text = "ITBIS:";
            lblTotal.Text = "Total:";

            btnRegistrar.Enabled = true;

            txtHuesped.Focus();

        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult r = MessageBox.Show(
                "¿Desea confirmar las reservas y salir?",
                "Confirmar salida", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (r == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
