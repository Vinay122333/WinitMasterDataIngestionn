using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using WinitMasterDataIngestion.Domain.DTOs;
using WinitMasterDataIngestion.Services;

namespace WinitMasterDataIngestion.Controllers
{
    [ApiController] // ✅ Only once
    [Route("api/v1/customers")]
    [Authorize]
    public class CustomersController : ControllerBase
    {
        private readonly IStagingLogger _logger;

        public CustomersController(IStagingLogger logger)
        {
            _logger = logger;
        }

        [HttpPost("ingest")]
        public async Task<IActionResult> Ingest([FromBody] CustomerIngestDto dto)
        {
            var raw = JsonSerializer.Serialize(dto);

            if (!ModelState.IsValid)
            {
                var errs = ModelState
                    .SelectMany(kv => kv.Value!.Errors.Select(e => new { field = kv.Key, reason = e.ErrorMessage }))
                    .ToList();

                await _logger.LogCustomerAsync(raw, 400, "VALIDATION_FAILED", JsonSerializer.Serialize(errs));
                return BadRequest(new
                {
                    status = "Failure",
                    message = "Validation failed for one or more fields.",
                    validationErrors = errs
                });
            }

            var id = await _logger.LogCustomerAsync(raw, 202, "SUCCESS");
            return Accepted(new
            {
                status = "Success",
                message = "Customer data received and queued for processing.",
                referenceId = $"INGEST-C-{DateTime.UtcNow:yyyyMMdd}-{id}"
            });
        }
    }
}
