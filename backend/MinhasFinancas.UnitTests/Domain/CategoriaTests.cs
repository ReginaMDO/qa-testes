using FluentAssertions;
using MinhasFinancas.Domain.Entities;
using Xunit;

namespace MinhasFinancas.UnitTests.Domain;

/// <summary>
/// Testes unitários para a entidade Categoria.
/// Foco: método PermiteTipo — regra de finalidade da categoria.
/// </summary>
public class CategoriaTests
{
    [Fact(DisplayName = "Categoria de Despesa permite transação do tipo Despesa")]
    public void PermiteTipo_CategoriaDespesa_PermiteDespesa()
    {
        var categoria = new Categoria
        {
            Descricao = "Alimentação",
            Finalidade = Categoria.EFinalidade.Despesa
        };

        categoria.PermiteTipo(Transacao.ETipo.Despesa).Should().BeTrue();
    }

    [Fact(DisplayName = "Categoria de Despesa rejeita transação do tipo Receita")]
    public void PermiteTipo_CategoriaDespesa_RejeitaReceita()
    {
        var categoria = new Categoria
        {
            Descricao = "Alimentação",
            Finalidade = Categoria.EFinalidade.Despesa
        };

        categoria.PermiteTipo(Transacao.ETipo.Receita).Should().BeFalse();
    }

    [Fact(DisplayName = "Categoria de Receita permite transação do tipo Receita")]
    public void PermiteTipo_CategoriaReceita_PermiteReceita()
    {
        var categoria = new Categoria
        {
            Descricao = "Salário",
            Finalidade = Categoria.EFinalidade.Receita
        };

        categoria.PermiteTipo(Transacao.ETipo.Receita).Should().BeTrue();
    }

    [Fact(DisplayName = "Categoria de Receita rejeita transação do tipo Despesa")]
    public void PermiteTipo_CategoriaReceita_RejeitaDespesa()
    {
        var categoria = new Categoria
        {
            Descricao = "Salário",
            Finalidade = Categoria.EFinalidade.Receita
        };

        categoria.PermiteTipo(Transacao.ETipo.Despesa).Should().BeFalse();
    }

    [Fact(DisplayName = "Categoria Ambas permite transação do tipo Despesa")]
    public void PermiteTipo_CategoriaAmbas_PermiteDespesa()
    {
        var categoria = new Categoria
        {
            Descricao = "Geral",
            Finalidade = Categoria.EFinalidade.Ambas
        };

        categoria.PermiteTipo(Transacao.ETipo.Despesa).Should().BeTrue();
    }

    [Fact(DisplayName = "Categoria Ambas permite transação do tipo Receita")]
    public void PermiteTipo_CategoriaAmbas_PermiteReceita()
    {
        var categoria = new Categoria
        {
            Descricao = "Geral",
            Finalidade = Categoria.EFinalidade.Ambas
        };

        categoria.PermiteTipo(Transacao.ETipo.Receita).Should().BeTrue();
    }
}
