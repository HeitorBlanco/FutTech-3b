using FutTech.Configs;
using FutTech.Models;
using MySql.Data.MySqlClient;

namespace FutTech.DAO;

public class ComunicadosDAO
{
    private readonly Conexao _conexao;

    public ComunicadosDAO(Conexao conexao)
    {
        _conexao = conexao;
    }

    public List<Comunicado> Listar()
    {
        var lista = new List<Comunicado>();

        using var comando = _conexao.CreateCommand(
            "SELECT * FROM Comunicado;"
        );

        using var leitor = (MySqlDataReader)comando.ExecuteReader();

        while (leitor.Read())
        {
            lista.Add(MapearComunicado(leitor));
        }

        return lista;
    }

    public Comunicado? BuscarPorId(int id)
    {
        using var comando = _conexao.CreateCommand(
            "SELECT * FROM Comunicado WHERE id_com = @id;"
        );

        comando.Parameters.AddWithValue("@id", id);

        using var leitor = (MySqlDataReader)comando.ExecuteReader();

        if (leitor.Read())
        {
            return MapearComunicado(leitor);
        }

        return null;
    }

    private static Comunicado MapearComunicado(MySqlDataReader leitor)
    {
        return new Comunicado
        {
            Id = leitor.GetInt32("id_com"),

            Titulo = leitor.GetString("titulo_com"),

            Conteudo = leitor.GetString("conteudo_com"),

            PublicadoEm = DateOnly.FromDateTime(
                leitor.GetDateTime("publicado_em_com")
            ),

            PublicadoAs = TimeOnly.FromTimeSpan(
                leitor.GetTimeSpan("publicado_as_com")
            ),

            Autor = leitor.GetString("autor_com"),

            Categoria = leitor.GetString("categoria_com"),

            Destacado = leitor.GetBoolean("destacado_com"),

            Ativo = leitor.GetBoolean("ativo_com")
        };
    }

    // CREATE — cadastra um novo comunicado
    public void Inserir(Comunicado comunicado)
    {
        using var con = _conexao.GetConnection();

        string sql = @"
            INSERT INTO Comunicado
            (
                titulo_com,
                conteudo_com,
                publicado_em_com,
                publicado_as_com,
                autor_com,
                categoria_com,
                destacado_com,
                ativo_com
            )
            VALUES
            (
                @titulo,
                @conteudo,
                @data,
                @hora,
                @autor,
                @categoria,
                @destacado,
                @ativo
            )";

        using var comando = con.CreateCommand();

        comando.CommandText = sql;

        comando.Parameters.AddWithValue("@titulo", comunicado.Titulo);
        comando.Parameters.AddWithValue("@conteudo", comunicado.Conteudo);
        comando.Parameters.AddWithValue("@data", comunicado.PublicadoEm);
        comando.Parameters.AddWithValue("@hora", comunicado.PublicadoAs);
        comando.Parameters.AddWithValue("@autor", comunicado.Autor);
        comando.Parameters.AddWithValue("@categoria", comunicado.Categoria);
        comando.Parameters.AddWithValue("@destacado", comunicado.Destacado);
        comando.Parameters.AddWithValue("@ativo", comunicado.Ativo);

        comando.ExecuteNonQuery();
    }

    // UPDATE — atualiza um comunicado existente
    public void Atualizar(Comunicado comunicado)
    {
        using var con = _conexao.GetConnection();

        string sql = @"
            UPDATE Comunicado
            SET
                titulo_com = @titulo,
                conteudo_com = @conteudo,
                publicado_em_com = @data,
                publicado_as_com = @hora,
                autor_com = @autor,
                categoria_com = @categoria,
                destacado_com = @destacado,
                ativo_com = @ativo
            WHERE id_com = @id;";

        using var comando = con.CreateCommand();

        comando.CommandText = sql;

        comando.Parameters.AddWithValue("@titulo", comunicado.Titulo);
        comando.Parameters.AddWithValue("@conteudo", comunicado.Conteudo);
        comando.Parameters.AddWithValue("@data", comunicado.PublicadoEm);
        comando.Parameters.AddWithValue("@hora", comunicado.PublicadoAs);
        comando.Parameters.AddWithValue("@autor", comunicado.Autor);
        comando.Parameters.AddWithValue("@categoria", comunicado.Categoria);
        comando.Parameters.AddWithValue("@destacado", comunicado.Destacado);
        comando.Parameters.AddWithValue("@ativo", comunicado.Ativo);
        comando.Parameters.AddWithValue("@id", comunicado.Id);

        comando.ExecuteNonQuery();
    }

    // DELETE — exclui um comunicado
    public void Excluir(int id)
    {
        using var con = _conexao.GetConnection();

        string sql = @"
            DELETE FROM Comunicado
            WHERE id_com = @id;";

        using var comando = con.CreateCommand();

        comando.CommandText = sql;

        comando.Parameters.AddWithValue("@id", id);

        comando.ExecuteNonQuery();
    }
}