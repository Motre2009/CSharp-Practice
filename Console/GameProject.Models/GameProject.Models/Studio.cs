namespace GamesProject.Models;

public class Studio
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int CityId { get; set; }
    public City City { get; set; }
    public List<Game> Games { get; set; }
}
