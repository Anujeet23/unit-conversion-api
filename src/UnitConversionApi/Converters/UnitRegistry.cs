namespace UnitConversionApi.Converters;

/// <summary>
/// Represents a unit of measurement with a name, category, and a conversion
/// factor/function relative to a canonical base unit for that category.
/// </summary>
public record UnitDefinition(
    string Code,
    string Name,
    string Category,
    Func<double, double> ToBase,
    Func<double, double> FromBase
);

/// <summary>
/// Central registry of all supported units.
/// Adding a new unit is as simple as adding an entry here — no other code changes needed.
/// </summary>
public static class UnitRegistry
{
    private static readonly Dictionary<string, UnitDefinition> _units = new(StringComparer.OrdinalIgnoreCase);

    static UnitRegistry()
    {
        // ── LENGTH (base: metre) ─────────────────────────────────────────────
        Register("m",   "Metre",      "Length", v => v,          v => v);
        Register("km",  "Kilometre",  "Length", v => v * 1000,   v => v / 1000);
        Register("cm",  "Centimetre", "Length", v => v / 100,    v => v * 100);
        Register("mm",  "Millimetre", "Length", v => v / 1000,   v => v * 1000);
        Register("mi",  "Mile",       "Length", v => v * 1609.344,  v => v / 1609.344);
        Register("yd",  "Yard",       "Length", v => v * 0.9144,    v => v / 0.9144);
        Register("ft",  "Foot",       "Length", v => v * 0.3048,    v => v / 0.3048);
        Register("in",  "Inch",       "Length", v => v * 0.0254,    v => v / 0.0254);
        Register("nmi", "Nautical Mile", "Length", v => v * 1852, v => v / 1852);

        // ── TEMPERATURE (base: Kelvin) ────────────────────────────────────────
        Register("K",  "Kelvin",     "Temperature", v => v,                  v => v);
        Register("C",  "Celsius",    "Temperature", v => v + 273.15,         v => v - 273.15);
        Register("F",  "Fahrenheit", "Temperature", v => (v + 459.67) * 5/9, v => v * 9/5 - 459.67);

        // ── WEIGHT / MASS (base: kilogram) ────────────────────────────────────
        Register("kg",  "Kilogram",    "Weight", v => v,             v => v);
        Register("g",   "Gram",        "Weight", v => v / 1000,      v => v * 1000);
        Register("mg",  "Milligram",   "Weight", v => v / 1_000_000, v => v * 1_000_000);
        Register("t",   "Metric Ton",  "Weight", v => v * 1000,      v => v / 1000);
        Register("lb",  "Pound",       "Weight", v => v * 0.45359237,  v => v / 0.45359237);
        Register("oz",  "Ounce",       "Weight", v => v * 0.02834952,  v => v / 0.02834952);
        Register("st",  "Stone",       "Weight", v => v * 6.35029318,  v => v / 6.35029318);

        // ── VOLUME (base: litre) ──────────────────────────────────────────────
        Register("L",    "Litre",         "Volume", v => v,           v => v);
        Register("mL",   "Millilitre",    "Volume", v => v / 1000,    v => v * 1000);
        Register("m3",   "Cubic Metre",   "Volume", v => v * 1000,    v => v / 1000);
        Register("gal",  "Gallon (US)",   "Volume", v => v * 3.785411784, v => v / 3.785411784);
        Register("qt",   "Quart (US)",    "Volume", v => v * 0.946352946, v => v / 0.946352946);
        Register("pt",   "Pint (US)",     "Volume", v => v * 0.473176473, v => v / 0.473176473);
        Register("floz", "Fluid Ounce",   "Volume", v => v * 0.02957352, v => v / 0.02957352);
        Register("cup",  "Cup (US)",      "Volume", v => v * 0.2365882365, v => v / 0.2365882365);

        // ── SPEED (base: metres per second) ──────────────────────────────────
        Register("mps",  "Metres/Second", "Speed", v => v,            v => v);
        Register("kph",  "Kilometres/Hour","Speed", v => v / 3.6,     v => v * 3.6);
        Register("mph",  "Miles/Hour",    "Speed", v => v * 0.44704,  v => v / 0.44704);
        Register("knot", "Knot",          "Speed", v => v * 0.514444, v => v / 0.514444);

        // ── AREA (base: square metre) ─────────────────────────────────────────
        Register("m2",   "Square Metre",    "Area", v => v,              v => v);
        Register("km2",  "Square Kilometre","Area", v => v * 1_000_000,  v => v / 1_000_000);
        Register("ha",   "Hectare",         "Area", v => v * 10_000,     v => v / 10_000);
        Register("ac",   "Acre",            "Area", v => v * 4046.8564,  v => v / 4046.8564);
        Register("ft2",  "Square Foot",     "Area", v => v * 0.09290304, v => v / 0.09290304);
        Register("in2",  "Square Inch",     "Area", v => v * 0.00064516, v => v / 0.00064516);

        // ── ENERGY (base: joule) ──────────────────────────────────────────────
        Register("J",    "Joule",          "Energy", v => v,              v => v);
        Register("kJ",   "Kilojoule",      "Energy", v => v * 1000,       v => v / 1000);
        Register("cal",  "Calorie",        "Energy", v => v * 4.184,      v => v / 4.184);
        Register("kcal", "Kilocalorie",    "Energy", v => v * 4184,       v => v / 4184);
        Register("Wh",   "Watt-Hour",      "Energy", v => v * 3600,       v => v / 3600);
        Register("kWh",  "Kilowatt-Hour",  "Energy", v => v * 3_600_000,  v => v / 3_600_000);
        Register("BTU",  "BTU",            "Energy", v => v * 1055.06,    v => v / 1055.06);
    }

    private static void Register(string code, string name, string category,
        Func<double, double> toBase, Func<double, double> fromBase)
        => _units[code] = new UnitDefinition(code, name, category, toBase, fromBase);

    public static bool TryGet(string code, out UnitDefinition? unit)
        => _units.TryGetValue(code, out unit);

    public static IEnumerable<UnitDefinition> All() => _units.Values;

    public static IEnumerable<string> Categories()
        => _units.Values.Select(u => u.Category).Distinct().Order();
}
