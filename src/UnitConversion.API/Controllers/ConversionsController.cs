using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UnitConversion.API.Models;
using UnitConversion.API.Repositories;
using UnitConversion.API.Services;

namespace UnitConversion.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ConversionsController : ControllerBase
    {
        private readonly IConversionService _conversionService;
        private readonly IUnitRepository _unitRepository;

        public ConversionsController(IConversionService conversionService, IUnitRepository unitRepository)
        {
            _conversionService = conversionService ?? throw new ArgumentNullException(nameof(conversionService));
            _unitRepository = unitRepository ?? throw new ArgumentNullException(nameof(unitRepository));
        }

        /// <summary>
        /// Converts a numerical value from one unit to another.
        /// </summary>
        /// <param name="value">The numerical value to convert.</param>
        /// <param name="from">The source unit symbol (e.g., 'm', 'C', 'kg').</param>
        /// <param name="to">The target unit symbol (e.g., 'ft', 'F', 'lb').</param>
        /// <response code="200">Returns the conversion result details.</response>
        /// <response code="400">If validation fails or parameters are invalid.</response>
        [HttpGet("convert")]
        [ProducesResponseType(typeof(ConversionResult), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Convert(
            [FromQuery] double value, 
            [FromQuery] string from, 
            [FromQuery] string to)
        {
            if (string.IsNullOrWhiteSpace(from))
            {
                return BadRequest("The 'from' parameter (source unit symbol) is required.");
            }
            if (string.IsNullOrWhiteSpace(to))
            {
                return BadRequest("The 'to' parameter (target unit symbol) is required.");
            }

            try
            {
                var result = await _conversionService.ConvertAsync(value, from, to);
                return Ok(result);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                // Catch absolute zero errors or negative Kelvin errors
                return BadRequest(new ProblemDetails
                {
                    Title = "Value Out Of Range",
                    Detail = ex.Message,
                    Status = StatusCodes.Status400BadRequest
                });
            }
            catch (ArgumentException ex)
            {
                // Catch mismatched categories or unsupported units
                return BadRequest(new ProblemDetails
                {
                    Title = "Invalid Conversion Request",
                    Detail = ex.Message,
                    Status = StatusCodes.Status400BadRequest
                });
            }
            catch (Exception ex)
            {
                // Catch any unexpected exceptions
                return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
                {
                    Title = "Internal Server Error",
                    Detail = ex.Message,
                    Status = StatusCodes.Status500InternalServerError
                });
            }
        }

        /// <summary>
        /// Gets all supported units of measurement, optionally filtered by category.
        /// </summary>
        /// <param name="category">Optional category to filter units by (e.g., 'Length', 'Temperature').</param>
        [HttpGet("units")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetUnits([FromQuery] UnitCategory? category)
        {
            if (category.HasValue)
            {
                var filtered = await _unitRepository.GetByCategoryAsync(category.Value);
                return Ok(filtered);
            }

            var all = await _unitRepository.GetAllAsync();
            
            // Return grouped by category for a cleaner metadata view
            var grouped = all
                .GroupBy(u => u.Category.ToString())
                .ToDictionary(g => g.Key, g => g.Select(u => new { u.Symbol, u.Name, u.IsBaseUnit }));
                
            return Ok(grouped);
        }

        /// <summary>
        /// Gets all supported measurement categories.
        /// </summary>
        [HttpGet("categories")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCategories()
        {
            var categories = await _unitRepository.GetCategoriesAsync();
            var result = categories.Select(c => c.ToString());
            return Ok(result);
        }
    }
}
