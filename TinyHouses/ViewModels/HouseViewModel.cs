using TinyHouses.Models;
namespace TinyHouses.ViewModels;

public class HouseViewModel
{
    public TinyHouse House { get; set; }
    public List<Reservation> Reservations { get; set; }
    public User? Host { get; set; }
    public IEnumerable<Comment> Comments { get; set; }
    public Dictionary<int, CommentAnswer> CommentAnswers { get; set; }
}

