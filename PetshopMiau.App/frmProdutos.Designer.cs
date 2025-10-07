namespace PetshopMiau.App
{
    partial class frmProdutos
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            numEstoqueMinimo = new NumericUpDown();
            numQtdEstoque = new NumericUpDown();
            numPrecoProduto = new NumericUpDown();
            txtDescricao = new TextBox();
            txtNomeProduto = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label = new Label();
            label2 = new Label();
            label1 = new Label();
            dgvProdutos = new DataGridView();
            btnNovoProduto = new Button();
            btnExcluirProduto = new Button();
            btnSalvarProduto = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numEstoqueMinimo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numQtdEstoque).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPrecoProduto).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvProdutos).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(numEstoqueMinimo);
            groupBox1.Controls.Add(numQtdEstoque);
            groupBox1.Controls.Add(numPrecoProduto);
            groupBox1.Controls.Add(txtDescricao);
            groupBox1.Controls.Add(txtNomeProduto);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(22, 50);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(855, 185);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Dados do Produto";
            // 
            // numEstoqueMinimo
            // 
            numEstoqueMinimo.Location = new Point(364, 97);
            numEstoqueMinimo.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numEstoqueMinimo.Name = "numEstoqueMinimo";
            numEstoqueMinimo.Size = new Size(115, 23);
            numEstoqueMinimo.TabIndex = 1;
            // 
            // numQtdEstoque
            // 
            numQtdEstoque.Location = new Point(124, 91);
            numQtdEstoque.Name = "numQtdEstoque";
            numQtdEstoque.Size = new Size(108, 23);
            numQtdEstoque.TabIndex = 1;
            // 
            // numPrecoProduto
            // 
            numPrecoProduto.DecimalPlaces = 2;
            numPrecoProduto.Location = new Point(720, 33);
            numPrecoProduto.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numPrecoProduto.Name = "numPrecoProduto";
            numPrecoProduto.Size = new Size(86, 23);
            numPrecoProduto.TabIndex = 8;
            // 
            // txtDescricao
            // 
            txtDescricao.Location = new Point(328, 38);
            txtDescricao.Name = "txtDescricao";
            txtDescricao.Size = new Size(296, 23);
            txtDescricao.TabIndex = 7;
            // 
            // txtNomeProduto
            // 
            txtNomeProduto.Location = new Point(132, 38);
            txtNomeProduto.Name = "txtNomeProduto";
            txtNomeProduto.Size = new Size(100, 23);
            txtNomeProduto.TabIndex = 6;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(264, 99);
            label5.Name = "label5";
            label5.Size = new Size(94, 15);
            label5.TabIndex = 5;
            label5.Text = "Estoque Mínimo";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(23, 91);
            label4.Name = "label4";
            label4.Size = new Size(95, 15);
            label4.TabIndex = 4;
            label4.Text = "Qtd. em Estoque";
            // 
            // label
            // 
            label.AutoSize = true;
            label.Location = new Point(653, 36);
            label.Name = "label";
            label.Size = new Size(61, 15);
            label.TabIndex = 3;
            label.Text = "Preço (R$)";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(264, 41);
            label2.Name = "label2";
            label2.Size = new Size(58, 15);
            label2.TabIndex = 2;
            label2.Text = "Descrição";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(23, 41);
            label1.Name = "label1";
            label1.Size = new Size(103, 15);
            label1.TabIndex = 1;
            label1.Text = "Nome do Produto";
            // 
            // dgvProdutos
            // 
            dgvProdutos.AllowUserToAddRows = false;
            dgvProdutos.AllowUserToDeleteRows = false;
            dgvProdutos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvProdutos.BackgroundColor = Color.White;
            dgvProdutos.BorderStyle = BorderStyle.None;
            dgvProdutos.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgvProdutos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProdutos.Location = new Point(22, 256);
            dgvProdutos.MultiSelect = false;
            dgvProdutos.Name = "dgvProdutos";
            dgvProdutos.ReadOnly = true;
            dgvProdutos.RowHeadersVisible = false;
            dgvProdutos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProdutos.Size = new Size(855, 304);
            dgvProdutos.TabIndex = 3;
            dgvProdutos.SelectionChanged += dgvProdutos_SelectionChanged;
            // 
            // btnNovoProduto
            // 
            btnNovoProduto.Location = new Point(640, 592);
            btnNovoProduto.Name = "btnNovoProduto";
            btnNovoProduto.Size = new Size(75, 23);
            btnNovoProduto.TabIndex = 4;
            btnNovoProduto.Text = "Novo";
            btnNovoProduto.UseVisualStyleBackColor = true;
            btnNovoProduto.Click += btnNovoProduto_Click;
            // 
            // btnExcluirProduto
            // 
            btnExcluirProduto.Location = new Point(721, 592);
            btnExcluirProduto.Name = "btnExcluirProduto";
            btnExcluirProduto.Size = new Size(75, 23);
            btnExcluirProduto.TabIndex = 5;
            btnExcluirProduto.Text = "Excluir";
            btnExcluirProduto.UseVisualStyleBackColor = true;
            btnExcluirProduto.Click += btnExcluirProduto_Click;
            // 
            // btnSalvarProduto
            // 
            btnSalvarProduto.Location = new Point(802, 592);
            btnSalvarProduto.Name = "btnSalvarProduto";
            btnSalvarProduto.Size = new Size(75, 23);
            btnSalvarProduto.TabIndex = 6;
            btnSalvarProduto.Text = "Salvar";
            btnSalvarProduto.UseVisualStyleBackColor = true;
            btnSalvarProduto.Click += btnSalvarProduto_Click;
            // 
            // frmProdutos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(911, 641);
            Controls.Add(btnSalvarProduto);
            Controls.Add(btnExcluirProduto);
            Controls.Add(btnNovoProduto);
            Controls.Add(dgvProdutos);
            Controls.Add(groupBox1);
            Name = "frmProdutos";
            Text = "Cadastro de Produtos";
            Load += frmProdutos_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numEstoqueMinimo).EndInit();
            ((System.ComponentModel.ISupportInitialize)numQtdEstoque).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPrecoProduto).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvProdutos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox txtDescricao;
        private TextBox txtNomeProduto;
        private Label label5;
        private Label label4;
        private Label label;
        private Label label2;
        private Label label1;
        private NumericUpDown numEstoqueMinimo;
        private NumericUpDown numQtdEstoque;
        private NumericUpDown numPrecoProduto;
        private DataGridView dgvProdutos;
        private Button btnNovoProduto;
        private Button btnExcluirProduto;
        private Button btnSalvarProduto;
    }
}