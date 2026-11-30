using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace CountryDirectory;

public class CountryItemViewModel : INotifyPropertyChanged
{
    public Country Country { get; private set; }

    private bool _isEditing;
    private bool _isNew;
    private string _draftName = "";
    private string _draftCapital = "";
    private string _draftContinent = "";
    private string _draftPopulationMillions = "";
    private string _draftAreaKm2 = "";

    public event PropertyChangedEventHandler PropertyChanged;

    public bool IsEditing
    {
        get { return _isEditing; }
        set
        {
            _isEditing = value;
            OnPropertyChanged();
        }
    }

    public bool IsNew
    {
        get { return _isNew; }
        set
        {
            _isNew = value;
            OnPropertyChanged();
        }
    }

    public string Name => Country.Name;
    public string Capital => Country.Capital;
    public string Continent => Country.Continent;
    public string PopulationMillionsText => Country.PopulationMillions.ToString("0.##");
    public string AreaKm2Text => Country.AreaKm2.ToString("N0");

    public string DraftName
    {
        get { return _draftName; }
        set { _draftName = value; OnPropertyChanged(); }
    }

    public string DraftCapital
    {
        get { return _draftCapital; }
        set { _draftCapital = value; OnPropertyChanged(); }
    }

    public string DraftContinent
    {
        get { return _draftContinent; }
        set { _draftContinent = value; OnPropertyChanged(); }
    }

    public string DraftPopulationMillions
    {
        get { return _draftPopulationMillions; }
        set { _draftPopulationMillions = value; OnPropertyChanged(); }
    }

    public string DraftAreaKm2
    {
        get { return _draftAreaKm2; }
        set { _draftAreaKm2 = value; OnPropertyChanged(); }
    }

    public CountryItemViewModel(Country country, bool isNew = false)
    {
        Country = country;
        IsNew = isNew;
        BeginEdit();
    }

    public void BeginEdit()
    {
        DraftName = Country.Name;
        DraftCapital = Country.Capital;
        DraftContinent = Country.Continent;
        DraftPopulationMillions = Country.PopulationMillions == 0 ? "" : Country.PopulationMillions.ToString();
        DraftAreaKm2 = Country.AreaKm2 == 0 ? "" : Country.AreaKm2.ToString();
        IsEditing = true;
    }

    public void CancelEdit()
    {
        IsEditing = false;
    }

    public void UpdateView()
    {
        OnPropertyChanged(nameof(Name));
        OnPropertyChanged(nameof(Capital));
        OnPropertyChanged(nameof(Continent));
        OnPropertyChanged(nameof(PopulationMillionsText));
        OnPropertyChanged(nameof(AreaKm2Text));
    }

    private void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
