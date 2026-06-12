using System;
using UnitConversion.API.Converters;
using UnitConversion.API.Models;
using Xunit;

namespace UnitConversion.Tests
{
    public class TemperatureConverterTests
    {
        private readonly TemperatureConverter _converter = new();
        
        private readonly UnitDefinition _celsius = new("C", "Celsius", UnitCategory.Temperature);
        private readonly UnitDefinition _fahrenheit = new("F", "Fahrenheit", UnitCategory.Temperature);
        private readonly UnitDefinition _kelvin = new("K", "Kelvin", UnitCategory.Temperature);

        [Theory]
        [InlineData(0, 32)]
        [InlineData(100, 212)]
        [InlineData(-40, -40)]
        public void Convert_CelsiusToFahrenheit_ReturnsCorrectValue(double celsius, double expectedFahrenheit)
        {
            double result = _converter.Convert(celsius, _celsius, _fahrenheit);
            Assert.Equal(expectedFahrenheit, result, precision: 5);
        }

        [Theory]
        [InlineData(32, 0)]
        [InlineData(212, 100)]
        [InlineData(-40, -40)]
        public void Convert_FahrenheitToCelsius_ReturnsCorrectValue(double fahrenheit, double expectedCelsius)
        {
            double result = _converter.Convert(fahrenheit, _fahrenheit, _celsius);
            Assert.Equal(expectedCelsius, result, precision: 5);
        }

        [Theory]
        [InlineData(0, 273.15)]
        [InlineData(100, 373.15)]
        [InlineData(-273.15, 0)]
        public void Convert_CelsiusToKelvin_ReturnsCorrectValue(double celsius, double expectedKelvin)
        {
            double result = _converter.Convert(celsius, _celsius, _kelvin);
            Assert.Equal(expectedKelvin, result, precision: 5);
        }

        [Theory]
        [InlineData(0, -273.15)]
        [InlineData(373.15, 100)]
        public void Convert_KelvinToCelsius_ReturnsCorrectValue(double kelvin, double expectedCelsius)
        {
            double result = _converter.Convert(kelvin, _kelvin, _celsius);
            Assert.Equal(expectedCelsius, result, precision: 5);
        }

        [Fact]
        public void Convert_KelvinToFahrenheit_ReturnsCorrectValue()
        {
            double result = _converter.Convert(300, _kelvin, _fahrenheit);
            // 300 K = 26.85 °C = 80.33 °F
            Assert.Equal(80.33, result, precision: 2);
        }

        [Theory]
        [InlineData("C", -273.16)]
        [InlineData("F", -459.68)]
        [InlineData("K", -0.01)]
        public void Convert_BelowAbsoluteZero_ThrowsArgumentOutOfRangeException(string unitSymbol, double value)
        {
            var fromUnit = new UnitDefinition(unitSymbol, "Test", UnitCategory.Temperature);
            
            Assert.Throws<ArgumentOutOfRangeException>(() => _converter.Convert(value, fromUnit, _celsius));
        }
    }
}
