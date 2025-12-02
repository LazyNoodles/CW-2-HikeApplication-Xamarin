using System;
using System.Linq;
using System.Collections.Generic;

namespace HikeApplication
{
    public partial class HikeListPage : ContentPage
    {
        private HikeRepository _hikeRepository;
        private List<Hike> _currentHikes;
        private bool _isFilteredView = false;

        public HikeListPage(HikeRepository hikeRepository, List<Hike> filteredHikes = null)
        {
            InitializeComponent();
            _hikeRepository = hikeRepository;
            _currentHikes = filteredHikes;
            _isFilteredView = filteredHikes != null;

            if (_currentHikes == null)
                LoadHikes();
            else
                HikesCollectionView.ItemsSource = _currentHikes;

            UpdateUIForFilterState();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            // Only reload if not showing filtered results
            if (!_isFilteredView)
            {
                LoadHikes();
            }
        }

        private void UpdateUIForFilterState()
        {
            if (_isFilteredView && _currentHikes != null)
            {
                Title = $"My Hikes ({_currentHikes.Count} found)";
                SearchButton.Text = "Show All";
            }
            else
            {
                Title = "My Hikes";
                SearchButton.Text = "Search";
            }
        }

        private async void LoadHikes()
        {
            try
            {
                _currentHikes = await _hikeRepository.GetAllHikesAsync();
                HikesCollectionView.ItemsSource = _currentHikes;
                _isFilteredView = false;
                UpdateUIForFilterState();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to load hikes: {ex.Message}", "OK");
            }
        }

        private async void OnEditClicked(object sender, EventArgs e)
        {
            if (sender is Button button && button.CommandParameter is Hike hike)
            {
                // Show action sheet with options (similar to Android dialog)
                var action = await DisplayActionSheet(
                    $"{hike.Name} - Options",
                    "Cancel",
                    "Delete",
                    "View Details",
                    "Edit Hike",
                    "Delete Hike");

                if (action == "View Details")
                {
                    await ShowHikeDetails(hike);
                }
                else if (action == "Edit Hike")
                {
                    await EditHike(hike);
                }
                else if (action == "Delete Hike")
                {
                    await DeleteHike(hike);
                }
            }
        }

        private async Task ShowHikeDetails(Hike hike)
        {
            var details = $@"**Hike Details**

Name: {hike.Name}
Location: {hike.Location}
Date: {hike.Date:dd/MM/yyyy}
Parking Available: {hike.Parking}
Length: {hike.Length} km
Difficulty: {hike.Difficulty}
Weather Conditions: {hike.Weather ?? "Not specified"}
Number of Hikers: {(hike.Hikers?.ToString() ?? "Not specified")}
Description: {(string.IsNullOrEmpty(hike.Description) ? "No description provided" : hike.Description)}";

            await DisplayAlert("Hike Details", details, "OK");
        }

        private async Task EditHike(Hike hike)
        {
            await Navigation.PushAsync(new EditHikePage(hike, _hikeRepository));
        }

        private async Task DeleteHike(Hike hike)
        {
            var confirm = await DisplayAlert(
                "Confirm Delete",
                $"Are you sure you want to delete '{hike.Name}'?\n\nThis action cannot be undone.",
                "DELETE",
                "CANCEL");

            if (confirm)
            {
                try
                {
                    var result = await _hikeRepository.DeleteHikeAsync(hike.Id);
                    if (result > 0)
                    {
                        await DisplayAlert("Success", "Hike deleted successfully!", "OK");
                        LoadHikes(); // Refresh the list
                    }
                    else
                    {
                        await DisplayAlert("Error", "Failed to delete hike", "OK");
                    }
                }
                catch (Exception ex)
                {
                    await DisplayAlert("Error", $"Failed to delete hike: {ex.Message}", "OK");
                }
            }
        }

        private async void OnResetClicked(object sender, EventArgs e)
        {
            var hikes = await _hikeRepository.GetAllHikesAsync();

            if (!hikes.Any())
            {
                await DisplayAlert("Info", "No hikes to delete.", "OK");
                return;
            }

            var confirm = await DisplayAlert(
                "Reset Database",
                $"Are you sure you want to delete ALL {hikes.Count} hikes?\n\nThis action cannot be undone and will permanently remove all hike records.",
                "DELETE ALL",
                "CANCEL");

            if (confirm)
            {
                try
                {
                    var result = await _hikeRepository.DeleteAllHikesAsync();
                    if (result > 0)
                    {
                        await DisplayAlert("Success", "All hikes deleted successfully!", "OK");
                        LoadHikes();
                    }
                    else
                    {
                        await DisplayAlert("Success", "Database cleared!", "OK");
                        LoadHikes();
                    }
                }
                catch (Exception ex)
                {
                    await DisplayAlert("Error", $"Failed to reset database: {ex.Message}", "OK");
                }
            }
        }

        private async void OnAddHikeClicked(object sender, EventArgs e)
        {
            await Navigation.PopToRootAsync();
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            // Check if we can go back
            if (Navigation.NavigationStack.Count > 1)
            {
                await Navigation.PopAsync();
            }
            else
            {
                // If no back pages, go to root
                await Navigation.PopToRootAsync();
            }
        }

        // Handle item tap (similar to Android item click)
        private async void OnHikeTapped(object sender, TappedEventArgs e)
        {
            if (e.Parameter is Hike hike)
            {
                await ShowHikeDetails(hike);
            }
        }

        private async void OnSearchClicked(object sender, EventArgs e)
        {
            if (_isFilteredView)
            {
                // If already in filtered view, show all hikes
                _isFilteredView = false;
                await Navigation.PushAsync(new HikeListPage(_hikeRepository));
            }
            else
            {
                // Navigate to search page
                await Navigation.PushAsync(new SearchFilterPage(_hikeRepository));
            }
        }
    }
}