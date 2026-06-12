using System;
using System.Threading.Tasks;
using UnitConversion.API.Converters;
using UnitConversion.API.Models;
using UnitConversion.API.Repositories;

namespace UnitConversion.API.Services
{
    public class ConversionService : IConversionService
    {
        private readonly IUnitRepository _unitRepository;
        private readonly ConverterRegistry _converterRegistry;

        public ConversionService(IUnitRepository unitRepository, ConverterRegistry converterRegistry)
        {
            _unitRepository = unitRepository ?? throw new ArgumentNullException(nameof(unitRepository));
            _converterRegistry = converterRegistry ?? throw new ArgumentNullException(nameof(converterRegistry));
        }

        public async Task<ConversionResult> ConvertAsync(double value, string fromSymbol, string toSymbol)
        {
            if (string.IsNullOrWhiteSpace(fromSymbol))
                throw new ArgumentException("Source unit symbol cannot be empty.", nameof(fromSymbol));
            if (string.IsNullOrWhiteSpace(toSymbol))
                throw new ArgumentException("Target unit symbol cannot be empty.", nameof(toSymbol));

            // Fetch unit definitions from the repository
            var fromUnit = await _unitRepository.GetBySymbolAsync(fromSymbol);
            if (fromUnit == null)
            {
                throw new ArgumentException($"Source unit '{fromSymbol}' is not supported.");
            }

            var toUnit = await _unitRepository.GetBySymbolAsync(toSymbol);
            if (toUnit == null)
            {
                throw new ArgumentException($"Target unit '{toSymbol}' is not supported.");
            }

            // Validate categories match
            if (fromUnit.Category != toUnit.Category)
            {
                throw new ArgumentException($"Cannot convert between different categories: '{fromSymbol}' is {fromUnit.Category} and '{toSymbol}' is {toUnit.Category}.");
            }

            // Retrieve the appropriate converter strategy
            var converter = _converterRegistry.GetConverter(fromUnit.Category);

            // Execute the conversion
            double convertedValue = converter.Convert(value, fromUnit, toUnit);

            // Format the result cleanly
            string formattedResult = FormatResult(value, fromUnit, toUnit, convertedValue);

            return new ConversionResult
            {
                Value = value,
                FromUnit = fromUnit.Symbol,
                ToUnit = toUnit.Symbol,
                ConvertedValue = convertedValue,
                Category = fromUnit.Category.ToString(),
                FormattedResult = formattedResult
            };
        }

        private static string FormatResult(double value, UnitDefinition fromUnit, UnitDefinition toUnit, double convertedValue)
        {
            // E.g., "10 m = 32.8084 ft" or "32 °C = 89.6 °F"
            string fromSymbol = GetFormattedSymbol(fromUnit);
            string toSymbol = GetFormattedSymbol(toUnit);

            // Use "G" format for inputs to avoid trailing zeros and keep standard notation.
            // For converted values, round to 4 decimal places for display purposes if fractional.
            string formattedConverted = convertedValue.ToString("0.####");
            return $"{value:G} {fromSymbol} = {formattedConverted} {toSymbol}";
        }

        private static string GetFormattedSymbol(UnitDefinition unit)
        {
            if (unit.Category == UnitCategory.Temperature)
            {
                // Format temperature symbol as °C or °F, but for Kelvin just K
                return unit.Symbol.ToUpperInvariant() == "K" ? "K" : $"°{unit.Symbol}";
            }
            return unit.Symbol;
        }
    }
}
