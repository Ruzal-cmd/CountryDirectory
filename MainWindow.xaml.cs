using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace CountryDirectory;

public partial class MainWindow : Window
{
    public ObservableCollection<CountryItemViewModel> Countries { get; set; } = new();
    public ICollectionView CountriesView { get; set; }
    public string[] Continents { get; set; } = new string[]
    {
        "Африка",
        "Азия",
        "Европа",
        "Северная Америка",
        "Южная Америка",
        "Австралия и Океания",
        "Антарктида"
    };

    public MainWindow()
    {
        InitializeComponent();
        CountriesView = CollectionViewSource.GetDefaultView(Countries);
        CountriesView.Filter = FilterCountry;
        DataContext = this;
        Countries.CollectionChanged += Countries_CollectionChanged;
        UpdateCounter();
    }

    private void Countries_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
    {
        CountriesView.Refresh();
        UpdateCounter();
    }

    private bool FilterCountry(object obj)
    {
        CountryItemViewModel item = obj as CountryItemViewModel;
        if (item == null)
            return false;
        if (item.IsEditing && item.IsNew)
            return true;

        string search = SearchBox.Text.Trim();
        if (search != "" && !item.Name.Contains(search, StringComparison.OrdinalIgnoreCase) && !item.Capital.Contains(search, StringComparison.OrdinalIgnoreCase))
            return false;

        string continent = (ContinentFilter.SelectedItem as ComboBoxItem)?.Content.ToString();
        if (continent != null && continent != "Все континенты" && item.Continent != continent)
            return false;

        string minText = MinPopulationBox.Text.Trim();
        if (minText != "")
        {
            decimal minPopulation;
            if (TryReadDecimal(minText, out minPopulation) && minPopulation > 0 && item.Country.PopulationMillions < minPopulation)
                return false;
        }

        return true;
    }

    private void Filter_Changed(object sender, EventArgs e)
    {
        if (CountriesView != null)
        {
            CountriesView.Refresh();
            UpdateCounter();
        }
    }

    private void UpdateCounter()
    {
        if (CountText == null || CountriesView == null)
            return;

        int shown = CountriesView.Cast<object>().Count();
        int total = Countries.Count;
        CountText.Text = "Показано " + shown + " из " + total + " " + GetCountryWord(total);
    }

