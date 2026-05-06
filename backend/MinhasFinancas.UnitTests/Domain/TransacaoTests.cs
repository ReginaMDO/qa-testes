using FluentAssertions;
using MinhasFinancas.Domain.Entities;
using System.Reflection;
using Xunit;

namespace MinhasFinancas.UnitTests.Domain;

/// <summary>
/// Testes unitários para a entidade Transacao.
///   1. Menor de idade não pode ter receita.
///   2. Categoria deve ser compatível com o tipo da transação.
/// </summary>
public class TransacaoTests
{
    private static Pessoa CriarPessoaMaiorDeIdade() => new()
    {
        Nome = "Adulto Teste",
        DataNascimento = DateTime.Today.AddYears(-30)
    };

    private static Pessoa CriarPessoaMenorDeIdade() => new()
    {
        Nome = "Menor Teste",
        DataNascimento = DateTime.Today.AddYears(-15)
    };

    private static Categoria CriarCategoria(Categoria.EFinalidade finalidade) => new()
    {
        Descricao = $"Categoria {finalidade}",
        Finalidade = finalidade
    };

    private static void SetPessoa(Transacao transacao, Pessoa pessoa)
    {
        typeof(Transacao).GetProperty(nameof(Transacao.Pessoa), BindingFlags.Instance | BindingFlags.Public)!
            .SetValue(transacao, pessoa);
    }

    private static void SetCategoria(Transacao transacao, Categoria categoria)
    {
        typeof(Transacao).GetProperty(nameof(Transacao.Categoria), BindingFlags.Instance | BindingFlags.Public)!
            .SetValue(transacao, categoria);
    }

    [Fact(DisplayName = "Menor de idade não pode registrar receita — deve lançar InvalidOperationException")]
    public void Pessoa_MenorDeIdade_NaoPodeRegistrarReceita()
    {
        var transacao = new Transacao
        {
            Descricao = "Freelance",
            Valor = 500,
            Tipo = Transacao.ETipo.Receita,
            Data = DateTime.Today
        };

        var menor = CriarPessoaMenorDeIdade();
        
        Action atribuir = () => SetPessoa(transacao, menor);

        atribuir.Should()
            .Throw<TargetInvocationException>()
            .WithInnerException<InvalidOperationException>()
            .WithMessage("*Menores de 18 anos não podem registrar receitas*");
    }

    [Fact(DisplayName = "Menor de idade pode registrar despesa — não lança exceção")]
    public void Pessoa_MenorDeIdade_PodeRegistrarDespesa()
    {
        var transacao = new Transacao
        {
            Descricao = "Lanche",
            Valor = 20,
            Tipo = Transacao.ETipo.Despesa,
            Data = DateTime.Today
        };

        var menor = CriarPessoaMenorDeIdade();

        Action atribuir = () => SetPessoa(transacao, menor);

        atribuir.Should().NotThrow();
        transacao.PessoaId.Should().Be(menor.Id);
    }

    [Fact(DisplayName = "Maior de idade pode registrar receita — não lança exceção")]
    public void Pessoa_MaiorDeIdade_PodeRegistrarReceita()
    {
        var transacao = new Transacao
        {
            Descricao = "Salário",
            Valor = 3000,
            Tipo = Transacao.ETipo.Receita,
            Data = DateTime.Today
        };

        var adulto = CriarPessoaMaiorDeIdade();

        Action atribuir = () => SetPessoa(transacao, adulto);

        atribuir.Should().NotThrow();
        transacao.PessoaId.Should().Be(adulto.Id);
    }

    [Fact(DisplayName = "Maior de idade pode registrar despesa — não lança exceção")]
    public void Pessoa_MaiorDeIdade_PodeRegistrarDespesa()
    {
        var transacao = new Transacao
        {
            Descricao = "Mercado",
            Valor = 150,
            Tipo = Transacao.ETipo.Despesa,
            Data = DateTime.Today
        };

        var adulto = CriarPessoaMaiorDeIdade();

        Action atribuir = () => SetPessoa(transacao, adulto);

        atribuir.Should().NotThrow();
        transacao.PessoaId.Should().Be(adulto.Id);
    }
    
    [Fact(DisplayName = "Pessoa que completa 18 anos hoje pode registrar receita")]
    public void Pessoa_Completa18AnosHoje_PodeRegistrarReceita()
    {
        var transacao = new Transacao
        {
            Descricao = "Primeiro salário",
            Valor = 1500,
            Tipo = Transacao.ETipo.Receita,
            Data = DateTime.Today
        };

        var pessoa = new Pessoa
        {
            Nome = "Aniversariante",
            DataNascimento = DateTime.Today.AddYears(-18)
        };

        Action atribuir = () => SetPessoa(transacao, pessoa);

        atribuir.Should().NotThrow();
    }

    
    [Fact(DisplayName = "Despesa em categoria de Receita deve lançar InvalidOperationException")]
    public void Categoria_DespesaEmCategoriaReceita_LancaExcecao()
    {
        var transacao = new Transacao
        {
            Descricao = "Pagamento errado",
            Valor = 100,
            Tipo = Transacao.ETipo.Despesa,
            Data = DateTime.Today
        };

        var categoriaReceita = CriarCategoria(Categoria.EFinalidade.Receita);

        Action atribuir = () => SetCategoria(transacao, categoriaReceita);

        atribuir.Should()
            .Throw<TargetInvocationException>()
            .WithInnerException<InvalidOperationException>()
            .WithMessage("*Não é possível registrar despesa em categoria de receita*");
    }

