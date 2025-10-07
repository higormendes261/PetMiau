using PetshopMiau.Core;
using PetshopMiau.Data;
using System;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

namespace PetshopMiau.App
{
    public partial class frmCaixa : Form
    {
        private int _idAgendamentoSelecionado = 0;

        public frmCaixa()
        {
            InitializeComponent();
        }

        private void frmCaixa_Load(object sender, EventArgs e)
        {
            CarregarDadosDoDia();
        }

        private void dtpDataCaixa_ValueChanged(object sender, EventArgs e)
        {
            CarregarDadosDoDia();
        }

        private void CarregarDadosDoDia()
        {
            DateTime dataSelecionada = dtpDataCaixa.Value.Date;

            using (var context = new PetshopContext())
            {
                // Carrega a lista de pagamentos pendentes
                // ATENÇÃO: Para testar, você precisa ter agendamentos com Status = Concluido
                var pagamentosPendentes = context.Agendamentos
                    .Include(a => a.Pet.Cliente)
                    .Include(a => a.Servico)
                    .Where(a => a.DataHora.Date == dataSelecionada &&
                                a.Status == StatusAgendamento.Concluido &&
                                a.Pagamento == StatusPagamento.Pendente)
                    .Select(a => new
                    {
                        Id = a.Id,
                        Cliente = a.Pet.Cliente.Nome,
                        Pet = a.Pet.Nome,
                        Servico = a.Servico.Nome,
                        Valor = a.ValorCobrado
                    })
                    .ToList();

                dgvPagamentosPendentes.DataSource = pagamentosPendentes;

                // Calcula e exibe o total recebido no dia
                decimal totalDoDia = context.Agendamentos
                    .Where(a => a.DataPagamento.HasValue && a.DataPagamento.Value.Date == dataSelecionada)
                    .Sum(a => (decimal?)a.ValorCobrado) ?? 0; // Soma os valores ou retorna 0 se for nulo

                lblTotalDoDia.Text = totalDoDia.ToString("C2"); // Formato de moeda
            }

            ConfigurarGrade();
            dgvPagamentosPendentes.ClearSelection();
            _idAgendamentoSelecionado = 0;
        }

        private void ConfigurarGrade()
        {
            if (dgvPagamentosPendentes.Columns.Count > 0)
            {
                dgvPagamentosPendentes.Columns["Id"].Visible = false;
                dgvPagamentosPendentes.Columns["Cliente"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgvPagamentosPendentes.Columns["Servico"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgvPagamentosPendentes.Columns["Valor"].DefaultCellStyle.Format = "C2";
            }
        }

        private void dgvPagamentosPendentes_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvPagamentosPendentes.SelectedRows.Count > 0)
            {
                _idAgendamentoSelecionado = Convert.ToInt32(dgvPagamentosPendentes.SelectedRows[0].Cells["Id"].Value);
            }
            else
            {
                _idAgendamentoSelecionado = 0;
            }
        }

        private void btnConfirmarPagamento_Click(object sender, EventArgs e)
        {
            if (_idAgendamentoSelecionado == 0)
            {
                MessageBox.Show("Por favor, selecione um serviço na lista para confirmar o pagamento.", "Nenhum item selecionado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var context = new PetshopContext())
            {
                var agendamentoParaPagar = context.Agendamentos.Find(_idAgendamentoSelecionado);
                if (agendamentoParaPagar != null)
                {
                    agendamentoParaPagar.Pagamento = StatusPagamento.Pago;
                    agendamentoParaPagar.DataPagamento = DateTime.Now; // Registra a data e hora do pagamento
                    context.SaveChanges();
                }
            }

            // Recarrega os dados da tela para atualizar a lista e o total
            CarregarDadosDoDia();
        }
    }
}