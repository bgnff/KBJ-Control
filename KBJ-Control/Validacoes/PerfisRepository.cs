using System.Data;
using MySqlConnector;

public class PerfisRepository
{
    public DataTable Listar(uint operadorId)
    {
        if (!new UsuarioRepository().EhAdministrador(operadorId)) throw new UnauthorizedAccessException();
        using var conexao = ConexaoBD.ObterConexao();
        using var comando = conexao.CreateCommand();
        comando.CommandText = """
            SELECT u.usuario_id, u.nome_usuario, u.status_ativo,
              CASE WHEN EXISTS (SELECT 1 FROM usuarios_funcoes uf JOIN funcoes f ON f.funcao_id=uf.funcao_id
                                WHERE uf.usuario_id=u.usuario_id AND f.nome='ADMINISTRADOR')
                   THEN 'ADMINISTRADOR' ELSE 'RECEPCIONISTA' END AS perfil
            FROM usuarios u ORDER BY u.nome_usuario
            """;
        conexao.Open();
        using var leitor = comando.ExecuteReader();
        var dados = new DataTable(); dados.Load(leitor); return dados;
    }

    public void Definir(uint operadorId, uint usuarioId, bool administrador)
    {
        using var conexao = ConexaoBD.ObterConexao();
        conexao.Open();
        using var transacao = conexao.BeginTransaction();
        using var comando = conexao.CreateCommand();
        comando.Transaction = transacao;
        comando.CommandText = "SELECT usuario_id FROM usuarios WHERE usuario_id=@operador AND status_ativo='ATIVA' FOR UPDATE";
        comando.Parameters.AddWithValue("@operador", operadorId);
        if (comando.ExecuteScalar() is null || !new UsuarioRepository().EhAdministrador(operadorId)) throw new UnauthorizedAccessException();
        if (operadorId == usuarioId && !administrador) throw new InvalidOperationException("Você não pode remover o próprio acesso de administrador.");
        comando.Parameters.AddWithValue("@usuario", usuarioId);
        comando.CommandText = "SELECT usuario_id FROM usuarios WHERE usuario_id=@usuario FOR UPDATE";
        if (comando.ExecuteScalar() is null) throw new InvalidOperationException("Usuário não encontrado.");
        comando.CommandText = "SELECT MIN(funcao_id) FROM funcoes WHERE nome='ADMINISTRADOR'";
        object? perfil = comando.ExecuteScalar();
        if (perfil is null || perfil == DBNull.Value) throw new InvalidOperationException("Os perfis iniciais ainda não foram configurados no banco.");
        comando.Parameters.AddWithValue("@perfil", perfil);
        comando.CommandText = administrador
            ? "INSERT IGNORE INTO usuarios_funcoes (usuario_id,funcao_id) VALUES (@usuario,@perfil)"
            : "DELETE uf FROM usuarios_funcoes uf JOIN funcoes f ON f.funcao_id=uf.funcao_id WHERE uf.usuario_id=@usuario AND f.nome='ADMINISTRADOR'";
        comando.ExecuteNonQuery();
        comando.CommandText = "INSERT INTO logs_auditoria (usuario_id,acao,recurso) VALUES (@operador,@acao,@recurso)";
        comando.Parameters.AddWithValue("@acao", administrador ? "PERFIL_ADMIN_CONCEDIDO" : "PERFIL_ADMIN_REMOVIDO");
        comando.Parameters.AddWithValue("@recurso", $"usuarios/{usuarioId}");
        comando.ExecuteNonQuery();
        transacao.Commit();
    }
}