    [Fact(DisplayName = "Receita em categoria de Despesa deve lançar InvalidOperationException")]
    public void Categoria_ReceitaEmCategoriaDespesa_LancaExcecao()
    {
        var transacao = new Transacao
        {
            Descricao = "Salário classificado errado",
            Valor = 3000,
            Tipo = Transacao.ETipo.Receita,
            Data = DateTime.Today
        };

        var categoriaDespesa = CriarCategoria(Categoria.EFinalidade.Despesa);

        Action atribuir = () => SetCategoria(transacao, categoriaDespesa);

        atribuir.Should()
            .Throw<TargetInvocationException>()
            .WithInnerException<InvalidOperationException>()
            .WithMessage("*Não é possível registrar receita em categoria de despesa*");
    }

    [Fact(DisplayName = "Despesa em categoria Ambas não lança exceção")]
    public void Categoria_DespesaEmCategoriaAmbas_NaoLancaExcecao()
    {
        var transacao = new Transacao
        {
            Descricao = "Compra",
            Valor = 50,
            Tipo = Transacao.ETipo.Despesa,
            Data = DateTime.Today
        };

        var categoriaAmbas = CriarCategoria(Categoria.EFinalidade.Ambas);

        Action atribuir = () => SetCategoria(transacao, categoriaAmbas);

        atribuir.Should().NotThrow();
        transacao.CategoriaId.Should().Be(categoriaAmbas.Id);
    }

    [Fact(DisplayName = "Receita em categoria Ambas não lança exceção")]
    public void Categoria_ReceitaEmCategoriaAmbas_NaoLancaExcecao()
    {
        var transacao = new Transacao
        {
            Descricao = "Renda extra",
            Valor = 200,
            Tipo = Transacao.ETipo.Receita,
            Data = DateTime.Today
        };

        var categoriaAmbas = CriarCategoria(Categoria.EFinalidade.Ambas);

        Action atribuir = () => SetCategoria(transacao, categoriaAmbas);

        atribuir.Should().NotThrow();
        transacao.CategoriaId.Should().Be(categoriaAmbas.Id);
    }

    [Fact(DisplayName = "Despesa em categoria de Despesa não lança exceção")]
    public void Categoria_DespesaEmCategoriaDespesa_NaoLancaExcecao()
    {
        var transacao = new Transacao
        {
            Descricao = "Aluguel",
            Valor = 1200,
            Tipo = Transacao.ETipo.Despesa,
            Data = DateTime.Today
        };

        var categoriaDespesa = CriarCategoria(Categoria.EFinalidade.Despesa);

        Action atribuir = () => SetCategoria(transacao, categoriaDespesa);

        atribuir.Should().NotThrow();
        transacao.CategoriaId.Should().Be(categoriaDespesa.Id);
    }

    [Fact(DisplayName = "Receita em categoria de Receita não lança exceção")]
    public void Categoria_ReceitaEmCategoriaReceita_NaoLancaExcecao()
    {
        var transacao = new Transacao
        {
            Descricao = "Dividendos",
            Valor = 500,
            Tipo = Transacao.ETipo.Receita,
            Data = DateTime.Today
        };

        var categoriaReceita = CriarCategoria(Categoria.EFinalidade.Receita);

        Action atribuir = () => SetCategoria(transacao, categoriaReceita);

        atribuir.Should().NotThrow();
        transacao.CategoriaId.Should().Be(categoriaReceita.Id);
    }

    [Fact(DisplayName = "Ao atribuir Pessoa, PessoaId é preenchido com o Id da pessoa")]
    public void Pessoa_AoAtribuir_PessoaIdEPreenchido()
    {
        var adulto = CriarPessoaMaiorDeIdade();
        var transacao = new Transacao
        {
            Descricao = "Despesa",
            Valor = 10,
            Tipo = Transacao.ETipo.Despesa,
            Data = DateTime.Today
        };

        SetPessoa(transacao, adulto);

        transacao.PessoaId.Should().Be(adulto.Id);
    }

    [Fact(DisplayName = "Ao atribuir Categoria, CategoriaId é preenchido com o Id da categoria")]
    public void Categoria_AoAtribuir_CategoriaIdEPreenchido()
    {
        var categoria = CriarCategoria(Categoria.EFinalidade.Despesa);
        var transacao = new Transacao
        {
            Descricao = "Despesa",
            Valor = 10,
            Tipo = Transacao.ETipo.Despesa,
            Data = DateTime.Today
        };

        SetCategoria(transacao, categoria);

        transacao.CategoriaId.Should().Be(categoria.Id);
    }
}
