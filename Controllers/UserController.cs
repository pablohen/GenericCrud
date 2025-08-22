using System.ComponentModel.DataAnnotations;
using GenericCrud.Models;
using GenericCrud.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace GenericCrud.Controllers;

[Route("users")]
[ApiController]
public class UserController(IUserRepository userRepository) : ControllerBase
{
    private readonly IUserRepository _userRepository = userRepository;

    [HttpGet("")]
    public async Task<ActionResult<IEnumerable<User>>> GetAll()
    {
        var users = await _userRepository.GetAllAsync();

        return Ok(users);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<User>> GetById([Required] Guid id)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest();
        }

        var user = await _userRepository.GetByIdAsync(id);

        if (user == null)
        {
            return NotFound();
        }

        return Ok(user);
    }

    [HttpPost("")]
    public async Task<ActionResult<User>> Create([FromBody] CreateUserRequest input)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest();
        }

        var user = await _userRepository.CreateAsync(input);

        if (user == null)
        {
            return BadRequest("Could not create user");
        }

        return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
    }

    [HttpPut("")]
    public async Task<ActionResult<User>> Update([FromBody] UpdateUserRequest input)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest();
        }

        await _userRepository.UpdateAsync(input);

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete([Required] Guid id)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest();
        }

        await _userRepository.DeleteAsync(id);

        return NoContent();
    }
}
