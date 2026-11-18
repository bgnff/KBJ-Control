using MySqlConnector;
using System.Data;

public class VisitanteRepository
{
    public DataTable Obter(uint visitanteId)
    {
        using var conexao = ConexaoBD.ObterConexao();
        using var comando = new MySqlCommand("SELECT visitante_id, nome, sobrenome, tipo_documento, codigo_legal, pais_emissor FROM visitantes WHERE visitante_id=@id", conexao);
        comando.Parameters.AddWithValue("@id", visitanteId);
        conexao.Open();
        using var leitor = comando.ExecuteReader();
        var tabela = new DataTable(); tabela.Load(leitor); return tabela;
    }

    public void Atualizar(uint operadorId, uint visitanteId, string nome, string sobrenome, string tipoDocumento, string documento, string pais)
    {
        if (!new UsuarioRepository().EhAdministrador(operadorId)) throw new UnauthorizedAccessException();
        using var conexao = ConexaoBD.ObterConexao();
        conexao.Open();
        using var transacao = conexao.BeginTransaction();
        using var comando = conexao.CreateCommand(); comando.Transaction = transacao;
        comando.CommandText = "SELECT visitante_id FROM visitantes WHERE visitante_id=@id FOR UPDATE";
        comando.Parameters.AddWithValue("@id", visitanteId);
        if (comando.ExecuteScalar() is null) throw new InvalidOperationException("Visitante não encontrado.");
        comando.CommandText = "UPDATE visitantes SET nome=@nome, sobrenome=@sobrenome, tipo_documento=@tipo, codigo_legal=@documento, pais_emissor=@pais WHERE visitante_id=@id";
        comando.Parameters.AddWithValue("@nome", nome); comando.Parameters.AddWithValue("@sobrenome", sobrenome);
        comando.Parameters.AddWithValue("@tipo", tipoDocumento); comando.Parameters.AddWithValue("@documento", documento);
        comando.Parameters.AddWithValue("@pais", pais);
        comando.ExecuteNonQuery();
        comando.CommandText = "INSERT INTO logs_auditoria (usuario_id, acao, recurso) VALUES (@usuario, 'EDITAR_VISITANTE', @recurso)";
        comando.Parameters.AddWithValue("@usuario", operadorId); comando.Parameters.AddWithValue("@recurso", $"visitantes/{visitanteId}");
        comando.ExecuteNonQuery(); transacao.Commit();
    }

    public uint Cadastrar(string nome, string sobrenome, string tipoDocumento, string documento, string pais, uint operadorId = 0)
    {
        const string sql = """
            INSERT INTO visitantes (nome, sobrenome, tipo_documento, codigo_legal, pais_emissor)
            VALUES (@nome, @sobrenome, @tipo, @documento, @pais);
            SELECT LAST_INSERT_ID();
            """;
        using var conexao = ConexaoBD.ObterConexao();
        conexao.Open();
        using var transacao = conexao.BeginTransaction();
        using var comando = new MySqlCommand(sql, conexao);
        comando.Transaction = transacao;
        comando.Parameters.AddWithValue("@nome", nome);
        comando.Parameters.AddWithValue("@sobrenome", sobrenome);
        comando.Parameters.AddWithValue("@tipo", tipoDocumento);
        comando.Parameters.AddWithValue("@documento", documento);
        comando.Parameters.AddWithValue("@pais", pais);
        uint id = Convert.ToUInt32(comando.ExecuteScalar());
        if (operadorId != 0)
        {
            comando.CommandText = "INSERT INTO logs_auditoria (usuario_id, acao, recurso) VALUES (@usuario, 'CADASTRAR_VISITANTE', @recurso)";
            comando.Parameters.AddWithValue("@usuario", operadorId);
            comando.Parameters.AddWithValue("@recurso", $"visitantes/{id}");
            comando.ExecuteNonQuery();
        }
        transacao.Commit();
        return id;
    }

    public DataTable Listar(string pesquisa = "")
    {
        const string sql = """
            SELECT
                v.visitante_id,
                CONCAT_WS(' ', v.nome, v.sobrenome) AS nome_completo,
                v.codigo_legal AS documento,
                (
                    SELECT vi.empresa_origem
                    FROM visitas vi
                    WHERE vi.visitante_id = v.visitante_id
                    ORDER BY vi.data_entrada DESC, vi.visita_id DESC
                    LIMIT 1
                ) AS empresa_origem
            FROM visitantes v
            WHERE @pesquisa = ''
               OR CONCAT_WS(' ', v.nome, v.sobrenome) LIKE @termo
               OR v.codigo_legal LIKE @termo
               OR EXISTS (SELECT 1 FROM visitas vi WHERE vi.visitante_id = v.visitante_id
                          AND (vi.empresa_origem LIKE @termo OR vi.destino LIKE @termo))
            ORDER BY v.nome, v.sobrenome, v.visitante_id;
            """;

        using var conexao = ConexaoBD.ObterConexao();
        using var comando = new MySqlCommand(sql, conexao);

        comando.Parameters.AddWithValue("@pesquisa", pesquisa.Trim());
        comando.Parameters.AddWithValue("@termo", "%" + pesquisa.Trim() + "%");

        conexao.Open();

        using var leitor = comando.ExecuteReader();

        var tabela = new DataTable();
        tabela.Load(leitor);

        return tabela;
    }
    public int ContarCadastrosHoje()
    {
        const string sql = """
        SELECT COUNT(*)
        FROM visitantes
        WHERE DATE(data_registro) = CURDATE()
        """;

        using var conexao = ConexaoBD.ObterConexao();
        using var comando = new MySqlConnector.MySqlCommand(sql, conexao);

        conexao.Open();

        return Convert.ToInt32(comando.ExecuteScalar());
    }
}
