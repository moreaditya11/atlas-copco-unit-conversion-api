using System;
using System.Threading.Tasks;
using UnitConversion.API.Converters;
using UnitConversion.API.Repositories;
using UnitConversion.API.Services;
using Xunit;

namespace UnitConversion.Tests
{
    public class ConversionServiceTests
    {
        private readonly ConversionService _service;

        public ConversionServiceTests()
        {
            var repository = new InMemoryUnitRepository();
            var registry = new ConverterRegistry();
            _service = new ConversionService(repository, registry);
        }

        [Fact]
        public async Task ConvertAsync_ValidLengthConversion_ReturnsCorrectResult()
        {
            // Act
            var result = await _service.ConvertAsync(10, "m", "ft");

            // Assert
            Assert.NotNull(result);
            Assert.Equal("m", result.FromUnit);
            Assert.Equal("ft", result.ToUnit);
            Assert.Equal(10.0, result.Value);
            Assert.Equal(32.80839895013123, result.ConvertedValue, precision: 6);
            Assert.Equal("Length", result.Category);
            Assert.Equal("10 m = 32.8084 ft", result.FormattedResult);
        }

        [Fact]
        public async Task ConvertAsync_ValidTemperatureConversion_ReturnsCorrectResult()
        {
            // Act
            var result = await _service.ConvertAsync(100, "C", "F");

            // Assert
            Assert.NotNull(result);
            Assert.Equal("C", result.FromUnit);
            Assert.Equal("F", result.ToUnit);
            Assert.Equal(100.0, result.Value);
            Assert.Equal(212.0, result.ConvertedValue);
            Assert.Equal("Temperature", result.Category);
            Assert.Equal("100 °C = 212 °F", result.FormattedResult);
        }

        [Fact]
        public async Task ConvertAsync_UnsupportedSourceUnit_ThrowsArgumentException()
        {
            // Act & Assert
            var ex = await Assert.ThrowsAsync<ArgumentException>(() => _service.ConvertAsync(10, "unsupported_unit", "m"));
            Assert.Contains("Source unit 'unsupported_unit' is not supported.", ex.Message);
        }

        [Fact]
        public async Task ConvertAsync_UnsupportedTargetUnit_ThrowsArgumentException()
        {
            // Act & Assert
            var ex = await Assert.ThrowsAsync<ArgumentException>(() => _service.ConvertAsync(10, "m", "unsupported_unit"));
            Assert.Contains("Target unit 'unsupported_unit' is not supported.", ex.Message);
        }

        [Fact]
        public async Task ConvertAsync_MismatchedCategories_ThrowsArgumentException()
        {
            // Act & Assert
            var ex = await Assert.ThrowsAsync<ArgumentException>(() => _service.ConvertAsync(10, "m", "kg"));
            Assert.Contains("Cannot convert between different categories", ex.Message);
        }

        [Theory]
        [InlineData("", "m")]
        [InlineData("m", "")]
        [InlineData(null, "m")]
        [InlineData("m", null)]
        public async Task ConvertAsync_EmptySymbols_ThrowsArgumentException(string from, string to)
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _service.ConvertAsync(10, from, to));
        }
    }
}
