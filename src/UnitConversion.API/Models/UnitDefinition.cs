namespace UnitConversion.API.Models
{
    public class UnitDefinition
    {
        public string Symbol { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public UnitCategory Category { get; set; }
        
        /// <summary>
        /// For linear units, multiplying a value in this unit by this factor converts it to the base unit.
        /// E.g., for 'km' (base unit 'm'), FactorToBase is 1000.
        /// For 'cm' (base unit 'm'), FactorToBase is 0.01.
        /// </summary>
        public double FactorToBase { get; set; } = 1.0;
        
        public bool IsBaseUnit { get; set; } = false;

        public UnitDefinition() { }

        public UnitDefinition(string symbol, string name, UnitCategory category, double factorToBase = 1.0, bool isBaseUnit = false)
        {
            Symbol = symbol;
            Name = name;
            Category = category;
            FactorToBase = factorToBase;
            IsBaseUnit = isBaseUnit;
        }
    }
}
