using System.Net;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using UnitConversion.API.Models;
using Xunit;

namespace UnitConversion.Tests
{
    public class IntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public IntegrationTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Convert_ValidLengthRequest_Returns200AndCorrectJson()
        {
            // Arrange
            var client = _factory.CreateClient();

            // Act
            var response = await client.GetAsync("/api/conversions/convert?value=100&from=m&to=cm");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            
            var result = await response.Content.ReadFromJsonAsync<ConversionResult>();
            Assert.NotNull(result);
            Assert.Equal(100.0, result.Value);
            Assert.Equal("m", result.FromUnit);
            Assert.Equal("cm", result.ToUnit);
            Assert.Equal(10000.0, result.ConvertedValue);
            Assert.Equal("Length", result.Category);
            Assert.Equal("100 m = 10000 cm", result.FormattedResult);
        }

        [Fact]
        public async Task Convert_ValidTempRequest_Returns200AndCorrectJson()
        {
            // Arrange
            var client = _factory.CreateClient();

            // Act
            var response = await client.GetAsync("/api/conversions/convert?value=32&from=F&to=C");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            
            var result = await response.Content.ReadFromJsonAsync<ConversionResult>();
            Assert.NotNull(result);
            Assert.Equal(32.0, result.Value);
            Assert.Equal("F", result.FromUnit);
            Assert.Equal("C", result.ToUnit);
            Assert.Equal(0.0, result.ConvertedValue);
            Assert.Equal("Temperature", result.Category);
            Assert.Equal("32 °F = 0 °C", result.FormattedResult);
        }

        [Fact]
        public async Task Convert_MismatchedCategories_Returns400BadRequest()
        {
            // Arrange
            var client = _factory.CreateClient();

            // Act
            var response = await client.GetAsync("/api/conversions/convert?value=10&from=m&to=kg");

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task Convert_BelowAbsoluteZero_Returns400BadRequest()
        {
            // Arrange
            var client = _factory.CreateClient();

            // Act
            var response = await client.GetAsync("/api/conversions/convert?value=-500&from=F&to=C");

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task GetCategories_ReturnsList()
        {
            // Arrange
            var client = _factory.CreateClient();

            // Act
            var response = await client.GetAsync("/api/conversions/categories");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var categories = await response.Content.ReadFromJsonAsync<string[]>();
            Assert.NotNull(categories);
            Assert.Contains("Length", categories);
            Assert.Contains("WeightOrMass", categories);
            Assert.Contains("Temperature", categories);
        }

        [Fact]
        public async Task GetUnits_ReturnsGroupedUnits()
        {
            // Arrange
            var client = _factory.CreateClient();

            // Act
            var response = await client.GetAsync("/api/conversions/units");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var content = await response.Content.ReadAsStringAsync();
            Assert.Contains("Length", content);
            Assert.Contains("WeightOrMass", content);
            Assert.Contains("Temperature", content);
        }
    }
}
