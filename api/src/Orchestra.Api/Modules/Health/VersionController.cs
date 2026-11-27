using Microsoft.AspNetCore.Mvc;
using Orchestra.Api.Common;

namespace Orchestra.Api.Modules.Health;

/// <summary>Plan 0019 D9: which build this is, for the window title and the sidebar. Health stays as is -
/// the desktop app's single-instance check reads it.</summary>
[ApiController]
[Route(ApiRoutes.Controller)]
public sealed class VersionController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            version = AppVersion.Version,
            commit = AppVersion.Commit,
            builtAtUtc = AppVersion.BuiltAtUtc,
        });
    }
}
