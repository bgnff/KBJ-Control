using System.Data;

namespace KBJK_Control.Telas.Administracao;
public partial class FrmPerfis : Form
{
    private readonly uint _operadorId;
    public FrmPerfis() { InitializeComponent(); }
    public FrmPerfis(uint operadorId) : this() { _operadorId = operadorId; }
    private void FrmPerfis_Load(object? sender, EventArgs e) => Carregar();
    private void Carregar()
    {
        if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
        try { dgvUsuarios.DataSource = new PerfisRepository().Listar(_operadorId); dgvUsuarios.Columns["usuario_id"].Visible = false; }
        catch (UnauthorizedAccessException) { MessageBox.Show("Somente administradores podem acessar esta tela."); Close(); }
        catch (MySqlConnector.MySqlException) { MessageBox.Show("Não foi possível consultar os perfis. Verifique o banco de dados."); }
    }
    private void btnAplicar_Click(object? sender, EventArgs e)
    {
        if (dgvUsuarios.CurrentRow?.DataBoundItem is not DataRowView linha || cmbPerfil.SelectedIndex < 0) { MessageBox.Show("Selecione um usuário e um perfil."); return; }
        string nome = Convert.ToString(linha["nome_usuario"]) ?? "";
        if (MessageBox.Show($"Alterar o perfil de {nome} para {cmbPerfil.Text}?", "Confirmar perfil", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try { new PerfisRepository().Definir(_operadorId, Convert.ToUInt32(linha["usuario_id"]), cmbPerfil.SelectedIndex == 1); Carregar(); }
        catch (Exception ex) when (ex is UnauthorizedAccessException or InvalidOperationException or MySqlConnector.MySqlException) { MessageBox.Show(ex is InvalidOperationException ? ex.Message : "Não foi possível alterar o perfil.", "Perfis", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }
    private void btnAuditoria_Click(object? sender, EventArgs e)
    {
        using var tela = new FrmAuditoria(_operadorId);
        tela.ShowDialog(this);
    }
}
