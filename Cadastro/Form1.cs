using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        private List<Cliente> clientes = new List<Cliente>();
        private readonly string arquivoDados = Path.Combine(
            Application.LocalUserAppDataPath, "clientes.xml");
        private string fotoAtual = string.Empty;
        private Image imagemCarregada;

        public Form1()
        {
            InitializeComponent();

            // Os campos extras só ficam disponíveis quando marcados.
            textBox6.Enabled = checkBox1.Checked;
            textBox7.Enabled = checkBox2.Checked;
            textBox8.Enabled = checkBox3.Checked;

            Foto.SizeMode = PictureBoxSizeMode.Zoom;

            // Estes dois botões ainda não tinham eventos no Designer.
            button2.Click += button2_Click;
            button4.Click += button4_Click;

            CarregarClientes();
        }

        //  INCLUIR 
        private void button1_Click(object sender, EventArgs e)
        {
            string erro;
            if (!ValidarCampos(out erro))
            {
                MessageBox.Show(erro, "Atenção", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            Cliente novoCliente = ObterClienteDosCampos();

            if (clientes.Any(c => string.Equals(c.Codigo, novoCliente.Codigo,
                StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Já existe um cliente com esse código. Use Consultar e depois Alterar.",
                    "Código já cadastrado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            clientes.Add(novoCliente);
            if (SalvarClientes())
            {
                MessageBox.Show("Cliente cadastrado com sucesso!", "Cadastro",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                clientes.Remove(novoCliente);
            }
        }

        //  ALTERAR 
        private void button2_Click(object sender, EventArgs e)
        {
            string codigo = textBox1.Text.Trim();
            if (codigo.Length == 0)
            {
                MessageBox.Show("Informe o código do cliente que deseja alterar.",
                    "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }

            int indice = clientes.FindIndex(c => string.Equals(c.Codigo, codigo,
                StringComparison.OrdinalIgnoreCase));

            if (indice < 0)
            {
                MessageBox.Show("Cliente não encontrado. Faça uma consulta antes de alterar.",
                    "Cadastro", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string erro;
            if (!ValidarCampos(out erro))
            {
                MessageBox.Show(erro, "Atenção", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            Cliente clienteAnterior = clientes[indice];
            Cliente clienteAtualizado = ObterClienteDosCampos();
            clientes[indice] = clienteAtualizado;

            if (SalvarClientes())
            {
                MessageBox.Show("Cadastro alterado com sucesso!", "Cadastro",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                clientes[indice] = clienteAnterior;
            }
        }

        //  CONSULTAR 
        private void button3_Click(object sender, EventArgs e)
        {
            string codigo = textBox1.Text.Trim();
            if (codigo.Length == 0)
            {
                MessageBox.Show("Digite o código do cliente que deseja consultar.",
                    "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }

            Cliente cliente = clientes.FirstOrDefault(c => string.Equals(c.Codigo,
                codigo, StringComparison.OrdinalIgnoreCase));

            if (cliente == null)
            {
                MessageBox.Show("Nenhum cliente foi encontrado com esse código.",
                    "Consulta", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            PreencherCampos(cliente);
            MessageBox.Show("Cadastro encontrado. Os dados foram carregados no formulário.",
                "Consulta", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        //  EXCLUIR 
        private void button4_Click(object sender, EventArgs e)
        {
            string codigo = textBox1.Text.Trim();
            if (codigo.Length == 0)
            {
                MessageBox.Show("Informe o código do cliente que deseja excluir.",
                    "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }

            int indice = clientes.FindIndex(c => string.Equals(c.Codigo, codigo,
                StringComparison.OrdinalIgnoreCase));

            if (indice < 0)
            {
                MessageBox.Show("Cliente não encontrado.", "Excluir",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Cliente clienteRemovido = clientes[indice];
            DialogResult resposta = MessageBox.Show(
                "Deseja realmente excluir o cadastro de " + clienteRemovido.Nome + "?",
                "Confirmar exclusão", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resposta != DialogResult.Yes)
                return;

            clientes.RemoveAt(indice);
            if (SalvarClientes())
            {
                MessageBox.Show("Cliente excluído com sucesso!", "Excluir",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimparFormulario();
            }
            else
            {
                clientes.Insert(indice, clienteRemovido);
            }
        }

        //  LIMPAR CAMPOS 
        private void button5_Click(object sender, EventArgs e)
        {
            LimparFormulario();
        }

        private void LimparFormulario()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            textBox7.Clear();
            textBox8.Clear();
            textBox9.Clear();
            textBox10.Clear();
            textBox11.Clear();
            textBox12.Clear();
            textBox13.Clear();

            checkBox1.Checked = false;
            checkBox2.Checked = false;
            checkBox3.Checked = false;
            textBox6.Enabled = false;
            textBox7.Enabled = false;
            textBox8.Enabled = false;

            radioButton1.Checked = false;
            radioButton2.Checked = false;

            LimparFoto();
            textBox1.Focus();
        }

        //  SAIR 
        private void button6_Click(object sender, EventArgs e)
        {
            Close();
        }

        //  CARREGAR FOTO 
        private void button7_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog abrirFoto = new OpenFileDialog())
            {
                abrirFoto.Title = "Selecionar foto do cliente";
                abrirFoto.Filter = "Imagens|*.jpg;*.jpeg;*.png;*.bmp;*.gif|Todos os arquivos|*.*";
                abrirFoto.Multiselect = false;

                if (abrirFoto.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    string pastaFotos = Path.Combine(Application.LocalUserAppDataPath,
                        "FotosClientes");
                    Directory.CreateDirectory(pastaFotos);

                    string extensao = Path.GetExtension(abrirFoto.FileName);
                    string nomeArquivo = Guid.NewGuid().ToString("N") + extensao;
                    string destino = Path.Combine(pastaFotos, nomeArquivo);
                    File.Copy(abrirFoto.FileName, destino, false);

                    ExibirFoto(destino);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Não foi possível carregar a imagem.\n" + ex.Message,
                        "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // LIMPAR FOTO 
        private void button8_Click(object sender, EventArgs e)
        {
            LimparFoto();
        }

        private void ExibirFoto(string caminho)
        {
            fotoAtual = caminho ?? string.Empty;

            if (imagemCarregada != null)
            {
                imagemCarregada.Dispose();
                imagemCarregada = null;
            }

            if (string.IsNullOrWhiteSpace(fotoAtual) || !File.Exists(fotoAtual))
            {
                Foto.Image = null;
                Foto.Visible = false;
                return;
            }

            // Cria uma cópia da imagem para não manter o arquivo bloqueado.
            using (Image original = Image.FromFile(fotoAtual))
            {
                imagemCarregada = new Bitmap(original);
            }

            Foto.Image = imagemCarregada;
            Foto.Visible = true;
        }

        private void LimparFoto()
        {
            if (imagemCarregada != null)
            {
                imagemCarregada.Dispose();
                imagemCarregada = null;
            }

            Foto.Image = null;
            Foto.Visible = false;
            fotoAtual = string.Empty;
        }

        //  DADOS EXTRAS 
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            textBox6.Enabled = checkBox1.Checked;
            if (!checkBox1.Checked) textBox6.Clear();
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            textBox7.Enabled = checkBox2.Checked;
            if (!checkBox2.Checked) textBox7.Clear();
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            textBox8.Enabled = checkBox3.Checked;
            if (!checkBox3.Checked) textBox8.Clear();
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            // Os RadioButtons do mesmo GroupBox já permitem selecionar apenas um.
        }

        private void label6_Click(object sender, EventArgs e)
        {
            // Evento mantido porque está associado ao Label no Designer.
        }

        //  VALIDAR E LER CAMPOS 
        private bool ValidarCampos(out string erro)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                erro = "Informe o código do cliente.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                erro = "Informe o nome do cliente.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                erro = "Informe o RG do cliente.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(textBox4.Text))
            {
                erro = "Informe o CPF do cliente.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(textBox5.Text))
            {
                erro = "Informe o telefone residencial.";
                return false;
            }
            if (!radioButton1.Checked && !radioButton2.Checked)
            {
                erro = "Selecione uma opção no campo Sexo.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(textBox9.Text))
            {
                erro = "Informe o CEP.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(textBox10.Text))
            {
                erro = "Informe o número do endereço.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(textBox11.Text))
            {
                erro = "Informe o logradouro.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(textBox12.Text))
            {
                erro = "Informe o bairro.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(textBox13.Text))
            {
                erro = "Informe a cidade.";
                return false;
            }
            if (checkBox1.Checked && string.IsNullOrWhiteSpace(textBox6.Text))
            {
                erro = "Preencha o campo E-mail ou desmarque essa opção.";
                return false;
            }
            if (checkBox2.Checked && string.IsNullOrWhiteSpace(textBox7.Text))
            {
                erro = "Preencha o campo Facebook ou desmarque essa opção.";
                return false;
            }
            if (checkBox3.Checked && string.IsNullOrWhiteSpace(textBox8.Text))
            {
                erro = "Preencha o campo Twitter ou desmarque essa opção.";
                return false;
            }

            erro = string.Empty;
            return true;
        }

        private Cliente ObterClienteDosCampos()
        {
            return new Cliente
            {
                Codigo = textBox1.Text.Trim(),
                Nome = textBox2.Text.Trim(),
                RG = textBox3.Text.Trim(),
                CPF = textBox4.Text.Trim(),
                Telefone = textBox5.Text.Trim(),
                Sexo = radioButton1.Checked ? "Masculino" : "Feminino",
                CEP = textBox9.Text.Trim(),
                Numero = textBox10.Text.Trim(),
                Logradouro = textBox11.Text.Trim(),
                Bairro = textBox12.Text.Trim(),
                Cidade = textBox13.Text.Trim(),
                Email = checkBox1.Checked ? textBox6.Text.Trim() : string.Empty,
                Facebook = checkBox2.Checked ? textBox7.Text.Trim() : string.Empty,
                Twitter = checkBox3.Checked ? textBox8.Text.Trim() : string.Empty,
                FotoPath = fotoAtual
            };
        }

        private void PreencherCampos(Cliente cliente)
        {
            textBox1.Text = cliente.Codigo;
            textBox2.Text = cliente.Nome;
            textBox3.Text = cliente.RG;
            textBox4.Text = cliente.CPF;
            textBox5.Text = cliente.Telefone;

            radioButton1.Checked = cliente.Sexo == "Masculino";
            radioButton2.Checked = cliente.Sexo == "Feminino";

            textBox9.Text = cliente.CEP;
            textBox10.Text = cliente.Numero;
            textBox11.Text = cliente.Logradouro;
            textBox12.Text = cliente.Bairro;
            textBox13.Text = cliente.Cidade;

            textBox6.Text = cliente.Email;
            textBox7.Text = cliente.Facebook;
            textBox8.Text = cliente.Twitter;

            checkBox1.Checked = !string.IsNullOrWhiteSpace(cliente.Email);
            checkBox2.Checked = !string.IsNullOrWhiteSpace(cliente.Facebook);
            checkBox3.Checked = !string.IsNullOrWhiteSpace(cliente.Twitter);

            textBox6.Enabled = checkBox1.Checked;
            textBox7.Enabled = checkBox2.Checked;
            textBox8.Enabled = checkBox3.Checked;

            ExibirFoto(cliente.FotoPath);
        }

        //ARMAZENAMENTO LOCAL
        private void CarregarClientes()
        {
            if (!File.Exists(arquivoDados))
                return;

            try
            {
                XmlSerializer serializador = new XmlSerializer(typeof(List<Cliente>));
                using (FileStream arquivo = new FileStream(arquivoDados,
                    FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    List<Cliente> dados = serializador.Deserialize(arquivo) as List<Cliente>;
                    clientes = dados ?? new List<Cliente>();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Não foi possível carregar os cadastros salvos.\n" + ex.Message,
                    "Erro ao abrir cadastros", MessageBoxButtons.OK, MessageBoxIcon.Error);
                clientes = new List<Cliente>();
            }
        }

        private bool SalvarClientes()
        {
            string arquivoTemporario = arquivoDados + ".tmp";

            try
            {
                string pasta = Path.GetDirectoryName(arquivoDados);
                if (!Directory.Exists(pasta))
                    Directory.CreateDirectory(pasta);

                XmlSerializer serializador = new XmlSerializer(typeof(List<Cliente>));
                using (FileStream arquivo = new FileStream(arquivoTemporario,
                    FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    serializador.Serialize(arquivo, clientes);
                }

                File.Copy(arquivoTemporario, arquivoDados, true);
                File.Delete(arquivoTemporario);
                return true;
            }
            catch (Exception ex)
            {
                try
                {
                    if (File.Exists(arquivoTemporario))
                        File.Delete(arquivoTemporario);
                }
                catch
                {
                    // Não substitui a mensagem do erro original.
                }

                MessageBox.Show("Não foi possível salvar os cadastros.\n" + ex.Message,
                    "Erro ao salvar", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (imagemCarregada != null)
            {
                imagemCarregada.Dispose();
                imagemCarregada = null;
            }

            base.OnFormClosed(e);
        }

        private Button button1;
        private CheckBox checkBox1;
        private Label label1;
        private GroupBox groupBox1;
        private ListBox listBox1;
        private PictureBox pictureBox1;
        private RadioButton radioButton1;
        private TextBox textBox1;
        private Label label2;
        private Label label3;

        private void InitializeComponent()
        {
            this.button1 = new System.Windows.Forms.Button();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(429, 203);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 0;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(292, 254);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(82, 19);
            this.checkBox1.TabIndex = 1;
            this.checkBox1.Text = "checkBox1";
            this.checkBox1.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(538, 396);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(38, 15);
            this.label1.TabIndex = 2;
            this.label1.Text = "label1";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Location = new System.Drawing.Point(603, 203);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(200, 100);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "groupBox1";
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.ItemHeight = 15;
            this.listBox1.Location = new System.Drawing.Point(920, 275);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(120, 124);
            this.listBox1.TabIndex = 4;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(223, 414);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(100, 50);
            this.pictureBox1.TabIndex = 5;
            this.pictureBox1.TabStop = false;
            // 
            // radioButton1
            // 
            this.radioButton1.AutoSize = true;
            this.radioButton1.Location = new System.Drawing.Point(346, 546);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(94, 19);
            this.radioButton1.TabIndex = 6;
            this.radioButton1.TabStop = true;
            this.radioButton1.Text = "radioButton1";
            this.radioButton1.UseVisualStyleBackColor = true;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(380, 317);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 23);
            this.textBox1.TabIndex = 7;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(698, 309);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(38, 15);
            this.label2.TabIndex = 8;
            this.label2.Text = "label2";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(706, 317);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(38, 15);
            this.label3.TabIndex = 9;
            this.label3.Text = "label3";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1435, 632);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.radioButton1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.checkBox1);
            this.Controls.Add(this.button1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        
    }

    // Classe usada pelo XML para guardar os dados de cada cliente.
    public class Cliente
    {
        public string Codigo { get; set; }
        public string Nome { get; set; }
        public string RG { get; set; }
        public string CPF { get; set; }
        public string Telefone { get; set; }
        public string Sexo { get; set; }
        public string CEP { get; set; }
        public string Numero { get; set; }
        public string Logradouro { get; set; }
        public string Bairro { get; set; }
        public string Cidade { get; set; }
        public string Email { get; set; }
        public string Facebook { get; set; }
        public string Twitter { get; set; }
        public string FotoPath { get; set; }
    }
}
