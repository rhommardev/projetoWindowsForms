namespace Funcionario
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            try
            {
                     //declaracao das variaveis
                const string servidor = "localhost";
                const string bancoDados ="dbFuncionarios";
                const string usuario = "root";
                const string senha = "Rhom*1982";

                //string de conexao usando as variaveis declaradas
                string conexaoBanco = $"server={servidor}; user id={usuario};database= {bancoDados}; password={senha}";

                //exibindo a string de conexao no label
                lblTeste.Text = $"A conexao com o banco {bancoDados} foi realizada com sucesso";

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocorreu um erro" + ex.Message);
            }
           

        }
    }
}
