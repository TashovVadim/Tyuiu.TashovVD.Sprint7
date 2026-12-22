namespace Project.V13.Lib;

public class StatisticsService_VD
{
    public CountryStatistics_VD Calculate(IReadOnlyCollection<Country_VD> countries)
    {
        if (countries.Count == 0)
            return new CountryStatistics_VD();

        return new CountryStatistics_VD
        {
            CountryCount = countries.Count,
            AveragePopulation = countries.Average(c => c.Population),
            MinArea = countries.Min(c => c.Area),
            MaxArea = countries.Max(c => c.Area),
            TotalArea = countries.Sum(c => c.Area)
        };
    }
}


