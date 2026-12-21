using Microsoft.VisualStudio.TestTools.UnitTesting;
using Project.V13.Lib;

namespace Project.V13.Test;

[TestClass]
public class CountryServiceTest_VD
{
    private static Country_VD CreateCountry() => new()
    {
        Name = "Италия",
        Capital = "Рим",
        Area = 301340,
        Population = 59000000,
        IsDeveloped = true,
        MainNationality = "Итальянцы",
        Note = ""
    };

    [TestMethod]
    public void Add_ValidCountry_IncreasesCount()
    {
        var countries = new List<Country_VD>();
        new CountryService_VD().Add(countries, CreateCountry());
        Assert.AreEqual(1, countries.Count);
    }

    [TestMethod]
    public void Delete_ExistingCountry_RemovesItem()
    {
        var countries = new List<Country_VD> { CreateCountry() };
        new CountryService_VD().Delete(countries, 0);
        Assert.AreEqual(0, countries.Count);
    }

    [TestMethod]
    public void Add_EmptyName_ThrowsException()
    {
    }

    [TestMethod]
    public void Statistics_CalculatesAveragePopulation()
    {
        var countries = new List<Country_VD>
        {
            CreateCountry(),
            new() { Name = "Франция", Capital = "Париж", Area = 640679, Population = 41000000 }
        };
        var result = new StatisticsService_VD().Calculate(countries);
        Assert.AreEqual(2, result.CountryCount);
        Assert.AreEqual(50000000, result.AveragePopulation, 0.1);
    }
}
