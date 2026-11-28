namespace KBJK_Control.Telas.Historico;
public partial class FrmEditarVisita : Form
{
    private readonly uint _operadorId;
    private readonly uint _visitaId;
    public FrmEditarVisita() { InitializeComponent(); }
    public FrmEditarVisita(uint operadorId, uint visitaId, string empresa, string destino, string observacoes) : this()
    { _operadorId = operadorId; _visitaId = visitaId; txtEmpresa.Text = empresa; txtDestino.Text = destino; txtObservacoes.Text = observacoes; }
    private void btnSalvar_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtDestino.Text)) { MessageBox.Show("Informe a pessoa ou setor visitado."); return; }
        try { new VisitaRepository().AtualizarDetalhes(_operadorId, _visitaId, txtEmpresa.Text.Trim(), txtDestino.Text.Trim(), txtObservacoes.Text.Trim()); DialogResult = DialogResult.OK; Close(); }
        catch (Exception ex) when (ex is UnauthorizedAccessException or InvalidOperationException or MySqlConnector.MySqlException) { MessageBox.Show(ex is InvalidOperationException ? ex.Message : "Não foi possível atualizar a visita.", "Editar visita", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }
}
