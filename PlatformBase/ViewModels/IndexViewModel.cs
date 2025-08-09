using Opal.Ioc;
using Opal.Mvvm;
using Opal.Regions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PlatformBase.ViewModels
{
    public class IndexViewModel : BindableBase, INavigationAware
    {
        public IndexViewModel(IContainerProvider containerProvider)
        {

        }

        public bool IsNavigationTarget(NavigationContext navigationContext)
        {
            return true;
        }

        public void OnNavigatedFrom(NavigationContext navigationContext)
        {

        }

        public void OnNavigatedTo(NavigationContext navigationContext)
        {

        }
    }
}
