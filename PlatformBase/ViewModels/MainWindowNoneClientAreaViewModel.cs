using Opal.Commands;
using Opal.Events;
using Opal.Ioc;
using Opal.Mvvm;
using PlatformBase.Event;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PlatformBase.ViewModels
{
    public class MainWindowNoneClientAreaViewModel : BindableBase
    {
        private readonly IEventAggregator eventAggregator;
        #region Binding
        private bool _ToggleButtonIsChecked;
        public bool ToggleButtonIsChecked
        {
            get { return _ToggleButtonIsChecked; }
            set { SetProperty(ref _ToggleButtonIsChecked, value); }
        }
        #endregion
        public MainWindowNoneClientAreaViewModel(IContainerProvider containerProvider)
        {
            this.eventAggregator = containerProvider.Resolve<IEventAggregator>();

            eventAggregator.GetEvent<NavigateSyncUpEvent>().Subscribe(x => { if (ToggleButtonIsChecked != x.IsOpen) ToggleButtonIsChecked = x.IsOpen; }, ThreadOption.UIThread, true, x => x.Fliter.Equals("NavigateSync"));
        }

        private DelegateCommand? _ChangeLeftDrawerCommand;
        public DelegateCommand ChangeLeftDrawerCommand => _ChangeLeftDrawerCommand ??= new DelegateCommand(ExecuteChangeLeftDrawerCommand);

        void ExecuteChangeLeftDrawerCommand()
        {
            eventAggregator.GetEvent<NavigateSyncDownEvent>().Publish(new NavigateSyncModel() { IsOpen = ToggleButtonIsChecked, Fliter = "NavigateSync" });
        }
    }
}
