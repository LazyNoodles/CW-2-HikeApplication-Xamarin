namespace HikeApplication
{
    public partial class ConfirmationPage : ContentPage
    {
        private Hike _hike;
        private HikeRepository _hikeRepository;

        public ConfirmationPage(Hike hike, HikeRepository hikeRepository)
        {
            InitializeComponent();
            _hike = hike;
            _hikeRepository = hikeRepository;

            // Display hike details
            HikeDetailsLabel.Text = FormatHikeDetails(hike);
        }

        private string FormatHikeDetails(Hike hike)
        {
            return $@"Name: {hike.Name}
Location: {hike.Location}
Date: {hike.Date:dd/MM/yyyy}
Parking Available: {hike.Parking}
Length: {hike.Length} km
Difficulty: {hike.Difficulty}
Weather: {hike.Weather ?? "Not specified"}
Number of Hikers: {(hike.Hikers?.ToString() ?? "Not specified")}
Description: {(string.IsNullOrEmpty(hike.Description) ? "No description provided" : hike.Description)}";
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            try
            {
                var result = await _hikeRepository.AddHikeAsync(_hike);

                if (result > 0)
                {
                    await DisplayAlert("Success", "Hike saved successfully!", "OK");

                    // Send message to clear the form
                    MessagingCenter.Send(this, "ClearForm");

                    await Navigation.PopToRootAsync();
                }
                else
                {
                    await DisplayAlert("Error", "Failed to save hike", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"An error occurred: {ex.Message}", "OK");
            }
        }

        private async void OnEditClicked(object sender, EventArgs e)
        {
            // Go back to edit the details
            await Navigation.PopAsync();
        }
    }
}