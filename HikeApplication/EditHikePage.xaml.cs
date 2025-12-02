namespace HikeApplication
{
    public partial class EditHikePage : ContentPage
    {
        private Hike _hike;
        private HikeRepository _hikeRepository;

        public EditHikePage(Hike hike, HikeRepository hikeRepository)
        {
            InitializeComponent();
            _hike = hike;
            _hikeRepository = hikeRepository;

            // Load the existing hike data into the form
            LoadHikeData();
        }

        private void LoadHikeData()
        {
            // Set form fields with existing hike data
            NameEntry.Text = _hike.Name;
            LocationEntry.Text = _hike.Location;
            DatePicker.Date = _hike.Date;

            // Set parking selection
            if (_hike.Parking == "Yes")
                ParkingPicker.SelectedIndex = 0;
            else
                ParkingPicker.SelectedIndex = 1;

            LengthEntry.Text = _hike.Length.ToString();

            // Set difficulty selection
            var difficultyLevels = new[] { "Easy", "Moderate", "Hard", "Very Hard" };
            var difficultyIndex = Array.IndexOf(difficultyLevels, _hike.Difficulty);
            if (difficultyIndex >= 0)
                DifficultyPicker.SelectedIndex = difficultyIndex;

            DescriptionEditor.Text = _hike.Description;

            // Set weather selection
            var weatherConditions = new[] { "Sunny", "Cloudy", "Rainy", "Windy", "Snow", "Foggy" };
            var weatherIndex = Array.IndexOf(weatherConditions, _hike.Weather);
            if (weatherIndex >= 0)
                WeatherPicker.SelectedIndex = weatherIndex;
            else
                WeatherPicker.SelectedIndex = 0;

            if (_hike.Hikers.HasValue)
                HikersEntry.Text = _hike.Hikers.Value.ToString();
        }

        private async void OnUpdateClicked(object sender, EventArgs e)
        {
            if (!ValidateForm())
                return;

            try
            {
                // Update the hike object with form data
                UpdateHikeFromForm();

                var result = await _hikeRepository.UpdateHikeAsync(_hike);

                if (result > 0)
                {
                    await DisplayAlert("Success", "Hike updated successfully!", "OK");

                    // Navigate back to the hike list
                    await Navigation.PopAsync();
                }
                else
                {
                    await DisplayAlert("Error", "Failed to update hike", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"An error occurred: {ex.Message}", "OK");
            }
        }

        private async void OnCancelClicked(object sender, EventArgs e)
        {
            // Go back without saving
            await Navigation.PopAsync();
        }

        private bool ValidateForm()
        {
            // Required field validation (same as MainPage)
            if (string.IsNullOrWhiteSpace(NameEntry.Text))
            {
                DisplayAlert("Validation Error", "Hike name is required", "OK");
                NameEntry.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(LocationEntry.Text))
            {
                DisplayAlert("Validation Error", "Location is required", "OK");
                LocationEntry.Focus();
                return false;
            }

            if (ParkingPicker.SelectedIndex == -1)
            {
                DisplayAlert("Validation Error", "Please select parking availability", "OK");
                return false;
            }

            if (string.IsNullOrWhiteSpace(LengthEntry.Text) || !double.TryParse(LengthEntry.Text, out double length) || length <= 0)
            {
                DisplayAlert("Validation Error", "Please enter a valid length greater than 0", "OK");
                LengthEntry.Focus();
                return false;
            }

            if (DifficultyPicker.SelectedIndex == -1)
            {
                DisplayAlert("Validation Error", "Please select difficulty level", "OK");
                return false;
            }

            return true;
        }

        private void UpdateHikeFromForm()
        {
            _hike.Name = NameEntry.Text?.Trim();
            _hike.Location = LocationEntry.Text?.Trim();
            _hike.Date = DatePicker.Date;
            _hike.Parking = ParkingPicker.SelectedItem?.ToString();
            _hike.Difficulty = DifficultyPicker.SelectedItem?.ToString();
            _hike.Description = DescriptionEditor.Text?.Trim();
            _hike.Weather = WeatherPicker.SelectedItem?.ToString();

            if (double.TryParse(LengthEntry.Text, out double length))
                _hike.Length = length;

            if (int.TryParse(HikersEntry.Text, out int hikers))
                _hike.Hikers = hikers;
            else
                _hike.Hikers = null;
        }
    }
}