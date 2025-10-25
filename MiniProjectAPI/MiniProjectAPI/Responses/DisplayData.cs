namespace ArtsyHubAPI.Responses
{
    public class DisplayData
    {
        public int ArtPieceId { get; set; }
        public int ExhibitionId { get; set; }
        public string Status { get; set; }
        public bool IsSetup { get; set; }
        public bool IsRemoved { get; set; }

        public string ExhibitionName { get; set; }
        public DateTime ExhibitionStartTime { get; set; }
        public DateTime ExhibitionEndTime { get; set; }
        public int ArtistId { get; set; }
        public string ArtPieceCategory { get; set; }
        public string ArtPieceName { get; set; } 
        public string ArtistName { get; set; }
        public string ArtistSurname { get; set; }
        public string ArtUrl { get; set; }
    }
}
