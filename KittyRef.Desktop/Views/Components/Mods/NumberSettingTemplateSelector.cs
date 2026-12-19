using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Metadata;
using JetBrains.Annotations;
using KittyRef.Core.Models.Mods;

namespace KittyRef.Desktop.Views.Components.Mods
{
    public class NumberSettingTemplateSelector : IDataTemplate
    {
        [Content, UsedImplicitly]
        public Dictionary<string, IDataTemplate> Templates { get; } = new();

        public bool Match(object? data) => data is NumberSetting;

        public Control? Build(object? param)
        {
            if (param is not NumberSetting setting)
                return null;

            return Templates[getKey(setting)].Build(param);
        }

        private static string getKey(NumberSetting setting)
        {
            bool hasRange = setting.Min != null && setting.Max != null && setting.Precision != null;

            if (!hasRange) return "text";
            return setting.IsNullable ? "nullableSlider" : "slider";
        }
    }
}
