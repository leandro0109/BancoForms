using EFA57_Banco.Service;
using EFA57_Banco.Util;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EFA57_Banco.Forms
{
    public partial class FormCriar : Form
    {
        public FormCriar()
        {
            InitializeComponent();
        }

        private void FormCriar_Load(object sender, EventArgs e)
        {
            cboxNivel.Items.Add("Admin");
            cboxNivel.Items.Add("User");

            cboxNivel.SelectedIndex = 0;
        }

        private void btnCriar_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = UtilizadorService.gerarHash(txtPassword.Text);
            string nivel = cboxNivel.SelectedItem.ToString();

            if (string.IsNullOrEmpty(username))
            {
                errorProvider1.SetError(txtUsername, "Username Inválido");
                txtUsername.Focus();
                return;
            }
            errorProvider1.SetError(txtUsername, "");

            if (string.IsNullOrEmpty(password))
            {
                errorProvider1.SetError(txtPassword, "Password Inválida");
                txtPassword.Focus();
                return;
            }
            errorProvider1.SetError(txtPassword, "");

            if (string.IsNullOrEmpty(nivel))
            {
                errorProvider1.SetError(cboxNivel, "Password Inválida");
                cboxNivel.Focus();
                return;
            }
            errorProvider1.SetError(cboxNivel, "");

            Utilizador u = new Utilizador(username, password, nivel);

            if (u == null)
            {
                MessageBox.Show("Erro ao criar utilizador", "ERRO", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (SqlConnection conn = DBConnection.getConnection())
            {
                UtilizadorService utilizadorService = new UtilizadorService(conn);
                utilizadorService.adicionarUtilizador(u);
            }
            MessageBox.Show("Utilizador criado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtPassword.Clear();
            txtUsername.Clear();
        }
    }
}
