using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace KittyRef.Core.Models.Mods;

public abstract class ModSetting : INotifyPropertyChanged
{
    private protected ModSetting(string name, string label, string description)
    {
        Name = name;
        Label = label;
        Description = description;
    }

    public string Name { get; }
    public string Label { get; }
    public string Description { get; }

    public abstract object? ObjectValue { get; }
    public abstract bool IsDefault { get; }

    internal abstract void copyValueFrom(ModSetting other);

    internal abstract bool trySetFromJson(JsonElement raw);
    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    protected virtual void OnValueChanged() { }
}

public abstract class ModSetting<T> : ModSetting
{
    private T value;

    private protected ModSetting(string name, string label, string description, T @default)
        : base(name, label, description)
    {
        Default = @default;
        value = @default;
    }

    public T Default { get; }

    public T Value
    {
        get => value;
        set
        {
            this.value = Normalize(value);
            OnPropertyChanged();
            OnPropertyChanged(nameof(IsDefault));
            OnValueChanged();
        }
    }

    protected virtual T Normalize(T rawValue) => rawValue;

    public override object? ObjectValue => value;
    public override bool IsDefault => EqualityComparer<T>.Default.Equals(value, Default);

    internal override void copyValueFrom(ModSetting other)
        => Value = ((ModSetting<T>)other).Value;
}

public sealed class BoolSetting : ModSetting<bool>
{
    internal BoolSetting(string name, string label, string description, bool @default)
        : base(name, label, description, @default)
    {
    }

    internal override bool trySetFromJson(JsonElement raw)
    {
        if (raw.ValueKind != JsonValueKind.True && raw.ValueKind != JsonValueKind.False) return false;
        Value = raw.GetBoolean();
        return true;
    }
}

public sealed class NumberSetting : ModSetting<double?>
{
    internal NumberSetting(
        string name,
        string label,
        string description,
        double? @default,
        double? min = null,
        double? max = null,
        double? precision = null,
        bool isInteger = false,
        bool isNullable = false)
        : base(name, label, description, @default)
    {
        Min = min;
        Max = max;
        Precision = precision;
        IsInteger = isInteger;
        IsNullable = isNullable;
    }

    public double? Min { get; }
    public double? Max { get; }
    public double? Precision { get; }
    public bool IsInteger { get; }
    public bool IsNullable { get; }

    public bool HasValue
    {
        get => Value != null;
        set => Value = value ? fallbackValue : null;
    }

    public double ValueOrFallback
    {
        get => Value ?? fallbackValue;
        set => Value = value;
    }

    private double fallbackValue => Default ?? ((Min ?? 0) + (Max ?? 0)) / 2;

    protected override double? Normalize(double? value)
    {
        if (value == null)
            return IsNullable ? null : Default;

        double v = value.Value;

        if (Min != null) v = Math.Max(v, Min.Value);
        if (Max != null) v = Math.Min(v, Max.Value);

        decimal step = Precision != null ? (decimal)Precision.Value : 0;

        if (step > 0)
            v = (double)(Math.Round((decimal)v / step) * step);
        else if (IsInteger)
            v = Math.Round(v);

        return v;
    }

    internal override bool trySetFromJson(JsonElement raw)
    {
        switch (raw.ValueKind)
        {
            case JsonValueKind.Number:
                Value = raw.GetDouble();
                return true;

            case JsonValueKind.Null:
                Value = null;
                return true;

            default:
                return false;
        }
    }

    public override bool IsDefault
    {
        get
        {
            if (Value == null || Default == null)
                return Value == null && Default == null;

            // Take 50% of the precision to ensure the value doesn't underflow and return true for non-default values.
            double tolerance = (Precision ?? 0) / 2;
            return Math.Abs(Value.Value - Default.Value) <= tolerance;
        }
    }

    protected override void OnValueChanged()
    {
        OnPropertyChanged(nameof(HasValue));
        OnPropertyChanged(nameof(ValueOrFallback));
    }
}

public sealed class ChoiceSetting : ModSetting<string>
{
    internal ChoiceSetting(string name, string label, string description, string @default,
        IReadOnlyList<string> choices)
        : base(name, label, description, @default)
    {
        Choices = choices;
    }

    public IReadOnlyList<string> Choices { get; }

    private string? findChoice(string? candidate)
    {
        return Choices.FirstOrDefault(choice => string.Equals(choice, candidate, StringComparison.OrdinalIgnoreCase));
    }

    protected override string Normalize(string value)
    {
        foreach (string choice in Choices)
            if (string.Equals(choice, value, StringComparison.OrdinalIgnoreCase))
                return choice;
        return Value;
    }

    internal override bool trySetFromJson(JsonElement raw)
    {
        if (raw.ValueKind != JsonValueKind.String) return false;

        string? choice = findChoice(raw.GetString());
        if (choice == null) return false;

        Value = choice;
        return true;
    }
}
