using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using UnitConversionApi.Models;

namespace UnitConversionApi.Tests;

public class ConvertControllerIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ConvertControllerIntegrationTests(WebApplicationFactory<Program> factory)
        => _client = factory.CreateClient();

    [Fact]
    public async Task Post_Convert_ValidRequest_Returns200WithResult()
    {
        var request = new ConversionRequest(100, "C", "F");

        var response = await _client.PostAsJsonAsync("/api/convert", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<ConversionResponse>();
        result.Should().NotBeNull();
        result!.ConvertedValue.Should().BeApproximately(212, precision: 0.001);
    }

    [Fact]
    public async Task Post_Convert_UnknownUnit_Returns400()
    {
        var request = new ConversionRequest(1, "unknown", "m");

        var response = await _client.PostAsJsonAsync("/api/convert", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Post_Convert_MismatchedCategories_Returns400()
    {
        var request = new ConversionRequest(1, "m", "kg");

        var response = await _client.PostAsJsonAsync("/api/convert", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Get_Units_Returns200WithUnits()
    {
        var response = await _client.GetAsync("/api/convert/units");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var units = await response.Content.ReadFromJsonAsync<List<UnitInfo>>();
        units.Should().NotBeEmpty();
    }

    [Fact]
    public async Task Get_Units_WithCategoryFilter_ReturnsFilteredUnits()
    {
        var response = await _client.GetAsync("/api/convert/units?category=Length");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var units = await response.Content.ReadFromJsonAsync<List<UnitInfo>>();
        units.Should().NotBeEmpty();
        units!.Should().AllSatisfy(u => u.Category.Should().Be("Length"));
    }

    [Fact]
    public async Task Get_Categories_Returns200WithCategories()
    {
        var response = await _client.GetAsync("/api/convert/categories");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var categories = await response.Content.ReadFromJsonAsync<List<string>>();
        categories.Should().Contain("Temperature");
    }
}
