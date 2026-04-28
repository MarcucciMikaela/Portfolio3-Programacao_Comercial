using System;
using System.Windows.Forms;
namespace WindowsFormApp1
{
    public partial class FormClientes : Form
    {
        private readonly ClienteRepository _clienteRepository;

        public FormClientes()
        {
            InitializeComponent();
            _clienteRepository = new ClienteRepository();
        }

        private void btnInserir_Click(object sender, EventArgs e)
        {
            try
            {
                var cliente = new Cliente
                {
                    IdClientes = int.Parse(textID.Text.Trim()),
                    Nome = textNome.Text.Trim(),
                    Endereco = textEndereco.Text.Trim(),
                    Telefone = textTelefone.Text.Trim()
                };

                bool sucesso = _clienteRepository.Inserir(cliente);

                if (!sucesso)
                    MessageBox.Show("Erro ao inserir");
                else
                    MessageBox.Show("Inserido com sucesso");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message, "Erro");
            }
        }
        }
    }