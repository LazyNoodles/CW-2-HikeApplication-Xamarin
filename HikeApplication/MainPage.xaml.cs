using System;

namespace HikeApplication
{
    public partial class MainPage : ContentPage
    {
        private HikeRepository _hikeRepository;

        public DateTime CurrentDate { get; set; } = DateTime.Now;

        public MainPage()
        {
            InitializeComponent();
            _hikeRepository = new HikeRepository();
            BindingContext = this;

            // Set default selections
            ParkingPicker.SelectedIndex = 0;
            DifficultyPicker.SelectedIndex = 0;
            WeatherPicker.SelectedIndex = 0;

            MessagingCenter.Subscribe<ConfirmationPage>(this, "ClearForm", (sender) =>
            {
                ClearForm();
            });
        }

        private async void OnConfirmClicked(object sender, EventArgs e)
        {
            if (!ValidateForm())
                return;

            // Create hike object from form data
            var hike = CreateHikeFromForm();

            await Navigation.PushAsync(new ConfirmationPage(hike, _hikeRepository));
        }

        private async void OnViewHikesClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new HikeListPage(_hikeRepository));
        }

        private bool ValidateForm()
        {
            // Required field validation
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

        public void ClearForm()
        {
            // Clear all fields
            NameEntry.Text = string.Empty;
            LocationEntry.Text = string.Empty;
            DatePicker.Date = DateTime.Now;
            ParkingPicker.SelectedIndex = 0;
            LengthEntry.Text = string.Empty;
            DifficultyPicker.SelectedIndex = 0;
            WeatherPicker.SelectedIndex = 0;
            HikersEntry.Text = string.Empty;
            DescriptionEditor.Text = string.Empty;
        }


        private Hike CreateHikeFromForm()
        {
            var hike = new Hike
            {
                Name = NameEntry.Text?.Trim(),
                Location = LocationEntry.Text?.Trim(),
                Date = DatePicker.Date,
                Parking = ParkingPicker.SelectedItem?.ToString(),
                Difficulty = DifficultyPicker.SelectedItem?.ToString(),
                Description = DescriptionEditor.Text?.Trim(),
                Weather = WeatherPicker.SelectedItem?.ToString()
            };

            if (double.TryParse(LengthEntry.Text, out double length))
                hike.Length = length;

            if (int.TryParse(HikersEntry.Text, out int hikers))
                hike.Hikers = hikers;

            return hike;
        }
    }
}