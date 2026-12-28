using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NWSDB.Data.Context;
using NWSDB.Models.DTOs;
using NWSDB.Models.Entities;
using System.Security.Claims;

namespace NWSDB.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UsageController : ControllerBase
    {
        private readonly NwsdbDbContext _context;

        public UsageController(NwsdbDbContext context)
        {
            _context = context;
        }

        // =========================================================
        // HELPER - GET LOGGED-IN USER ID
        // =========================================================
        private int GetLoggedInUserId()
        {
            var userIdClaim =
                User.FindFirst(
                    ClaimTypes.NameIdentifier
                );

            if (userIdClaim == null)
            {
                return 0;
            }

            return int.Parse(
                userIdClaim.Value
            );
        }

        // =========================================================
        // ADMIN - GET ALL WATER USAGE
        // GET: api/Usage
        // =========================================================
        [HttpGet]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> GetAllUsage()
        {
            var usageRecords =
                await _context.WaterUsages
                    .OrderByDescending(
                        u => u.UsageId
                    )
                    .Select(u =>
                        new UsageResponse
                        {
                            UsageId =
                                u.UsageId,

                            CustomerId =
                                u.CustomerId,

                            Period =
                                u.Period,

                            UsageValue =
                                u.UsageValue
                        })
                    .ToListAsync();

            return Ok(usageRecords);
        }

        // =========================================================
        // GET USAGE HISTORY BY CUSTOMER
        // GET: api/Usage/customer/1
        // =========================================================
        [HttpGet("customer/{customerId}")]
        public async Task<IActionResult> GetUsageHistory(
            int customerId)
        {
            var customerExists =
                await _context.Customers
                    .AnyAsync(c =>
                        c.CustomerId == customerId
                    );

            if (!customerExists)
            {
                return NotFound(
                    new
                    {
                        message =
                            "Customer not found."
                    }
                );
            }

            if (!User.IsInRole("Administrator"))
            {
                int loggedInUserId =
                    GetLoggedInUserId();

                var customerBelongsToUser =
                    await _context.Customers
                        .AnyAsync(c =>
                            c.CustomerId == customerId &&
                            c.UserId == loggedInUserId
                        );

                if (!customerBelongsToUser)
                {
                    return Forbid();
                }
            }

            var usageRecords =
                await _context.WaterUsages
                    .Where(u =>
                        u.CustomerId == customerId
                    )
                    .OrderByDescending(
                        u => u.UsageId
                    )
                    .Select(u =>
                        new UsageResponse
                        {
                            UsageId =
                                u.UsageId,

                            CustomerId =
                                u.CustomerId,

                            Period =
                                u.Period,

                            UsageValue =
                                u.UsageValue
                        })
                    .ToListAsync();

            return Ok(usageRecords);
        }

        // =========================================================
        // GET CURRENT USAGE
        // GET: api/Usage/current/1
        // =========================================================
        [HttpGet("current/{customerId}")]
        public async Task<IActionResult> GetCurrentUsage(
            int customerId)
        {
            var customer =
                await _context.Customers
                    .FirstOrDefaultAsync(c =>
                        c.CustomerId == customerId
                    );

            if (customer == null)
            {
                return NotFound(
                    new
                    {
                        message =
                            "Customer not found."
                    }
                );
            }

            if (!User.IsInRole("Administrator"))
            {
                int loggedInUserId =
                    GetLoggedInUserId();

                if (customer.UserId !=
                    loggedInUserId)
                {
                    return Forbid();
                }
            }

            var usage =
                await _context.WaterUsages
                    .Where(u =>
                        u.CustomerId == customerId
                    )
                    .OrderByDescending(
                        u => u.UsageId
                    )
                    .Select(u =>
                        new UsageResponse
                        {
                            UsageId =
                                u.UsageId,

                            CustomerId =
                                u.CustomerId,

                            Period =
                                u.Period,

                            UsageValue =
                                u.UsageValue
                        })
                    .FirstOrDefaultAsync();

            if (usage == null)
            {
                return NotFound(
                    new
                    {
                        message =
                            "No water usage record found."
                    }
                );
            }

            return Ok(usage);
        }

        // =========================================================
        // GET USAGE BY ID
        // GET: api/Usage/5
        // =========================================================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUsage(
            int id)
        {
            var usageEntity =
                await _context.WaterUsages
                    .FirstOrDefaultAsync(u =>
                        u.UsageId == id
                    );

            if (usageEntity == null)
            {
                return NotFound(
                    new
                    {
                        message =
                            "Water usage record not found."
                    }
                );
            }

            if (!User.IsInRole("Administrator"))
            {
                int loggedInUserId =
                    GetLoggedInUserId();

                var customerBelongsToUser =
                    await _context.Customers
                        .AnyAsync(c =>
                            c.CustomerId ==
                            usageEntity.CustomerId &&
                            c.UserId ==
                            loggedInUserId
                        );

                if (!customerBelongsToUser)
                {
                    return Forbid();
                }
            }

            var response =
                new UsageResponse
                {
                    UsageId =
                        usageEntity.UsageId,

                    CustomerId =
                        usageEntity.CustomerId,

                    Period =
                        usageEntity.Period,

                    UsageValue =
                        usageEntity.UsageValue
                };

            return Ok(response);
        }

        // =========================================================
        // CREATE USAGE
        // POST: api/Usage
        // =========================================================
        [HttpPost]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> CreateUsage(
            CreateUsageRequest request)
        {
            var customerExists =
                await _context.Customers
                    .AnyAsync(c =>
                        c.CustomerId ==
                        request.CustomerId
                    );

            if (!customerExists)
            {
                return BadRequest(
                    new
                    {
                        message =
                            "Customer does not exist."
                    }
                );
            }

            if (request.UsageValue < 0)
            {
                return BadRequest(
                    new
                    {
                        message =
                            "Usage value cannot be negative."
                    }
                );
            }

            var usage =
                new WaterUsage
                {
                    CustomerId =
                        request.CustomerId,

                    Period =
                        request.Period,

                    UsageValue =
                        request.UsageValue
                };

            _context.WaterUsages.Add(
                usage
            );

            await _context
                .SaveChangesAsync();

            var response =
                new UsageResponse
                {
                    UsageId =
                        usage.UsageId,

                    CustomerId =
                        usage.CustomerId,

                    Period =
                        usage.Period,

                    UsageValue =
                        usage.UsageValue
                };

            return CreatedAtAction(
                nameof(GetUsage),
                new
                {
                    id = usage.UsageId
                },
                response
            );
        }

        // =========================================================
        // UPDATE USAGE
        // PUT: api/Usage/5
        // =========================================================
        [HttpPut("{id}")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> UpdateUsage(
            int id,
            UpdateUsageRequest request)
        {
            var usage =
                await _context.WaterUsages
                    .FindAsync(id);

            if (usage == null)
            {
                return NotFound(
                    new
                    {
                        message =
                            "Water usage record not found."
                    }
                );
            }

            var customerExists =
                await _context.Customers
                    .AnyAsync(c =>
                        c.CustomerId ==
                        request.CustomerId
                    );

            if (!customerExists)
            {
                return BadRequest(
                    new
                    {
                        message =
                            "Customer does not exist."
                    }
                );
            }

            if (request.UsageValue < 0)
            {
                return BadRequest(
                    new
                    {
                        message =
                            "Usage value cannot be negative."
                    }
                );
            }

            usage.CustomerId =
                request.CustomerId;

            usage.Period =
                request.Period;

            usage.UsageValue =
                request.UsageValue;

            await _context
                .SaveChangesAsync();

            return NoContent();
        }

        // =========================================================
        // DELETE USAGE
        // DELETE: api/Usage/5
        // =========================================================
        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> DeleteUsage(
            int id)
        {
            var usage =
                await _context.WaterUsages
                    .FindAsync(id);

            if (usage == null)
            {
                return NotFound(
                    new
                    {
                        message =
                            "Water usage record not found."
                    }
                );
            }

            _context.WaterUsages.Remove(
                usage
            );

            await _context
                .SaveChangesAsync();

            return NoContent();
        }
    }
}