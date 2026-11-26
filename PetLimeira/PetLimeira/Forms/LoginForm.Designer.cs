namespace PetLimeira.Forms
{
    partial class LoginForm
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
            lblTítulo = new Label();
            pictureBox1 = new PictureBox();
            txtUsuario = new Panel();
            txtLogin = new TextBox();
            label1 = new Label();
            label3 = new Label();
            txtSuaSenha = new Panel();
            txtSenha = new TextBox();
            lbConta = new LinkLabel();
            label5 = new Label();
            label4 = new Label();
            checkBox1 = new CheckBox();
            btnCancelar = new Button();
            btnEntrar = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            txtUsuario.SuspendLayout();
            txtSuaSenha.SuspendLayout();
            SuspendLayout();
            // 
            // lblTítulo
            // 
            lblTítulo.AutoSize = true;
            lblTítulo.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTítulo.Location = new Point(104, 21);
            lblTítulo.Name = "lblTítulo";
            lblTítulo.Size = new Size(192, 30);
            lblTítulo.TabIndex = 0;
            lblTítulo.Text = "Acesso ao Sistema";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Captura_de_tela_2026_06_26_2005531;
            pictureBox1.Location = new Point(137, 54);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(131, 78);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // txtUsuario
            // 
            txtUsuario.BackColor = SystemColors.Window;
            txtUsuario.BorderStyle = BorderStyle.FixedSingle;
            txtUsuario.Controls.Add(txtLogin);
            txtUsuario.Location = new Point(39, 156);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(322, 42);
            txtUsuario.TabIndex = 14;
            // 
            // txtLogin
            // 
            txtLogin.BorderStyle = BorderStyle.None;
            txtLogin.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLogin.Location = new Point(4, 8);
            txtLogin.Name = "txtLogin";
            txtLogin.PlaceholderText = "Digite seu usuário";
            txtLogin.Size = new Size(315, 22);
            txtLogin.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(39, 136);
            label1.Name = "label1";
            label1.Size = new Size(40, 17);
            label1.TabIndex = 16;
            label1.Text = "Login";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(39, 218);
            label3.Name = "label3";
            label3.Size = new Size(43, 17);
            label3.TabIndex = 17;
            label3.Text = "Senha";
            // 
            // txtSuaSenha
            // 
            txtSuaSenha.AccessibleRole = AccessibleRole.MenuPopup;
            txtSuaSenha.BackColor = SystemColors.Window;
            txtSuaSenha.BorderStyle = BorderStyle.FixedSingle;
            txtSuaSenha.Controls.Add(txtSenha);
            txtSuaSenha.Location = new Point(39, 238);
            txtSuaSenha.Name = "txtSuaSenha";
            txtSuaSenha.Size = new Size(322, 42);
            txtSuaSenha.TabIndex = 18;
            // 
            // txtSenha
            // 
            txtSenha.BorderStyle = BorderStyle.None;
            txtSenha.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSenha.Location = new Point(4, 8);
            txtSenha.Name = "txtSenha";
            txtSenha.PlaceholderText = "Sua senha";
            txtSenha.Size = new Size(315, 22);
            txtSenha.TabIndex = 1;
            txtSenha.UseSystemPasswordChar = true;
            // 
            // lbConta
            // 
            lbConta.AutoSize = true;
            lbConta.Location = new Point(231, 396);
            lbConta.Name = "lbConta";
            lbConta.Size = new Size(65, 15);
            lbConta.TabIndex = 25;
            lbConta.TabStop = true;
            lbConta.Text = "Criar conta";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.Black;
            label5.Location = new Point(99, 396);
            label5.Name = "label5";
            label5.Size = new Size(126, 15);
            label5.TabIndex = 24;
            label5.Text = "Ainda não tem conta ?";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.Blue;
            label4.Location = new Point(241, 291);
            label4.Name = "label4";
            label4.Size = new Size(118, 15);
            label4.TabIndex = 23;
            label4.Text = "Esqueci minha senha";
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.ForeColor = Color.Black;
            checkBox1.Location = new Point(39, 291);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(88, 19);
            checkBox1.TabIndex = 22;
            checkBox1.Text = "Lembre-me";
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = SystemColors.MenuHighlight;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.ForeColor = SystemColors.Window;
            btnCancelar.Location = new Point(235, 339);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(126, 35);
            btnCancelar.TabIndex = 21;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnEntrar
            // 
            btnEntrar.BackColor = SystemColors.MenuHighlight;
            btnEntrar.FlatStyle = FlatStyle.Flat;
            btnEntrar.ForeColor = SystemColors.Window;
            btnEntrar.Location = new Point(39, 339);
            btnEntrar.Name = "btnEntrar";
            btnEntrar.Size = new Size(126, 35);
            btnEntrar.TabIndex = 20;
            btnEntrar.Text = "Entrar";
            btnEntrar.UseVisualStyleBackColor = false;
            btnEntrar.Click += btnEntrar_Click;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(400, 444);
            Controls.Add(lbConta);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(checkBox1);
            Controls.Add(btnCancelar);
            Controls.Add(btnEntrar);
            Controls.Add(txtSuaSenha);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(txtUsuario);
            Controls.Add(pictureBox1);
            Controls.Add(lblTítulo);
            Name = "LoginForm";
            Text = "LoginForm";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            txtUsuario.ResumeLayout(false);
            txtUsuario.PerformLayout();
            txtSuaSenha.ResumeLayout(false);
            txtSuaSenha.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTítulo;
        private PictureBox pictureBox1;
        private Panel txtUsuario;
        private TextBox txtLogin;
        private Label label1;
        private Label label3;
        private Panel txtSuaSenha;
        private TextBox txtSenha;
        private LinkLabel lbConta;
        private Label label5;
        private Label label4;
        private CheckBox checkBox1;
        private Button btnCancelar;
        private Button btnEntrar;
    }
}