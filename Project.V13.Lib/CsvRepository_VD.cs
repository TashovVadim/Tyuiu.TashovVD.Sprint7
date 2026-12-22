using System.Globalization;
using System.Text;

namespace Project.V13.Lib;

/// <summary>Чтение и запись списка стран в CSV без сторонних библиотек.</summary>
public class CsvRepository_VD
{
    private static readonly string Header =
        "Name;Capital;Area;Population;IsDeveloped;MainNationality;Note";

    public List<Country_VD> Load(string path)
    {
        if (!File.Exists(path)) return new List<Country_VD>();

        var lines = File.ReadAllLines(path, Encoding.UTF8);
        var result = new List<Country_VD>();

        foreach (var line in lines.Skip(1))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var fields = ParseLine(line);
            if (fields.Count != 7) continue;

            if (!double.TryParse(fields[2], NumberStyles.Float, CultureInfo.InvariantCulture, out var area))
                continue;
            if (!long.TryParse(fields[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out var population))
                continue;

            result.Add(new Country_VD
            {
                Name = fields[0],
                Capital = fields[1],
                Area = area,
                Population = population,
                IsDeveloped = bool.TryParse(fields[4], out var developed) && developed,
                MainNationality = fields[5],
                Note = fields[6]
            });
        }

        return result;
    }

    public void Save(string path, IEnumerable<Country_VD> countries)
    {
        var lines = new List<string> { Header };
        lines.AddRange(countries.Select(country => string.Join(";",
            Escape(country.Name),
            Escape(country.Capital),
            country.Area.ToString(CultureInfo.InvariantCulture),
            country.Population.ToString(CultureInfo.InvariantCulture),
            country.IsDeveloped.ToString(),
            Escape(country.MainNationality),
            Escape(country.Note))));
        File.WriteAllLines(path, lines, new UTF8Encoding(true));
    }

    private static string Escape(string value)
    {
        value ??= "";
        if (value.Contains(';') || value.Contains('"') || value.Contains('\n') || value.Contains('\r'))
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        return value;
    }

    private static List<string> ParseLine(string line)
    {
        var fields = new List<string>();
        var current = new StringBuilder();
        var inQuotes = false;

        for (int i = 0; i < line.Length; i++)
        {
            char ch = line[i];
            if (ch == '"')
            {
                if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                {
                    current.Append('"');
                    i++;
                }
                else inQuotes = !inQuotes;
            }
            else if (ch == ';' && !inQuotes)
            {
                fields.Add(current.ToString());
                current.Clear();
            }
            else current.Append(ch);
        }

        fields.Add(current.ToString());
        return fields;
    }
}


