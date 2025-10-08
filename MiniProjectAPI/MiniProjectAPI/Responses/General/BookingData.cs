namespace ArtsyHubAPI.Responses
{
    public class BookingData
    {
        public int Id { get; set; }
        public ExhibitionData Exhibition { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string UserEmail { get; set; }
        public string UserSurname { get; set; }
        public string NumGuests { get; set; }
    }
}
