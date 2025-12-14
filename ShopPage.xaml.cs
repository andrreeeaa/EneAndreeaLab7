using EneAndreeaLab7.Models;
using Microsoft.Maui.Devices.Sensors;
using Plugin.LocalNotification;
namespace EneAndreeaLab7;

public partial class ShopPage : ContentPage
{
	public ShopPage()
	{
		InitializeComponent();
	}

    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;
        await App.Database.SaveShopAsync(shop);
        await Navigation.PopAsync();
    }
    async void OnShowMapButtonClicked(object sender, EventArgs e)
    {
        try
        {
            var shop = (Shop)BindingContext;
            var address = shop.Adress;

            var options = new MapLaunchOptions { Name = "Magazinul meu preferat" };
            var locations = await Geocoding.GetLocationsAsync(address);
            var shoplocation = locations?.FirstOrDefault();

            // Pasul de debugging 2: Verificam locatia
            var myLocation = await Geolocation.GetLocationAsync();

            //var myLocation = new Location(46.7731796289, 23.6213886738); //pentru Windows Machine

            var distance = myLocation.CalculateDistance(shoplocation, DistanceUnits.Kilometers);

            // Pasul de debugging 3: AFISAM DISTANTA REALA
            //await DisplayAlert("Debug", $"Distanța calculată este: {distance:F2} km", "OK");

            if (distance < 5)
            {

                var request = new NotificationRequest
                {
                    Title = "Ai de facut cumparaturi in apropiere!",
                    Description = address,
                    Schedule = new NotificationRequestSchedule
                    {
                        NotifyTime = DateTime.Now.AddSeconds(1)
                    }
                    //CategoryType = NotificationCategoryType.Status, // Ajuta pe unele versiuni Android

                    //Android = new Plugin.LocalNotification.AndroidOption.AndroidOptions
                    //{
                    //    IconSmallName =
                    //    {
                    //        ResourceName = "dotnet_bot" // Numele fisierului din Resources/AppIcon fara extensie
                    //    }
                    //}
    
                };
                await LocalNotificationCenter.Current.Show(request);
                // Mesajul de confirmare ca functia s-a executat
                //await DisplayAlert("Info", "Am executat linia de notificare!", "OK");
            }
            else
            {
                await DisplayAlert("Info", "Ești prea departe (> 5km) pentru a primi notificare.", "OK");
            }

            await Map.OpenAsync(shoplocation, options);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Crash", $"A aparut o eroare: {ex.Message}", "OK");
        }
    }

    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;

        bool answer = await DisplayAlert("Confirmare", "Ești sigur că vrei să ștergi acest magazin?", "Da", "Nu");

        if (answer) // Daca a raspuns "Da"
        {
            // Apelam functia din baza de date
            await App.Database.DeleteShopAsync(shop);

            // Ne intoarcem la pagina anterioara (lista de magazine)
            await Navigation.PopAsync();
        }
    }
}