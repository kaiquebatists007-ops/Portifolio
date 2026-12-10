using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows.Forms;

namespace Portifolio
{
    public partial class FrmEstudos : Form
    {
        private Dictionary<string, string> estudos; // Dicionário para armazenar os conteúdos e seus caminhos de execução

        public FrmEstudos() 
        {
            InitializeComponent();
            CarregarEstudos(); // Carrega os conteúdos de estudo no ComboBox
        }

        private void CarregarEstudos()
        {
            string repoBase = "https://github.com/kaiquebatists007-ops/Portifolio/tree/Estudos/Portifolio/Estudos/Repositorios";

            estudos = new Dictionary<string, string> // Inicializa o dicionário com os conteúdos de estudo e seus caminhos de execução
            {
                { "01 - Criando os Primeiros Projetos", $"{repoBase}/1-CriandoOsPrimeirosProjetos/CriandoOsPrimeirosProjetos" },
                { "02 - Operadores e Média", $"{repoBase}/2-OperadoresEmCSharpMedia/OperadoresEmCSharpMedia" },
                { "03 - Loop For", $"{repoBase}/3-LoopForEmCsharp/LoopForEmCsharp" },
                { "04 - Array", $"{repoBase}/4-ArrayEmCSharp/ArrayEmCSharp" },
                { "05 - Classe", $"{repoBase}/5-ClasseEmCSharp/ClasseEmCSharp" },
                { "06 - Criando uma classe" , $"{repoBase}/6-CriandoUmaClasseEmCSharp/CriandoUmaClasseEmCSharp" },
                { "07 - Metodos", $"{repoBase}/7-MetodosEmCSharp/MetodosEmCSharp" },
                { "08 - Metodos 2", $"{repoBase}/8-MetodoEmCSharp2/MetodoEmCSharp2" },
                { "09 - Metodos e Parâmetros", $"{repoBase}/9-MetodoEParametrosEmCSharp/MetodoEParametrosEmCSharp " },
                { "10 - Metodos e Parâmetros 2", $"{repoBase}/10-MetodosEparametroEmCSharp2/MetodosEparametroEmCSharp2 " },
                { "11 - Metodos com Referencia", $"{repoBase}/11-MetodosComReferenciaEmCSharp/MetodosComReferenciaEmCSharp " },
                { "12 - Campos e Propriedades", $"{repoBase}/12-CamposEPropriedadesEmCSharp/CamposEPropriedadesEmCSharp " },
                { "13 - Construtores", $"{repoBase}/13-ConstrutoresEmCSharp/ConstrutoresEmCSharp " },
                { "14 - Overloading", $"{repoBase}/14-OverloadingEmCSharp/OverloadingEmCSharp " },
                { "15 - Enum Enumeracao", $"{repoBase}/15-EnumEnumeracaoEmCSharp/EnumEnumeracaoEmCSharp " },
                { "16 - Criando uma Aplicação", $"{repoBase}/16-CriandoUmaAplicacaoEmCSharp/CriandoUmaAplicacaoEmCSharp " },
                { "17 - Classe Static", $"{repoBase}/17-ClasseStaticEmCSharp/ClasseStaticEmCSharp " },
                { "18 - Constante", $"{repoBase}/18-ConstanteEmCSharp/ClasseStaticEmCSharp" },
                { "19 - Struct", $"{repoBase}/19-StructEmCSharp/ClasseStaticEmCSharp " },
                { "20 - Classe Partial", $"{repoBase}/20-ClassPartialEmCSharp/ClasseStaticEmCSharp" },
                { "21 - Classe Abstrata", $"{repoBase}/21-AbstractClasseAbstrataEncapsuladaEmCSharp/ClasseStaticEmCSharp" },
                { "22 - Classe com Herança", $"{repoBase}/22-ClasseComHeranca/ClasseComHeranca " },
                { "23 - Polimorfismo", $"{repoBase}/23-PolimorfismoEmCSharp/PolimorfismoEmCSharp " },
                { "24 - Classe Virtual", $"{repoBase}/24-ClasseVirtualCSharp/PolimorfismoEmCSharp " },
                { "25 - Classe Sealed", $"{repoBase}/25-ClasseSealedCSharp/PolimorfismoEmCSharp " },
                { "26 - Controles por Códigos", $"{repoBase}/26-ControlesporCodigosCSharp/PolimorfismoEmCSharp " },
                { "27 - Eventos em Windows Forms", $"{repoBase}/27-EventosWindowsFormsCSharp/PolimorfismoEmCSharp" },
                { "28 - Windows Form Instanciando Um Objeto", $"{repoBase}/28-WindowsFormInstanciandoUmObjetoCSharp/PolimorfismoEmCSharp " },
                { "29 - Passando Informações Entre Formulários", $"{repoBase}/29-PassandoInformacoesEntreFormulariosCSharp/PolimorfismoEmCSharp" },
                { "30 - Criando Menu no Form", $"{repoBase}/30-CriandoMenuNoFormCSharpP1/PolimorfismoEmCSharp " },
                { "31 - Criando Menu no Form 2", $"{repoBase}/31-CriandoMenuNoFormCSharpP2/PolimorfismoEmCSharp " },
                { "32 - MDI Parent e MDI Child", $"{repoBase}/32-MDIParentMDIChildECntainerCSharp/MDIParentMDIChildECntainerCSharp " },
                { "33 - DateTime e Estrutura", $"{repoBase}/33-DateimeEstruturaEmCSharp/MDIParentMDIChildECntainerCSharp " },
                { "34 - Manipulação de Cores", $"{repoBase}/34-ManipulacaoDeCoresEmCSharp/MDIParentMDIChildECntainerCSharp " },
                { "35 - Calcular Frete", $"{repoBase}/35-CalcularFreteEmCSharp/CalcularFreteEmCSharp " },
                { "36 - Calcular Frete 2", $"{repoBase}/36-CalcularFreteEmCSharp2/CalcularFreteEmCSharp " },
                { "37 - Criar Arquivo", $"{repoBase}/37-CriarArquivosComCSharp/CriarArquivosComCSharp " },
                { "38 - Lendo Arquivos", $"{repoBase}/38-StreamReaderLendoArquivosComCSharp/StreamReaderLendoArquivosComCSharp " },
                { "39 - Criando Pasta e Arquivo", $"{repoBase}/39-CreateDirectoryCriandoPastaEArquivoEmCSharp/CreateDirectoryCriandoPastaEArquivoEmCSharp " },
                { "40 - Dialog Result - Caixa de Diálogo WPF", $"{repoBase}/40-DialogResultCaixaDeDialogoWPF/DialogResultCaixaDeDialogoWPF " },
                { "41 - Open File Dialog", $"{repoBase}/41-OpenFileDialogCSharp/OpenFileDialogCSharp " },
                { "42 - Salvando Arquivo", $"{repoBase}/42-SalvandoArquivoEmMeusDocumentosEmCSharp" },
                { "43 -Não implementado", $"{repoBase}/"},
                { "44 -Não implementado", $"{repoBase}/"},
                { "45 -Não implementado", $"{repoBase}/"},
                { "46 -Não implementado", $"{repoBase}/"},
                { "47 -Não implementado", $"{repoBase}/"},
                { "48 -Não implementado", $"{repoBase}/"},
                { "49 -Não implementado", $"{repoBase}/"},
                { "50 -Não implementado", $"{repoBase}/"},
                { "51 -Não implementado", $"{repoBase}/"},
                { "52 -Não implementado", $"{repoBase}/"},
                { "53 -Não implementado", $"{repoBase}/"},
                { "54 -Não implementado", $"{repoBase}/"},
                { "55 -Não implementado", $"{repoBase}/"},
                { "56 -Não implementado", $"{repoBase}/"},
                { "57 -Não implementado", $"{repoBase}/"},
                { "58 -Não implementado", $"{repoBase}/"},
                { "59 -Não implementado", $"{repoBase}/"},

    };

            cbConteudo.Items.Clear();
            foreach (string titulo in estudos.Keys) // Itera sobre os títulos dos conteúdos de estudo
            {
                cbConteudo.Items.Add(titulo); // Adiciona o título do conteúdo ao ComboBox
            }
        }




        private void btnExecutar_Click(object sender, EventArgs e)
        {

            if (cbConteudo.SelectedItem == null)
            {
                MessageBox.Show("Selecione um conteúdo antes de executar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selecionado = cbConteudo.SelectedItem.ToString(); // Obtém o conteúdo selecionado no ComboBox
            string url = estudos[selecionado]; // Obtém o caminho de execução do conteúdo selecionado

            try // Tenta abrir o link no navegador padrão
            {
                Process.Start(new ProcessStartInfo // Abre o link no navegador padrão
                {
                    FileName = url, // Caminho do conteúdo selecionado
                    UseShellExecute = true // Necessário para abrir URLs no navegador padrão
                });
            }
            catch (Exception ex) // Captura qualquer exceção que ocorra ao tentar abrir o link
            {
                MessageBox.Show("Não foi possível abrir o GitHub: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }
    }
}
