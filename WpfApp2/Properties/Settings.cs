using System.Configuration;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace WpfApp2.Properties
{
    [CompilerGenerated]
    [SettingsProvider(typeof(LocalFileSettingsProvider))]
    internal sealed partial class Settings : ApplicationSettingsBase
    {
        private static readonly Settings instance =
            (Settings)Synchronized(new Settings());

        public static Settings Default => instance;

        [UserScopedSetting]
        [DefaultSettingValue("False")]
        [DebuggerNonUserCode]
        public bool IsMaximize
        {
            get => (bool)this[nameof(IsMaximize)];
            set => this[nameof(IsMaximize)] = value;
        }
        
        [UserScopedSetting]
        [DefaultSettingValue("0")]
        [DebuggerNonUserCode]
        public int IsGroupSelected
        {
            get => (int)this[nameof(IsGroupSelected)];
            set => this[nameof(IsGroupSelected)] = value;
        }
        //Server=192.168.64.1,1433;Database=wpfDb;User Id=sa;Password=Promenada1!!;TrustServerCertificate=True;
        [UserScopedSetting]
        [DefaultSettingValue("localhost")]
        [DebuggerNonUserCode]
        public string IsHostNameSet
        {
            get => (string)this[nameof(IsHostNameSet)];
            set => this[nameof(IsHostNameSet)] = value;
        }
        
        [UserScopedSetting]
        [DefaultSettingValue("db")]
        [DebuggerNonUserCode]
        public string IsDatabaseNameSet
        {
            get => (string)this[nameof(IsDatabaseNameSet)];
            set => this[nameof(IsDatabaseNameSet)] = value;
        }
        
        [UserScopedSetting]
        [DefaultSettingValue("sa")]
        [DebuggerNonUserCode]
        public string IsUserNameSet
        {
            get => (string)this[nameof(IsUserNameSet)];
            set => this[nameof(IsUserNameSet)] = value;
        }
        
        [UserScopedSetting]
        [DefaultSettingValue("abc")]
        [DebuggerNonUserCode]
        public string IsPasswordSet
        {
            get => (string)this[nameof(IsPasswordSet)];
            set => this[nameof(IsPasswordSet)] = value;
        }
    }
}