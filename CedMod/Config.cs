using System.ComponentModel;
using CedMod.Addons.Events;
using CedMod.Addons.QuerySystem;
#if EXILED
using Exiled.API.Interfaces;
#endif

namespace CedMod
{

    #if EXILED
    public sealed class Config : IConfig
    #else
    public sealed class Config
    #endif
    {
#if EXILED
        [Description("Indicates whether the plugin is enabled or not")]
        public bool IsEnabled { get; set; } = true;
#endif

        public bool Debug { get; set; } = false;

        public CedModConfig CedMod { get; set; } = new CedModConfig();
        public QueryConfig QuerySystem { get; set; } = new QueryConfig();
        public EventsConfig EventManager { get; set; } = new EventsConfig();
    }
}