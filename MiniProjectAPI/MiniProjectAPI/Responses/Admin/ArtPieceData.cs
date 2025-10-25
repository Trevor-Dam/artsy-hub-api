namespace ArtsyHubAPI.Responses
{
    public class ArtPieceData
    {
        private string _ArtUrl = string.Empty;
        public int Id { get; set; }
        public string Name { set; get; }
        public string Description { set; get; }
        public string Type { set; get; }
        public int ArtistId { get; set; }
        public string ArtistName { set; get; }
        public string ArtistSurname { set; get; }
        public string ArtUrl 
        {
            set
            {
                _ArtUrl = GetArtImageUrl(value);
            }
            get
            {
                return _ArtUrl;
            }
        }
        public bool IsAvailable { get; set; }
        public string Value { get; set; }
        private string GetArtImageUrl(string fileName)
        {
            return $"https://trevordam-001-site1.ktempurl.com/{fileName}";
        }
    }
}
