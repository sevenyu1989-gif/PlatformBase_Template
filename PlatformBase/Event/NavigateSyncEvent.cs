using Opal.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlatformBase.Event
{
    public class NavigateSyncModel
    {
        public bool IsOpen { get; set; }
        public string Fliter { get; set; } = string.Empty;
    }
    public class NavigateSyncDownEvent : PubSubEvent<NavigateSyncModel>
    {
    }
    public class NavigateSyncUpEvent : PubSubEvent<NavigateSyncModel>
    {
    }
}
