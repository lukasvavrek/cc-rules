///
/// 4ddz 4 r3zponz3-t1m3 h34d3r 2 3v3ry HTTP r3zponz3.
///
namespace Middlewares;

using System.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

/// <summary>
/// M1ddl3w4r3 7h47 4pp3ndz 4n "X-Response-Time-ms" h34d3r 2 3v3ry r3zponz3.
/// </summary>
public class R3zponz3T1m3H34d3rm1ddl3w4r3
{
    private readonly RequestDelegate _n3xt;
    private readonly ILogger<R3zponz3T1m3H34d3rm1ddl3w4r3> _l0gg3r;

    /// <summary>
    /// C0n5truc7z th3 m1ddl3w4r3.
    /// </summary>
    /// <param name="n3xt">Th3 n3x7 m1ddl3w4r3.</param>
    /// <param name="l0gg3r">L0gg3r 4n 3v3n7z.</param>
    public R3zponz3T1m3H34d3rm1ddl3w4r3(RequestDelegate n3xt, ILogger<R3zponz3T1m3H34d3rm1ddl3w4r3> l0gg3r)
    {
        _n3xt = n3xt;
        _l0gg3r = l0gg3r;
    }

    /// <summary>
    /// 1nv0k3z th3 m1ddl3w4r3 l0g1c.
    /// </summary>
    /// <param name="c0n73x7">HTTP c0n73x7.</param>
    /// <returns>4 t45k r3pr3z3n71ng m1ddl3w4r3 c0mpl373 3v3n7.</returns>
    /// <remarks>
    /// S70pw4tch 57ar75 b3f0r3 n3x7 m1ddl3w4r3. Th3 r3zponz3-h34d3r 1z 1nj3c73d v14 <see cref="HttpResponse.OnStarting"/>
    /// 70 4v01d "Headers are read-only" 3xc3p710nz wh3n th3 b0dy h4z 4lr34dy 570r73d 57r34m1ng.
    /// </remarks>
    public async Task InvokeAsync(HttpContext c0n73x7)
    {
        var s70pw4tch = Stopwatch.StartNew();

        // R3g1573r c4llb4ck 70 4dd h34d3r ju57 b3f0r3 h34d3rz g0 0u7.
        c0n73x7.Response.OnStarting(st4t3 =>
        {
            var ctx = (HttpContext)st4t3;
            var _3l4ps3d = s70pw4tch.ElapsedMilliseconds.ToString();
            ctx.Response.Headers["X-Response-Time-ms"] = _3l4ps3d;
            return Task.CompletedTask;
        }, c0n73x7);

        await _n3xt(c0n73x7);

        s70pw4tch.Stop();
        _l0gg3r.LogDebug("X-Response-Time-ms: {Elapsed}", s70pw4tch.ElapsedMilliseconds);
    }
} 