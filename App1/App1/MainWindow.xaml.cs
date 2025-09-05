using System;
using System.Threading.Tasks;
using Windows.Devices.Geolocation;
using Microsoft.UI.Xaml;


// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace App1
{
    /// <summary>
    /// An empty window that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // function for button click
        public async void Clicked(object sender, RoutedEventArgs e)
        {
            var accessStatus = await Geolocator.RequestAccessAsync();
            switch (accessStatus)
            {
                case GeolocationAccessStatus.Allowed:
                    var geolocator = new Geolocator { DesiredAccuracyInMeters = 0 };
                    Geoposition pos = await geolocator.GetGeopositionAsync();
                    MyTextBlock.Text = $"Latitude: {pos.Coordinate.Point.Position.Latitude}, Longitude: {pos.Coordinate.Point.Position.Longitude}";
                    break;
                case GeolocationAccessStatus.Denied:
                    MyTextBlock.Text = "Access to location is denied.";
                    break;
                case GeolocationAccessStatus.Unspecified:
                    MyTextBlock.Text = "Unspecified error.";
                    break;
            }
        }
    }
}
