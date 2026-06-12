using Microsoft.AspNetCore.Mvc;
using UnitConversionApi.Models;
using UnitConversionApi.Services;

namespace UnitConversionApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ConvertController : ControllerBase
{
    private readonly IConversionService _conversionService;

    public ConvertController(IConversionService conversionService)
        => _conversionService = conversionService;

    /// <summary>
    /// Converts a numerical value from one unit to another.
    /// </summary>
    /// <remarks>
    /// Example request:
    ///
    ///     POST /api/convert
    ///     {
    ///         "value": 100,
    ///         "fromUnit": "C",
    ///         "toUnit": "F"
    ///     }
    ///
    /// Unit codes are case-insensitive. Use GET /api/convert/units to list all available codes.
    /// </remarks>
    [HttpPost]
    [ProducesResponseType(typeof(ConversionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public ActionResult<ConversionResponse> Convert([FromBody] ConversionRequest request)
    {
        if (request.Value is double.NaN or double.PositiveInfinity or double.NegativeInfinity)
            return BadRequest(new ErrorResponse("Invalid value", "Value must be a finite number."));

        try
        {
            var result = _conversionService.Convert(request);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ErrorResponse("Conversion error", ex.Message));
        }
    }

    /// <summary>
    /// Returns all supported units, optionally filtered by category.
    /// </summary>
    [HttpGet("units")]
    [ProducesResponseType(typeof(IEnumerable<UnitInfo>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<UnitInfo>> GetUnits([FromQuery] string? category = null)
    {
        var units = _conversionService.GetSupportedUnits(category);
        return Ok(units);
    }

    /// <summary>
    /// Returns all available conversion categories.
    /// </summary>
    [HttpGet("categories")]
    [ProducesResponseType(typeof(IEnumerable<string>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<string>> GetCategories()
        => Ok(_conversionService.GetCategories());
}
