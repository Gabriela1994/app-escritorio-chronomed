using System.Diagnostics;

namespace App_escritorio
{
    public partial class LoginForm : Form
    {

        ListadoTurnosForm listado;
        BienvenidaForm bienvenida;
        public LoginForm()
        {
            InitializeComponent();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void bigLabel1_Click(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {
            this.BackColor = Color.FromArgb(255, 232, 232);
        }

        bool menuExpand = false;
        private const int ExpandedHeight = 148;
        private const int CollapsedHeight = 43;
        private const int Step = 30; // píxeles por tick
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (menuExpand == false)
            {
                // crece pero no pasa de ExpandedHeight
                menuContainer.Height = Math.Min(menuContainer.Height + Step, ExpandedHeight);

                if (menuContainer.Height >= 148)
                {
                    menuTransition.Stop();
                    menuExpand = true;
                }
            }
            else
            {
                // se contrae pero no baja de CollapsedHeight
                menuContainer.Height = Math.Max(menuContainer.Height - Step, CollapsedHeight);

                if (menuContainer.Height <= 43)
                {
                    menuTransition.Stop();
                    menuExpand = false;
                }
            }
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            menuTransition.Start();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void bigTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            Debug.WriteLine("Entra en el login");
        }
    }
}
