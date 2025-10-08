namespace ArtsyHubAPI.Requests
{
    public class ExhibitionSchema
    {
        public string Name { get; set; }
        public string Category { get; set; } = string.Empty;
        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }
        public int Capacity { get; set; }
    }
}
