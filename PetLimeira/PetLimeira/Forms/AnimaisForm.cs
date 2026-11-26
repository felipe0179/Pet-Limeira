using PetLimeira.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PetLimeira.Forms
{
    public partial class AnimaisForm : Form
    {
        public AnimaisForm()
        {
            InitializeComponent();
        }
        private void CarregarCombos()
        {
            var banco = new BancoContext();

            // Combobox de Tutor
            cmbTutor.DisplayMember = "";       // O que o usuário vê
            cmbTutor.ValueMember = "idSede";         // O que é recuperado
            cmbTutor.DataSource = banco.ControleTutores.ToList();

            // Combobox de Animal
            cmbAnimal.DisplayMember = "nome";     // O que o usuário vê
            cmbAnimal.ValueMember = "idSelecao";  // O que é recuperado
            cmbAnimal.DataSource = banco.ControleAnimal.ToList();

           
        }


        private void AnimaisForm_Load(object sender, EventArgs e)
        {

        }

        private void dtpData_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dtpHora_ValueChanged(object sender, EventArgs e)
        {

        }

        private void cmbSede_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbMandante_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnAdicionar_Click(object sender, EventArgs e)
        {

        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {

        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {

        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
