namespace CampusRoomFinder.Models
{
    public class Room
    {
        public int Id { get; set; }
        public string Number { get; set; } = default!;
        public int HostelId { get; set; }
        public Hostel? Hostel { get; set; }
    }
}
