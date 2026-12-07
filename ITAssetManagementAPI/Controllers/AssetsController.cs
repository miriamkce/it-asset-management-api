
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using ITAssetManagementAPI.Data;
using ITAssetManagementAPI.Models;

namespace ITAssetManagementAPI.Controllers
{
    /// <summary>
    /// Manages organizational IT assets and provides analytical insights.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class AssetsController : ControllerBase
    {
        private readonly AssetDbContext _context;

        public AssetsController(AssetDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Retrieves all IT assets with optional search and filtering.
        /// </summary>
        /// <remarks>
        /// Supports filtering by category, manufacturer and status.
        /// Search matches asset names and serial numbers.
        /// Multiple filters can be combined.
        /// </remarks>
        /// <param name="search">Asset name or serial number.</param>
        /// <param name="category">Asset category, for example Laptop.</param>
        /// <param name="manufacturer">Manufacturer, for example Dell.</param>
        /// <param name="status">Available, In Use, Maintenance or Retired.</param>
        /// <response code="200">Assets successfully retrieved.</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Asset>), 200)]
        public async Task<ActionResult<IEnumerable<Asset>>> GetAssets(
            [FromQuery] string? search,
            [FromQuery] string? category,
            [FromQuery] string? manufacturer,
            [FromQuery] string? status)
        {
            var query = _context.Assets.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(a =>
                    a.Name.Contains(search) ||
                    a.SerialNumber.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(category))
            {
                query = query.Where(a => a.Category == category);
            }

            if (!string.IsNullOrWhiteSpace(manufacturer))
            {
                query = query.Where(a => a.Manufacturer == manufacturer);
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(a => a.Status == status);
            }

            return await query.ToListAsync();
        }

        /// <summary>
        /// Retrieves overall asset statistics and key performance indicators.
        /// </summary>
        /// <remarks>
        /// Returns total asset count, purchase value, average purchase price,
        /// asset status distribution, utilization rate and maintenance rate.
        /// Both rates are calculated as percentages of all registered assets.
        /// Designed to support Business Intelligence reporting.
        /// </remarks>
        /// <response code="200">Statistics successfully retrieved.</response>
        [HttpGet("statistics")]
        [ProducesResponseType(200)]
        public async Task<IActionResult> GetStatistics()
        {
            var statistics = await _context.Assets
                .AsNoTracking()
                .GroupBy(a => 1)
                .Select(g => new
                {
                    TotalAssets = g.Count(),
                    TotalPurchaseValue = g.Sum(a => a.PurchasePrice),
                    AvailableAssets = g.Count(a => a.Status == "Available"),
                    AssetsInUse = g.Count(a => a.Status == "In Use"),
                    MaintenanceAssets = g.Count(a => a.Status == "Maintenance"),
                    RetiredAssets = g.Count(a => a.Status == "Retired"),
                    AveragePurchasePrice = g.Average(a => a.PurchasePrice)
                })
                .FirstOrDefaultAsync();

            var totalAssets = statistics?.TotalAssets ?? 0;
            var assetsInUse = statistics?.AssetsInUse ?? 0;
            var maintenanceAssets = statistics?.MaintenanceAssets ?? 0;

            var utilizationRate = totalAssets > 0
                ? Math.Round((decimal)assetsInUse / totalAssets * 100, 2)
                : 0;

            var maintenanceRate = totalAssets > 0
                ? Math.Round((decimal)maintenanceAssets / totalAssets * 100, 2)
                : 0;

            return Ok(new
            {
                TotalAssets = totalAssets,
                TotalPurchaseValue = statistics?.TotalPurchaseValue ?? 0,
                AvailableAssets = statistics?.AvailableAssets ?? 0,
                AssetsInUse = assetsInUse,
                MaintenanceAssets = maintenanceAssets,
                RetiredAssets = statistics?.RetiredAssets ?? 0,
                UtilizationRate = utilizationRate,
                MaintenanceRate = maintenanceRate,
                AveragePurchasePrice = Math.Round(
                    statistics?.AveragePurchasePrice ?? 0, 2)
            });
        }

        /// <summary>
        /// Retrieves asset statistics grouped by category.
        /// </summary>
        /// <remarks>
        /// Provides asset counts, purchase values, average purchase prices
        /// and status distribution for each asset category.
        /// Results are ordered by total asset count in descending order.
        /// </remarks>
        /// <response code="200">Category statistics successfully retrieved.</response>
        [HttpGet("statistics/categories")]
        [ProducesResponseType(200)]
        public async Task<IActionResult> GetCategoryStatistics()
        {
            var statistics = await _context.Assets
                .AsNoTracking()
                .GroupBy(a => a.Category)
                .Select(g => new
                {
                    Category = g.Key,
                    TotalAssets = g.Count(),
                    TotalPurchaseValue = g.Sum(a => a.PurchasePrice),
                    AveragePurchasePrice = g.Average(a => a.PurchasePrice),
                    AvailableAssets = g.Count(a => a.Status == "Available"),
                    AssetsInUse = g.Count(a => a.Status == "In Use"),
                    MaintenanceAssets = g.Count(a => a.Status == "Maintenance"),
                    RetiredAssets = g.Count(a => a.Status == "Retired")
                })
                .OrderByDescending(a => a.TotalAssets)
                .ToListAsync();

            return Ok(statistics);
        }

        /// <summary>
        /// Retrieves asset statistics grouped by manufacturer.
        /// </summary>
        /// <remarks>
        /// Supports manufacturer comparisons based on asset counts,
        /// purchase values, average purchase prices, maintenance
        /// and retired assets.
        /// Results are ordered by total asset count in descending order.
        /// </remarks>
        /// <response code="200">Manufacturer statistics successfully retrieved.</response>
        [HttpGet("statistics/manufacturers")]
        [ProducesResponseType(200)]
        public async Task<IActionResult> GetManufacturerStatistics()
        {
            var statistics = await _context.Assets
                .AsNoTracking()
                .GroupBy(a => a.Manufacturer)
                .Select(g => new
                {
                    Manufacturer = g.Key,
                    TotalAssets = g.Count(),
                    TotalPurchaseValue = g.Sum(a => a.PurchasePrice),
                    AveragePurchasePrice = g.Average(a => a.PurchasePrice),
                    MaintenanceAssets = g.Count(a => a.Status == "Maintenance"),
                    RetiredAssets = g.Count(a => a.Status == "Retired")
                })
                .OrderByDescending(a => a.TotalAssets)
                .ToListAsync();

            return Ok(statistics);
        }

        /// <summary>
        /// Retrieves annual purchase statistics for registered assets.
        /// </summary>
        /// <remarks>
        /// Groups currently registered assets by purchase year.
        /// Returns annual asset counts, total purchase values
        /// and average purchase prices.
        /// Deleted assets are not included.
        /// Supports historical cost analysis and procurement planning.
        /// </remarks>
        /// <response code="200">Purchase statistics successfully retrieved.</response>
        [HttpGet("statistics/purchases")]
        [ProducesResponseType(200)]
        public async Task<IActionResult> GetPurchaseStatistics()
        {
            var statistics = await _context.Assets
                .AsNoTracking()
                .GroupBy(a => a.PurchaseDate.Year)
                .Select(g => new
                {
                    Year = g.Key,
                    TotalAssets = g.Count(),
                    TotalPurchaseValue = g.Sum(a => a.PurchasePrice),
                    AveragePurchasePrice = g.Average(a => a.PurchasePrice)
                })
                .OrderBy(a => a.Year)
                .ToListAsync();

            return Ok(statistics);
        }

        /// <summary>
        /// Retrieves a specific IT asset by its unique ID.
        /// </summary>
        /// <param name="id">The unique identifier of the asset.</param>
        /// <response code="200">Asset successfully retrieved.</response>
        /// <response code="400">Invalid asset ID format.</response>
        /// <response code="404">Asset not found.</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(Asset), 200)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<Asset>> GetAsset(int id)
        {
            var asset = await _context.Assets.FindAsync(id);

            if (asset == null)
            {
                return NotFound();
            }

            return Ok(asset);
        }

        /// <summary>
        /// Registers a new IT asset.
        /// </summary>
        /// <remarks>
        /// Creates a new asset with validated information and a unique
        /// serial number. The asset ID is generated by the database.
        /// </remarks>
        /// <param name="asset">The asset information to register.</param>
        /// <response code="201">Asset successfully created.</response>
        /// <response code="400">Invalid asset information.</response>
        /// <response code="409">An asset with this serial number already exists.</response>
        [HttpPost]
        [ProducesResponseType(typeof(Asset), 201)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        [ProducesResponseType(409)]
        public async Task<ActionResult<Asset>> CreateAsset(Asset asset)
        {
            var serialExists = await _context.Assets
                .AnyAsync(a => a.SerialNumber == asset.SerialNumber);

            if (serialExists)
            {
                return Conflict(new
                {
                    message = "An asset with this serial number already exists."
                });
            }

            asset.Id = 0;

            _context.Assets.Add(asset);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when
                (ex.InnerException is SqlException sqlEx &&
                (sqlEx.Number == 2601 || sqlEx.Number == 2627))
            {
                return Conflict(new
                {
                    message = "An asset with this serial number already exists."
                });
            }

            return CreatedAtAction(
                nameof(GetAsset),
                new { id = asset.Id },
                asset);
        }

        /// <summary>
        /// Updates an existing IT asset.
        /// </summary>
        /// <remarks>
        /// Replaces the editable information of an existing asset.
        /// Validates the updated information and prevents duplicate
        /// serial numbers. The asset is identified by the route ID.
        /// </remarks>
        /// <param name="id">The unique identifier of the asset.</param>
        /// <param name="updatedAsset">The complete updated asset information.</param>
        /// <response code="200">Asset successfully updated.</response>
        /// <response code="400">Invalid asset information or ID format.</response>
        /// <response code="404">Asset not found.</response>
        /// <response code="409">The serial number is already assigned to another asset.</response>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(Asset), 200)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(409)]
        public async Task<IActionResult> UpdateAsset(
            int id, Asset updatedAsset)
        {
            var asset = await _context.Assets.FindAsync(id);

            if (asset == null)
            {
                return NotFound();
            }

            var serialExists = await _context.Assets
                .AnyAsync(a =>
                    a.SerialNumber == updatedAsset.SerialNumber &&
                    a.Id != id);

            if (serialExists)
            {
                return Conflict(new
                {
                    message = "An asset with this serial number already exists."
                });
            }

            asset.Name = updatedAsset.Name;
            asset.Category = updatedAsset.Category;
            asset.SerialNumber = updatedAsset.SerialNumber;
            asset.Manufacturer = updatedAsset.Manufacturer;
            asset.Status = updatedAsset.Status;
            asset.PurchaseDate = updatedAsset.PurchaseDate;
            asset.PurchasePrice = updatedAsset.PurchasePrice;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when
                (ex.InnerException is SqlException sqlEx &&
                (sqlEx.Number == 2601 || sqlEx.Number == 2627))
            {
                return Conflict(new
                {
                    message = "An asset with this serial number already exists."
                });
            }

            return Ok(asset);
        }

        /// <summary>
        /// Permanently deletes an IT asset.
        /// </summary>
        /// <remarks>
        /// Removes the specified asset from the database.
        /// Deleted assets are no longer included in statistical reports.
        /// To retain the asset record, update its status to Retired instead.
        /// </remarks>
        /// <param name="id">The unique identifier of the asset.</param>
        /// <response code="204">Asset successfully deleted.</response>
        /// <response code="400">Invalid asset ID format.</response>
        /// <response code="404">Asset not found.</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> DeleteAsset(int id)
        {
            var asset = await _context.Assets.FindAsync(id);

            if (asset == null)
            {
                return NotFound();
            }

            _context.Assets.Remove(asset);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}



