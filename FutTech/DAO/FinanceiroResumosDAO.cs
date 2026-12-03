
using FutTech.Configs;
using FutTech.Models;
using MySql.Data.MySqlClient;

namespace FutTech.DAO;

public class FinanceiroResumosDAO
{
    private readonly Conexao _conexao;

    public FinanceiroResumosDAO(Conexao conexao)
    {
        _conexao = conexao;
    }

    public List<FinanceiroResumo> Listar()
    {
        var lista = new List<FinanceiroResumo>();

        var comando = _conexao.CreateCommand(
            "SELECT id_fin, recebido_mes_atual_fin, pendentes_fin, total_a_receber_fin, total_pago_fin FROM Financeiro;"
        );

        var leitor = (MySqlDataReader)comando.ExecuteReader();

        while (leitor.Read())
        {
            lista.Add(Mapear(leitor));
        }

        leitor.Close();

        return lista;
    }

    public void Inserir(FinanceiroResumo financeiro)
    {
        var comando = _conexao.CreateCommand(
            "INSERT INTO Financeiro (recebido_mes_atual_fin, pendentes_fin, total_a_receber_fin, total_pago_fin) VALUES (@recebido, @pendentes, @totalReceber, @totalPago);"
        );

        comando.Parameters.AddWithValue("@recebido", financeiro.RecebidoMesAtual);
        comando.Parameters.AddWithValue("@pendentes", financeiro.Pendentes);
        comando.Parameters.AddWithValue("@totalReceber", financeiro.TotalAReceber);
        comando.Parameters.AddWithValue("@totalPago", financeiro.TotalPago);

        comando.ExecuteNonQuery();
    }

    public FinanceiroResumo? ObterPorId(int id)
    {
        var comando = _conexao.CreateCommand(
            "SELECT id_fin, recebido_mes_atual_fin, pendentes_fin, total_a_receber_fin, total_pago_fin FROM Financeiro WHERE id_fin = @id;"
        );

        comando.Parameters.AddWithValue("@id", id);

        var leitor = (MySqlDataReader)comando.ExecuteReader();

        if (!leitor.Read())
        {
            leitor.Close();
            return null;
        }

        var financeiro = Mapear(leitor);

        leitor.Close();

        return financeiro;
    }

    public void Atualizar(FinanceiroResumo financeiro)
    {
        var comando = _conexao.CreateCommand(
            "UPDATE Financeiro SET recebido_mes_atual_fin = @recebido, pendentes_fin = @pendentes, total_a_receber_fin = @totalReceber, total_pago_fin = @totalPago WHERE id_fin = @id;"
        );

        comando.Parameters.AddWithValue("@recebido", financeiro.RecebidoMesAtual);
        comando.Parameters.AddWithValue("@pendentes", financeiro.Pendentes);
        comando.Parameters.AddWithValue("@totalReceber", financeiro.TotalAReceber);
        comando.Parameters.AddWithValue("@totalPago", financeiro.TotalPago);
        comando.Parameters.AddWithValue("@id", financeiro.Id);

        comando.ExecuteNonQuery();
    }

    public void Excluir(int id)
    {
        var comando = _conexao.CreateCommand(
            "DELETE FROM Financeiro WHERE id_fin = @id;"
        );

        comando.Parameters.AddWithValue("@id", id);

        comando.ExecuteNonQuery();
    }

    private static FinanceiroResumo Mapear(MySqlDataReader leitor)
    {
        return new FinanceiroResumo
        {
            Id = leitor.GetInt32("id_fin"),
            RecebidoMesAtual = leitor.GetDecimal("recebido_mes_atual_fin"),
            Pendentes = leitor.GetInt32("pendentes_fin"),
            TotalAReceber = leitor.GetDecimal("total_a_receber_fin"),
            TotalPago = leitor.GetDecimal("total_pago_fin")
        };
    }
}
