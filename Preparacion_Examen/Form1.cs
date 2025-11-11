namespace Preparacion_Examen
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            limpiarPantalla();
        }
        private void limpiarPantalla()
        {
            txtNombres.Clear();
            txtApellidos.Clear();
            txtMail.Clear();
            txtCelular.Clear();
            txtDocumento.Clear();
            lblEstado.Text = "";
            rbSexoF.Checked = false;
            rbSexoM.Checked = false;

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void btnCrear_Click(object sender, EventArgs e)
        {
            if (validaciones())
            {
                CrearCliente();
            }
        }
        private void CrearCliente()
        {
           
        }

        private bool validaciones()
        {
            if (cmbTipoDocumento.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar un tipo de documento", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmbTipoDocumento.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtDocumento.Text))
            {
                MessageBox.Show("Debe ingresar un número de documento", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtDocumento.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtNombres.Text))
            {
                MessageBox.Show("Debe ingresar los nombres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNombres.Focus();
                return   false;
            }
            if (string.IsNullOrWhiteSpace(txtApellidos.Text))
            {
                MessageBox.Show("Debe ingresar los apellidos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtApellidos.Focus();
                return false;
            }

            if (!rbSexoF.Checked && !rbSexoM.Checked)
            {
                MessageBox.Show("Debe seleccionar un sexo", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                rbSexoF.Focus();
                return false;
            }


            if (string.IsNullOrWhiteSpace(txtCelular.Text))
            {
                MessageBox.Show("Debe ingresar un número de celular", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtCelular.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtMail.Text))
            {
                MessageBox.Show("Debe ingresar un correo electrónico", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMail.Focus();
                return false;
            }


            return true;
        }

        private void btnInactivar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Está seguro de inactivar el cliente?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                inactivarCliente();
            }
        }

        private void inactivarCliente()
        {

        }

        
        private void ActualizarCliente()
        {
            
        }


        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (validaciones())
            {
                ActualizarCliente();
            }
        }
       private void btnNuevo_Click(object sender, EventArgs e)
        {
            limpiarPantalla();
        } 
        
    }
}
