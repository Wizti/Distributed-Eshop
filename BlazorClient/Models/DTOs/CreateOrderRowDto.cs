namespace BlazorClient.Models.DTOs
{
    internal class CreateOrderRowDto
    {
        public string ArtNumber { get; set; } = string.Empty;
        public int Amount { get; set; }
    }
}