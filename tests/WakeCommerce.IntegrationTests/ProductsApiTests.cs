using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using WakeCommerce.API.Models;
using WakeCommerce.Application.DTOs;

namespace WakeCommerce.IntegrationTests;

public class ProductsApiTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public ProductsApiTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
        factory.SeedData();
    }

    [Fact]
    public async Task GetAll_ShouldReturnSeededProducts()
    {
        var response = await _client.GetAsync("/api/v1/products?pageSize=50");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<ApiResponse<PagedResponse<ProductResponse>>>();
        body!.Success.Should().BeTrue();
        body.Data!.Items.Count.Should().BeGreaterThanOrEqualTo(5);
    }

    [Fact]
    public async Task GetById_WithValidId_ShouldReturnProduct()
    {
        var listResponse = await _client.GetAsync("/api/v1/products?pageSize=50");
        var listBody = await listResponse.Content.ReadFromJsonAsync<ApiResponse<PagedResponse<ProductResponse>>>();
        var firstProduct = listBody!.Data!.Items.First();

        var response = await _client.GetAsync($"/api/v1/products/{firstProduct.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<ApiResponse<ProductResponse>>();
        body!.Success.Should().BeTrue();
        body.Data!.Name.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task GetById_WithInvalidId_ShouldReturn404()
    {
        var response = await _client.GetAsync("/api/v1/products/99999");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Create_WithValidData_ShouldReturn201()
    {
        var request = new CreateProductRequest("Integration Test Product", 5, 25.50m);

        var response = await _client.PostAsJsonAsync("/api/v1/products", request);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var body = await response.Content.ReadFromJsonAsync<ApiResponse<ProductResponse>>();
        body!.Success.Should().BeTrue();
        body.Data!.Name.Should().Be("Integration Test Product");
        body.Data.Stock.Should().Be(5);
        body.Data.Value.Should().Be(25.50m);
    }

    [Fact]
    public async Task Create_WithNegativeValue_ShouldReturn422()
    {
        var request = new CreateProductRequest("Bad Product", 5, -10m);

        var response = await _client.PostAsJsonAsync("/api/v1/products", request);

        response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
    }

    [Fact]
    public async Task Create_WithEmptyName_ShouldReturn422()
    {
        var request = new CreateProductRequest("", 5, 10m);

        var response = await _client.PostAsJsonAsync("/api/v1/products", request);

        response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
    }

    [Fact]
    public async Task Update_WithValidData_ShouldReturn200()
    {
        var createRequest = new CreateProductRequest("To Update", 10, 50m);
        var createResponse = await _client.PostAsJsonAsync("/api/v1/products", createRequest);
        var created = await createResponse.Content.ReadFromJsonAsync<ApiResponse<ProductResponse>>();

        var updateRequest = new UpdateProductRequest("Updated Product", 99, 199.90m);
        var response = await _client.PutAsJsonAsync($"/api/v1/products/{created!.Data!.Id}", updateRequest);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<ApiResponse<ProductResponse>>();
        body!.Success.Should().BeTrue();
        body.Data!.Name.Should().Be("Updated Product");
    }

    [Fact]
    public async Task Update_WithInvalidId_ShouldReturn404()
    {
        var request = new UpdateProductRequest("Updated Product", 99, 199.90m);

        var response = await _client.PutAsJsonAsync("/api/v1/products/99999", request);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Delete_WithValidId_ShouldReturn200()
    {
        var createRequest = new CreateProductRequest("To Delete", 10, 50m);
        var createResponse = await _client.PostAsJsonAsync("/api/v1/products", createRequest);
        var created = await createResponse.Content.ReadFromJsonAsync<ApiResponse<ProductResponse>>();
        var productId = created!.Data!.Id;

        var response = await _client.DeleteAsync($"/api/v1/products/{productId}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var getResponse = await _client.GetAsync($"/api/v1/products/{productId}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Delete_WithInvalidId_ShouldReturn404()
    {
        var response = await _client.DeleteAsync("/api/v1/products/99999");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetAll_WithSearchFilter_ShouldReturnFilteredResults()
    {
        var response = await _client.GetAsync("/api/v1/products?search=notebook");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<ApiResponse<PagedResponse<ProductResponse>>>();
        body!.Data!.Items.Should().OnlyContain(p => p.Name.Contains("Notebook", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task GetAll_WithSorting_ShouldReturnSortedResults()
    {
        var response = await _client.GetAsync("/api/v1/products?sortBy=value&order=asc&pageSize=50");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<ApiResponse<PagedResponse<ProductResponse>>>();
        var values = body!.Data!.Items.Select(p => p.Value).ToList();
        values.Should().BeInAscendingOrder();
    }
}
