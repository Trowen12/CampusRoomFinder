using System.Collections.Generic;
namespace CampusRoomFinder.Models
{
    public class Hostel
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public ICollection<Room> Rooms { get; set; } = new List<Room>();
    }
}
