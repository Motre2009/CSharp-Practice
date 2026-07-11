using System.Collections.Generic;

namespace GamesProject.Models;

public class City
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int CountryId { get; set; }
    public Country Country { get; set; }
    public List<Studio> Studios { get; set; }
}
