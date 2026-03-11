using Companis.Shared.DTOs.AuthDtos;
using Microsoft.AspNetCore.Mvc;
using Service.Contracts;

namespace Companies.Presentation.Controllers;

[Route("api/token")]
[ApiController]
public class TokenController(IAuthService authenticationService) : ControllerBase
{
    [HttpPost("refresh")]
    public async Task<ActionResult<TokenDto>> RefreshToken(TokenDto token) =>
         Ok(await authenticationService.RefreshTokenAsync(token));
}
