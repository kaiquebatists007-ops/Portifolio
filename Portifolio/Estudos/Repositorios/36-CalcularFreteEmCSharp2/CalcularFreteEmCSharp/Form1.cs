using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CalcularFreteEmCSharp2
{
    public partial class Form1 : Form
    {
        float KmRodado = 0;
        float KmAutonomia = 0;

        float QtdCombustivel = 0;
        double ValorComustivel, custoDeCombustivel;


        public Form1()
        {
            InitializeComponent();
        }

        private void txtVeiculo_Leave(object sender, EventArgs e)
        {
            if (txtVeiculo.Text == "Fusca")
            {
                ImgVeiculo.Image = CalcularFreteEmCSharp.Properties.Resources.Fusca; // Modelo de chamar uma imagem do resources
                                   //Projeto           //Proriedade//Pasta  //Imagem        
            }
            else if(txtVeiculo.Text == "fusca")
            {
                ImgVeiculo.Image = CalcularFreteEmCSharp.Properties.Resources.Fusca;
            }
            else if(txtVeiculo.Text == "Moto")
            {
                ImgVeiculo.Image = CalcularFreteEmCSharp.Properties.Resources.Moto; // Modelo de chamar uma imagem do resources
                                                                                   
            }
            else if (txtVeiculo.Text == "moto")
            {
                ImgVeiculo.Image = CalcularFreteEmCSharp.Properties.Resources.Moto; // Modelo de chamar uma imagem do resources

            }
            else if (txtVeiculo.Text == "Caminhão")
            {
                ImgVeiculo.Image = CalcularFreteEmCSharp.Properties.Resources.Caminhao; // Modelo de chamar uma imagem do resources

            }
            else if (txtVeiculo.Text == "Caminhao")
            {
                ImgVeiculo.Image = CalcularFreteEmCSharp.Properties.Resources.Caminhao; // Modelo de chamar uma imagem do resources

            }
            else if (txtVeiculo.Text == "caminhao")
            {
                ImgVeiculo.Image = CalcularFreteEmCSharp.Properties.Resources.Caminhao; // Modelo de chamar uma imagem do resources
            }
            else if (txtVeiculo.Text == "caminhão")
            {
                ImgVeiculo.Image = CalcularFreteEmCSharp.Properties.Resources.Caminhao; // Modelo de chamar uma imagem do resources

            }
            else
            {
                MessageBox.Show("Ops! Você não escolheu a opção correta.");
                txtVeiculo.Text = "";
                txtVeiculo.Focus();
            }
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            KmRodado = float.Parse(txtDistancia.Text); // Converte o valor digitado em float

            float KmDobrado = 0;

            if (checkBoxIdaVolta.Checked == false)
            {
                KmDobrado = KmRodado * 1; // Se o checkbox não estiver marcado, o valor digitado será multiplicado por 1, so ida
            }
            else if (checkBoxIdaVolta.Checked == true)
            {
                KmDobrado = KmRodado * 2; // Se o checkbox estiver marcado, o valor digitado será multiplicado por 2, ida e volta
            }

            // Consumo do combustível

            QtdCombustivel = KmDobrado / float.Parse(txtAutonomia.Text);

            // custo do combustivel  // gastei de combustivel

            custoDeCombustivel = double.Parse(txtValorCombustivel.Text) * QtdCombustivel;

            txtDepesaCombustivel.Text = custoDeCombustivel.ToString();

            txtTotal.Text = Convert.ToString(custoDeCombustivel * int.Parse(cbTabela.Text));

            txtConsumoDeCombustivel.Text = custoDeCombustivel.ToString();

            txtRodado.Text = KmDobrado.ToString();

            txtCustoPorKm.Text = Convert.ToString(float.Parse(txtTotal.Text) / KmDobrado);


        }
    }
}
