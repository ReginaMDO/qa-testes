using FluentAssertions;
using MinhasFinancas.Application.DTOs;
using System.ComponentModel.DataAnnotations;
using Xunit;

namespace MinhasFinancas.UnitTests.Domain;

/// <summary>
/// Testes unitários para PessoaValidation — valida a regra de data de nascimento.
/// </summary>
public class PessoaValidationTests
{
    private static ValidationResult? Validar(DateTime data)
    {
        var context = new ValidationContext(new object());
        return PessoaValidation.ValidarDataNascimento(data, context);
    }

    [Fact(DisplayName = "Data de nascimento no passado é válida")]
    public void ValidarDataNascimento_DataNoPassado_Valida()
    {
        var resultado = Validar(DateTime.Today.AddYears(-20));
        resultado.Should().Be(ValidationResult.Success);
    }

    [Fact(DisplayName = "Data de nascimento hoje é válida")]
    public void ValidarDataNascimento_DataHoje_Valida()
    {
        var resultado = Validar(DateTime.Today);
        resultado.Should().Be(ValidationResult.Success);
    }

    [Fact(DisplayName = "Data de nascimento no futuro é inválida")]
    public void ValidarDataNascimento_DataNoFuturo_Invalida()
    {
        var resultado = Validar(DateTime.Today.AddDays(1));

        resultado.Should().NotBe(ValidationResult.Success);
        resultado!.ErrorMessage.Should().Contain("futuro");
    }

    [Fact(DisplayName = "Data de nascimento muito no futuro é inválida")]
    public void ValidarDataNascimento_DataMuitoNoFuturo_Invalida()
    {
        var resultado = Validar(DateTime.Today.AddYears(5));

        resultado.Should().NotBe(ValidationResult.Success);
    }
}
