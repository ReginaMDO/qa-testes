using FluentAssertions;
using MinhasFinancas.Domain.Entities;
using Xunit;

namespace MinhasFinancas.UnitTests.Domain;

/// <summary>
/// Testes unitários para a entidade Pessoa.
/// Foco: cálculo de idade e regra de maioridade.
/// </summary>
public class PessoaTests
{
    [Fact(DisplayName = "Idade é calculada corretamente quando aniversário já passou no ano atual")]
    public void Idade_AniversarioJaPassou_RetornaIdadeCorreta()
    {
        var pessoa = new Pessoa
        {
            Nome = "Ana",
            DataNascimento = new DateTime(2000, 1, 1)
        };

        var idadeEsperada = DateTime.Today.Year - 2000;
        if (new DateTime(DateTime.Today.Year, 1, 1) > DateTime.Today)
            idadeEsperada--;

        pessoa.Idade.Should().Be(idadeEsperada);
    }

    [Fact(DisplayName = "Idade é calculada corretamente quando aniversário ainda não chegou no ano atual")]
    public void Idade_AniversarioAindaNaoChegou_NaoIncrementaAno()
    {
        var nascimento = new DateTime(DateTime.Today.Year - 20, 12, 31);
        var pessoa = new Pessoa { Nome = "Bruno", DataNascimento = nascimento };

        var idadeEsperada = nascimento.Date > DateTime.Today.AddYears(-(DateTime.Today.Year - nascimento.Year))
            ? DateTime.Today.Year - nascimento.Year - 1
            : DateTime.Today.Year - nascimento.Year;

        pessoa.Idade.Should().Be(idadeEsperada);
    }

    [Fact(DisplayName = "Idade de pessoa recém-nascida (hoje) é zero")]
    public void Idade_NascidaHoje_RetornaZero()
    {
        var pessoa = new Pessoa { Nome = "Bebê", DataNascimento = DateTime.Today };
        pessoa.Idade.Should().Be(0);
    }

    [Fact(DisplayName = "EhMaiorDeIdade retorna true para pessoa com 18 anos completos")]
    public void EhMaiorDeIdade_Com18Anos_RetornaTrue()
    {
        var pessoa = new Pessoa
        {
            Nome = "Carlos",
            DataNascimento = DateTime.Today.AddYears(-18)
        };

        pessoa.EhMaiorDeIdade().Should().BeTrue();
    }

    [Fact(DisplayName = "EhMaiorDeIdade retorna true para pessoa com mais de 18 anos")]
    public void EhMaiorDeIdade_ComMaisDe18Anos_RetornaTrue()
    {
        var pessoa = new Pessoa
        {
            Nome = "Diana",
            DataNascimento = DateTime.Today.AddYears(-30)
        };

        pessoa.EhMaiorDeIdade().Should().BeTrue();
    }

    [Fact(DisplayName = "EhMaiorDeIdade retorna false para pessoa com 17 anos")]
    public void EhMaiorDeIdade_Com17Anos_RetornaFalse()
    {
        var pessoa = new Pessoa
        {
            Nome = "Eduardo",
            DataNascimento = DateTime.Today.AddYears(-17)
        };

        pessoa.EhMaiorDeIdade().Should().BeFalse();
    }

    [Fact(DisplayName = "EhMaiorDeIdade retorna false para pessoa com menos de 1 ano")]
    public void EhMaiorDeIdade_ComMenosDeUmAno_RetornaFalse()
    {
        var pessoa = new Pessoa
        {
            Nome = "Fernanda",
            DataNascimento = DateTime.Today.AddMonths(-6)
        };

        pessoa.EhMaiorDeIdade().Should().BeFalse();
    }

    [Fact(DisplayName = "EhMaiorDeIdade retorna false para pessoa que completa 18 amanhã")]
    public void EhMaiorDeIdade_Completara18Amanha_RetornaFalse()
    {
        var pessoa = new Pessoa
        {
            Nome = "Gabriel",
            DataNascimento = DateTime.Today.AddYears(-18).AddDays(1)
        };

        pessoa.EhMaiorDeIdade().Should().BeFalse();
    }
}
