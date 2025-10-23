namespace OrderService.Records
{
    public record OrderStatusOptions
    {
        public string Value { get; }

        private OrderStatusOptions(string value)
        {
            Value = value;
        }

        public static readonly OrderStatusOptions Pending = new("Pending");
        public static readonly OrderStatusOptions InProgress = new("InProgress");
        public static readonly OrderStatusOptions Sent = new("Sent");
        public static readonly OrderStatusOptions Done = new("Done");
        public static readonly OrderStatusOptions Cancelled = new("Cancelled");

        public static OrderStatusOptions FromString(string status)
        {
            return status switch
            {
                "Pending" => Pending,
                "InProgress" => InProgress,
                "Sent" => Sent,
                "Done" => Done,
                "Cancelled" => Cancelled                
            };
        }

        public static bool CheckIfValidStatus(string status)
        {
            if (status == "Pending" || status == "InProgress" || status == "Sent" || status == "Done" || status == "Cancelled")
            {
                return true;
            }
            else return false;
        }

        public override string ToString() => Value;
    }
}
