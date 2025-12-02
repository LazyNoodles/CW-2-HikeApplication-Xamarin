using System;

namespace HikeApplication
{
    public partial class SearchFilterPage : ContentPage
    {
        private HikeRepository _hikeRepository;
        private SearchPreferences _currentPreferences;

        public SearchFilterPage(HikeRepository hikeRepository)
        {
            InitializeComponent();
            _hikeRepository = hikeRepository;
            _currentPreferences = new SearchPreferences();

            // Set default dates (last 6 months)
            StartDatePicker.Date = DateTime.Now.AddMonths(-6);
            EndDatePicker.Date = DateTime.Now;

            LoadSavedPreferences();
        }

        private async void LoadSavedPreferences()
        {
            var saved = await _hikeRepository.LoadSearchPreferencesAsync();
            if (saved != null)
            {
                _currentPreferences = saved;
                ApplyPreferencesToUI();
            }
        }

        private void ApplyPreferencesToUI()
        {
            SearchEntry.Text = _currentPreferences.SearchText;
            DifficultyPicker.SelectedItem = _currentPreferences.Difficulty;
            WeatherPicker.SelectedItem = _currentPreferences.Weather;
            ParkingPicker.SelectedItem = _currentPreferences.Parking;

            MinLengthEntry.Text = _currentPreferences.MinLength?.ToString();
            MaxLengthEntry.Text = _currentPreferences.MaxLength?.ToString();
            MinHikersEntry.Text = _currentPreferences.MinHikers?.ToString();

            if (_currentPreferences.StartDate.HasValue)
                StartDatePicker.Date = _currentPreferences.StartDate.Value;

            if (_currentPreferences.EndDate.HasValue)
                EndDatePicker.Date = _currentPreferences.EndDate.Value;
        }

        private SearchPreferences GetPreferencesFromUI()
        {
            return new SearchPreferences
            {
                SearchText = SearchEntry.Text?.Trim(),
                Difficulty = DifficultyPicker.SelectedItem?.ToString(),
                Weather = WeatherPicker.SelectedItem?.ToString(),
                Parking = ParkingPicker.SelectedItem?.ToString(),
                MinLength = double.TryParse(MinLengthEntry.Text, out double minLen) ? minLen : null,
                MaxLength = double.TryParse(MaxLengthEntry.Text, out double maxLen) ? maxLen : null,
                MinHikers = int.TryParse(MinHikersEntry.Text, out int minHikers) ? minHikers : null,
                StartDate = StartDatePicker.Date,
                EndDate = EndDatePicker.Date
            };
        }

        private async void OnSearchClicked(object sender, EventArgs e)
        {
            var preferences = GetPreferencesFromUI();
            var results = await _hikeRepository.SearchHikesAsync(preferences);

            // Navigate back to HikeListPage with results
            await Navigation.PushAsync(new HikeListPage(_hikeRepository, results));
        }

        private async void OnSavePreferencesClicked(object sender, EventArgs e)
        {
            var preferences = GetPreferencesFromUI();
            await _hikeRepository.SaveSearchPreferencesAsync(preferences);
            await DisplayAlert("Success", "Filter preferences saved!", "OK");
        }

        private void OnClearClicked(object sender, EventArgs e)
        {
            // Clear all UI fields
            SearchEntry.Text = string.Empty;
            DifficultyPicker.SelectedIndex = -1;
            WeatherPicker.SelectedIndex = -1;
            ParkingPicker.SelectedIndex = -1;
            MinLengthEntry.Text = string.Empty;
            MaxLengthEntry.Text = string.Empty;
            MinHikersEntry.Text = string.Empty;
            StartDatePicker.Date = DateTime.Now.AddMonths(-6);
            EndDatePicker.Date = DateTime.Now;
        }

        private async void OnResetClicked(object sender, EventArgs e)
        {
            bool answer = await DisplayAlert("Confirm", "Reset to default preferences?", "Yes", "No");
            if (answer)
            {
                SecureStorage.Remove("saved_search_preferences");
                OnClearClicked(sender, e);
                await DisplayAlert("Success", "Preferences reset to default", "OK");
            }
        }
    }
}