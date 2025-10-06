namespace App_escritorio
{
    partial class LoginForm
    {
        ///  Required designer variable.
        private System.ComponentModel.IContainer components = null;

        ///  Clean up any resources being used.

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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            metroControlBox1 = new ReaLTaiizor.Controls.MetroControlBox();
            label1 = new Label();
            flowLayoutPanel1 = new FlowLayoutPanel();
            panel9 = new Panel();
            pictureBox4 = new PictureBox();
            menuContainer = new FlowLayoutPanel();
            panel4 = new Panel();
            btnMenu = new Button();
            panel5 = new Panel();
            button1 = new Button();
            panel6 = new Panel();
            button4 = new Button();
            panel3 = new Panel();
            button6 = new Button();
            panel2 = new Panel();
            button2 = new Button();
            panel11 = new Panel();
            panel10 = new Panel();
            button3 = new Button();
            menuTransition = new System.Windows.Forms.Timer(components);
            btnLogin = new ReaLTaiizor.Controls.MaterialButton();
            panel7 = new Panel();
            foxLinkLabel1 = new ReaLTaiizor.Controls.FoxLinkLabel();
            pictureBox3 = new PictureBox();
            pictureBox2 = new PictureBox();
            foxLinkLabel2 = new ReaLTaiizor.Controls.FoxLinkLabel();
            bigTextBox2 = new ReaLTaiizor.Controls.BigTextBox();
            bigTextBox1 = new ReaLTaiizor.Controls.BigTextBox();
            moonLabel2 = new ReaLTaiizor.Controls.MoonLabel();
            moonLabel1 = new ReaLTaiizor.Controls.MoonLabel();
            bigLabel1 = new ReaLTaiizor.Controls.BigLabel();
            panel8 = new Panel();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            flowLayoutPanel1.SuspendLayout();
            panel9.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            menuContainer.SuspendLayout();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            panel6.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            panel11.SuspendLayout();
            panel10.SuspendLayout();
            panel7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel8.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Snow;
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(metroControlBox1);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(988, 37);
            panel1.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(3, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(40, 37);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // metroControlBox1
            // 
            metroControlBox1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            metroControlBox1.CloseHoverBackColor = Color.FromArgb(183, 40, 40);
            metroControlBox1.CloseHoverForeColor = Color.White;
            metroControlBox1.CloseNormalForeColor = Color.Gray;
            metroControlBox1.DefaultLocation = ReaLTaiizor.Enum.Metro.LocationType.Normal;
            metroControlBox1.DisabledForeColor = Color.DimGray;
            metroControlBox1.IsDerivedStyle = true;
            metroControlBox1.Location = new Point(885, 3);
            metroControlBox1.MaximizeBox = true;
            metroControlBox1.MaximizeHoverBackColor = Color.FromArgb(238, 238, 238);
            metroControlBox1.MaximizeHoverForeColor = Color.Gray;
            metroControlBox1.MaximizeNormalForeColor = Color.Gray;
            metroControlBox1.MinimizeBox = true;
            metroControlBox1.MinimizeHoverBackColor = Color.FromArgb(238, 238, 238);
            metroControlBox1.MinimizeHoverForeColor = Color.Gray;
            metroControlBox1.MinimizeNormalForeColor = Color.Gray;
            metroControlBox1.Name = "metroControlBox1";
            metroControlBox1.Size = new Size(100, 25);
            metroControlBox1.Style = ReaLTaiizor.Enum.Metro.Style.Light;
            metroControlBox1.StyleManager = null;
            metroControlBox1.TabIndex = 1;
            metroControlBox1.Text = "metroControlBox1";
            metroControlBox1.ThemeAuthor = "Taiizor";
            metroControlBox1.ThemeName = "MetroLight";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(49, 9);
            label1.Name = "label1";
            label1.Size = new Size(107, 23);
            label1.TabIndex = 1;
            label1.Text = "Chronomed\r\n";
            label1.Click += label1_Click;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = Color.FromArgb(0, 124, 106);
            flowLayoutPanel1.Controls.Add(panel9);
            flowLayoutPanel1.Controls.Add(menuContainer);
            flowLayoutPanel1.Controls.Add(panel3);
            flowLayoutPanel1.Controls.Add(panel2);
            flowLayoutPanel1.Controls.Add(panel11);
            flowLayoutPanel1.Dock = DockStyle.Left;
            flowLayoutPanel1.Location = new Point(0, 37);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(194, 549);
            flowLayoutPanel1.TabIndex = 1;
            flowLayoutPanel1.Paint += flowLayoutPanel1_Paint;
            // 
            // panel9
            // 
            panel9.Controls.Add(pictureBox4);
            panel9.Location = new Point(3, 3);
            panel9.Name = "panel9";
            panel9.Size = new Size(191, 141);
            panel9.TabIndex = 10;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(32, 15);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(118, 113);
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.TabIndex = 2;
            pictureBox4.TabStop = false;
            // 
            // menuContainer
            // 
            menuContainer.BackColor = Color.FromArgb(0, 124, 106);
            menuContainer.Controls.Add(panel4);
            menuContainer.Controls.Add(panel5);
            menuContainer.Controls.Add(panel6);
            menuContainer.Location = new Point(3, 150);
            menuContainer.Name = "menuContainer";
            menuContainer.Size = new Size(194, 43);
            menuContainer.TabIndex = 5;
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(0, 124, 106);
            panel4.Controls.Add(btnMenu);
            panel4.Location = new Point(3, 3);
            panel4.Name = "panel4";
            panel4.Padding = new Padding(0, 30, 0, 0);
            panel4.Size = new Size(194, 43);
            panel4.TabIndex = 6;
            // 
            // btnMenu
            // 
            btnMenu.BackColor = Color.FromArgb(0, 124, 106);
            btnMenu.FlatStyle = FlatStyle.Flat;
            btnMenu.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnMenu.ForeColor = Color.White;
            btnMenu.Image = (Image)resources.GetObject("btnMenu.Image");
            btnMenu.ImageAlign = ContentAlignment.MiddleLeft;
            btnMenu.Location = new Point(-7, -6);
            btnMenu.Name = "btnMenu";
            btnMenu.Padding = new Padding(10, 0, 0, 0);
            btnMenu.Size = new Size(204, 51);
            btnMenu.TabIndex = 3;
            btnMenu.Text = "      Menú";
            btnMenu.TextAlign = ContentAlignment.MiddleLeft;
            btnMenu.UseVisualStyleBackColor = false;
            btnMenu.Click += btnMenu_Click;
            // 
            // panel5
            // 
            panel5.BackColor = Color.FromArgb(0, 124, 106);
            panel5.Controls.Add(button1);
            panel5.Location = new Point(3, 52);
            panel5.Name = "panel5";
            panel5.Padding = new Padding(0, 30, 0, 0);
            panel5.Size = new Size(194, 43);
            panel5.TabIndex = 7;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(0, 124, 106);
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Image = (Image)resources.GetObject("button1.Image");
            button1.ImageAlign = ContentAlignment.MiddleLeft;
            button1.Location = new Point(-2, -3);
            button1.Name = "button1";
            button1.Padding = new Padding(10, 0, 0, 0);
            button1.Size = new Size(199, 51);
            button1.TabIndex = 3;
            button1.Text = "      Sub menu";
            button1.TextAlign = ContentAlignment.MiddleLeft;
            button1.UseVisualStyleBackColor = false;
            // 
            // panel6
            // 
            panel6.BackColor = Color.FromArgb(0, 124, 106);
            panel6.Controls.Add(button4);
            panel6.Location = new Point(3, 101);
            panel6.Name = "panel6";
            panel6.Padding = new Padding(0, 30, 0, 0);
            panel6.Size = new Size(194, 43);
            panel6.TabIndex = 8;
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(0, 124, 106);
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button4.ForeColor = Color.White;
            button4.Image = (Image)resources.GetObject("button4.Image");
            button4.ImageAlign = ContentAlignment.MiddleLeft;
            button4.Location = new Point(-2, -3);
            button4.Name = "button4";
            button4.Padding = new Padding(10, 0, 0, 0);
            button4.Size = new Size(207, 51);
            button4.TabIndex = 3;
            button4.Text = "      Sub menu";
            button4.TextAlign = ContentAlignment.MiddleLeft;
            button4.UseVisualStyleBackColor = false;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(0, 124, 106);
            panel3.Controls.Add(button6);
            panel3.Location = new Point(3, 199);
            panel3.Name = "panel3";
            panel3.Padding = new Padding(0, 30, 0, 0);
            panel3.Size = new Size(194, 43);
            panel3.TabIndex = 5;
            // 
            // button6
            // 
            button6.BackColor = Color.FromArgb(0, 124, 106);
            button6.FlatStyle = FlatStyle.Flat;
            button6.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button6.ForeColor = Color.White;
            button6.Image = (Image)resources.GetObject("button6.Image");
            button6.ImageAlign = ContentAlignment.MiddleLeft;
            button6.Location = new Point(-4, -3);
            button6.Name = "button6";
            button6.Padding = new Padding(10, 0, 0, 0);
            button6.Size = new Size(207, 51);
            button6.TabIndex = 3;
            button6.Text = "      Configuración";
            button6.TextAlign = ContentAlignment.MiddleLeft;
            button6.UseVisualStyleBackColor = false;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(0, 124, 106);
            panel2.Controls.Add(button2);
            panel2.Location = new Point(3, 248);
            panel2.Name = "panel2";
            panel2.Padding = new Padding(0, 30, 0, 0);
            panel2.Size = new Size(194, 43);
            panel2.TabIndex = 0;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(0, 124, 106);
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button2.ForeColor = Color.White;
            button2.Image = (Image)resources.GetObject("button2.Image");
            button2.ImageAlign = ContentAlignment.MiddleLeft;
            button2.Location = new Point(-3, -2);
            button2.Name = "button2";
            button2.Padding = new Padding(10, 0, 0, 0);
            button2.Size = new Size(203, 51);
            button2.TabIndex = 3;
            button2.Text = "      Turnos";
            button2.TextAlign = ContentAlignment.MiddleLeft;
            button2.UseVisualStyleBackColor = false;
            // 
            // panel11
            // 
            panel11.Controls.Add(panel10);
            panel11.Location = new Point(3, 297);
            panel11.Name = "panel11";
            panel11.Size = new Size(200, 171);
            panel11.TabIndex = 10;
            // 
            // panel10
            // 
            panel10.BackColor = Color.FromArgb(0, 124, 106);
            panel10.Controls.Add(button3);
            panel10.Location = new Point(0, 125);
            panel10.Name = "panel10";
            panel10.Padding = new Padding(0, 30, 0, 0);
            panel10.Size = new Size(194, 43);
            panel10.TabIndex = 9;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(0, 124, 106);
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button3.ForeColor = Color.White;
            button3.Image = (Image)resources.GetObject("button3.Image");
            button3.ImageAlign = ContentAlignment.MiddleLeft;
            button3.Location = new Point(-3, -2);
            button3.Name = "button3";
            button3.Padding = new Padding(10, 0, 0, 0);
            button3.Size = new Size(203, 51);
            button3.TabIndex = 3;
            button3.Text = "      Salir";
            button3.TextAlign = ContentAlignment.MiddleLeft;
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // menuTransition
            // 
            menuTransition.Tick += timer1_Tick;
            // 
            // btnLogin
            // 
            btnLogin.AutoSize = false;
            btnLogin.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnLogin.CharacterCasing = ReaLTaiizor.Controls.MaterialButton.CharacterCasingEnum.Normal;
            btnLogin.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnLogin.Depth = 0;
            btnLogin.HighEmphasis = true;
            btnLogin.Icon = null;
            btnLogin.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            btnLogin.Location = new Point(111, 206);
            btnLogin.Margin = new Padding(4, 6, 4, 6);
            btnLogin.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            btnLogin.Name = "btnLogin";
            btnLogin.NoAccentTextColor = Color.Empty;
            btnLogin.Size = new Size(233, 41);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "Iniciar sessión";
            btnLogin.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            btnLogin.UseAccentColor = false;
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // panel7
            // 
            panel7.Controls.Add(foxLinkLabel1);
            panel7.Controls.Add(pictureBox3);
            panel7.Controls.Add(pictureBox2);
            panel7.Controls.Add(foxLinkLabel2);
            panel7.Controls.Add(bigTextBox2);
            panel7.Controls.Add(bigTextBox1);
            panel7.Controls.Add(moonLabel2);
            panel7.Controls.Add(moonLabel1);
            panel7.Controls.Add(btnLogin);
            panel7.Location = new Point(375, 207);
            panel7.Name = "panel7";
            panel7.Size = new Size(453, 308);
            panel7.TabIndex = 5;
            // 
            // foxLinkLabel1
            // 
            foxLinkLabel1.BackColor = Color.Transparent;
            foxLinkLabel1.DownColor = Color.FromArgb(255, 149, 0);
            foxLinkLabel1.EnabledCalc = true;
            foxLinkLabel1.Font = new Font("Segoe UI", 10F);
            foxLinkLabel1.ForeColor = Color.FromArgb(0, 149, 221);
            foxLinkLabel1.Location = new Point(183, 287);
            foxLinkLabel1.Name = "foxLinkLabel1";
            foxLinkLabel1.OverColor = Color.FromArgb(23, 140, 229);
            foxLinkLabel1.Size = new Size(84, 18);
            foxLinkLabel1.TabIndex = 12;
            foxLinkLabel1.Text = "Crear cuenta";
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(111, 102);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(36, 26);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 11;
            pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(111, 5);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(36, 26);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 9;
            pictureBox2.TabStop = false;
            // 
            // foxLinkLabel2
            // 
            foxLinkLabel2.BackColor = Color.Transparent;
            foxLinkLabel2.DownColor = Color.FromArgb(255, 149, 0);
            foxLinkLabel2.EnabledCalc = true;
            foxLinkLabel2.Font = new Font("Segoe UI", 10F);
            foxLinkLabel2.ForeColor = Color.FromArgb(0, 149, 221);
            foxLinkLabel2.Location = new Point(161, 268);
            foxLinkLabel2.Name = "foxLinkLabel2";
            foxLinkLabel2.OverColor = Color.FromArgb(23, 140, 229);
            foxLinkLabel2.Size = new Size(131, 18);
            foxLinkLabel2.TabIndex = 10;
            foxLinkLabel2.Text = "Olvidé mi contraseña";
            // 
            // bigTextBox2
            // 
            bigTextBox2.BackColor = Color.Transparent;
            bigTextBox2.Font = new Font("Tahoma", 11F);
            bigTextBox2.ForeColor = Color.DimGray;
            bigTextBox2.Image = null;
            bigTextBox2.Location = new Point(111, 134);
            bigTextBox2.MaxLength = 32767;
            bigTextBox2.Multiline = false;
            bigTextBox2.Name = "bigTextBox2";
            bigTextBox2.ReadOnly = false;
            bigTextBox2.Size = new Size(233, 41);
            bigTextBox2.TabIndex = 9;
            bigTextBox2.TextAlignment = HorizontalAlignment.Left;
            bigTextBox2.UseSystemPasswordChar = false;
            // 
            // bigTextBox1
            // 
            bigTextBox1.BackColor = Color.Transparent;
            bigTextBox1.Font = new Font("Tahoma", 11F);
            bigTextBox1.ForeColor = Color.DimGray;
            bigTextBox1.Image = null;
            bigTextBox1.Location = new Point(111, 34);
            bigTextBox1.MaxLength = 32767;
            bigTextBox1.Multiline = false;
            bigTextBox1.Name = "bigTextBox1";
            bigTextBox1.ReadOnly = false;
            bigTextBox1.Size = new Size(233, 41);
            bigTextBox1.TabIndex = 7;
            bigTextBox1.TextAlignment = HorizontalAlignment.Left;
            bigTextBox1.UseSystemPasswordChar = false;
            bigTextBox1.TextChanged += bigTextBox1_TextChanged;
            // 
            // moonLabel2
            // 
            moonLabel2.AutoSize = true;
            moonLabel2.BackColor = Color.Transparent;
            moonLabel2.Font = new Font("Tahoma", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            moonLabel2.ForeColor = Color.Gray;
            moonLabel2.Location = new Point(153, 108);
            moonLabel2.Name = "moonLabel2";
            moonLabel2.Size = new Size(104, 23);
            moonLabel2.TabIndex = 8;
            moonLabel2.Text = "Contraseña";
            // 
            // moonLabel1
            // 
            moonLabel1.AutoSize = true;
            moonLabel1.BackColor = Color.Transparent;
            moonLabel1.Font = new Font("Tahoma", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            moonLabel1.ForeColor = Color.Gray;
            moonLabel1.Location = new Point(153, 8);
            moonLabel1.Name = "moonLabel1";
            moonLabel1.Size = new Size(72, 23);
            moonLabel1.TabIndex = 7;
            moonLabel1.Text = "Usuario";
            // 
            // bigLabel1
            // 
            bigLabel1.BackColor = Color.Transparent;
            bigLabel1.Font = new Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bigLabel1.ForeColor = Color.FromArgb(80, 80, 80);
            bigLabel1.Location = new Point(42, 39);
            bigLabel1.Name = "bigLabel1";
            bigLabel1.Size = new Size(388, 37);
            bigLabel1.TabIndex = 6;
            bigLabel1.Text = "BIENVENIDOS A CHRONOMED";
            // 
            // panel8
            // 
            panel8.Controls.Add(bigLabel1);
            panel8.Location = new Point(375, 81);
            panel8.Name = "panel8";
            panel8.Size = new Size(453, 100);
            panel8.TabIndex = 8;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(988, 586);
            Controls.Add(panel8);
            Controls.Add(panel7);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(panel1);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.None;
            Name = "LoginForm";
            Text = "Form1";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            flowLayoutPanel1.ResumeLayout(false);
            panel9.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            menuContainer.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel5.ResumeLayout(false);
            panel6.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel11.ResumeLayout(false);
            panel10.ResumeLayout(false);
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel8.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private PictureBox pictureBox1;
        private Label label1;
        private ReaLTaiizor.Controls.MetroControlBox metroControlBox1;
        private FlowLayoutPanel flowLayoutPanel1;
        private FlowLayoutPanel menuContainer;
        private System.Windows.Forms.Timer menuTransition;
        private Panel panel3;
        private Button button6;
        private Panel panel4;
        private Button btnMenu;
        private Button button2;
        private Panel panel2;
        private Panel panel5;
        private Button button1;
        private Panel panel6;
        private Button button4;
        private ReaLTaiizor.Controls.MaterialButton btnLogin;
        private Panel panel7;
        private ReaLTaiizor.Controls.BigLabel bigLabel1;
        private ReaLTaiizor.Controls.MoonLabel moonLabel2;
        private ReaLTaiizor.Controls.MoonLabel moonLabel1;
        private ReaLTaiizor.Controls.BigTextBox bigTextBox2;
        private ReaLTaiizor.Controls.BigTextBox bigTextBox1;
        private ReaLTaiizor.Controls.FoxLinkLabel foxLinkLabel2;
        private Panel panel8;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private Panel panel9;
        private PictureBox pictureBox4;
        private ReaLTaiizor.Controls.FoxLinkLabel foxLinkLabel1;
        private Button button3;
        private Panel panel11;
        private Panel panel10;
    }
}
