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
    public class PaymentsController : ControllerBase
    {
        private readonly NwsdbDbContext _context;

        public PaymentsController(NwsdbDbContext context)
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
        // ADMIN - GET ALL PAYMENTS
        // GET: api/Payments
        // =========================================================
        [HttpGet]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> GetAllPayments()
        {
            var payments =
                await _context.Payments
                    .OrderByDescending(
                        p => p.PaymentDate
                    )
                    .Select(p =>
                        new PaymentResponse
                        {
                            PaymentId =
                                p.PaymentId,

                            CustomerId =
                                p.CustomerId,

                            BillId =
                                p.BillId,

                            Amount =
                                p.Amount,

                            PaymentDate =
                                p.PaymentDate,

                            ReferenceNumber =
                                p.ReferenceNumber,

                            Status =
                                p.Status
                        })
                    .ToListAsync();

            return Ok(payments);
        }

        // =========================================================
        // GET PAYMENT HISTORY BY CUSTOMER
        // GET: api/Payments/customer/1
        // =========================================================
        [HttpGet("customer/{customerId}")]
        public async Task<IActionResult> GetPaymentHistory(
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

            var payments =
                await _context.Payments
                    .Where(p =>
                        p.CustomerId == customerId
                    )
                    .OrderByDescending(
                        p => p.PaymentDate
                    )
                    .Select(p =>
                        new PaymentResponse
                        {
                            PaymentId =
                                p.PaymentId,

                            CustomerId =
                                p.CustomerId,

                            BillId =
                                p.BillId,

                            Amount =
                                p.Amount,

                            PaymentDate =
                                p.PaymentDate,

                            ReferenceNumber =
                                p.ReferenceNumber,

                            Status =
                                p.Status
                        })
                    .ToListAsync();

            return Ok(payments);
        }

        // =========================================================
        // GET PAYMENT BY ID
        // GET: api/Payments/5
        // =========================================================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPayment(
            int id)
        {
            var paymentEntity =
                await _context.Payments
                    .FirstOrDefaultAsync(p =>
                        p.PaymentId == id
                    );

            if (paymentEntity == null)
            {
                return NotFound(
                    new
                    {
                        message =
                            "Payment not found."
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
                            paymentEntity.CustomerId &&
                            c.UserId ==
                            loggedInUserId
                        );

                if (!customerBelongsToUser)
                {
                    return Forbid();
                }
            }

            var response =
                new PaymentResponse
                {
                    PaymentId =
                        paymentEntity.PaymentId,

                    CustomerId =
                        paymentEntity.CustomerId,

                    BillId =
                        paymentEntity.BillId,

                    Amount =
                        paymentEntity.Amount,

                    PaymentDate =
                        paymentEntity.PaymentDate,

                    ReferenceNumber =
                        paymentEntity.ReferenceNumber,

                    Status =
                        paymentEntity.Status
                };

            return Ok(response);
        }

        // =========================================================
        // CREATE PAYMENT
        // POST: api/Payments
        // =========================================================
        [HttpPost]
        public async Task<IActionResult> CreatePayment(
            CreatePaymentRequest request)
        {
            var customer =
                await _context.Customers
                    .FirstOrDefaultAsync(c =>
                        c.CustomerId ==
                        request.CustomerId
                    );

            if (customer == null)
            {
                return BadRequest(
                    new
                    {
                        message =
                            "Customer does not exist."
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

            var bill =
                await _context.Bills
                    .FirstOrDefaultAsync(b =>
                        b.BillId ==
                        request.BillId
                    );

            if (bill == null)
            {
                return BadRequest(
                    new
                    {
                        message =
                            "Bill does not exist."
                    }
                );
            }

            if (bill.CustomerId !=
                request.CustomerId)
            {
                return BadRequest(
                    new
                    {
                        message =
                            "Bill does not belong to this customer."
                    }
                );
            }

            if (bill.Status == "Paid")
            {
                return BadRequest(
                    new
                    {
                        message =
                            "This bill has already been paid."
                    }
                );
            }

            if (request.Amount <= 0)
            {
                return BadRequest(
                    new
                    {
                        message =
                            "Payment amount must be greater than zero."
                    }
                );
            }

            if (request.Amount !=
                bill.Amount)
            {
                return BadRequest(
                    new
                    {
                        message =
                            "Payment amount must match the bill amount."
                    }
                );
            }

            var payment =
                new Payment
                {
                    CustomerId =
                        request.CustomerId,

                    BillId =
                        request.BillId,

                    Amount =
                        request.Amount,

                    PaymentDate =
                        DateTime.UtcNow,

                    ReferenceNumber =
                        "PAY-" +
                        Guid.NewGuid()
                            .ToString("N")[..10]
                            .ToUpper(),

                    Status =
                        "Successful"
                };

            _context.Payments.Add(
                payment
            );

            bill.Status =
                "Paid";

            await _context
                .SaveChangesAsync();

            var response =
                new PaymentResponse
                {
                    PaymentId =
                        payment.PaymentId,

                    CustomerId =
                        payment.CustomerId,

                    BillId =
                        payment.BillId,

                    Amount =
                        payment.Amount,

                    PaymentDate =
                        payment.PaymentDate,

                    ReferenceNumber =
                        payment.ReferenceNumber,

                    Status =
                        payment.Status
                };

            return CreatedAtAction(
                nameof(GetPayment),
                new
                {
                    id = payment.PaymentId
                },
                response
            );
        }

        // =========================================================
        // DELETE PAYMENT
        // DELETE: api/Payments/5
        // =========================================================
        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> DeletePayment(
            int id)
        {
            var payment =
                await _context.Payments
                    .FindAsync(id);

            if (payment == null)
            {
                return NotFound(
                    new
                    {
                        message =
                            "Payment not found."
                    }
                );
            }

            _context.Payments.Remove(
                payment
            );

            await _context
                .SaveChangesAsync();

            return NoContent();
        }
    }
}
