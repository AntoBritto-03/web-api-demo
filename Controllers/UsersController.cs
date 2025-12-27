using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WEB_API.Properties.Models;

// using WEB_API.Models;
using WEB_API.Properties.Services;
namespace WEB_API.Properties.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly ApplicationDBContext _db;
        public UsersController(ApplicationDBContext db) => _db = db;
        [HttpGet]

        public async Task<IActionResult> GetUsers()
        {
            var list = await _db.Users.ToListAsync();
            return Ok(list);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUser(int id)
        {
            var user = await _db.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }
            return Ok(user);
        }

        [HttpPost]
        public async Task<IActionResult> AddUser([FromBody] Users user)
        {
            if (user == null)
            {
                return BadRequest();
            }

            _db.Users.Add(user);
            await _db.SaveChangesAsync();
            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] Users user)
        {
            // Force the body ID to match the URL ID
            user.ID = id;

            // Check if the user exists in DB
            var exists = await _db.Users.AsNoTracking().AnyAsync(u => u.ID == id);
            if (!exists)
            {
                return NotFound(new { message = "User not found" });
            }

            // Update user
            _db.Users.Update(user);
            await _db.SaveChangesAsync();

            return Ok(user);
        }



    }}