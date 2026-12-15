using System;
using System.ComponentModel;
using System.Reflection;

namespace KittyRef.Desktop.Helpers
{
    public static class MethodHelper
    {
        /// <summary>
        /// Returns the description of a given object, via (in order):
        /// <list type="number">
        ///   <item>
        ///     <description>Any attached <see cref="DescriptionAttribute"/>.</description>
        ///   </item>
        ///   <item>
        ///     <description>The object's <see cref="object.ToString()"/>.</description>
        ///   </item>
        /// </list>
        /// </summary>
        /// <remarks>
        /// If the passed value is already of type <see cref="string"/>, it will be returned.
        /// </remarks>
        public static string GetDescription(this object value)
        {
            if (value is string description)
                return description;

            Type type = value as Type ?? value.GetType();
            return type.GetField(value.ToString() ?? string.Empty)
                       ?.GetCustomAttribute<DescriptionAttribute>()?.Description
                   ?? value.ToString()
                   ?? string.Empty;
        }
    }

}
