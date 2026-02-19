using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsintro
{
    

    public partial class Form1 : Form
    {

        List<Pessoa> pessoas;
        public Form1()
        {
            InitializeComponent();
            
            pessoas = new List<Pessoa>();

            txtES.Items.Add("Casado");
            txtES.Items.Add("Solteiro");
            txtES.Items.Add("Test1");
            txtES.Items.Add("Test");

            txtES.SelectedIndex = 1;
        }


        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtNome.Text = "";
            txtTelefone.Text = "";
            txtES.SelectedIndex = 1;
            txtData.Text = "";
            checkBF.Checked = false;
            checkCasa.Checked = false;
            radioM.Checked = true;
            radioF.Checked = false;
            radioN.Checked = false;
            txtNome.Focus();
        }

        private void txtTelefone_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            int index = -1;

            foreach (var pessoa in pessoas) { 
            if (pessoa.Nome == txtNome.Text)
                {
                    index = pessoas.IndexOf(pessoa);
                }
                ;
            
            }
            if (txtNome.Text == "") {
                MessageBox.Show("Preencha o campo Nome");
                txtNome.Focus();
                return;
            }
            if (txtTelefone.Text == "(  )      -")
            {
                MessageBox.Show("Preencha o campo Telefone");
                txtTelefone.Focus();
                return;
            }

            char sexo = ' ';

            if (radioM.Checked)
            {
                sexo = 'M';
            }
            else if (radioF.Checked)
            {
                sexo = 'F';
            }
            else if (radioN.Checked)
            {
                sexo = 'O';
            }




            Pessoa p = new Pessoa();  
            
            p.Nome = txtNome.Text;
            p.Telefone = txtTelefone.Text;
            p.DataDeNascimento = txtData.Text;
            p.EstadoCivil = txtES.SelectedItem.ToString();
            p.BolsaFamilia = checkBF.Checked;
            p.CasaPropria = checkCasa.Checked;
            p.Sexo = sexo;


            if (index < 0)
            {

                pessoas.Add(p);
            } else
            {
                pessoas[index] = p;
            }

            btnLimpar_Click(btnLimpar, EventArgs.Empty);

            Listar();

        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            int indice = list.SelectedIndex;
            pessoas.RemoveAt(indice);
            Listar();



        }

        private void Listar()
        {
            list.Items.Clear(); 

            foreach (Pessoa p in pessoas)
            {
                list.Items.Add(p.Nome);
            }
        }

        private void radioM_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void list_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            int indice = list.SelectedIndex;
            Pessoa p = pessoas[indice];


            txtNome.Text = p.Nome;
            txtData.Text = p.DataDeNascimento;
            txtES.SelectedItem = p.EstadoCivil;
            txtTelefone.Text = p.Telefone;
            checkCasa.Checked = p.CasaPropria;
            checkBF.Checked = p.BolsaFamilia;

            switch (p.Sexo)
            {
                case 'M':
                    radioM.Checked = true;
                    break;
                case 'F':
                    radioF.Checked = true;
                    break;
                default:
                    radioN.Checked = true;
                    break;






            }

        }
    }
}
