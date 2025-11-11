using CommunityToolkit.Mvvm.ComponentModel;
using FancyIP.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FancyIP.ViewModels
{
    public partial class FavouriteItemViewModel : ViewModelBase
    {

        public FavouriteItemViewModel() { }

        public FavouriteItemViewModel(FavouriteItem favouriteItem) {
            ShortName = favouriteItem.ShortName;
            IsInUse = favouriteItem.IsInUse;
        }

        [ObservableProperty]
        private string? _shortName;

        [ObservableProperty]
        private bool _isInUse;

        

        public FavouriteItem GetFavouriteItem()
        {
            return new FavouriteItem()
            {
                IsInUse = this.IsInUse,
                ShortName = this.ShortName
            };
        }
    }
}
