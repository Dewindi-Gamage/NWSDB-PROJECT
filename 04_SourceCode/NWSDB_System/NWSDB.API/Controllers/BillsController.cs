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
    public class BillsController : ControllerBase
    {
        private readonly NwsdbDbContext _context;

        public BillsController(NwsdbDbContext context)
        {
            _context = context;
        }

        // =========================================================
       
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
        //  CHECK CUSTOMER ACCESS
        // =========================================================
        private async Task<bool> CanAccessCustomer(
            int customerId)
        {
            // Administrator can access any customer
            if (User.IsInRole("Administrator"))
            {
                return true;
            }

            int loggedInUserId =
                GetLoggedInUserId();

            if (loggedInUserId == 0)
            {
                return false;
            }

            return await _context.Customers
                .AnyAsync(c =>
                    c.CustomerId == customerId &&
                    c.UserId == loggedInUserId
                );
        }

        // =========================================================
        // ADMIN - GET ALL BILLS
        // GET: api/Bills
        // =========================================================
        [HttpGet]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> GetAllBills()
        {
            var bills =
                await _context.Bills
                    .OrderByDescending(
                        b => b.DueDate
                    )
                    .Select(b =>
                        new BillResponse
                        {
                            BillId =
                                b.BillId,

                            CustomerId =
                                b.CustomerId,

                            BillingPeriod =
                                b.BillingPeriod,

                            Amount =
                                b.Amount,

                            DueDate =
                                b.DueDate,

                            Status =
                                b.Status
                        })
                    .ToListAsync();

            return Ok(bills);
        }

        // =========================================================
        // GET BILLS BY CUSTOMER
        
        // =========================================================
        [HttpGet("customer/{customerId}")]
        public async Task<IActionResult>
            GetBillsByCustomer(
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

            if (!await CanAccessCustomer(
                    customerId))
            {
                return Forbid();
            }

            var bills =
                await _context.Bills
                    .Where(b =>
                        b.CustomerId == customerId
                    )
                    .OrderByDescending(
                        b => b.DueDate
                    )
                    .Select(b =>
                        new BillResponse
                        {
                            BillId =
                                b.BillId,

                            CustomerId =
                                b.CustomerId,

                            BillingPeriod =
                                b.BillingPeriod,

                            Amount =
                                b.Amount,

                            DueDate =
                                b.DueDate,

                            Status =
                                b.Status
                        })
                    .ToListAsync();

            return Ok(bills);
        }

        // =========================================================
        // GET CURRENT BILL
        
        // =========================================================
        [HttpGet("current/{customerId}")]
        public async Task<IActionResult>
            GetCurrentBill(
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

            if (!await CanAccessCustomer(
                    customerId))
            {
                return Forbid();
            }

            var bill =
                await _context.Bills
                    .Where(b =>
                        b.CustomerId == customerId
                    )
                    .OrderByDescending(
                        b => b.DueDate
                    )
                    .Select(b =>
                        new BillResponse
                        {
                            BillId =
                                b.BillId,

                            CustomerId =
                                b.CustomerId,

                            BillingPeriod =
                                b.BillingPeriod,

                            Amount =
                                b.Amount,

                            DueDate =
                                b.DueDate,

                            Status =
                                b.Status
                        })
                    .FirstOrDefaultAsync();

            if (bill == null)
            {
                return NotFound(
                    new
                    {
                        message =
                            "No bill found for this customer."
                    }
                );
            }

            return Ok(bill);
        }

        // =========================================================
        // GET BILL BY ID
        // GET: api/Bills/5
        // =========================================================
        [HttpGet("{id}")]
        public async Task<IActionResult>
            GetBill(
                int id)
        {
            var bill =
                await _context.Bills
                    .Where(b =>
                        b.BillId == id
                    )
                    .Select(b =>
                        new BillResponse
                        {
                            BillId =
                                b.BillId,

                            CustomerId =
                                b.CustomerId,

                            BillingPeriod =
                                b.BillingPeriod,

                            Amount =
                                b.Amount,

                            DueDate =
                                b.DueDate,

                            Status =
                                b.Status
                        })
                    .FirstOrDefaultAsync();

            if (bill == null)
            {
                return NotFound(
                    new
                    {
                        message =
                            "Bill not found."
                    }
                );
            }

            if (!await CanAccessCustomer(
                    bill.CustomerId))
            {
                return Forbid();
            }

            return Ok(bill);
        }

        // =========================================================
        // CREATE BILL
        // POST: api/Bills
        // =========================================================
        [HttpPost]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult>
            CreateBill(
                CreateBillRequest request)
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

            if (string.IsNullOrWhiteSpace(
                    request.BillingPeriod))
            {
                return BadRequest(
                    new
                    {
                        message =
                            "Billing period is required."
                    }
                );
            }

            if (request.Amount <= 0)
            {
                return BadRequest(
                    new
                    {
                        message =
                            "Bill amount must be greater than zero."
                    }
                );
            }

            var bill =
                new Bill
                {
                    CustomerId =
                        request.CustomerId,

                    BillingPeriod =
                        request.BillingPeriod,

                    Amount =
                        request.Amount,

                    DueDate =
                        request.DueDate,

                    Status =
                        string.IsNullOrWhiteSpace(
                            request.Status
                        )
                            ? "Unpaid"
                            : request.Status
                };

            _context.Bills.Add(
                bill
            );

            await _context
                .SaveChangesAsync();

            var response =
                new BillResponse
                {
                    BillId =
                        bill.BillId,

                    CustomerId =
                        bill.CustomerId,

                    BillingPeriod =
                        bill.BillingPeriod,

                    Amount =
                        bill.Amount,

                    DueDate =
                        bill.DueDate,

                    Status =
                        bill.Status
                };

            return CreatedAtAction(
                nameof(GetBill),
                new
                {
                    id = bill.BillId
                },
                response
            );
        }

        // =========================================================
        // UPDATE BILL
        // PUT: api/Bills/5
        // =========================================================
        [HttpPut("{id}")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult>
            UpdateBill(
                int id,
                UpdateBillRequest request)
        {
            var bill =
                await _context.Bills
                    .FindAsync(id);

            if (bill == null)
            {
                return NotFound(
                    new
                    {
                        message =
                            "Bill not found."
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

            if (string.IsNullOrWhiteSpace(
                    request.BillingPeriod))
            {
                return BadRequest(
                    new
                    {
                        message =
                            "Billing period is required."
                    }
                );
            }

            if (request.Amount <= 0)
            {
                return BadRequest(
                    new
                    {
                        message =
                            "Bill amount must be greater than zero."
                    }
                );
            }

            bill.CustomerId =
                request.CustomerId;

            bill.BillingPeriod =
                request.BillingPeriod;

            bill.Amount =
                request.Amount;

            bill.DueDate =
                request.DueDate;

            bill.Status =
                request.Status;

            await _context
                .SaveChangesAsync();

            return NoContent();
        }

        // =========================================================
        // DELETE BILL
        // DELETE: api/Bills/5
        // =========================================================
        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult>
            DeleteBill(
                int id)
        {
            var bill =
                await _context.Bills
                    .FindAsync(id);

            if (bill == null)
            {
                return NotFound(
                    new
                    {
                        message =
                            "Bill not found."
                    }
                );
            }

            _context.Bills.Remove(
                bill
            );

            await _context
                .SaveChangesAsync();

            return NoContent();
        }
    }
}