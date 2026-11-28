namespace KBJK_Control.Telas.Administracao;
public partial class FrmAuditoria : Form
{
    private readonly uint _operadorId;
    public FrmAuditoria() { InitializeComponent(); }
    public FrmAuditoria(uint operadorId) : this() => _operadorId = operadorId;
    private void FrmAuditoria_Load(object? sender, EventArgs e)
    {
        if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
        try
        {
            if (!new UsuarioRepository().EhAdministrador(_operadorId)) { MessageBox.Show("Somente administradores podem consultar a auditoria."); Close(); return; }
            using var conexao = ConexaoBD.ObterConexao(); using var comando = conexao.CreateCommand();
            comando.CommandText = "SELECT l.data_registro AS Data, u.nome_usuario AS Usuário, l.acao AS Ação, l.recurso AS Recurso FROM logs_auditoria l JOIN usuarios u ON u.usuario_id=l.usuario_id ORDER BY l.data_registro DESC, l.log_id DESC LIMIT 1000";
            conexao.Open(); using var leitor = comando.ExecuteReader(); var tabela = new System.Data.DataTable(); tabela.Load(leitor); dgvAuditoria.DataSource = tabela;
        }
        catch (MySqlConnector.MySqlException) { MessageBox.Show("Não foi possível consultar a auditoria. Verifique a conexão."); }
    }
}
