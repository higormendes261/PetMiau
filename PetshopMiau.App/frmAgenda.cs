using PetshopMiau.Core;
using PetshopMiau.Data;
using System;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

namespace PetshopMiau.App
{
    public partial class frmAgenda : Form
    {
        public frmAgenda()
        {
            InitializeComponent();
        }

        private void frmAgenda_Load(object sender, EventArgs e)
        {
            CarregarComboBoxes();
            CarregarAgendamentosDoDia();
        }

        private void CarregarComboBoxes()
        {
            using (var context = new PetshopContext())
            {
                var listaClientes = context.Clientes
                    .OrderBy(c => c.Nome)
                    .Select(c => new { c.Id, c.Nome })
                    .ToList();

                if (listaClientes.Any())
                {
                    cmbCliente.DataSource = listaClientes;
                    cmbCliente.DisplayMember = "Nome";
                    cmbCliente.ValueMember = "Id";
                }
                else
                {
                    cmbCliente.DataSource = null;
                }

                var listaServicos = context.Servicos.OrderBy(s => s.Nome).ToList();
                if (listaServicos.Any())
                {
                    cmbServico.DataSource = listaServicos;
                    cmbServico.DisplayMember = "Nome";
                    cmbServico.ValueMember = "Id";
                }
                else
                {
                    cmbServico.DataSource = null;
                }
            }

            cmbCliente.SelectedIndex = -1;
            cmbServico.SelectedIndex = -1;
            cmbPet.DataSource = null;
        }

        private void cmbCliente_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Verifica se o SelectedValue é válido e do tipo int
            if (cmbCliente.SelectedValue == null || !(cmbCliente.SelectedValue is int idClienteSelecionado))
            {
                cmbPet.DataSource = null;
                return;
            }

            using (var context = new PetshopContext())
            {
                var listaPets = context.Pets
                    .Where(p => p.ClienteId == idClienteSelecionado)
                    .OrderBy(p => p.Nome)
                    .ToList();

                if (listaPets.Any())
                {
                    cmbPet.DataSource = listaPets;
                    cmbPet.DisplayMember = "Nome";
                    cmbPet.ValueMember = "Id";
                }
                else
                {
                    cmbPet.DataSource = null;
                }
            }
        }

        private void dtpDataAgenda_ValueChanged(object sender, EventArgs e)
        {
            CarregarAgendamentosDoDia();
        }

        private void CarregarAgendamentosDoDia()
        {
            DateTime dataSelecionada = dtpDataAgenda.Value.Date;
            using (var context = new PetshopContext())
            {
                var agendamentosDoDia = context.Agendamentos
                    .Include(a => a.Pet.Cliente)
                    .Include(a => a.Servico)
                    .Where(a => a.DataHora.Date == dataSelecionada)
                    .OrderBy(a => a.DataHora)
                    .Select(a => new
                    {
                        Id = a.Id,
                        Horario = a.DataHora.ToString("HH:mm"),
                        Cliente = a.Pet.Cliente.Nome,
                        Pet = a.Pet.Nome,
                        Servico = a.Servico.Nome,
                        Status = a.Status.ToString()
                    })
                    .ToList();
                dgvAgendamentos.DataSource = agendamentosDoDia;
            }

            if (dgvAgendamentos.Columns.Count > 0)
            {
                dgvAgendamentos.Columns["Id"].Visible = false;
                dgvAgendamentos.Columns["Horario"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                dgvAgendamentos.Columns["Cliente"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgvAgendamentos.Columns["Pet"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgvAgendamentos.Columns["Servico"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgvAgendamentos.Columns["Status"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            }
        }

        private void btnSalvarAgendamento_Click(object sender, EventArgs e)
        {
            if (cmbCliente.SelectedValue == null || cmbPet.SelectedValue == null || cmbServico.SelectedValue == null)
            {
                MessageBox.Show("Por favor, selecione o cliente, o pet e o serviço.", "Dados incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime dataDoAgendamento = dtpDataAgenda.Value.Date;
            DateTime horaDoAgendamento = dtpHorario.Value;
            DateTime dataHoraCompleta = dataDoAgendamento.AddHours(horaDoAgendamento.Hour).AddMinutes(horaDoAgendamento.Minute);

            using (var context = new PetshopContext())
            {
                var servicoSelecionado = (Servico)cmbServico.SelectedItem;
                var novoAgendamento = new Agendamento
                {
                    DataHora = dataHoraCompleta,
                    PetId = (int)cmbPet.SelectedValue,
                    ServicoId = (int)cmbServico.SelectedValue,
                    ValorCobrado = servicoSelecionado.Preco,
                    Observacoes = txtObsAgendamento.Text,
                    Status = StatusAgendamento.Agendado,
                    Pagamento = StatusPagamento.Pendente
                };
                context.Agendamentos.Add(novoAgendamento);
                context.SaveChanges();
            }

            MessageBox.Show("Agendamento salvo com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            CarregarAgendamentosDoDia();
            LimparCamposNovoAgendamento();
        }

        private void LimparCamposNovoAgendamento()
        {
            cmbCliente.SelectedIndex = -1;
            cmbPet.DataSource = null;
            cmbServico.SelectedIndex = -1;
            txtObsAgendamento.Text = "";
        }
    }
}