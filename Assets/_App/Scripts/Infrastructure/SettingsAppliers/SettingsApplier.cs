using System;
using AncientLoot.Data.Settings;

namespace AncientLoot.Infrastructure.SettingsAppliers
{
    public abstract class SettingsApplier
    {
        public abstract IDisposable BindSettings(SettingsModel settingsModel);
    }
}