using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace SignUpWithOtp.Controllers;


[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public AuthController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpPost("sendotp")]
    public async Task<IActionResult> SendOtp([FromBody] RegisterDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        if (dto.Password != dto.ConfirmPassword)
        {
            return BadRequest("Passwords do not match");
        }

        var existingUser = await _context.Users.FirstOrDefaultAsync(x => x.Email == dto.Email);

        if (existingUser != null && existingUser.IsVerified)
        {
            return BadRequest("Email Already exist");
        }

        var otp = Random.Shared.Next(100000, 1000000).ToString();

        var otpRecord = await _context.OtpVerifications.FirstOrDefaultAsync(x => x.Email == dto.Email);

        if (otpRecord == null)
        {
            otpRecord = new OtpVerification
            {
                Email = dto.Email
            };
            _context.OtpVerifications.Add(otpRecord);
        }

        otpRecord.Otp = otp;
        otpRecord.ExpiryTime = DateTime.UtcNow.AddMinutes(5);

        if (existingUser == null)
        {
            _context.Users.Add(new User
            {
                Name = dto.Name,
                Email = dto.Email,
                Password = dto.Password,
                IsVerified = false
            });
        }
        else
        {
            existingUser.Name = dto.Name;
            existingUser.Password = dto.Password;
            existingUser.IsVerified = false;
        }

        _context.SaveChanges();

        return Ok(new
            {
                Message = "OTP Generated",
                Otp = otp
            });
    } 

    [HttpPost("verifyotp")]
    public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpDto dto)
    {
        var otpRecord = await _context.OtpVerifications.FirstOrDefaultAsync(x => x.Email == dto.Email);

        if (otpRecord == null)
        {
            return BadRequest("OTP not found");
        }

        if (otpRecord.ExpiryTime < DateTime.UtcNow)
        {
            _context.OtpVerifications.Remove(otpRecord);
            await _context.SaveChangesAsync();
            return BadRequest("OTP expired");
        }

        if (!string.Equals(otpRecord.Otp, dto.Otp, StringComparison.Ordinal))
        {
            return BadRequest("Invalid OTP");
        }

        var user = await _context.Users.FirstOrDefaultAsync(x => x.Email == dto.Email);

        if (user == null)
        {
            return BadRequest("User not found");
        }

        user.IsVerified = true;
        _context.OtpVerifications.Remove(otpRecord);

        await _context.SaveChangesAsync();

        return Ok(new
        {
            Message = "Registration completed"
        });
    }

}    
