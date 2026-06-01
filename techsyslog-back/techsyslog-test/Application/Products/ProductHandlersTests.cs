using Moq;
using Techsyslog.Application.Products.CreateProduct;
using Techsyslog.Application.Products.GetAllProducts;
using Techsyslog.Application.Products.GetProductById;
using Techsyslog.Application.Products.SearchProducts;
using Techsyslog.Application.Products.UpdateProduct;
using Techsyslog.Domain.Enums;
using Techsyslog.Domain.Repositories;
using Techsyslog.Test.Fakers;
using Techsyslog.Test.Support;

namespace Techsyslog.Test.Application.Products;

public class ProductHandlersTests
{
    [Fact(DisplayName = "Criar produto com EAN duplicado deve falhar")]
    public async Task CreateProduct_WhenEanExists_ShouldFail()
    {
        // Arrange
        var command = BogusFakers.CreateProductCommand();
        var repo = new Mock<IProductRepository>();
        repo.Setup(r => r.ExistsByEanAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var sut = new CreateProductCommandHandler(repo.Object, NoOpCacheService.Instance);

        // Act
        var result = await sut.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeFalse();
    }
    [Fact(DisplayName = "Criar produto com EAN novo deve persistir o produto")]
    public async Task CreateProduct_WhenEanIsNew_ShouldSucceed()
    {
        // Arrange
        var command = BogusFakers.CreateProductCommand();
        var repo = new Mock<IProductRepository>();
        repo.Setup(r => r.ExistsByEanAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);
        var sut = new CreateProductCommandHandler(repo.Object, NoOpCacheService.Instance);

        // Act
        var result = await sut.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        repo.Verify(r => r.AddAsync(It.IsAny<Techsyslog.Domain.Entities.Product>(), It.IsAny<CancellationToken>()), Times.Once);
    }
    [Fact(DisplayName = "Buscar produto por id inexistente deve falhar")]
    public async Task GetProductById_WhenMissing_ShouldFail()
    {
        // Arrange
        var query = BogusFakers.GetProductByIdQuery();
        var repo = new Mock<IProductRepository>();
        repo.Setup(r => r.GetByIdAsync(query.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Techsyslog.Domain.Entities.Product?)null);
        var sut = new GetProductByIdQueryHandler(repo.Object, NoOpCacheService.Instance);

        // Act
        var result = await sut.Handle(query, CancellationToken.None);

        // Assert
        result.Success.Should().BeFalse();
    }
    [Fact(DisplayName = "Atualizar produto com EAN de outro produto deve falhar")]
    public async Task UpdateProduct_WhenEanConflict_ShouldFail()
    {
        // Arrange
        var product = BogusFakers.CreateProduct();
        var other = BogusFakers.CreateProduct();
        var command = BogusFakers.UpdateProductCommand(product, ean: other.Ean);
        var repo = new Mock<IProductRepository>();
        repo.Setup(r => r.GetByIdAsync(product.Id, It.IsAny<CancellationToken>())).ReturnsAsync(product);
        repo.Setup(r => r.GetByEanAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(other);
        var sut = new UpdateProductCommandHandler(repo.Object, NoOpCacheService.Instance);

        // Act
        var result = await sut.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeFalse();
        result.Message.Should().Contain("EAN");
    }
    [Fact(DisplayName = "Listar todos os produtos deve retornar lista mapeada")]
    public async Task GetAllProducts_ShouldReturnMappedList()
    {
        // Arrange
        var products = new[] { BogusFakers.CreateProduct() };
        var repo = new Mock<IProductRepository>();
        repo.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(products);
        var sut = new GetAllProductsQueryHandler(repo.Object, NoOpCacheService.Instance);

        // Act
        var result = await sut.Handle(new GetAllProductsQuery(), CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Data.Should().HaveCount(1);
    }
    [Fact(DisplayName = "Buscar produtos deve retornar resultado paginado")]
    public async Task SearchProducts_ShouldReturnPagedResult()
    {
        // Arrange
        var product = BogusFakers.CreateProduct();
        var query = BogusFakers.SearchProductsQuery();
        var repo = new Mock<IProductRepository>();
        repo.Setup(r => r.SearchAsync(It.IsAny<string?>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((new List<Techsyslog.Domain.Entities.Product> { product }, 1));
        var sut = new SearchProductsQueryHandler(repo.Object, NoOpCacheService.Instance);

        // Act
        var result = await sut.Handle(query, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Data!.Items.Should().HaveCount(1);
    }
}
