namespace Project.V13.Lib
{
    public class CountryService_VD
    {
        public void Add(List<Country_VD> countries, Country_VD country)
        {
            Validate(country);
            countries.Add(country);
        }

        public void Update(List<Country_VD> countries, int index, Country_VD country)
        {
            if (index < 0 || index >= countries.Count)
                throw new ArgumentOutOfRangeException(nameof(index));
            Validate(country);
            countries[index] = country;
        }

        public void Delete(List<Country_VD> countries, int index)
        {
            if (index < 0 || index >= countries.Count)
                throw new ArgumentOutOfRangeException(nameof(index));
            countries.RemoveAt(index);
        }

        private static void Validate(Country_VD country)
        {
            ArgumentNullException.ThrowIfNull(country);
            if (string.IsNullOrWhiteSpace(country.Name))
                throw new ArgumentException("Введите название страны.");
            if (string.IsNullOrWhiteSpace(country.Capital))
                throw new ArgumentException("Введите столицу.");
            if (country.Area <= 0)
                throw new ArgumentException("Площадь должна быть больше нуля.");
            if (country.Population < 0)
                throw new ArgumentException("Население не может быть отрицательным.");
        }
    }
}
