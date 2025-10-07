namespace PetshopMiau.App
{
    partial class frmClientes
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            groupBox1 = new GroupBox();
            txtEndereco = new TextBox();
            btnSalvar = new Button();
            txtTelefone = new TextBox();
            txtNome = new TextBox();
            btnExcluir = new Button();
            labelEndereco = new Label();
            btnNovo = new Button();
            labelTelefone = new Label();
            labelNome = new Label();
            dgvClientes = new DataGridView();
            tabPage2 = new TabPage();
            btnSalvarPet = new Button();
            btnExcluirPet = new Button();
            btnNovoPet = new Button();
            dgvPets = new DataGridView();
            groupBox2 = new GroupBox();
            dtpDataNascimento = new DateTimePicker();
            label2 = new Label();
            label1 = new Label();
            cbmPorte = new ComboBox();
            txtPetObservacoes = new TextBox();
            txtPetRaca = new TextBox();
            txtPetEspecie = new TextBox();
            txtPetNome = new TextBox();
            labelPetObservacoes = new Label();
            labelPetRaca = new Label();
            labelPetNome = new Label();
            labelPetEspecie = new Label();
            lblNomeClientePets = new Label();
            menuStrip1 = new MenuStrip();
            cadastrosToolStripMenuItem = new ToolStripMenuItem();
            serviçosToolStripMenuItem = new ToolStripMenuItem();
            produtosToolStripMenuItem = new ToolStripMenuItem();
            agendaToolStripMenuItem = new ToolStripMenuItem();
            produtosToolStripMenuItem1 = new ToolStripMenuItem();
            financeiroToolStripMenuItem = new ToolStripMenuItem();
            controleDeCaixaToolStripMenuItem = new ToolStripMenuItem();
            label3 = new Label();
            txtPesquisaCliente = new TextBox();
            btnPesquisar = new Button();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPets).BeginInit();
            groupBox2.SuspendLayout();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 24);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(881, 583);
            tabControl1.TabIndex = 5;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(btnPesquisar);
            tabPage1.Controls.Add(txtPesquisaCliente);
            tabPage1.Controls.Add(label3);
            tabPage1.Controls.Add(groupBox1);
            tabPage1.Controls.Add(dgvClientes);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(873, 555);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Dados do cliente";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBox1.Controls.Add(txtEndereco);
            groupBox1.Controls.Add(btnSalvar);
            groupBox1.Controls.Add(txtTelefone);
            groupBox1.Controls.Add(txtNome);
            groupBox1.Controls.Add(btnExcluir);
            groupBox1.Controls.Add(labelEndereco);
            groupBox1.Controls.Add(btnNovo);
            groupBox1.Controls.Add(labelTelefone);
            groupBox1.Controls.Add(labelNome);
            groupBox1.Location = new Point(27, 26);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(812, 122);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Dados do Cliente";
            // 
            // txtEndereco
            // 
            txtEndereco.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtEndereco.Location = new Point(344, 37);
            txtEndereco.Name = "txtEndereco";
            txtEndereco.Size = new Size(458, 23);
            txtEndereco.TabIndex = 5;
            // 
            // btnSalvar
            // 
            btnSalvar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSalvar.Location = new Point(727, 93);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(75, 23);
            btnSalvar.TabIndex = 4;
            btnSalvar.Text = "Salvar";
            btnSalvar.UseVisualStyleBackColor = true;
            btnSalvar.Click += btnSalvar_Click;
            // 
            // txtTelefone
            // 
            txtTelefone.Location = new Point(192, 37);
            txtTelefone.Name = "txtTelefone";
            txtTelefone.Size = new Size(146, 23);
            txtTelefone.TabIndex = 4;
            // 
            // txtNome
            // 
            txtNome.Location = new Point(15, 37);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(171, 23);
            txtNome.TabIndex = 3;
            // 
            // btnExcluir
            // 
            btnExcluir.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnExcluir.Location = new Point(646, 93);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(75, 23);
            btnExcluir.TabIndex = 3;
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = true;
            btnExcluir.Click += btnExcluir_Click;
            // 
            // labelEndereco
            // 
            labelEndereco.AutoSize = true;
            labelEndereco.Location = new Point(344, 19);
            labelEndereco.Name = "labelEndereco";
            labelEndereco.Size = new Size(56, 15);
            labelEndereco.TabIndex = 2;
            labelEndereco.Text = "Endereço";
            // 
            // btnNovo
            // 
            btnNovo.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnNovo.Location = new Point(565, 93);
            btnNovo.Name = "btnNovo";
            btnNovo.Size = new Size(75, 23);
            btnNovo.TabIndex = 2;
            btnNovo.Text = "Novo";
            btnNovo.UseVisualStyleBackColor = true;
            btnNovo.Click += btnNovo_Click;
            // 
            // labelTelefone
            // 
            labelTelefone.AutoSize = true;
            labelTelefone.Location = new Point(192, 19);
            labelTelefone.Name = "labelTelefone";
            labelTelefone.Size = new Size(52, 15);
            labelTelefone.TabIndex = 1;
            labelTelefone.Text = "Telefone";
            // 
            // labelNome
            // 
            labelNome.AutoSize = true;
            labelNome.Location = new Point(15, 19);
            labelNome.Name = "labelNome";
            labelNome.Size = new Size(40, 15);
            labelNome.TabIndex = 0;
            labelNome.Text = "Nome";
            // 
            // dgvClientes
            // 
            dgvClientes.AllowUserToAddRows = false;
            dgvClientes.AllowUserToDeleteRows = false;
            dgvClientes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvClientes.BackgroundColor = Color.White;
            dgvClientes.BorderStyle = BorderStyle.None;
            dgvClientes.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClientes.Location = new Point(27, 240);
            dgvClientes.MultiSelect = false;
            dgvClientes.Name = "dgvClientes";
            dgvClientes.ReadOnly = true;
            dgvClientes.RowHeadersVisible = false;
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.Size = new Size(812, 298);
            dgvClientes.TabIndex = 1;
            dgvClientes.SelectionChanged += dgvClientes_SelectionChanged;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(btnSalvarPet);
            tabPage2.Controls.Add(btnExcluirPet);
            tabPage2.Controls.Add(btnNovoPet);
            tabPage2.Controls.Add(dgvPets);
            tabPage2.Controls.Add(groupBox2);
            tabPage2.Controls.Add(lblNomeClientePets);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(873, 555);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Pets do cliente";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // btnSalvarPet
            // 
            btnSalvarPet.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSalvarPet.Font = new Font("Segoe UI", 9F);
            btnSalvarPet.Location = new Point(767, 508);
            btnSalvarPet.Name = "btnSalvarPet";
            btnSalvarPet.Size = new Size(75, 23);
            btnSalvarPet.TabIndex = 5;
            btnSalvarPet.Text = "Salvar Pet";
            btnSalvarPet.UseVisualStyleBackColor = true;
            btnSalvarPet.Click += btnSalvarPet_Click;
            // 
            // btnExcluirPet
            // 
            btnExcluirPet.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnExcluirPet.Font = new Font("Segoe UI", 9F);
            btnExcluirPet.Location = new Point(686, 508);
            btnExcluirPet.Name = "btnExcluirPet";
            btnExcluirPet.Size = new Size(75, 23);
            btnExcluirPet.TabIndex = 4;
            btnExcluirPet.Text = "Excluir Pet";
            btnExcluirPet.UseVisualStyleBackColor = true;
            btnExcluirPet.Click += btnExcluirPet_Click;
            // 
            // btnNovoPet
            // 
            btnNovoPet.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnNovoPet.Font = new Font("Segoe UI", 9F);
            btnNovoPet.Location = new Point(605, 508);
            btnNovoPet.Name = "btnNovoPet";
            btnNovoPet.Size = new Size(75, 23);
            btnNovoPet.TabIndex = 3;
            btnNovoPet.Text = "Novo Pet";
            btnNovoPet.UseVisualStyleBackColor = true;
            btnNovoPet.Click += btnNovoPet_Click;
            // 
            // dgvPets
            // 
            dgvPets.AllowUserToAddRows = false;
            dgvPets.AllowUserToDeleteRows = false;
            dgvPets.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvPets.BackgroundColor = Color.White;
            dgvPets.BorderStyle = BorderStyle.None;
            dgvPets.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgvPets.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPets.Location = new Point(32, 206);
            dgvPets.MultiSelect = false;
            dgvPets.Name = "dgvPets";
            dgvPets.ReadOnly = true;
            dgvPets.RowHeadersVisible = false;
            dgvPets.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPets.Size = new Size(810, 287);
            dgvPets.TabIndex = 2;
            dgvPets.SelectionChanged += dgvPets_SelectionChanged;
            // 
            // groupBox2
            // 
            groupBox2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBox2.Controls.Add(dtpDataNascimento);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(cbmPorte);
            groupBox2.Controls.Add(txtPetObservacoes);
            groupBox2.Controls.Add(txtPetRaca);
            groupBox2.Controls.Add(txtPetEspecie);
            groupBox2.Controls.Add(txtPetNome);
            groupBox2.Controls.Add(labelPetObservacoes);
            groupBox2.Controls.Add(labelPetRaca);
            groupBox2.Controls.Add(labelPetNome);
            groupBox2.Controls.Add(labelPetEspecie);
            groupBox2.Font = new Font("Segoe UI", 9F);
            groupBox2.Location = new Point(32, 74);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(810, 126);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Dados do Pet";
            // 
            // dtpDataNascimento
            // 
            dtpDataNascimento.Location = new Point(127, 92);
            dtpDataNascimento.Name = "dtpDataNascimento";
            dtpDataNascimento.Size = new Size(246, 23);
            dtpDataNascimento.TabIndex = 12;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(127, 74);
            label2.Name = "label2";
            label2.Size = new Size(115, 15);
            label2.TabIndex = 11;
            label2.Text = "Data de nascimento:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 74);
            label1.Name = "label1";
            label1.Size = new Size(38, 15);
            label1.TabIndex = 10;
            label1.Text = "Porte:";
            // 
            // cbmPorte
            // 
            cbmPorte.FormattingEnabled = true;
            cbmPorte.Location = new Point(6, 92);
            cbmPorte.Name = "cbmPorte";
            cbmPorte.Size = new Size(115, 23);
            cbmPorte.TabIndex = 6;
            // 
            // txtPetObservacoes
            // 
            txtPetObservacoes.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPetObservacoes.Location = new Point(383, 31);
            txtPetObservacoes.Multiline = true;
            txtPetObservacoes.Name = "txtPetObservacoes";
            txtPetObservacoes.Size = new Size(410, 84);
            txtPetObservacoes.TabIndex = 9;
            // 
            // txtPetRaca
            // 
            txtPetRaca.Location = new Point(248, 31);
            txtPetRaca.Name = "txtPetRaca";
            txtPetRaca.Size = new Size(125, 23);
            txtPetRaca.TabIndex = 8;
            // 
            // txtPetEspecie
            // 
            txtPetEspecie.Location = new Point(127, 31);
            txtPetEspecie.Name = "txtPetEspecie";
            txtPetEspecie.Size = new Size(115, 23);
            txtPetEspecie.TabIndex = 7;
            // 
            // txtPetNome
            // 
            txtPetNome.Location = new Point(6, 31);
            txtPetNome.Name = "txtPetNome";
            txtPetNome.Size = new Size(115, 23);
            txtPetNome.TabIndex = 6;
            // 
            // labelPetObservacoes
            // 
            labelPetObservacoes.AutoSize = true;
            labelPetObservacoes.Location = new Point(383, 13);
            labelPetObservacoes.Name = "labelPetObservacoes";
            labelPetObservacoes.Size = new Size(74, 15);
            labelPetObservacoes.TabIndex = 5;
            labelPetObservacoes.Text = "Observações";
            // 
            // labelPetRaca
            // 
            labelPetRaca.AutoSize = true;
            labelPetRaca.Location = new Point(248, 13);
            labelPetRaca.Name = "labelPetRaca";
            labelPetRaca.Size = new Size(32, 15);
            labelPetRaca.TabIndex = 2;
            labelPetRaca.Text = "Raça";
            // 
            // labelPetNome
            // 
            labelPetNome.AutoSize = true;
            labelPetNome.Location = new Point(6, 13);
            labelPetNome.Name = "labelPetNome";
            labelPetNome.Size = new Size(40, 15);
            labelPetNome.TabIndex = 3;
            labelPetNome.Text = "Nome";
            // 
            // labelPetEspecie
            // 
            labelPetEspecie.AutoSize = true;
            labelPetEspecie.Location = new Point(127, 13);
            labelPetEspecie.Name = "labelPetEspecie";
            labelPetEspecie.Size = new Size(46, 15);
            labelPetEspecie.TabIndex = 4;
            labelPetEspecie.Text = "Espécie";
            // 
            // lblNomeClientePets
            // 
            lblNomeClientePets.AutoSize = true;
            lblNomeClientePets.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            lblNomeClientePets.Location = new Point(26, 25);
            lblNomeClientePets.Name = "lblNomeClientePets";
            lblNomeClientePets.Size = new Size(101, 25);
            lblNomeClientePets.TabIndex = 0;
            lblNomeClientePets.Text = "Pets de: --";
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { cadastrosToolStripMenuItem, agendaToolStripMenuItem, produtosToolStripMenuItem1, financeiroToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(881, 24);
            menuStrip1.TabIndex = 6;
            menuStrip1.Text = "menuStrip1";
            // 
            // cadastrosToolStripMenuItem
            // 
            cadastrosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { serviçosToolStripMenuItem, produtosToolStripMenuItem });
            cadastrosToolStripMenuItem.Name = "cadastrosToolStripMenuItem";
            cadastrosToolStripMenuItem.Size = new Size(71, 20);
            cadastrosToolStripMenuItem.Text = "Cadastros";
            // 
            // serviçosToolStripMenuItem
            // 
            serviçosToolStripMenuItem.Name = "serviçosToolStripMenuItem";
            serviçosToolStripMenuItem.Size = new Size(122, 22);
            serviçosToolStripMenuItem.Text = "Serviços";
            serviçosToolStripMenuItem.Click += serviçosToolStripMenuItem_Click;
            // 
            // produtosToolStripMenuItem
            // 
            produtosToolStripMenuItem.Name = "produtosToolStripMenuItem";
            produtosToolStripMenuItem.Size = new Size(122, 22);
            produtosToolStripMenuItem.Text = "Produtos";
            produtosToolStripMenuItem.Click += produtosToolStripMenuItem_Click;
            // 
            // agendaToolStripMenuItem
            // 
            agendaToolStripMenuItem.Name = "agendaToolStripMenuItem";
            agendaToolStripMenuItem.Size = new Size(60, 20);
            agendaToolStripMenuItem.Text = "Agenda";
            agendaToolStripMenuItem.Click += agendaToolStripMenuItem_Click;
            // 
            // produtosToolStripMenuItem1
            // 
            produtosToolStripMenuItem1.Name = "produtosToolStripMenuItem1";
            produtosToolStripMenuItem1.Size = new Size(62, 20);
            produtosToolStripMenuItem1.Text = "Serviços";
            produtosToolStripMenuItem1.Click += produtosToolStripMenuItem1_Click;
            // 
            // financeiroToolStripMenuItem
            // 
            financeiroToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { controleDeCaixaToolStripMenuItem });
            financeiroToolStripMenuItem.Name = "financeiroToolStripMenuItem";
            financeiroToolStripMenuItem.Size = new Size(74, 20);
            financeiroToolStripMenuItem.Text = "Financeiro";
            // 
            // controleDeCaixaToolStripMenuItem
            // 
            controleDeCaixaToolStripMenuItem.Name = "controleDeCaixaToolStripMenuItem";
            controleDeCaixaToolStripMenuItem.Size = new Size(167, 22);
            controleDeCaixaToolStripMenuItem.Text = "Controle de Caixa";
            controleDeCaixaToolStripMenuItem.Click += controleDeCaixaToolStripMenuItem_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(27, 210);
            label3.Name = "label3";
            label3.Size = new Size(117, 15);
            label3.TabIndex = 2;
            label3.Text = "Pesquisar por Nome:";
            // 
            // txtPesquisaCliente
            // 
            txtPesquisaCliente.Location = new Point(150, 207);
            txtPesquisaCliente.Name = "txtPesquisaCliente";
            txtPesquisaCliente.Size = new Size(100, 23);
            txtPesquisaCliente.TabIndex = 3;
            // 
            // btnPesquisar
            // 
            btnPesquisar.Location = new Point(256, 206);
            btnPesquisar.Name = "btnPesquisar";
            btnPesquisar.Size = new Size(75, 23);
            btnPesquisar.TabIndex = 4;
            btnPesquisar.Text = "Pesquisar";
            btnPesquisar.UseVisualStyleBackColor = true;
            btnPesquisar.Click += btnPesquisar_Click;
            // 
            // frmClientes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(881, 607);
            Controls.Add(tabControl1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "frmClientes";
            Text = "Gestão de Clientes e Pets - Petshop Miau";
            Load += frmClientes_Load;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPets).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtEndereco;
        private System.Windows.Forms.TextBox txtTelefone;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.Label labelEndereco;
        private System.Windows.Forms.Label labelTelefone;
        private System.Windows.Forms.Label labelNome;
        private System.Windows.Forms.Button btnSalvar;
        private System.Windows.Forms.DataGridView dgvClientes;
        private System.Windows.Forms.Button btnExcluir;
        private System.Windows.Forms.Button btnNovo;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Button btnSalvarPet;
        private System.Windows.Forms.Button btnExcluirPet;
        private System.Windows.Forms.Button btnNovoPet;
        private System.Windows.Forms.DataGridView dgvPets;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtPetObservacoes;
        private System.Windows.Forms.TextBox txtPetRaca;
        private System.Windows.Forms.TextBox txtPetEspecie;
        private System.Windows.Forms.TextBox txtPetNome;
        private System.Windows.Forms.Label labelPetObservacoes;
        private System.Windows.Forms.Label labelPetRaca;
        private System.Windows.Forms.Label labelPetNome;
        private System.Windows.Forms.Label labelPetEspecie;
        private System.Windows.Forms.Label lblNomeClientePets;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem cadastrosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem serviçosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem produtosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem agendaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem financeiroToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem controleDeCaixaToolStripMenuItem;
        private ToolStripMenuItem produtosToolStripMenuItem1;
        private Label label1;
        private ComboBox cbmPorte;
        private Label label2;
        private DateTimePicker dtpDataNascimento;
        private Button btnPesquisar;
        private TextBox txtPesquisaCliente;
        private Label label3;
    }
}