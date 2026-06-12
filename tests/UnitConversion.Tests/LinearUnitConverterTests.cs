using System;
using UnitConversion.API.Converters;
using UnitConversion.API.Models;
using Xunit;

namespace UnitConversion.Tests
{
    public class LinearUnitConverterTests
    {
        private readonly LinearUnitConverter _converter = new();

        [Fact]
        public void Convert_MetersToFeet_ReturnsCorrectValue()
        {
            // Arrange
            var meters = new UnitDefinition("m", "Meter", UnitCategory.Length, 1.0, isBaseUnit: true);
            var feet = new UnitDefinition("ft", "Foot", UnitCategory.Length, 0.3048);

            // Act
            double result = _converter.Convert(10, meters, feet);

            // Assert
            Assert.Equal(32.80839895013123, result, precision: 10);
        }

        [Fact]
        public void Convert_FeetToMeters_ReturnsCorrectValue()
        {
            // Arrange
            var feet = new UnitDefinition("ft", "Foot", UnitCategory.Length, 0.3048);
            var meters = new UnitDefinition("m", "Meter", UnitCategory.Length, 1.0, isBaseUnit: true);

            // Act
            double result = _converter.Convert(32.80839895, feet, meters);

            // Assert
            Assert.Equal(10, result, precision: 5);
        }

        [Fact]
        public void Convert_DifferentCategories_ThrowsArgumentException()
        {
            // Arrange
            var meters = new UnitDefinition("m", "Meter", UnitCategory.Length, 1.0, isBaseUnit: true);
            var kilograms = new UnitDefinition("kg", "Kilogram", UnitCategory.WeightOrMass, 1.0, isBaseUnit: true);

            // Act & Assert
            Assert.Throws<ArgumentException>(() => _converter.Convert(10, meters, kilograms));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Convert_InvalidFactorSource_ThrowsArgumentException(double invalidFactor)
        {
            // Arrange
            var badUnit = new UnitDefinition("bad", "Bad", UnitCategory.Length, invalidFactor);
            var meters = new UnitDefinition("m", "Meter", UnitCategory.Length, 1.0, isBaseUnit: true);

            // Act & Assert
            Assert.Throws<ArgumentException>(() => _converter.Convert(10, badUnit, meters));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Convert_InvalidFactorTarget_ThrowsArgumentException(double invalidFactor)
        {
            // Arrange
            var meters = new UnitDefinition("m", "Meter", UnitCategory.Length, 1.0, isBaseUnit: true);
            var badUnit = new UnitDefinition("bad", "Bad", UnitCategory.Length, invalidFactor);

            // Act & Assert
            Assert.Throws<ArgumentException>(() => _converter.Convert(10, meters, badUnit));
        }
    }
}
