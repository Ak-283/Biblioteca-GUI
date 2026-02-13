namespace Biblioteca_GUI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void BtnGestionLibros_Click(object sender, EventArgs e)
        {
            var form = new FormGestionLibros();
            form.ShowDialog();
        }

        private void BtnEdicionLibros_Click(object sender, EventArgs e)
        {
            var form = new FormEdicionLibros();
            form.ShowDialog();
        }

        private void BtnGestionPrestamos_Click(object sender, EventArgs e)
        {
            var form = new FormGestionPrestamos();
            form.ShowDialog();
        }

        private void BtnReporteInventario_Click(object sender, EventArgs e)
        {
            var form = new FormReporteInventario();
            form.ShowDialog();
        }

        private void BtnSalir_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Está seguro que desea salir?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
