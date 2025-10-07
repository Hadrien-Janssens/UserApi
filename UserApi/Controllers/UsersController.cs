using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserApi.Database;
using UserApi.Dtos.UserDtos;
using UserApi.Models;

namespace UserApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<UsersController> _logger;

        public UsersController(AppDbContext context, ILogger<UsersController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/Users
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetUser(
            [FromQuery] string? Firstname,
            [FromQuery] string? Lastname,
            CancellationToken cancellationToken)
        {

            Firstname = Firstname?.Trim();
            Lastname = Lastname?.Trim();

            var query = _context.Users.AsQueryable();

            //TODO: DRY => I can refactor the code below but not for this technical test 
            // Note : Contains(), plutôt que StartsWith et EndsWith, serait plus polyvalant; mais ce n'est pas ce qui est demandé
            if (!string.IsNullOrEmpty(Firstname))
                query = query.Where(u => !string.IsNullOrEmpty(u.Firstname) && (u.Firstname.ToLower().StartsWith(Firstname.ToLower()) || u.Firstname.ToLower().EndsWith(Firstname.ToLower())));

            if (!string.IsNullOrEmpty(Lastname))
                query = query.Where(u => !string.IsNullOrEmpty(u.Lastname) && (u.Lastname.ToLower().StartsWith(Lastname.ToLower()) || u.Lastname.EndsWith(Lastname.ToLower())));

            var users = await query.ToListAsync(cancellationToken);

            var usersDto = users.Select(user => new UserDto
            {
                Id = user.Id,
                Firstname = user.Firstname,
                Lastname = user.Lastname
            });

            return Ok(usersDto);
        }

        // GET: api/Users/5
        [HttpGet("{id}")]
        public async Task<ActionResult<UserDto>> GetUser(Guid id, CancellationToken cancellationToken)
        {
            var user = await _context.Users.FindAsync(new object[] { id }, cancellationToken);

            if (user == null)
            {
                return NotFound();
            }

            var userDto = new UserDto()
            {
                Id = user.Id,
                Firstname = user.Firstname,
                Lastname = user.Lastname
            };
            
            return Ok(userDto);
        }

        // PUT: api/Users/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutUser(Guid id, UpdateUserDto updateUserDto, CancellationToken cancellationToken)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                return NotFound();
            }

            user.Firstname = updateUserDto.Firstname;
            user.Lastname = updateUserDto.Lastname;

            _context.Entry(user).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync(cancellationToken);

                //TODO: If user data contains password => remove password before the log or create DTO for userLog ?
                _logger.LogInformation("User: {UserJson} has been modifed with success", JsonSerializer.Serialize(user));

            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UserExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/Users
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<UserDto>> PostUser(CreateUserDto createUserDto, CancellationToken cancellationToken)
        {
            var user = new User
            {
                Firstname = createUserDto.Firstname,
                Lastname = createUserDto.Lastname
            };

            _context.Users.Add(user);

            await _context.SaveChangesAsync(cancellationToken);

            //TODO: If user data contains password => remove password before the log or create DTO for userLog ?
            _logger.LogInformation("User: {UserJson} has been created with success", JsonSerializer.Serialize(user));

            var userDto = new UserDto()
            {
                Id = user.Id,
                Firstname = user.Firstname,
                Lastname = user.Lastname
            };

            return CreatedAtAction("GetUser", new { id = user.Id }, userDto);
        }

        // DELETE: api/Users/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(Guid id, CancellationToken cancellationToken)
        {
            var user = await _context.Users.FindAsync(id, cancellationToken);

            if (user == null)
            {
                return NotFound();
            }

            _context.Users.Remove(user);

            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("User: {UserJson} has been deleted with success", JsonSerializer.Serialize(user));

            return NoContent();
        }

        private bool UserExists(Guid id)
        {
            return _context.Users.Any(e => e.Id == id);
        }
    }
    
}
