namespace PetshopMiau.App
{
    partial class frmCaixa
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
            label1 = new Label();
            dtpDataCaixa = new DateTimePicker();
            groupBox1 = new GroupBox();
            btnConfirmarPagamento = new Button();
            dgvPagamentosPendentes = new DataGridView();
            panel1 = new Panel();
            label2 = new Label();
            lblTotalDoDia = new Label();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPagamentosPendentes).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(34, 38);
            label1.Name = "label1";
            label1.Size = new Size(90, 15);
            label1.TabIndex = 0;
            label1.Text = "Selecione o Dia:";
            // 
            // dtpDataCaixa
            // 
            dtpDataCaixa.Location = new Point(130, 32);
            dtpDataCaixa.Name = "dtpDataCaixa";
            dtpDataCaixa.Size = new Size(200, 23);
            dtpDataCaixa.TabIndex = 1;
            dtpDataCaixa.ValueChanged += dtpDataCaixa_ValueChanged;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnConfirmarPagamento);
            groupBox1.Controls.Add(dgvPagamentosPendentes);
            groupBox1.Location = new Point(34, 155);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(823, 383);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Pagamentos Pendentes do Dia";
            // 
            // btnConfirmarPagamento
            // 
            btnConfirmarPagamento.Location = new Point(616, 345);
            btnConfirmarPagamento.Name = "btnConfirmarPagamento";
            btnConfirmarPagamento.Size = new Size(161, 23);
            btnConfirmarPagamento.TabIndex = 4;
            btnConfirmarPagamento.Text = "Confirmar Pagamento";
            btnConfirmarPagamento.UseVisualStyleBackColor = true;
            btnConfirmarPagamento.Click += btnConfirmarPagamento_Click;
            // 
            // dgvPagamentosPendentes
            // 
            dgvPagamentosPendentes.AllowUserToAddRows = false;
            dgvPagamentosPendentes.AllowUserToDeleteRows = false;
            dgvPagamentosPendentes.BackgroundColor = Color.White;
            dgvPagamentosPendentes.BorderStyle = BorderStyle.None;
            dgvPagamentosPendentes.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgvPagamentosPendentes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPagamentosPendentes.Location = new Point(6, 30);
            dgvPagamentosPendentes.MultiSelect = false;
            dgvPagamentosPendentes.Name = "dgvPagamentosPendentes";
            dgvPagamentosPendentes.ReadOnly = true;
            dgvPagamentosPendentes.RowHeadersVisible = false;
            dgvPagamentosPendentes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPagamentosPendentes.Size = new Size(771, 274);
            dgvPagamentosPendentes.TabIndex = 3;
            dgvPagamentosPendentes.SelectionChanged += dgvPagamentosPendentes_SelectionChanged;
            // 
            // panel1
            // 
            panel1.Controls.Add(label2);
            panel1.Controls.Add(lblTotalDoDia);
            panel1.Location = new Point(365, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(492, 117);
            panel1.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(42, 30);
            label2.Name = "label2";
            label2.Size = new Size(125, 15);
            label2.TabIndex = 4;
            label2.Text = "Total Recebido no Dia:";
            // 
            // lblTotalDoDia
            // 
            lblTotalDoDia.AutoSize = true;
            lblTotalDoDia.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalDoDia.Location = new Point(173, 20);
            lblTotalDoDia.Name = "lblTotalDoDia";
            lblTotalDoDia.Size = new Size(92, 32);
            lblTotalDoDia.TabIndex = 5;
            lblTotalDoDia.Text = "R$ 0,00";
            // 
            // frmCaixa
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(899, 563);
            Controls.Add(panel1);
            Controls.Add(groupBox1);
            Controls.Add(dtpDataCaixa);
            Controls.Add(label1);
            Name = "frmCaixa";
            Text = "Controle de Caixa";
            Load += frmCaixa_Load;
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPagamentosPendentes).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DateTimePicker dtpDataCaixa;
        private GroupBox groupBox1;
        private Button btnConfirmarPagamento;
        private DataGridView dgvPagamentosPendentes;
        private Panel panel1;
        private Label label2;
        private Label lblTotalDoDia;
    }
}