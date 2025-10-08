using HttpMultipartParser;

namespace ArtsyHubAPI.Requests
{
    public class ArtPieceSchema
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Type { get; set; }
        public decimal Value { get; set; }
        public int Artist { get; set; }
        public IFormFile Artifact { get; set; }
        public bool IsAvailable { get; set; }
    }
}
