using System;
using System.Windows.Forms;
using System.Drawing.Drawing2D;
using KBJK_Control.Controles;

namespace KBJK_Control.Telas.Visitantes
{
    public partial class ucVisitantes : UserControl
    {
        private readonly VisitanteRepository _repository = new();
        private readonly uint _usuarioId;

        public ucVisitantes()
        {
            InitializeComponent();
            KBJK_Control.Controles.AnimacaoUI.AplicarHoverBotoes(this);
            EstiloTabela.Aplicar(dgvVisitantes);
            EstiloTabela.AplicarCampo(txtPesquisaVisitantes);
            EstiloTabela.AplicarBotao(btnPesquisarVisitantes);
            EstiloTabela.AplicarBotao(btnCadastrarVisitante);

            ConfigurarTabela();

            Load += ucVisitantes_Load;
            btnPesquisarVisitantes.Click += btnPesquisarVisitantes_Click;
            txtPesquisaVisitantes.KeyDown += txtPesquisaVisitantes_KeyDown;
            btnCadastrarVisitante.Click += btnCadastrarVisitante_Click;
            btnEditarVisitante.Click += EditarVisitante;
            dgvVisitantes.CellContentClick += SelecionarParaEntrada;
            Resize += (_, _) => AplicarBordasArredondadas();
            HandleCreated += (_, _) => AplicarBordasArredondadas();
        }

        public ucVisitantes(uint usuarioId) : this() => _usuarioId = usuarioId;

        private void EditarVisitante(object? sender, EventArgs e)
        {
            if (dgvVisitantes.CurrentRow?.DataBoundItem is not System.Data.DataRowView linha) { MessageBox.Show("Selecione um visitante."); return; }
            using var tela = new KBJK_Control.Telas.Dashboard.FrmCadastrarVisitante(_usuarioId, Convert.ToUInt32(linha["visitante_id"]));
            if (tela.ShowDialog(FindForm()) == DialogResult.OK) CarregarVisitantes();
        }

        private void SelecionarParaEntrada(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colSelecionarEntrada.Index ||
                dgvVisitantes.Rows[e.RowIndex].DataBoundItem is not System.Data.DataRowView visitante) return;
            if (_usuarioId == 0)
            {
                MessageBox.Show("Entre no sistema para registrar uma entrada.", "Registrar entrada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using var tela = new KBJK_Control.Telas.Tela_RegistrarEntrada.frmRegistrarEntrada(_usuarioId, Convert.ToUInt32(visitante["visitante_id"]));
            if (tela.ShowDialog(FindForm()) == DialogResult.OK) CarregarVisitantes();
        }

        private void btnCadastrarVisitante_Click(object? sender, EventArgs e)
        {
            using var tela = new KBJK_Control.Telas.Dashboard.FrmCadastrarVisitante(_usuarioId);
            if (tela.ShowDialog(FindForm()) == DialogResult.OK)
                CarregarVisitantes();
        }

        private void AplicarBordasArredondadas()
        {
        }

        private static Region CriarRegiaoArredondada(Rectangle area, int raio)
        {
            using GraphicsPath caminho = new GraphicsPath();
            int diametro = raio * 2;
            caminho.AddArc(area.Left, area.Top, diametro, diametro, 180, 90);
            caminho.AddArc(area.Right - diametro, area.Top, diametro, diametro, 270, 90);
            caminho.AddArc(area.Right - diametro, area.Bottom - diametro, diametro, diametro, 0, 90);
            caminho.AddArc(area.Left, area.Bottom - diametro, diametro, diametro, 90, 90);
            caminho.CloseFigure();
            return new Region(caminho);
        }

        private void ConfigurarTabela()
        {
            // Usa somente as colunas que você criou no Designer.
            dgvVisitantes.AutoGenerateColumns = false;

            dgvVisitantes.Columns["colNome"].DataPropertyName =
                "nome_completo";

            dgvVisitantes.Columns["colDocumento"].DataPropertyName =
                "documento";

            dgvVisitantes.Columns["colEmpresa"].DataPropertyName =
                "empresa_origem";

            dgvVisitantes.Columns["colEmpresa"].HeaderText =
                "Empresa da última visita";

            dgvVisitantes.Columns["colEmpresa"]
                .DefaultCellStyle.NullValue = "—";
        }

        private void ucVisitantes_Load(object? sender, EventArgs e)
        {
            try { btnEditarVisitante.Visible = _usuarioId != 0 && new UsuarioRepository().EhAdministrador(_usuarioId); }
            catch (MySqlConnector.MySqlException) { btnEditarVisitante.Visible = false; }
            CarregarVisitantes();
        }

        private void CarregarVisitantes()
        {
            try
            {
                var tabela = _repository.Listar(
                    txtPesquisaVisitantes.Text);

                dgvVisitantes.DataSource = tabela;

                lblTotalVisitantes.Text =
                    $"Visitantes encontrados: {tabela.Rows.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Não foi possível carregar os visitantes.\n\n"
                    + ex.Message,
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnPesquisarVisitantes_Click(
            object? sender, EventArgs e)
        {
            CarregarVisitantes();
        }

        private void txtPesquisaVisitantes_KeyDown(
            object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                CarregarVisitantes();
            }
        }

        private void btnCadastrarVisitante_Click_1(object sender, EventArgs e)
        {

        }
    }
}
