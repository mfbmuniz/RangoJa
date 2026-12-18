using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using RangoJa.Contracts.Requests;
using RangoJa.Core.Interfaces.Services;

namespace RangoJa.API.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(IAccountService accounts, IWebHostEnvironment environment) : ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var result = await accounts.LoginAsync(request);
        return result is null ? Unauthorized(new
        {
            message = "Credenciais inválidas ou usuário indisponível."
        }) : Ok(result);
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(CreateUserRequest request)
    {
        var (user, error) = await accounts.RegisterAsync(request);
        return error is null ? StatusCode(201, user) : BadRequest(new
        {
            message = error
        });
    }

    [HttpPost("forgot-password/email")]
    public async Task<IActionResult> ForgotPasswordByEmail(ForgotPasswordRequest request)
    {
        var token = await accounts.CreateRecoveryTokenAsync(request.Email);
        if (token is not null)
        {
            try
            {
                await accounts.SendRecoveryEmailAsync(request.Email, token);
            }
            catch (Exception)
            {
                return StatusCode(503, new
                {
                    message = "Não foi possível enviar o e-mail de recuperação."
                });
            }
        }

        return Ok(new
        {
            message = "Se o usuário existir e estiver ativo, as instruções serão enviadas."
        });
    }

    [HttpPost("forgot-password/demo")]
    public async Task<IActionResult> ForgotPasswordDemo(ForgotPasswordRequest request)
    {
        if (!environment.IsDevelopment())
        {
            return NotFound();
        }

        var token = await accounts.CreateRecoveryTokenAsync(request.Email);
        return Ok(new
        {
            message = "Recurso de demonstração; token disponível apenas em Development.",
            token
        });
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword(ResetPasswordRequest request)
    {
        return await accounts.ResetPasswordAsync(request) ? Ok(new
        {
            message = "Senha atualizada."
        }) : BadRequest(new
        {
            message = "Token, usuário ou nova senha inválidos."
        });
    }
}
