using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace CountryDirectory;

public partial class CountryWindow : Window
{
    private List<Country> _countries;
    private Country _oldCountry;
    private string[] _continents =
    {
        "Африка",
        "Азия",
        "Европа",
        "Северная Америка",
        "Южная Америка",
        "Австралия и Океания",
        "Антарктида"
    };

    public Country ResultCountry { get; private set; }

    public CountryWindow() : this(null, null)
    {
    }

    public CountryWindow(List<Country> countries, Country country = null)
    {
        InitializeComponent();
        _countries = countries ?? new List<Country>();
        _oldCountry = country;

        if (country != null)
        {
            WindowTitle.Text = "Изменение страны";
            NameBox.Text = country.Name;
            CapitalBox.Text = country.Capital;
            PopulationBox.Text = country.PopulationMillions.ToString();
            AreaBox.Text = country.AreaKm2.ToString();
            foreach (ComboBoxItem item in ContinentBox.Items)
            {
                if (item.Content.ToString() == country.Continent)
                    ContinentBox.SelectedItem = item;
            }
        }
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        string name = NameBox.Text.Trim();
        string capital = CapitalBox.Text.Trim();
        string continent = (ContinentBox.SelectedItem as ComboBoxItem)?.Content.ToString();

        if (name == "")
        {
            MessageBox.Show("Введите название страны.");
            return;
        }
        if (capital == "")
        {
            MessageBox.Show("Введите столицу.");
            return;
        }
        if (!_continents.Contains(continent))
        {
            MessageBox.Show("Выберите континент.");
            return;
        }

        decimal population;
        if (!decimal.TryParse(PopulationBox.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out population) && !decimal.TryParse(PopulationBox.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out population))
        {
            MessageBox.Show("Введите население числом больше нуля.");
            return;
        }
        if (population <= 0)
        {
            MessageBox.Show("Население должно быть больше нуля.");
            return;
        }

        int area;
        if (!int.TryParse(AreaBox.Text, out area) || area <= 0)
        {
            MessageBox.Show("Площадь должна быть целым числом больше нуля.");
            return;
        }

        foreach (Country country in _countries)
        {
            if (country != _oldCountry && country.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Страна с таким названием уже есть.");
                return;
            }
        }

        ResultCountry = new Country
        {
            Name = name,
            Capital = capital,
            Continent = continent,
            PopulationMillions = population,
            AreaKm2 = area
        };
        DialogResult = true;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }
}
