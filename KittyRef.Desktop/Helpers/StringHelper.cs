namespace KittyRef.Desktop.Helpers
{
    public static class StringHelper
    {
        public static string JoinAnd(string[] items)
        {
            return items.Length switch
            {
                0 => "",
                1 => items[0],
                _ => $"{string.Join(", ", items[..^1])} and {items[^1]}"
            };
        }
    }
}
