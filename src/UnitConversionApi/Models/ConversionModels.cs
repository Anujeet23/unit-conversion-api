namespace UnitConversionApi.Models;

public record ConversionRequest(
    double Value,
    string FromUnit,
    string ToUnit
);

public record ConversionResponse(
    double InputValue,
    string FromUnit,
    string ToUnit,
    double ConvertedValue,
    string Category
);

public record UnitInfo(
    string Code,
    string Name,
    string Category
);

public record ErrorResponse(
    string Error,
    string? Detail = null
);
