
using FutTech.Configs;
using FutTech.Models;
using MySql.Data.MySqlClient;

namespace FutTech.DAO;

public class EscolinhasDAO
{
    private readonly Conexao _conexao;

    public EscolinhasDAO(Conexao conexao)
    {
        _conexao = conexao;
    }

    public List<Escolinha> Listar()
    {
        var lista = new List<Escolinha>();

        using var comando = _conexao.CreateCommand(
            "SELECT * FROM Escolinha;"
        );

        using var leitor = (MySqlDataReader)comando.ExecuteReader();

        while (leitor.Read())
        {
            lista.Add(MapearEscolinha(leitor));
        }

        return lista;
    }

    public Escolinha? ObterPorId(int id)
    {
        using var comando = _conexao.CreateCommand(
            "SELECT * FROM Escolinha WHERE id_esc = @id;"
        );

        comando.Parameters.AddWithValue("@id", id);

        using var leitor = (MySqlDataReader)comando.ExecuteReader();

        if (leitor.Read())
        {
            return MapearEscolinha(leitor);
        }

        return null;
    }

    public void Inserir(Escolinha escolinha)
    {
        using var comando = _conexao.CreateCommand(
            "INSERT INTO Escolinha (nome_esc, cnpj_esc, ativo_esc) VALUES (@nome, @cnpj, @ativo);"
        );

        comando.Parameters.AddWithValue("@nome", escolinha.Nome);
        comando.Parameters.AddWithValue("@cnpj", escolinha.Cnpj);
        comando.Parameters.AddWithValue("@ativo", escolinha.Ativo);

        comando.ExecuteNonQuery();
    }

    public void Atualizar(Escolinha escolinha)
    {
        using var comando = _conexao.CreateCommand(
            "UPDATE Escolinha SET nome_esc = @nome, cnpj_esc = @cnpj, ativo_esc = @ativo WHERE id_esc = @id;"
        );

        comando.Parameters.AddWithValue("@nome", escolinha.Nome);
        comando.Parameters.AddWithValue("@cnpj", escolinha.Cnpj);
        comando.Parameters.AddWithValue("@ativo", escolinha.Ativo);
        comando.Parameters.AddWithValue("@id", escolinha.Id);

        comando.ExecuteNonQuery();
    }

    public void Excluir(int id)
    {
        using var comando = _conexao.CreateCommand(
            "DELETE FROM Escolinha WHERE id_esc = @id;"
        );

        comando.Parameters.AddWithValue("@id", id);

        comando.ExecuteNonQuery();
    }

    private static Escolinha MapearEscolinha(MySqlDataReader leitor)
    {
        return new Escolinha
        {
            Id = leitor.GetInt32("id_esc"),
            Nome = leitor.GetString("nome_esc"),
            Cnpj = leitor.GetString("cnpj_esc"),
            Ativo = leitor.GetBoolean("ativo_esc")
        };
    }
}
