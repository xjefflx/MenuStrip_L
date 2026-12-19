namespace MenuStrip
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Estado inicial al abrir el formulario
        private void Form1_Load(object sender, EventArgs e)
        {
            txtEditor.Enabled = false;
            txtEditor.Visible = false;
            pbrGuardado.Value = 0;
            lblEstadoEdicion.Text = "Sin cambio";
            lblCursosr.Text = "Pos: 0";
            lblHoraSistema.Text = DateTime.Now.ToString("HH:mm:ss");
        }

        // --- OPCIONES DEL MENUSTRIP (controlan txtEditor) ---

        private void nuevoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            txtEditor.Clear();
            txtEditor.Enabled = true;
            txtEditor.Visible = true;
            txtEditor.Focus();
            lblEstadoEdicion.Text = "Nuevo documento";
            lblEstadoEdicion.ForeColor = Color.DarkGreen;
        }

        private void verToolStripMenuItem_Click(object sender, EventArgs e)
        {
            txtEditor.Enabled = true;
            txtEditor.Visible = true;
        }

        private void cerrarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            txtEditor.Visible = false;
            txtEditor.Enabled = false;
            lblEstadoEdicion.Text = "Cerrado";
            lblEstadoEdicion.ForeColor = Color.Gray;
        }

        private void salirToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // --- BOTONES DEL TOOLSTRIP (controlan txtE) ---

        private void tsbLimpiar_Click(object sender, EventArgs e)
        {
            txtE.Clear();
        }

        private void tsbRojo_Click(object sender, EventArgs e)
        {
            txtE.ForeColor = Color.Red;
        }

        // --- PANEL INFERIOR Y STATUSSTRIP (controlan textBox2) ---

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            pbrGuardado.Value = 0;
            lblCursosr.Text = $"Pos: {textBox2.SelectionStart}";
            lblHoraSistema.Text = DateTime.Now.ToString("HH:mm:ss");

            if (textBox2.Text.Length == 0)
            {
                lblEstadoEdicion.Text = "Sin cambio";
                lblEstadoEdicion.ForeColor = Color.DarkGreen;
            }
            else
            {
                lblEstadoEdicion.Text = "Editando...";
                lblEstadoEdicion.ForeColor = Color.DarkOrange;
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            lblHoraSistema.Text = DateTime.Now.ToString("HH:mm:ss");

            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                lblEstadoEdicion.Text = "Escribe algo primero";
                lblEstadoEdicion.ForeColor = Color.DarkRed;
                return;
            }

            // Simulación de carga en la barra de progreso
            pbrGuardado.Value = 0;
            while (pbrGuardado.Value < pbrGuardado.Maximum)
            {
                pbrGuardado.Value = Math.Min(pbrGuardado.Maximum, pbrGuardado.Value + 10);
                Application.DoEvents();
                System.Threading.Thread.Sleep(25);
            }

            lblEstadoEdicion.Text = "Guardado (100%)";
            lblEstadoEdicion.ForeColor = Color.DarkGreen;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            textBox2.Clear();
            pbrGuardado.Value = 0;
            lblEstadoEdicion.Text = "Sin cambio";
            lblEstadoEdicion.ForeColor = Color.DarkGreen;
            lblCursosr.Text = "Pos: 0";
            lblHoraSistema.Text = DateTime.Now.ToString("HH:mm:ss");
        }
    }
}