using PetLimeira.Data;
using PetLimeira.Models;
using PetLimeira.services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PetLimeira.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
           // CriarHashParaOBanco();
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            // validar os campos vazios
            if (txtLogin.Text.Trim() == "")
            {
                Mensagem.Aviso("Informe o login");
                txtLogin.Focus();
                return;
            }
            if (txtSenha.Text.Trim() == "")
            {
                Mensagem.Aviso("Informe a senha");
                txtSenha.Focus();
                return;
            }
            // autenticar o usuario no banco de dados
            var banco = new BancoContext();

            // buscar no banco de dados o usuario com o login e senha informados
            var usuario = banco.ControleUsuario
                .FirstOrDefault(novoDoBanco =>
                novoDoBanco.Login == txtLogin.Text.Trim());

            // O código acima irá retornar um objeto usuário do banco.
            // Com isso poderemos usar usuario.id, usuario.login e usuario.senha
            // Na comparação abaixo, chamo o método verificar e passo como parâmetro
            // a senha digitada e a senha etornada do banco

            if (
               usuario == null ||
               !HashSenha.Verificar(txtSenha.Text, usuario.Senha))
            {
                Mensagem.Aviso("Usuário ou senha Invalidos");
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void CriarHashParaOBanco()
        {
            var minhahash = HashSenha.Gerar("maycon123");


            var banco = new BancoContext();
            var admin = new Usuario
            {
                Login = "maycon",
                Senha = minhahash
            };
            banco.ControleUsuario.Add(admin);
            banco.SaveChanges();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

    }
}
