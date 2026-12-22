namespace Project.V13.Lib;

/// <summary>Модель страны географического справочника.</summary>
public class Country_VD
{
    public string Name { get; set; } = "";
    public string Capital { get; set; } = "";
    public double Area { get; set; }
    public long Population { get; set; }
    public bool IsDeveloped { get; set; }
    public string MainNationality { get; set; } = "";
    public string Note { get; set; } = "";
}



