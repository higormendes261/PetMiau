namespace PetshopMiau.App
{
    partial class frmAgenda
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
            dtpDataAgenda = new DateTimePicker();
            dgvAgendamentos = new DataGridView();
            groupBox1 = new GroupBox();
            btnSalvarAgendamento = new Button();
            txtObsAgendamento = new TextBox();
            dtpHorario = new DateTimePicker();
            cmbServico = new ComboBox();
            cmbPet = new ComboBox();
            cmbCliente = new ComboBox();
            label6 = new Label();
            lblServico = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            checkBox1 = new CheckBox();
            ((System.ComponentModel.ISupportInitialize)dgvAgendamentos).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(36, 29);
            label1.Name = "label1";
            label1.Size = new Size(96, 15);
            label1.TabIndex = 0;
            label1.Text = "Selecione a Data:";
            // 
            // dtpDataAgenda
            // 
            dtpDataAgenda.Location = new Point(138, 23);
            dtpDataAgenda.Name = "dtpDataAgenda";
            dtpDataAgenda.Size = new Size(200, 23);
            dtpDataAgenda.TabIndex = 1;
            // 
            // dgvAgendamentos
            // 
            dgvAgendamentos.AllowUserToAddRows = false;
            dgvAgendamentos.AllowUserToDeleteRows = false;
            dgvAgendamentos.BackgroundColor = Color.White;
            dgvAgendamentos.BorderStyle = BorderStyle.None;
            dgvAgendamentos.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgvAgendamentos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAgendamentos.Location = new Point(36, 207);
            dgvAgendamentos.MultiSelect = false;
            dgvAgendamentos.Name = "dgvAgendamentos";
            dgvAgendamentos.ReadOnly = true;
            dgvAgendamentos.RowHeadersVisible = false;
            dgvAgendamentos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAgendamentos.Size = new Size(788, 334);
            dgvAgendamentos.TabIndex = 2;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(checkBox1);
            groupBox1.Controls.Add(btnSalvarAgendamento);
            groupBox1.Controls.Add(txtObsAgendamento);
            groupBox1.Controls.Add(dtpHorario);
            groupBox1.Controls.Add(cmbServico);
            groupBox1.Controls.Add(cmbPet);
            groupBox1.Controls.Add(cmbCliente);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(lblServico);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(36, 67);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(788, 120);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Novo Agendamento";
            // 
            // btnSalvarAgendamento
            // 
            btnSalvarAgendamento.Location = new Point(607, 88);
            btnSalvarAgendamento.Name = "btnSalvarAgendamento";
            btnSalvarAgendamento.Size = new Size(175, 29);
            btnSalvarAgendamento.TabIndex = 10;
            btnSalvarAgendamento.Text = "Salvar Agendamento";
            btnSalvarAgendamento.UseVisualStyleBackColor = true;
            btnSalvarAgendamento.Click += btnSalvarAgendamento_Click;
            // 
            // txtObsAgendamento
            // 
            txtObsAgendamento.Location = new Point(251, 82);
            txtObsAgendamento.Multiline = true;
            txtObsAgendamento.Name = "txtObsAgendamento";
            txtObsAgendamento.Size = new Size(332, 23);
            txtObsAgendamento.TabIndex = 9;
            // 
            // dtpHorario
            // 
            dtpHorario.Format = DateTimePickerFormat.Time;
            dtpHorario.Location = new Point(77, 82);
            dtpHorario.Name = "dtpHorario";
            dtpHorario.ShowUpDown = true;
            dtpHorario.Size = new Size(76, 23);
            dtpHorario.TabIndex = 8;
            // 
            // cmbServico
            // 
            cmbServico.FormattingEnabled = true;
            cmbServico.Location = new Point(462, 33);
            cmbServico.Name = "cmbServico";
            cmbServico.Size = new Size(121, 23);
            cmbServico.TabIndex = 7;
            // 
            // cmbPet
            // 
            cmbPet.FormattingEnabled = true;
            cmbPet.Location = new Point(251, 33);
            cmbPet.Name = "cmbPet";
            cmbPet.Size = new Size(121, 23);
            cmbPet.TabIndex = 6;
            // 
            // cmbCliente
            // 
            cmbCliente.FormattingEnabled = true;
            cmbCliente.Location = new Point(71, 33);
            cmbCliente.Name = "cmbCliente";
            cmbCliente.Size = new Size(121, 23);
            cmbCliente.TabIndex = 5;
            cmbCliente.SelectedIndexChanged += cmbCliente_SelectedIndexChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(21, 82);
            label6.Name = "label6";
            label6.Size = new Size(50, 15);
            label6.TabIndex = 4;
            label6.Text = "Hórario:";
            // 
            // lblServico
            // 
            lblServico.AutoSize = true;
            lblServico.Location = new Point(408, 36);
            lblServico.Name = "lblServico";
            lblServico.Size = new Size(48, 15);
            lblServico.TabIndex = 3;
            lblServico.Text = "Serviço:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(171, 88);
            label4.Name = "label4";
            label4.Size = new Size(74, 15);
            label4.TabIndex = 2;
            label4.Text = "Observações";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(218, 36);
            label3.Name = "label3";
            label3.Size = new Size(27, 15);
            label3.TabIndex = 1;
            label3.Text = "Pet:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(21, 36);
            label2.Name = "label2";
            label2.Size = new Size(47, 15);
            label2.TabIndex = 0;
            label2.Text = "Cliente:";
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(623, 37);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(62, 19);
            checkBox1.TabIndex = 11;
            checkBox1.Text = "Pacote";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // frmAgenda
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(868, 598);
            Controls.Add(groupBox1);
            Controls.Add(dgvAgendamentos);
            Controls.Add(dtpDataAgenda);
            Controls.Add(label1);
            Name = "frmAgenda";
            Text = "Agenda de Atendimentos";
            Load += frmAgenda_Load;
            ((System.ComponentModel.ISupportInitialize)dgvAgendamentos).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DateTimePicker dtpDataAgenda;
        private DataGridView dgvAgendamentos;
        private GroupBox groupBox1;
        private Label label6;
        private Label lblServico;
        private Label label4;
        private Label label3;
        private Label label2;
        private ComboBox cmbPet;
        private ComboBox cmbCliente;
        private TextBox txtObsAgendamento;
        private DateTimePicker dtpHorario;
        private ComboBox cmbServico;
        private Button btnSalvarAgendamento;
        private CheckBox checkBox1;
    }
}