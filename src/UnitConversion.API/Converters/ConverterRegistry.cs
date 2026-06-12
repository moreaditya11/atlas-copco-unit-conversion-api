using System;
using System.Collections.Generic;
using UnitConversion.API.Models;

namespace UnitConversion.API.Converters
{
    public class ConverterRegistry
    {
        private readonly Dictionary<UnitCategory, IUnitConverter> _converters = new();

        public ConverterRegistry()
        {
            // Register default converters
            var linearConverter = new LinearUnitConverter();
            var temperatureConverter = new TemperatureConverter();

            _converters[UnitCategory.Length] = linearConverter;
            _converters[UnitCategory.WeightOrMass] = linearConverter;
            _converters[UnitCategory.Volume] = linearConverter;
            _converters[UnitCategory.Area] = linearConverter;
            
            _converters[UnitCategory.Temperature] = temperatureConverter;
        }

        public IUnitConverter GetConverter(UnitCategory category)
        {
            if (_converters.TryGetValue(category, out var converter))
            {
                return converter;
            }

            throw new NotSupportedException($"No converter registered for category '{category}'.");
        }

        public void RegisterConverter(UnitCategory category, IUnitConverter converter)
        {
            _converters[category] = converter ?? throw new ArgumentNullException(nameof(converter));
        }
    }
}
