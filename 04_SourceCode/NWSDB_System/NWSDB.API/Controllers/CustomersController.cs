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
    public class CustomersController : ControllerBase
    {
        private readonly NwsdbDbContext _context;

        public CustomersController(NwsdbDbContext context)
        {
            _context = context;
        }


        // =========================================================
        // GET: api/Customers
        // Administrator only
        // =========================================================
        [HttpGet]
        [Authorize(Roles = "Administrator")]
        public async Task<ActionResult<IEnumerable<CustomerResponse>>> GetCustomers()
        {
            var customers = await _context.Customers
                .Select(c => new CustomerResponse
                {
                    CustomerId = c.CustomerId,
                    UserId = c.UserId,
                    AccountNumber = c.AccountNumber,
                    FullName = c.FullName,
                    Address = c.Address,
                    Phone = c.Phone,
                    Email = c.Email
                })
                .ToListAsync();

            return Ok(customers);
        }


        // =========================================================
        // GET: api/Customers/me
        // Logged-in customer can retrieve only own customer details
        // =========================================================
        [HttpGet("me")]
        public async Task<ActionResult<CustomerResponse>> GetMyCustomer()
        {
            var userIdClaim =
                User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null)
            {
                return Unauthorized();
            }

            if (!int.TryParse(userIdClaim.Value, out int userId))
            {
                return Unauthorized();
            }

            var customer = await _context.Customers
                .Where(c => c.UserId == userId)
                .Select(c => new CustomerResponse
                {
                    CustomerId = c.CustomerId,
                    UserId = c.UserId,
                    AccountNumber = c.AccountNumber,
                    FullName = c.FullName,
                    Address = c.Address,
                    Phone = c.Phone,
                    Email = c.Email
                })
                .FirstOrDefaultAsync();

            if (customer == null)
            {
                return NotFound(new
                {
                    message = "Customer account not found."
                });
            }

            return Ok(customer);
        }


        // =========================================================
        // GET: api/Customers/5
        // Admin can view anyone
        // Customer can view only their own record
        // =========================================================
        [HttpGet("{id}")]
        public async Task<ActionResult<CustomerResponse>> GetCustomer(int id)
        {
            var customer = await _context.Customers
                .Where(c => c.CustomerId == id)
                .Select(c => new CustomerResponse
                {
                    CustomerId = c.CustomerId,
                    UserId = c.UserId,
                    AccountNumber = c.AccountNumber,
                    FullName = c.FullName,
                    Address = c.Address,
                    Phone = c.Phone,
                    Email = c.Email
                })
                .FirstOrDefaultAsync();

            if (customer == null)
            {
                return NotFound(new
                {
                    message = "Customer not found."
                });
            }

            if (!User.IsInRole("Administrator"))
            {
                var userIdClaim =
                    User.FindFirst(ClaimTypes.NameIdentifier);

                if (userIdClaim == null)
                {
                    return Unauthorized();
                }

                if (!int.TryParse(userIdClaim.Value, out int loggedInUserId))
                {
                    return Unauthorized();
                }

                if (customer.UserId != loggedInUserId)
                {
                    return Forbid();
                }
            }

            return Ok(customer);
        }


        // =========================================================
        // POST: api/Customers
        // Administrator only
        // =========================================================
        [HttpPost]
        [Authorize(Roles = "Administrator")]
        public async Task<ActionResult<Customer>> PostCustomer(
            Customer customer)
        {
            var userExists = await _context.Users
                .AnyAsync(u => u.UserId == customer.UserId);

            if (!userExists)
            {
                return BadRequest(new
                {
                    message = "User does not exist."
                });
            }

            var accountExists = await _context.Customers
                .AnyAsync(c =>
                    c.AccountNumber == customer.AccountNumber);

            if (accountExists)
            {
                return BadRequest(new
                {
                    message = "Account number already exists."
                });
            }

            _context.Customers.Add(customer);

            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetCustomer),
                new
                {
                    id = customer.CustomerId
                },
                customer
            );
        }


        // =========================================================
        // PUT: api/Customers/5
        // Administrator only
        // =========================================================
        [HttpPut("{id}")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> PutCustomer(
            int id,
            Customer customer)
        {
            if (id != customer.CustomerId)
            {
                return BadRequest(new
                {
                    message = "Customer ID mismatch."
                });
            }

            var existingCustomer =
                await _context.Customers
                    .FirstOrDefaultAsync(c =>
                        c.CustomerId == id);

            if (existingCustomer == null)
            {
                return NotFound(new
                {
                    message = "Customer not found."
                });
            }

            var duplicateAccount =
                await _context.Customers
                    .AnyAsync(c =>
                        c.AccountNumber == customer.AccountNumber &&
                        c.CustomerId != id);

            if (duplicateAccount)
            {
                return BadRequest(new
                {
                    message = "Account number already exists."
                });
            }

            existingCustomer.UserId =
                customer.UserId;

            existingCustomer.AccountNumber =
                customer.AccountNumber;

            existingCustomer.FullName =
                customer.FullName;

            existingCustomer.Address =
                customer.Address;

            existingCustomer.Phone =
                customer.Phone;

            existingCustomer.Email =
                customer.Email;

            await _context.SaveChangesAsync();

            return NoContent();
        }


        // =========================================================
        // DELETE: api/Customers/5
        // Administrator only
        // =========================================================
        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> DeleteCustomer(int id)
        {
            var customer =
                await _context.Customers.FindAsync(id);

            if (customer == null)
            {
                return NotFound(new
                {
                    message = "Customer not found."
                });
            }

            _context.Customers.Remove(customer);

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}