using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;
using MySql.Data.MySqlClient;
using System.Windows.Forms;




namespace Projeto_Integrador
{
    partial class Filminho : Form
    {
        struct dados
        {
            public string id, nome, email, senha;
        };
        class Usuario
        {
            private dados dd;
            public Usuario()
            {
                dd.email = "";
                dd.senha = "";
                dd.nome = "";
                dd.id = "";
            }

            public Usuario(string nome, string email, string senha, string id)
            {
                dd.email = email;
                dd.senha = senha;
                dd.nome = nome;
                dd.id = id;
            }

            public void cadastrar(string nome, string email, string senha, string id)
            {
                dd.email = email;
                dd.senha = senha;
                dd.nome = nome;
                dd.id = id;
            }

            public string getNome()
            {
                return dd.nome;
            }

            public string getEmail()
            {
                return dd.email;
            }
            public string getSenha()
            {
                return dd.senha;
            }

            public string getId()
            {
                return dd.id;
            }

            public void setNome(string n)
            {
                dd.nome = n;
            }

            public void setEmail(string e)
            {
                dd.email = e;
            }

            public void setSenha(string s)
            {
                dd.senha = s;
            }

            public void setId(string i)
            {
                dd.id = i;
            }
        };

        public class sistema
        {
            private Usuario[] usuario = new Usuario[100];
            private int nCadastros = 0;

            public void cadatrar(string nome, string email, string senha, string id)
            {
                usuario[nCadastros].cadastrar(nome, email, senha, id);
                nCadastros++;
            }

            public bool Consultar(string n,string s)
            {
                for (int i = 0; i < nCadastros; i++)
                {
                    if (usuario[i].getNome() == n)
                    {
                        for (int j = 0; j < nCadastros; j++) 
                        {
                            if (usuario[j].getSenha() == s) 
                            {
                                return true;
                            }
                        }
                    }
                }
                return false;
            }

            public int getNCadastros()
            {
                return nCadastros;
            }
        };



        private string ServerName = "localHost";
        private string Porta = "3306";
        private string NomeBD = "movies";
        private string Login = "root";
        private string Senha = "2689531471";

        sistema sis;

        MySqlConnection connection;
        Boolean flagConexao = false;

        public Filminho()
        {
            InitializeComponent();
            btnConectar_Click(this, null);
        }

        private void Filminho_Load(object sender, EventArgs e)
        {

        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            if (flagConexao == true)
            {
                connection.Close();
            }
            Close();
        }

        private void btnConectar_Click(object sender, EventArgs e)
        {
            //STRING PARA CONEXAO COM O BANCO DE DADOS
            //"Server=SEU_SERVIDOR;port=PORTA DE CONEXAO;Database=SEU_BANCO_DE_DADOS;User Id=SEU_USUARIO;Password=SUA_SENHA;";
            string connectionString = "Server=" + ServerName + ";port=" + Porta + ";Database=" + NomeBD + ";User Id=" + Login + ";Password=" + Senha;

            // DEFINIR CONEXAO COM O BANCO DE DADOS
            //using (SqlConnection connection = new SqlConnection(connectionString))
            using (connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    flagConexao = true;
                    lblMsg.Text = "CONEXAO ESTABELECIDA COM SUCESSO";




                    //string connectionString = "Server=" + txbServerName.Text + ";port=" + txbPorta.Text + ";Database=" + txbNomeBD.Text + ";User Id=" + txbLogin.Text + ";Password=" + txbSenha.Text + ";SslMode=none";

                    //LINHA DE COMANDO SQL
                    string queryFilme = "SELECT  * FROM filme";

                    //ATENCÃO: A CONEXAO COM O BANCO DEVE ESTAR ESTABELECIDA
                    using (MySqlCommand command = new MySqlCommand(queryFilme, connection))
                    {

                        //connection.Open();
                        //command.ExecuteNonQuery(); 
                        /*using (MySqlDataReader reader = command.ExecuteReader())
                        {


                            while (reader.Read())
                            {
                                lblMsg.Text = "PRIMEIRA COLUNA: " + reader[0];
                                lbDados.Items.Add(reader["codigo"]);
                                lbDados.Items.Add(reader["titulo"]);
                            }
                        }*/

                        // Configurar colunas manualmente
                        dataGridView1.ColumnCount = 10;
                        //dataGridView1.Columns[0].Name = "Codigo";

                        dataGridView1.Columns[0].Name = "Titulo";
                        dataGridView1.Columns[1].Name = "Ano de Lançamento";
                        dataGridView1.Columns[2].Name = "Duração";


                        string[] aux = new string[10];
                        /*string id, nome;

                        id = "12345";
                        nome = "ANTENOR";
                        aux[0] = id;
                        aux[1] = nome;
                        dataGridView1.Rows.Add(aux);*/

                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            //dataGridView1.DataSource = reader;

                            while (reader.Read())
                            {
                                aux[0] = reader["titulo"].ToString();
                                aux[1] = reader["ano_lancamento"].ToString();
                                aux[2] = reader["duracao"].ToString();
                                dataGridView1.Rows.Add(aux);
                            }
                        }
                        //****************************************************************************
                        //ATÉ AQUI
                    }

                    //LINHA DE COMANDO SQL
                    string queryGenero = "SELECT  * FROM genero";

                    using (MySqlCommand command = new MySqlCommand(queryGenero, connection))
                    {
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            string filtros;
                            while (reader.Read())
                            {
                                filtros = reader["genero"].ToString();
                                cbFiltroGenero.Items.Add(filtros);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    flagConexao = false;
                    lblMsg.Text = "ERRO: CONEXAO NAO ESTABELECIDA - " + ex.Message;
                }
            }        
        }
    }
}
