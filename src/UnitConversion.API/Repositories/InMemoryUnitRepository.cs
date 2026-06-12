using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnitConversion.API.Models;

namespace UnitConversion.API.Repositories
{
    public class InMemoryUnitRepository : IUnitRepository
    {
        private readonly Dictionary<string, UnitDefinition> _unitsBySymbol;

        public InMemoryUnitRepository()
        {
            var units = new List<UnitDefinition>
            {
                // ==================== LENGTH (Base: m) ====================
                new UnitDefinition("m", "Meter", UnitCategory.Length, 1.0, isBaseUnit: true),
                new UnitDefinition("km", "Kilometer", UnitCategory.Length, 1000.0),
                new UnitDefinition("cm", "Centimeter", UnitCategory.Length, 0.01),
                new UnitDefinition("mm", "Millimeter", UnitCategory.Length, 0.001),
                new UnitDefinition("mi", "Mile", UnitCategory.Length, 1609.344),
                new UnitDefinition("yd", "Yard", UnitCategory.Length, 0.9144),
                new UnitDefinition("ft", "Foot", UnitCategory.Length, 0.3048),
                new UnitDefinition("in", "Inch", UnitCategory.Length, 0.0254),

                // ==================== WEIGHT/MASS (Base: kg) ====================
                new UnitDefinition("kg", "Kilogram", UnitCategory.WeightOrMass, 1.0, isBaseUnit: true),
                new UnitDefinition("g", "Gram", UnitCategory.WeightOrMass, 0.001),
                new UnitDefinition("mg", "Milligram", UnitCategory.WeightOrMass, 0.000001),
                new UnitDefinition("lb", "Pound", UnitCategory.WeightOrMass, 0.45359237),
                new UnitDefinition("oz", "Ounce", UnitCategory.WeightOrMass, 0.028349523),
                new UnitDefinition("st", "Stone", UnitCategory.WeightOrMass, 6.35029318),

                // ==================== TEMPERATURE (Base: C) ====================
                // Note: Temperature conversions are non-linear, so FactorToBase is not directly used by the converter,
                // but we keep Celsius as base for consistency.
                new UnitDefinition("C", "Celsius", UnitCategory.Temperature, 1.0, isBaseUnit: true),
                new UnitDefinition("F", "Fahrenheit", UnitCategory.Temperature, 1.0),
                new UnitDefinition("K", "Kelvin", UnitCategory.Temperature, 1.0),

                // ==================== VOLUME (Base: L) ====================
                new UnitDefinition("L", "Liter", UnitCategory.Volume, 1.0, isBaseUnit: true),
                new UnitDefinition("mL", "Milliliter", UnitCategory.Volume, 0.001),
                new UnitDefinition("gal", "Gallon (US)", UnitCategory.Volume, 3.785411784),
                new UnitDefinition("qt", "Quart (US)", UnitCategory.Volume, 0.946352946),
                new UnitDefinition("pt", "Pint (US)", UnitCategory.Volume, 0.473176473),
                new UnitDefinition("cup", "Cup (US)", UnitCategory.Volume, 0.236588236),

                // ==================== AREA (Base: m2) ====================
                new UnitDefinition("m2", "Square Meter", UnitCategory.Area, 1.0, isBaseUnit: true),
                new UnitDefinition("km2", "Square Kilometer", UnitCategory.Area, 1000000.0),
                new UnitDefinition("ft2", "Square Foot", UnitCategory.Area, 0.09290304),
                new UnitDefinition("ac", "Acre", UnitCategory.Area, 4046.8564224),
                new UnitDefinition("ha", "Hectare", UnitCategory.Area, 10000.0)
            };

            // Index units by symbol with case-insensitive comparer
            _unitsBySymbol = units.ToDictionary(
                u => u.Symbol,
                u => u,
                StringComparer.OrdinalIgnoreCase
            );
        }

        public Task<UnitDefinition?> GetBySymbolAsync(string symbol)
        {
            if (string.IsNullOrWhiteSpace(symbol))
            {
                return Task.FromResult<UnitDefinition?>(null);
            }

            _unitsBySymbol.TryGetValue(symbol.Trim(), out var unit);
            return Task.FromResult(unit);
        }

        public Task<IEnumerable<UnitDefinition>> GetAllAsync()
        {
            return Task.FromResult<IEnumerable<UnitDefinition>>(_unitsBySymbol.Values);
        }

        public Task<IEnumerable<UnitDefinition>> GetByCategoryAsync(UnitCategory category)
        {
            var matched = _unitsBySymbol.Values.Where(u => u.Category == category);
            return Task.FromResult(matched);
        }

        public Task<IEnumerable<UnitCategory>> GetCategoriesAsync()
        {
            var categories = Enum.GetValues(typeof(UnitCategory)).Cast<UnitCategory>();
            return Task.FromResult(categories);
        }
    }
}
