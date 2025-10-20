namespace OrderService.Records
{
    public record StockStatusOptions
    {
        public string Value { get; }

        private StockStatusOptions(string value)
        {
            Value = value;
        }

        public static readonly StockStatusOptions Available = new("Available");
        public static readonly StockStatusOptions OutOfStock = new("OutOfStock");

        public static StockStatusOptions FromString(string status)
        {
            return status switch
            {
                "Available" => Available,
                "OutOfStock" => OutOfStock,
  
                _ => throw new ArgumentException($"Invalid stock status: {status}", nameof(status)),
            };
        }

        public override string ToString() => Value;
    }
}
