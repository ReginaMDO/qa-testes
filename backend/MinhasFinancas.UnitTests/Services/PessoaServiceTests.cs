using FluentAssertions;
using MinhasFinancas.Application.DTOs;
using MinhasFinancas.Application.Services;
using MinhasFinancas.Domain.Entities;
using MinhasFinancas.Domain.Interfaces;
using MinhasFinancas.Domain.ValueObjects;
using Moq;
using Xunit;

namespace MinhasFinancas.UnitTests.Services;

/// <summary>
/// Testes unitários para PessoaService.
/// </summary>
public class PessoaServiceTests
{

    private readonly Mock<IUnitOfWork> _uowMock = new();
    private readonly Mock<IPessoaRepository> _repoMock = new();
    private readonly PessoaService _sut;

    public PessoaServiceTests()
    {
        _uowMock.Setup(u => u.Pessoas).Returns(_repoMock.Object);
        _sut = new PessoaService(_uowMock.Object);
    }

    [Fact(DisplayName = "GetByIdAsync retorna null quando pessoa não existe")]
    public async Task GetByIdAsync_PessoaNaoExiste_RetornaNull()
    {
        _repoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
                 .ReturnsAsync((Pessoa?)null);

        var resultado = await _sut.GetByIdAsync(Guid.NewGuid());

        resultado.Should().BeNull();
    }

    [Fact(DisplayName = "GetByIdAsync retorna DTO correto quando pessoa existe")]
    public async Task GetByIdAsync_PessoaExiste_RetornaDto()
    {
        var id = Guid.NewGuid();
        var pessoa = new Pessoa
        {
            Id = id,
            Nome = "Helena",
            DataNascimento = new DateTime(1990, 5, 10)
        };

        _repoMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync(pessoa);

        var resultado = await _sut.GetByIdAsync(id);

        resultado.Should().NotBeNull();
        resultado!.Id.Should().Be(id);
        resultado.Nome.Should().Be("Helena");
        resultado.DataNascimento.Should().Be(new DateTime(1990, 5, 10));
        resultado.Idade.Should().BeGreaterThan(0);
    }

    [Fact(DisplayName = "CreateAsync persiste pessoa e retorna DTO com dados corretos")]
    public async Task CreateAsync_DadosValidos_RetornaDtoCorreto()
    {
        var dto = new CreatePessoaDto
        {
            Nome = "Igor",
            DataNascimento = new DateTime(1995, 3, 20)
        };

        _repoMock.Setup(r => r.AddAsync(It.IsAny<Pessoa>())).Returns(Task.CompletedTask);
        _uowMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

        var resultado = await _sut.CreateAsync(dto);

        resultado.Should().NotBeNull();
        resultado.Nome.Should().Be("Igor");
        resultado.DataNascimento.Should().Be(dto.DataNascimento);
        resultado.Id.Should().NotBeEmpty();

        _repoMock.Verify(r => r.AddAsync(It.Is<Pessoa>(p => p.Nome == "Igor")), Times.Once);
        _uowMock.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    [Fact(DisplayName = "CreateAsync lança ArgumentNullException quando DTO é null")]
    public async Task CreateAsync_DtoNull_LancaArgumentNullException()
    {
        Func<Task> acao = () => _sut.CreateAsync(null!);

        await acao.Should().ThrowAsync<ArgumentNullException>();
    }

    [Fact(DisplayName = "UpdateAsync lança KeyNotFoundException quando pessoa não existe")]
    public async Task UpdateAsync_PessoaNaoExiste_LancaKeyNotFoundException()
    {
        _repoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
                 .ReturnsAsync((Pessoa?)null);

        var dto = new UpdatePessoaDto { Nome = "Joana", DataNascimento = DateTime.Today.AddYears(-25) };

        Func<Task> acao = () => _sut.UpdateAsync(Guid.NewGuid(), dto);

        await acao.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage("*Pessoa não encontrada*");
    }

    [Fact(DisplayName = "UpdateAsync atualiza campos e chama SaveChanges quando pessoa existe")]
    public async Task UpdateAsync_PessoaExiste_AtualizaESalva()
    {
        var id = Guid.NewGuid();
        var pessoa = new Pessoa { Id = id, Nome = "Antiga", DataNascimento = new DateTime(1990, 1, 1) };

        _repoMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync(pessoa);
        _repoMock.Setup(r => r.UpdateAsync(It.IsAny<Pessoa>())).Returns(Task.CompletedTask);
        _uowMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

        var dto = new UpdatePessoaDto { Nome = "Nova", DataNascimento = new DateTime(1985, 6, 15) };
        await _sut.UpdateAsync(id, dto);

        pessoa.Nome.Should().Be("Nova");
        pessoa.DataNascimento.Should().Be(dto.DataNascimento);
        _uowMock.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    [Fact(DisplayName = "UpdateAsync lança ArgumentNullException quando DTO é null")]
    public async Task UpdateAsync_DtoNull_LancaArgumentNullException()
    {
        Func<Task> acao = () => _sut.UpdateAsync(Guid.NewGuid(), null!);

        await acao.Should().ThrowAsync<ArgumentNullException>();
    }

    [Fact(DisplayName = "DeleteAsync chama repositório e SaveChanges")]
    public async Task DeleteAsync_Chamado_DelegaAoRepositorioESalva()
    {
        var id = Guid.NewGuid();

        _repoMock.Setup(r => r.DeleteAsync(id)).Returns(Task.CompletedTask);
        _uowMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

        await _sut.DeleteAsync(id);

        _repoMock.Verify(r => r.DeleteAsync(id), Times.Once);
        _uowMock.Verify(u => u.SaveChangesAsync(), Times.Once);
    }
}
