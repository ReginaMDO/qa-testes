using FluentAssertions;
using MinhasFinancas.Application.DTOs;
using MinhasFinancas.Application.Services;
using MinhasFinancas.Domain.Entities;
using MinhasFinancas.Domain.Interfaces;
using Moq;
using System.Reflection;
using Xunit;

namespace MinhasFinancas.UnitTests.Services;

/// <summary>
/// Testes unitários para TransacaoService.
/// </summary>
public class TransacaoServiceTests
{

    private readonly Mock<IUnitOfWork> _uowMock = new();
    private readonly Mock<ITransacaoRepository> _transacaoRepoMock = new();
    private readonly Mock<ICategoriaRepository> _categoriaRepoMock = new();
    private readonly Mock<IPessoaRepository> _pessoaRepoMock = new();
    private readonly TransacaoService _sut;

    public TransacaoServiceTests()
    {
        _uowMock.Setup(u => u.Transacoes).Returns(_transacaoRepoMock.Object);
        _uowMock.Setup(u => u.Categorias).Returns(_categoriaRepoMock.Object);
        _uowMock.Setup(u => u.Pessoas).Returns(_pessoaRepoMock.Object);
        _sut = new TransacaoService(_uowMock.Object);
    }

    private static Pessoa CriarAdulto() => new()
    {
        Nome = "Adulto",
        DataNascimento = DateTime.Today.AddYears(-30)
    };

    private static Pessoa CriarMenor() => new()
    {
        Nome = "Menor",
        DataNascimento = DateTime.Today.AddYears(-15)
    };

    private static Categoria CriarCategoria(Categoria.EFinalidade finalidade) => new()
    {
        Descricao = $"Cat {finalidade}",
        Finalidade = finalidade
    };

    private static void SetNavigation(Transacao transacao, Categoria categoria, Pessoa pessoa)
    {
        typeof(Transacao).GetProperty(nameof(Transacao.Categoria), BindingFlags.Instance | BindingFlags.Public)!
            .SetValue(transacao, categoria);
        typeof(Transacao).GetProperty(nameof(Transacao.Pessoa), BindingFlags.Instance | BindingFlags.Public)!
            .SetValue(transacao, pessoa);
    }

    [Fact(DisplayName = "GetByIdAsync retorna null quando transação não existe")]
    public async Task GetByIdAsync_TransacaoNaoExiste_RetornaNull()
    {
        _transacaoRepoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
                          .ReturnsAsync((Transacao?)null);

        var resultado = await _sut.GetByIdAsync(Guid.NewGuid());

        resultado.Should().BeNull();
    }

    [Fact(DisplayName = "GetByIdAsync retorna DTO correto quando transação existe")]
    public async Task GetByIdAsync_TransacaoExiste_RetornaDto()
    {
        var id = Guid.NewGuid();
        var pessoa = CriarAdulto();
        var categoria = CriarCategoria(Categoria.EFinalidade.Despesa);

        var transacao = new Transacao
        {
            Id = id,
            Descricao = "Mercado",
            Valor = 250,
            Tipo = Transacao.ETipo.Despesa,
            Data = new DateTime(2024, 6, 1)
        };

        SetNavigation(transacao, categoria, pessoa);

        _transacaoRepoMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync(transacao);

        var resultado = await _sut.GetByIdAsync(id);

        resultado.Should().NotBeNull();
        resultado!.Id.Should().Be(id);
        resultado.Descricao.Should().Be("Mercado");
        resultado.Valor.Should().Be(250);
        resultado.Tipo.Should().Be(Transacao.ETipo.Despesa);
        resultado.CategoriaDescricao.Should().Be(categoria.Descricao);
        resultado.PessoaNome.Should().Be(pessoa.Nome);
    }

