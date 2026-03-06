using EFA57_Banco.Forms;
using EFA57_Banco.Service;
using EFA57_Banco.Util;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace EFA57_Banco
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;
            password = UtilizadorService.gerarHash(password);

            if (string.IsNullOrWhiteSpace(username))
            {
                errorProvider1.SetError(txtUsername, "Username inválido");
                txtUsername.Clear();
                txtPassword.Clear();
                txtUsername.Focus();
                return;
            }
            errorProvider1.SetError(txtUsername, "");

            if (string.IsNullOrWhiteSpace(password))
            {
                errorProvider1.SetError(txtPassword, "Password inválida");
                txtUsername.Clear();
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }
            errorProvider1.SetError(txtPassword, "");

            using (SqlConnection conn = DBConnection.getConnection())
            {
                UtilizadorService utilizadorService = new UtilizadorService(conn);
                List<Utilizador> utilizadores = utilizadorService.listaUtilizadores();

                var user = utilizadores.FirstOrDefault(u => u.Nome == username && u.Senha == password);

                if (user == null)
                {
                    MessageBox.Show("Utilizador Inválido ou não existe", "ERRO", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtUsername.Clear();
                    txtPassword.Clear();
                    return;
                }
            }

            FormMenu FormMenu = new FormMenu();
            FormMenu.Show();
            this.Hide();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            DialogResult res = MessageBox.Show("Deseja sair?", "Confirma", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (res == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btnCriar_Click(object sender, EventArgs e)
        {
            FormCriar FormCriar = new FormCriar();
            FormCriar.Show();
            this.Hide();
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {

        }
    }
}
