using PetshopMiau.Core;
using PetshopMiau.Data;
using System;
using System.Linq;
using System.Windows.Forms;

namespace PetshopMiau.App
{
    public partial class frmProdutos : Form
    {
        private int _idProdutoSelecionado = 0;

        public frmProdutos()
        {
            InitializeComponent();
        }

        private void frmProdutos_Load(object sender, EventArgs e)
        {
            CarregarProdutos();
        }

        private void CarregarProdutos()
        {
            using (var context = new PetshopContext())
            {
                dgvProdutos.DataSource = context.Produtos.ToList();
            }

            if (dgvProdutos.Columns.Count > 0)
            {
                dgvProdutos.Columns["Id"].Visible = false;

                dgvProdutos.Columns["Nome"].HeaderText = "Nome do Produto";
                dgvProdutos.Columns["Descricao"].HeaderText = "Descrição";
                dgvProdutos.Columns["PrecoVenda"].HeaderText = "Preço (R$)";
                dgvProdutos.Columns["QuantidadeEstoque"].HeaderText = "Qtd. Estoque";
                dgvProdutos.Columns["EstoqueMinimo"].HeaderText = "Estoque Mínimo";

                dgvProdutos.Columns["PrecoVenda"].DefaultCellStyle.Format = "C2"; // Formato de moeda

                dgvProdutos.Columns["Nome"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgvProdutos.Columns["Descricao"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }

        private void dgvProdutos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvProdutos.SelectedRows.Count > 0)
            {
                DataGridViewRow linha = dgvProdutos.SelectedRows[0];
                _idProdutoSelecionado = Convert.ToInt32(linha.Cells["Id"].Value);

                txtNomeProduto.Text = linha.Cells["Nome"].Value.ToString();
                txtDescricao.Text = linha.Cells["Descricao"].Value.ToString();
                numPrecoProduto.Value = Convert.ToDecimal(linha.Cells["PrecoVenda"].Value);
                numQtdEstoque.Value = Convert.ToDecimal(linha.Cells["QuantidadeEstoque"].Value);
                numEstoqueMinimo.Value = Convert.ToDecimal(linha.Cells["EstoqueMinimo"].Value);
            }
        }

        private void btnNovoProduto_Click(object sender, EventArgs e)
        {
            txtNomeProduto.Text = "";
            txtDescricao.Text = "";
            numPrecoProduto.Value = 0;
            numQtdEstoque.Value = 0;
            numEstoqueMinimo.Value = 0;
            _idProdutoSelecionado = 0;
            dgvProdutos.ClearSelection();
            txtNomeProduto.Focus();
        }

        private void btnExcluirProduto_Click(object sender, EventArgs e)
        {
            if (_idProdutoSelecionado > 0)
            {
                DialogResult res = MessageBox.Show("Tem certeza que deseja excluir este produto?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (res == DialogResult.Yes)
                {
                    using (var context = new PetshopContext())
                    {
                        var produtoParaExcluir = context.Produtos.Find(_idProdutoSelecionado);
                        if (produtoParaExcluir != null)
                        {
                            context.Produtos.Remove(produtoParaExcluir);
                            context.SaveChanges();
                        }
                    }
                    MessageBox.Show("Produto excluído com sucesso!");
                    CarregarProdutos();
                    btnNovoProduto_Click(null, null);
                }
            }
            else
            {
                MessageBox.Show("Selecione um produto para excluir.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSalvarProduto_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNomeProduto.Text))
            {
                MessageBox.Show("O nome do produto não pode estar em branco.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_idProdutoSelecionado == 0) // Modo Criação
            {
                using (var context = new PetshopContext())
                {
                    var novoProduto = new Produto
                    {
                        Nome = txtNomeProduto.Text,
                        Descricao = txtDescricao.Text,
                        PrecoVenda = numPrecoProduto.Value,
                        QuantidadeEstoque = (int)numQtdEstoque.Value,
                        EstoqueMinimo = (int)numEstoqueMinimo.Value
                    };
                    context.Produtos.Add(novoProduto);
                    context.SaveChanges();
                }
                MessageBox.Show("Produto salvo com sucesso!");
            }
            else // Modo Edição
            {
                using (var context = new PetshopContext())
                {
                    var produtoExistente = context.Produtos.Find(_idProdutoSelecionado);
                    if (produtoExistente != null)
                    {
                        produtoExistente.Nome = txtNomeProduto.Text;
                        produtoExistente.Descricao = txtDescricao.Text;
                        produtoExistente.PrecoVenda = numPrecoProduto.Value;
                        produtoExistente.QuantidadeEstoque = (int)numQtdEstoque.Value;
                        produtoExistente.EstoqueMinimo = (int)numEstoqueMinimo.Value;
                        context.SaveChanges();
                    }
                }
                MessageBox.Show("Produto atualizado com sucesso!");
            }

            CarregarProdutos();
            btnNovoProduto_Click(null, null);
        }
    }
}