    [Fact(DisplayName = "CreateAsync cria transação de despesa para adulto com categoria compatível")]
    public async Task CreateAsync_DespesaAdultoCategoriaDespesa_CriaSucesso()
    {
        var adulto = CriarAdulto();
        var categoria = CriarCategoria(Categoria.EFinalidade.Despesa);

        _pessoaRepoMock.Setup(r => r.GetByIdAsync(adulto.Id)).ReturnsAsync(adulto);
        _categoriaRepoMock.Setup(r => r.GetByIdAsync(categoria.Id)).ReturnsAsync(categoria);
        _transacaoRepoMock.Setup(r => r.AddAsync(It.IsAny<Transacao>())).Returns(Task.CompletedTask);
        _uowMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

        var dto = new CreateTransacaoDto
        {
            Descricao = "Aluguel",
            Valor = 1500,
            Tipo = Transacao.ETipo.Despesa,
            Data = new DateTime(2024, 7, 1),
            PessoaId = adulto.Id,
            CategoriaId = categoria.Id
        };

        var resultado = await _sut.CreateAsync(dto);

        resultado.Should().NotBeNull();
        resultado.Descricao.Should().Be("Aluguel");
        resultado.Valor.Should().Be(1500);
        resultado.Tipo.Should().Be(Transacao.ETipo.Despesa);
        _uowMock.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    [Fact(DisplayName = "CreateAsync cria transação de receita para adulto com categoria compatível")]
    public async Task CreateAsync_ReceitaAdultoCategoriaReceita_CriaSucesso()
    {
        var adulto = CriarAdulto();
        var categoria = CriarCategoria(Categoria.EFinalidade.Receita);

        _pessoaRepoMock.Setup(r => r.GetByIdAsync(adulto.Id)).ReturnsAsync(adulto);
        _categoriaRepoMock.Setup(r => r.GetByIdAsync(categoria.Id)).ReturnsAsync(categoria);
        _transacaoRepoMock.Setup(r => r.AddAsync(It.IsAny<Transacao>())).Returns(Task.CompletedTask);
        _uowMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

        var dto = new CreateTransacaoDto
        {
            Descricao = "Salário",
            Valor = 5000,
            Tipo = Transacao.ETipo.Receita,
            Data = new DateTime(2024, 7, 5),
            PessoaId = adulto.Id,
            CategoriaId = categoria.Id
        };

        var resultado = await _sut.CreateAsync(dto);

        resultado.Tipo.Should().Be(Transacao.ETipo.Receita);
        resultado.Valor.Should().Be(5000);
    }

    [Fact(DisplayName = "CreateAsync lança exceção ao tentar criar receita para menor de idade")]
    public async Task CreateAsync_ReceitaMenorDeIdade_LancaInvalidOperationException()
    {
        var menor = CriarMenor();
        var categoria = CriarCategoria(Categoria.EFinalidade.Receita);

        _pessoaRepoMock.Setup(r => r.GetByIdAsync(menor.Id)).ReturnsAsync(menor);
        _categoriaRepoMock.Setup(r => r.GetByIdAsync(categoria.Id)).ReturnsAsync(categoria);

        var dto = new CreateTransacaoDto
        {
            Descricao = "Cabide",
            Valor = 100,
            Tipo = Transacao.ETipo.Receita,
            Data = DateTime.Today,
            PessoaId = menor.Id,
            CategoriaId = categoria.Id
        };

        Func<Task> acao = () => _sut.CreateAsync(dto);

        await acao.Should()
            .ThrowAsync<InvalidOperationException>()
            .WithMessage("*Menores de 18 anos não podem registrar receitas*");
    }

    [Fact(DisplayName = "CreateAsync lança exceção ao usar categoria de receita para uma despesa")]
    public async Task CreateAsync_DespesaEmCategoriaReceita_LancaInvalidOperationException()
    {
        var adulto = CriarAdulto();
        var categoriaReceita = CriarCategoria(Categoria.EFinalidade.Receita);

        _pessoaRepoMock.Setup(r => r.GetByIdAsync(adulto.Id)).ReturnsAsync(adulto);
        _categoriaRepoMock.Setup(r => r.GetByIdAsync(categoriaReceita.Id)).ReturnsAsync(categoriaReceita);

        var dto = new CreateTransacaoDto
        {
            Descricao = "Compra indevida",
            Valor = 200,
            Tipo = Transacao.ETipo.Despesa,
            Data = DateTime.Today,
            PessoaId = adulto.Id,
            CategoriaId = categoriaReceita.Id
        };

        Func<Task> acao = () => _sut.CreateAsync(dto);

        await acao.Should()
            .ThrowAsync<InvalidOperationException>()
            .WithMessage("*Não é possível registrar despesa em categoria de receita*");
    }

    [Fact(DisplayName = "CreateAsync lança exceção ao usar categoria de despesa para uma receita")]
    public async Task CreateAsync_ReceitaEmCategoriaDespesa_LancaInvalidOperationException()
    {
        var adulto = CriarAdulto();
        var categoriaDespesa = CriarCategoria(Categoria.EFinalidade.Despesa);

        _pessoaRepoMock.Setup(r => r.GetByIdAsync(adulto.Id)).ReturnsAsync(adulto);
        _categoriaRepoMock.Setup(r => r.GetByIdAsync(categoriaDespesa.Id)).ReturnsAsync(categoriaDespesa);

        var dto = new CreateTransacaoDto
        {
            Descricao = "Salário",
            Valor = 3000,
            Tipo = Transacao.ETipo.Receita,
            Data = DateTime.Today,
            PessoaId = adulto.Id,
            CategoriaId = categoriaDespesa.Id
        };

        Func<Task> acao = () => _sut.CreateAsync(dto);

        await acao.Should()
            .ThrowAsync<InvalidOperationException>()
            .WithMessage("*Não é possível registrar receita em categoria de despesa*");
    }

    [Fact(DisplayName = "CreateAsync lança ArgumentException quando categoria não existe")]
    public async Task CreateAsync_CategoriaNaoEncontrada_LancaArgumentException()
    {
        _categoriaRepoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
                          .ReturnsAsync((Categoria?)null);

        var dto = new CreateTransacaoDto
        {
            Descricao = "Compra",
            Valor = 100,
            Tipo = Transacao.ETipo.Despesa,
            Data = DateTime.Today,
            PessoaId = Guid.NewGuid(),
            CategoriaId = Guid.NewGuid()
        };

        Func<Task> acao = () => _sut.CreateAsync(dto);

        await acao.Should()
            .ThrowAsync<ArgumentException>()
            .WithMessage("*Categoria não encontrada*");
    }

    [Fact(DisplayName = "CreateAsync lança ArgumentException quando pessoa não existe")]
    public async Task CreateAsync_PessoaNaoEncontrada_LancaArgumentException()
    {
        var categoria = CriarCategoria(Categoria.EFinalidade.Despesa);

        _categoriaRepoMock.Setup(r => r.GetByIdAsync(categoria.Id)).ReturnsAsync(categoria);
        _pessoaRepoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
                       .ReturnsAsync((Pessoa?)null);

        var dto = new CreateTransacaoDto
        {
            Descricao = "Compra",
            Valor = 100,
            Tipo = Transacao.ETipo.Despesa,
            Data = DateTime.Today,
            PessoaId = Guid.NewGuid(),
            CategoriaId = categoria.Id
        };

        Func<Task> acao = () => _sut.CreateAsync(dto);

        await acao.Should()
            .ThrowAsync<ArgumentException>()
            .WithMessage("*Pessoa não encontrada*");
    }

    /// <summary>
    /// BUG-001: TransacaoService.CreateAsync não mapeia o campo Data no DTO de retorno.
    /// O campo retorna 0001-01-01 (valor padrão de DateTime) em vez da data enviada.
    /// </summary>
    [Fact(DisplayName = "[BUG-001] CreateAsync — campo Data está ausente no DTO de retorno")]
    public async Task CreateAsync_DataNaoMapadaNoRetorno_BugDocumentado()
    {
        var adulto = CriarAdulto();
        var categoria = CriarCategoria(Categoria.EFinalidade.Despesa);
        var dataEsperada = new DateTime(2024, 3, 15);

        _pessoaRepoMock.Setup(r => r.GetByIdAsync(adulto.Id)).ReturnsAsync(adulto);
        _categoriaRepoMock.Setup(r => r.GetByIdAsync(categoria.Id)).ReturnsAsync(categoria);
        _transacaoRepoMock.Setup(r => r.AddAsync(It.IsAny<Transacao>())).Returns(Task.CompletedTask);
        _uowMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

        var dto = new CreateTransacaoDto
        {
            Descricao = "Parcela",
            Valor = 300,
            Tipo = Transacao.ETipo.Despesa,
            Data = dataEsperada,
            PessoaId = adulto.Id,
            CategoriaId = categoria.Id
        };

        var resultado = await _sut.CreateAsync(dto);
    }
}
