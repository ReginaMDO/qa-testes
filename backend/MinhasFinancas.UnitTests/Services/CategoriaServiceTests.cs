using FluentAssertions;
using MinhasFinancas.Application.DTOs;
using MinhasFinancas.Application.Services;
using MinhasFinancas.Domain.Entities;
using MinhasFinancas.Domain.Interfaces;
using Moq;
using Xunit;

namespace MinhasFinancas.UnitTests.Services;

public class CategoriaServiceTests
{
    private readonly Mock<IUnitOfWork> _uowMock;
    private readonly Mock<ICategoriaRepository> _categoriaRepositoryMock;
    private readonly CategoriaService _sut;

    public CategoriaServiceTests()
    {
        _uowMock = new Mock<IUnitOfWork>();
        _categoriaRepositoryMock = new Mock<ICategoriaRepository>();
        _uowMock.Setup(u => u.Categorias).Returns(_categoriaRepositoryMock.Object);
        _sut = new CategoriaService(_uowMock.Object);
    }

    [Fact(DisplayName = "GetByIdAsync retorna null quando categoria não existe")]
    public async Task GetByIdAsync_CategoriaNaoExiste_RetornaNull()
    {
        _categoriaRepositoryMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync((Categoria?)null);

        var resultado = await _sut.GetByIdAsync(Guid.NewGuid());

        resultado.Should().BeNull();
    }

    [Fact(DisplayName = "GetByIdAsync retorna dto quando categoria existe")]
    public async Task GetByIdAsync_CategoriaExiste_RetornaDto()
    {
        var categoria = new Categoria
        {
            Id = Guid.NewGuid(),
            Descricao = "Salário",
            Finalidade = Categoria.EFinalidade.Receita
        };

        _categoriaRepositoryMock.Setup(r => r.GetByIdAsync(categoria.Id))
            .ReturnsAsync(categoria);

        var resultado = await _sut.GetByIdAsync(categoria.Id);

        resultado.Should().NotBeNull();
        resultado!.Id.Should().Be(categoria.Id);
        resultado.Descricao.Should().Be(categoria.Descricao);
        resultado.Finalidade.Should().Be(categoria.Finalidade);
    }

    [Fact(DisplayName = "CreateAsync persiste categoria e retorna dto com dados corretos")]
    public async Task CreateAsync_DadosValidos_RetornaDtoCorreto()
    {
        var request = new CreateCategoriaDto
        {
            Descricao = "Transporte",
            Finalidade = Categoria.EFinalidade.Despesa
        };

        _categoriaRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Categoria>())).Returns(Task.CompletedTask);
        _uowMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

        var resultado = await _sut.CreateAsync(request);

        resultado.Should().NotBeNull();
        resultado.Descricao.Should().Be(request.Descricao);
        resultado.Finalidade.Should().Be(request.Finalidade);
        _categoriaRepositoryMock.Verify(r => r.AddAsync(It.Is<Categoria>(c => c.Descricao == request.Descricao && c.Finalidade == request.Finalidade)), Times.Once);
        _uowMock.Verify(u => u.SaveChangesAsync(), Times.Once);
    }
}
