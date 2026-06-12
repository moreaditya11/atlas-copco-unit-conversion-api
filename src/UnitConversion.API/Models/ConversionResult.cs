namespace UnitConversion.API.Models
{
    public class ConversionResult
    {
        public double Value { get; set; }
        public string FromUnit { get; set; } = string.Empty;
        public string ToUnit { get; set; } = string.Empty;
        public double ConvertedValue { get; set; }
        public string Category { get; set; } = string.Empty;
        public string FormattedResult { get; set; } = string.Empty;

        public ConversionResult() { }

        public ConversionResult(double value, string fromUnit, string toUnit, double convertedValue, string category, string formattedResult)
        {
            Value = value;
            FromUnit = fromUnit;
            ToUnit = toUnit;
            ConvertedValue = convertedValue;
            Category = category;
            FormattedResult = formattedResult;
        }
    }
}
