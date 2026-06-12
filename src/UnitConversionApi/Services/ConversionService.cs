using UnitConversionApi.Converters;
using UnitConversionApi.Models;

namespace UnitConversionApi.Services;

public interface IConversionService
{
    /// <summary>
    /// Converts a value from one unit to another.
    /// </summary>
    /// <exception cref="ArgumentException">Thrown when a unit code is unknown or the units belong to different categories.</exception>
    ConversionResponse Convert(ConversionRequest request);

    /// <summary>Returns all supported units, optionally filtered by category.</summary>
    IEnumerable<UnitInfo> GetSupportedUnits(string? category = null);

    /// <summary>Returns all available category names.</summary>
    IEnumerable<string> GetCategories();
}

public class ConversionService : IConversionService
{
    public ConversionResponse Convert(ConversionRequest request)
    {
        if (!UnitRegistry.TryGet(request.FromUnit, out var fromDef) || fromDef is null)
            throw new ArgumentException($"Unknown unit: '{request.FromUnit}'.", nameof(request.FromUnit));

        if (!UnitRegistry.TryGet(request.ToUnit, out var toDef) || toDef is null)
            throw new ArgumentException($"Unknown unit: '{request.ToUnit}'.", nameof(request.ToUnit));

        if (!string.Equals(fromDef.Category, toDef.Category, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException(
                $"Cannot convert between different categories: '{fromDef.Category}' and '{toDef.Category}'.");

        // Two-step conversion: source → base unit → target unit
        double baseValue = fromDef.ToBase(request.Value);
        double result    = toDef.FromBase(baseValue);

        return new ConversionResponse(
            InputValue:     request.Value,
            FromUnit:       fromDef.Code,
            ToUnit:         toDef.Code,
            ConvertedValue: result,
            Category:       fromDef.Category
        );
    }

    public IEnumerable<UnitInfo> GetSupportedUnits(string? category = null)
    {
        var units = UnitRegistry.All();

        if (!string.IsNullOrWhiteSpace(category))
            units = units.Where(u => string.Equals(u.Category, category, StringComparison.OrdinalIgnoreCase));

        return units
            .OrderBy(u => u.Category)
            .ThenBy(u => u.Name)
            .Select(u => new UnitInfo(u.Code, u.Name, u.Category));
    }

    public IEnumerable<string> GetCategories()
        => UnitRegistry.Categories();
}
