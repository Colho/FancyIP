using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core;
using Avalonia.Data.Core.Plugins;
using Avalonia.Markup.Xaml;
using FancyIP.Services;
using FancyIP.ViewModels;
using FancyIP.Views;
using System.Linq;
using System.Threading.Tasks;

namespace FancyIP
{
    public partial class App : Application
    {
        public override void Initialize()
        {
            AvaloniaXamlLoader.Load(this);
        }

        // This is a reference to our MainWindowViewModel which we use to save the list on shutdown. You can also use Dependency Injection 
        // in your App.
        private readonly MainWindowViewModel _mainViewModel = new MainWindowViewModel();

        public override void OnFrameworkInitializationCompleted()
        {
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                // Avoid duplicate validations from both Avalonia and the CommunityToolkit. 
                // More info: https://docs.avaloniaui.net/docs/guides/development-guides/data-validation#manage-validationplugins
                DisableAvaloniaDataAnnotationValidation();
                desktop.MainWindow = new MainWindow
                {
                    DataContext = new MainWindowViewModel(),
                };
            }

            base.OnFrameworkInitializationCompleted();
        }

        private void DisableAvaloniaDataAnnotationValidation()
        {
            // Get an array of plugins to remove
            var dataValidationPluginsToRemove =
                BindingPlugins.DataValidators.OfType<DataAnnotationsValidationPlugin>().ToArray();

            // remove each entry found
            foreach (var plugin in dataValidationPluginsToRemove)
            {
                BindingPlugins.DataValidators.Remove(plugin);
            }
        }

        // We want to save our Favourites before we actually shutdown the App. As File I/O is async, we need to wait until file is closed 
        // before we can actually close this window

        private bool _canClose; // This flag is used to check if window is allowed to close
        private async void DesktopOnShutdownRequested(object? sender, ShutdownRequestedEventArgs e)
        {
            e.Cancel = !_canClose; // cancel closing event first time

            if (!_canClose)
            {
                // To save the items, we map them to the Favourite-Model which is better suited for I/O operations
                var itemsToSave = _mainViewModel.FavouriteItems.Select(item => item.GetFavouriteItem());

                await FavouriteFileService.SaveToFileAsync(itemsToSave);

                // Set _canClose to true and Close this Window again
                _canClose = true;
                if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
                {
                    desktop.Shutdown();
                }
            }
        }

        // Optional: Load data from disc
        private async Task InitMainViewModelAsync()
        {
            // get the items to load
            var itemsLoaded = await FavouriteFileService.LoadFromFileAsync();

            if (itemsLoaded is not null)
            {
                foreach (var item in itemsLoaded)
                {
                    _mainViewModel.FavouriteItems.Add(new FavouriteItemViewModel(item));
                }
            }
        }
    }
}