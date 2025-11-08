using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;
using MySql.Data.MySqlClient;
using System.Windows.Forms; 

namespace Projeto_Integrador
{
    public partial class PaginaLogin : Form
    {
        public PaginaLogin()
        {
            InitializeComponent();
        }

        private Projeto_Integrador.Filminho.sistema meuSistema = new Projeto_Integrador.Filminho.sistema();

        private void btnEntrar_Click_1(object sender, EventArgs e)
        {
            string senha, usuario;
            usuario = txbUsuario.Text;
            senha = txbSenha.Text;
            bool flag = meuSistema.Consultar(usuario, senha);

            if (flag == false)
            {
                Filminho telaPrincipal = new Filminho();
                telaPrincipal.Show();
                this.Close();
            }
            else
            {
                lblMsg.Text = "Usuário ou senha inválidos., Erro";
            }
        }

        private Label label1;
        private TextBox txbSenha;
        private Label label2;
        private Label label3;
        private Button button2;
        private Button button3;
        private Button btnEntrar;
        private TextBox txbUsuario;

        private void InitializeComponent()
        {
            label1 = new Label();
            txbSenha = new TextBox();
            label2 = new Label();
            label3 = new Label();
            txbUsuario = new TextBox();
            button2 = new Button();
            button3 = new Button();
            btnEntrar = new Button();
            lblMsg = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Variable Text", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(337, 96);
            label1.Name = "label1";
            label1.Size = new Size(399, 37);
            label1.TabIndex = 0;
            label1.Text = "Bem Vindo ao Filminhos.NET";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txbSenha
            // 
            txbSenha.Location = new Point(475, 239);
            txbSenha.Name = "txbSenha";
            txbSenha.Size = new Size(125, 27);
            txbSenha.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(475, 157);
            label2.Name = "label2";
            label2.Size = new Size(110, 20);
            label2.TabIndex = 2;
            label2.Text = "Usuário / Email";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(475, 216);
            label3.Name = "label3";
            label3.Size = new Size(49, 20);
            label3.TabIndex = 4;
            label3.Text = "Senha";
            // 
            // txbUsuario
            // 
            txbUsuario.Location = new Point(475, 180);
            txbUsuario.Name = "txbUsuario";
            txbUsuario.Size = new Size(125, 27);
            txbUsuario.TabIndex = 3;
            // 
            // button2
            // 
            button2.Location = new Point(12, 445);
            button2.Name = "button2";
            button2.Size = new Size(158, 29);
            button2.TabIndex = 6;
            button2.Text = "Esqueci minha senha";
            button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(961, 445);
            button3.Name = "button3";
            button3.Size = new Size(108, 29);
            button3.TabIndex = 7;
            button3.Text = "Me Cadastrar";
            button3.UseVisualStyleBackColor = true;
            // 
            // btnEntrar
            // 
            btnEntrar.Location = new Point(491, 272);
            btnEntrar.Name = "btnEntrar";
            btnEntrar.Size = new Size(94, 29);
            btnEntrar.TabIndex = 8;
            btnEntrar.Text = "Entrar";
            btnEntrar.UseVisualStyleBackColor = true;
            btnEntrar.Click += btnEntrar_Click_1;
            // 
            // lblMsg
            // 
            lblMsg.AutoSize = true;
            lblMsg.Location = new Point(475, 304);
            lblMsg.Name = "lblMsg";
            lblMsg.Size = new Size(18, 20);
            lblMsg.TabIndex = 9;
            lblMsg.Text = "...";
            lblMsg.TextAlign = ContentAlignment.TopCenter;
            // 
            // PaginaLogin
            // 
            ClientSize = new Size(1081, 486);
            Controls.Add(lblMsg);
            Controls.Add(btnEntrar);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(label3);
            Controls.Add(txbUsuario);
            Controls.Add(label2);
            Controls.Add(txbSenha);
            Controls.Add(label1);
            Name = "PaginaLogin";
            ResumeLayout(false);
            PerformLayout();

        }
        private Label lblMsg;
    }
}