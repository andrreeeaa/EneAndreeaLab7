using EneAndreeaLab7.Models;
namespace EneAndreeaLab7;

public partial class ListPage : ContentPage
{
	public ListPage()
	{
		InitializeComponent();
	}

    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;
        slist.Date = DateTime.UtcNow;
        Shop selectedShop = (ShopPicker.SelectedItem as Shop);
        // Verificam sa nu fie null (daca utilizatorul nu a ales nimic)
        if (selectedShop != null)
        {
            slist.ShopID = selectedShop.ID;
        }
        await App.Database.SaveShopListAsync(slist);
        await Navigation.PopAsync();
    }

    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        //var slist = (ShopList)BindingContext;
        //await App.Database.DeleteShopListAsync(slist);
        //await Navigation.PopAsync();

        var selectedProduct = listView.SelectedItem as Product;

        // Preia ID-ul listei curente din BindingContext
        var currentShopList = BindingContext as ShopList;

        if (selectedProduct == null || currentShopList == null)
        {
            // Nu permite ștergerea dacă nu este selectat nimic
            await DisplayAlert("Eroare", "Selectați un produs din listă pentru ștergere.", "OK");
            return;
        }

        // Execută ștergerea legăturii (ListProduct) din baza de date
        await App.Database.DeleteListProductAsync(currentShopList.ID, selectedProduct.ID);

        // Reîmprospătează lista de produse afișate
        listView.ItemsSource = await App.Database.GetListProductsAsync(currentShopList.ID);

        // (Opțional) Deselectează elementul pentru a preveni ștergeri accidentale
        listView.SelectedItem = null;
    }

    async void OnChooseButtonClicked(object sender, EventArgs e)
    {

        await Navigation.PushAsync(new ProductPage((ShopList)
            this.BindingContext)
        {
            BindingContext = new Product()
        });

    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var shopl = (ShopList)BindingContext;

        var items = await App.Database.GetShopsAsync();
        ShopPicker.ItemsSource = (System.Collections.IList)items;
        ShopPicker.ItemDisplayBinding = new Binding("ShopDetails");

        if (shopl.ShopID != 0)
        {
            // Cautam in lista 'items' magazinul care are acelasi ID cu cel din lista de cumparaturi
            var selectedShop = items.FirstOrDefault(s => s.ID == shopl.ShopID);

            ShopPicker.SelectedItem = selectedShop;
        }

        listView.ItemsSource = await App.Database.GetListProductsAsync(shopl.ID);
    }
}