using Company.Template.Application.DTOs;
using Company.Template.Application.Interfaces;
using Company.Template.Domain.Entities;
using Company.Template.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Company.Template.API.Endpoints
{
    public static class AuthEndpoints
    {
        public static void MapAuthEndpoints(this WebApplication app)
        {
            app.MapPost("/register", async ([FromServices] IAppDbContext db,
            [FromServices] IAuthService authService,
            [FromServices] IPasswordService passwordService,
            User request) =>
            {
                request.PasswordHash = passwordService.HashPassword(request.PasswordHash);

                await db.Set<User>().AddAsync(request);
                await db.SaveChangesAsync();

                var token = await authService.GenerateJwtTokenAsync(request.Id, request.Role);
                return Results.Ok(new { token });
            });

            app.MapPost("/login", async ([FromServices] IAppDbContext db,
            [FromServices] IAuthService authService,
            [FromServices] IPasswordService passwordService,
            User request) =>
            {
                var user = db.Set<User>().FirstOrDefault(u => u.Username == request.Username);
                if (user == null || !passwordService.VerifyPassword(request.PasswordHash, user.PasswordHash))
                    return Results.Unauthorized();

                var token = await authService.GenerateJwtTokenAsync(user.Id, user.Role);
                return Results.Ok(new { token });
            });

            app.MapPost("/change-password", [Authorize] async (
            [FromServices] IAppDbContext db,
            [FromServices] IPasswordService passwordService,
            ClaimsPrincipal userClaims,
            ChangePasswordRequest request) =>
            {
                var userIdClaim = userClaims.FindFirst("id");
                if (userIdClaim == null)
                    return Results.Unauthorized();

                var userId = Guid.Parse(userIdClaim.Value);

                var user = await db.Set<User>().FindAsync(userId);
                if (user == null)
                    return Results.NotFound("User not found");

                if (!passwordService.VerifyPassword(request.CurrentPassword, user.PasswordHash))
                    return Results.BadRequest("Current password is incorrect");

                user.PasswordHash = passwordService.HashPassword(request.NewPassword);
                await db.SaveChangesAsync();

                return Results.Ok("Password changed successfully");
            });

            app.MapPost("/send-otp", async (
            [FromServices] IAppDbContext db,
            [FromServices] IEmailService emailService,
            [FromServices] IPasswordService passwordService,
            SendOtpRequest request) =>
            {
                var user = db.Set<User>().FirstOrDefault(x => x.Email == request.Email);
                if (user == null)
                    return Results.Ok();

                var otp = OtpService.GenerateOtp();

                user.PasswordResetOtpHash = passwordService.HashPassword(otp);
                user.PasswordResetOtpExpiry = DateTime.UtcNow.AddMinutes(10);

                await db.SaveChangesAsync();

                await emailService.SendAsync(
                    user.Email,
                    "Password Reset OTP",
                    $"Your OTP is: {otp}. It will expire in 10 minutes."
                );

                return Results.Ok("OTP sent if email exists");
            });

            app.MapPost("/verify-otp", async (
            [FromServices] IAppDbContext db,
            [FromServices] IPasswordService passwordService,
            VerifyOtpRequest request) =>
            {
                var user = db.Set<User>().FirstOrDefault(x => x.Email == request.Email);
                if (user == null)
                    return Results.BadRequest("Invalid OTP");

                if (user.PasswordResetOtpExpiry < DateTime.UtcNow)
                    return Results.BadRequest("OTP expired");

                if (!passwordService.VerifyPassword(
                        request.Otp,
                        user.PasswordResetOtpHash!))
                    return Results.BadRequest("Invalid OTP");

                user.PasswordHash = passwordService.HashPassword(request.NewPassword);

                user.PasswordResetOtpHash = null;
                user.PasswordResetOtpExpiry = null;

                await db.SaveChangesAsync();

                return Results.Ok("Password reset successful");
            });

        }
    }
}