    private string GetCountryWord(int number)
    {
        int lastTwo = number % 100;
        int last = number % 10;
        if (last == 1 && lastTwo != 11)
            return "страна";
        if (last >= 2 && last <= 4 && (lastTwo < 12 || lastTwo > 14))
            return "страны";
        return "стран";
    }

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        CountryItemViewModel item = new CountryItemViewModel(new Country(), true);
        Countries.Add(item);
        CountryList.SelectedItem = item;
        CountryList.ScrollIntoView(item);
    }

    private void EditSelected_Click(object sender, RoutedEventArgs e)
    {
        CountryItemViewModel item = CountryList.SelectedItem as CountryItemViewModel;
        if (item == null)
        {
            MessageBox.Show("Сначала выберите страну.", "Справочник стран", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        item.BeginEdit();
        CountryList.ScrollIntoView(item);
    }

    private CountryItemViewModel GetItemFromSender(object sender)
    {
        FrameworkElement element = sender as FrameworkElement;
        if (element != null && element.Tag is CountryItemViewModel)
            return element.Tag as CountryItemViewModel;
        return null;
    }

    private void EditCard_Click(object sender, RoutedEventArgs e)
    {
        CountryItemViewModel item = GetItemFromSender(sender);
        if (item == null)
            return;
        CountryList.SelectedItem = item;
        item.BeginEdit();
    }

    private void SaveCard_Click(object sender, RoutedEventArgs e)
    {
        CountryItemViewModel item = GetItemFromSender(sender);
        if (item == null)
            return;

        string name = item.DraftName.Trim();
        string capital = item.DraftCapital.Trim();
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
        if (!Continents.Contains(item.DraftContinent))
        {
            MessageBox.Show("Выберите континент из списка.");
            return;
        }

        decimal population;
        if (!TryReadDecimal(item.DraftPopulationMillions, out population) || population <= 0)
        {
            MessageBox.Show("Введите население больше нуля.");
            return;
        }

        int area;
        if (!int.TryParse(item.DraftAreaKm2, NumberStyles.Integer, CultureInfo.CurrentCulture, out area) || area <= 0)
        {
            MessageBox.Show("Введите площадь целым числом больше нуля.");
            return;
        }

        foreach (CountryItemViewModel country in Countries)
        {
            if (country != item && country.Name.Trim().Equals(name, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Страна с таким названием уже есть.");
                return;
            }
        }

        item.Country.Name = name;
        item.Country.Capital = capital;
        item.Country.Continent = item.DraftContinent;
        item.Country.PopulationMillions = population;
        item.Country.AreaKm2 = area;
        item.IsNew = false;
        item.IsEditing = false;
        item.UpdateView();
        CountriesView.Refresh();
        UpdateCounter();
    }

    private void CancelCard_Click(object sender, RoutedEventArgs e)
    {
        CountryItemViewModel item = GetItemFromSender(sender);
        if (item == null)
            return;
        if (item.IsNew)
            Countries.Remove(item);
        else
            item.CancelEdit();
    }

    private void DeleteSelected_Click(object sender, RoutedEventArgs e)
    {
        CountryItemViewModel item = CountryList.SelectedItem as CountryItemViewModel;
        DeleteCountry(item);
    }

    private void DeleteCard_Click(object sender, RoutedEventArgs e)
    {
        DeleteCountry(GetItemFromSender(sender));
    }

    private void DeleteCountry(CountryItemViewModel item)
    {
        if (item == null)
        {
            MessageBox.Show("Сначала выберите страну.");
            return;
        }

        MessageBoxResult result = MessageBox.Show("Удалить страну «" + item.Name + "»?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (result == MessageBoxResult.Yes)
            Countries.Remove(item);
    }

    private void DuplicateSelected_Click(object sender, RoutedEventArgs e)
    {
        CountryItemViewModel item = CountryList.SelectedItem as CountryItemViewModel;
        DuplicateCountry(item);
    }

    private void DuplicateCard_Click(object sender, RoutedEventArgs e)
    {
        DuplicateCountry(GetItemFromSender(sender));
    }

    private void DuplicateCountry(CountryItemViewModel item)
    {
        if (item == null)
        {
            MessageBox.Show("Сначала выберите страну.");
            return;
        }

        string newName = item.Name + " копия";
        int number = 2;
        while (Countries.Any(c => c.Name.Equals(newName, StringComparison.OrdinalIgnoreCase)))
        {
            newName = item.Name + " копия " + number;
            number++;
        }

        Country copy = new Country
        {
            Name = newName,
            Capital = item.Capital,
            Continent = item.Continent,
            PopulationMillions = item.Country.PopulationMillions,
            AreaKm2 = item.Country.AreaKm2
        };
        CountryItemViewModel newItem = new CountryItemViewModel(copy);
        newItem.IsEditing = false;
        newItem.IsNew = false;
        Countries.Add(newItem);
        CountryList.SelectedItem = newItem;
        CountryList.ScrollIntoView(newItem);
    }

    private void TestData_Click(object sender, RoutedEventArgs e)
    {
        SearchBox.Clear();
        MinPopulationBox.Clear();
        ContinentFilter.SelectedIndex = 0;
        Countries.Clear();
        AddSample("Россия", "Москва", "Европа", 146.2m, 17098246);
        AddSample("Китай", "Пекин", "Азия", 1410m, 9596961);
        AddSample("Индия", "Нью-Дели", "Азия", 1428m, 3287263);
        AddSample("Германия", "Берлин", "Европа", 84.4m, 357592);
        AddSample("Франция", "Париж", "Европа", 68.2m, 551695);
        AddSample("Бразилия", "Бразилиа", "Южная Америка", 216.4m, 8515767);
        AddSample("Канада", "Оттава", "Северная Америка", 40.1m, 9984670);
        AddSample("Египет", "Каир", "Африка", 112.7m, 1002450);
        AddSample("Австралия", "Канберра", "Австралия и Океания", 26.6m, 7692024);
        AddSample("Япония", "Токио", "Азия", 123.3m, 377975);
    }

    private void AddSample(string name, string capital, string continent, decimal population, int area)
    {
        Country country = new Country
        {
            Name = name,
            Capital = capital,
            Continent = continent,
            PopulationMillions = population,
            AreaKm2 = area
        };
        CountryItemViewModel item = new CountryItemViewModel(country);
        item.IsEditing = false;
        item.IsNew = false;
        Countries.Add(item);
    }

    private void SaveJson_Click(object sender, RoutedEventArgs e)
    {
        if (Countries.Any(c => c.IsEditing))
        {
            MessageBox.Show("Сначала сохраните или отмените редактирование карточек.");
            return;
        }

        SaveFileDialog dialog = new SaveFileDialog
        {
            Filter = "JSON файлы (*.json)|*.json",
            DefaultExt = ".json",
            FileName = "countries.json"
        };
        if (dialog.ShowDialog() != true)
            return;

        try
        {
            List<Country> list = Countries.Select(c => c.Country).ToList();
            string json = JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(dialog.FileName, json);
            MessageBox.Show("Список сохранён.");
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось сохранить файл: " + ex.Message);
        }
    }

    private void LoadJson_Click(object sender, RoutedEventArgs e)
    {
        OpenFileDialog dialog = new OpenFileDialog
        {
            Filter = "JSON файлы (*.json)|*.json"
        };
        if (dialog.ShowDialog() != true)
            return;

        try
        {
            string json = File.ReadAllText(dialog.FileName);
            List<Country> list = JsonSerializer.Deserialize<List<Country>>(json);
            if (list == null)
                throw new Exception("В файле нет списка стран.");

            HashSet<string> names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (Country country in list)
            {
                if (country == null || string.IsNullOrWhiteSpace(country.Name) || string.IsNullOrWhiteSpace(country.Capital) || !Continents.Contains(country.Continent) || country.PopulationMillions <= 0 || country.AreaKm2 <= 0)
                    throw new Exception("В файле найдена запись с неправильными данными.");
                if (!names.Add(country.Name.Trim()))
                    throw new Exception("В файле есть страны с одинаковыми названиями.");
            }

            Countries.Clear();
            foreach (Country country in list)
                AddLoadedCountry(country);
            MessageBox.Show("Список загружен.");
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось загрузить файл: " + ex.Message);
        }
    }

    private void AddLoadedCountry(Country country)
    {
        CountryItemViewModel item = new CountryItemViewModel(country);
        item.IsEditing = false;
        item.IsNew = false;
        Countries.Add(item);
    }

    private void ImportCsv_Click(object sender, RoutedEventArgs e)
    {
        OpenFileDialog dialog = new OpenFileDialog
        {
            Filter = "CSV файлы (*.csv)|*.csv"
        };
        if (dialog.ShowDialog() != true)
            return;

        try
        {
            string[] lines = File.ReadAllLines(dialog.FileName);
            List<Country> imported = new List<Country>();
            HashSet<string> names = new HashSet<string>(Countries.Select(c => c.Name), StringComparer.OrdinalIgnoreCase);
            int skipped = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim().TrimStart('\uFEFF');
                if (line == "")
                    continue;
                if (i == 0 && line.StartsWith("Name;", StringComparison.OrdinalIgnoreCase))
                    continue;

                string[] parts = line.Split(';');
                if (parts.Length != 5)
                {
                    skipped++;
                    continue;
                }

                string name = parts[0].Trim();
                string capital = parts[1].Trim();
                string continent = parts[2].Trim();
                decimal population;
                int area;

                if (name == "" || capital == "" || !Continents.Contains(continent) || !TryReadDecimal(parts[3].Trim(), out population) || population <= 0 || !int.TryParse(parts[4].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out area) || area <= 0 || !names.Add(name))
                {
                    skipped++;
                    continue;
                }

                imported.Add(new Country
                {
                    Name = name,
                    Capital = capital,
                    Continent = continent,
                    PopulationMillions = population,
                    AreaKm2 = area
                });
            }

            foreach (Country country in imported)
                AddLoadedCountry(country);

            MessageBox.Show("Импортировано: " + imported.Count + "\nПропущено: " + skipped);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось прочитать CSV-файл: " + ex.Message);
        }
    }

    private bool TryReadDecimal(string value, out decimal result)
    {
        if (decimal.TryParse(value, NumberStyles.Number, CultureInfo.CurrentCulture, out result))
            return true;
        return decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out result);
    }

    private void NewCatalog_Click(object sender, RoutedEventArgs e)
    {
        MessageBoxResult result = MessageBox.Show("Очистить весь справочник?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (result == MessageBoxResult.Yes)
            Countries.Clear();
    }

    private void ToggleFilter_Click(object sender, RoutedEventArgs e)
    {
        FilterPanel.Visibility = FilterPanel.Visibility == Visibility.Visible ? Visibility.Collapsed : Visibility.Visible;
    }

    private void ClearFilters_Click(object sender, RoutedEventArgs e)
    {
        SearchBox.Clear();
        MinPopulationBox.Clear();
        ContinentFilter.SelectedIndex = 0;
        Filter_Changed(sender, e);
    }

    private void Exit_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void About_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Справочник стран\nУчебное приложение на C# и WPF.", "О программе");
    }
}
