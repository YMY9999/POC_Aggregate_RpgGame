namespace RpgGame.Api.Requests
{
    public class PickUpItemRequest
    {
        public string ItemName { get; set; } = string.Empty;
        public decimal ItemWeight { get; set; }
    }
}
