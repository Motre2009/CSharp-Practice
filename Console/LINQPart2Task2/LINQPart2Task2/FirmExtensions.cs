namespace LINQPart2Task2;

static class FirmExtensions
{
    public static IEnumerable<Firm> GetFirmsFoundedBefore(this IEnumerable<Firm> firms, DateTime date)
    {
        return firms.Where(f => f.FoundationDate < date);
    }
}
