namespace ArtsyHubAPI.Requests
{
    public class ArtistSchema
    {
        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string Bio { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Race { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public string Style { get; set; } = string.Empty;
    }
}
