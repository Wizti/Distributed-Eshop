namespace SharedLib
{
    public record Money
    {
        public decimal Value { get; }

        public static Money Create(decimal value)
        {
            if(value < 0)
            {
                // Add return ?
                throw new ArgumentException("Value cannot be negative", nameof(value));
            }
            return new Money(value);
        }

        private Money(decimal value)
        {
            Value = value;
        }
        private Money() { }
    }
}
