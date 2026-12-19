using System.Collections.Generic;
using Avalonia.Data.Converters;
using KittyRef.Core.Models.Mods;
using KittyRef.Core.Utils;

namespace KittyRef.Desktop.Converters;

public static class ModConverters
{
    public static readonly FuncValueConverter<IEnumerable<Mod>?, string> MODS_TEXT =
        new(mods => mods?.GetModsStringWithSettings() ?? "");
}
