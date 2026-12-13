using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

using System.Security.Cryptography;
using System.Net;

namespace DBapplication;

// Temporary listener for phone sharing on the selected Windows network adapter.
internal sealed class LocalApi : IAsyncDisposable
{
    WebApplication? server;
    public async Task<string> StartAsync(IPAddress phoneAddress)
    {
        if (!DBManager.HasAdministrator())
            throw new InvalidOperationException("Create the administrator on this PC before pairing.");
        string key = Convert.ToHexString(RandomNumberGenerator.GetBytes(16));
        string path = "/join/" + key;
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            ContentRootPath = AppContext.BaseDirectory,
            ApplicationName = typeof(LocalApi).Assembly.GetName().Name
        });
        builder.WebHost.ConfigureKestrel(k => k.Listen(phoneAddress, 0));
        builder.Services.AddDistributedMemoryCache();
        builder.Services.AddSession(opt =>
        {
            opt.Cookie.Name = "Galab.Phone." + key[..8];
            opt.Cookie.HttpOnly = true;
            opt.Cookie.SameSite = SameSiteMode.Strict;
            opt.IdleTimeout = TimeSpan.FromHours(2);
        });
        var app = server = builder.Build();
        app.UseSession();
        app.MapGet(path, (HttpContext ctx) =>
        {
            ctx.Response.Headers.CacheControl = "no-store";
            ctx.Response.Headers["Referrer-Policy"] = "same-origin";
            ctx.Session.SetString("pair", key);
            return Results.Json(new { galab = 3 });
        });
        // Mobile clients use the operation named in the URL. Only customer
        // operations are exposed here. Staff actions stay in Windows Forms.
        app.MapPost("/api/{action}", (string action, HttpContext context, Dictionary<string, string> data) =>
        {
            if (action is not ("dashboard" or "register" or "login" or "logout" or
                "password" or "order" or "cancel" or "rate")) return Results.NotFound();
            if (context.Request.Headers.Origin.ToString() != "http://" + context.Request.Host ||
                context.Request.Host.Host != (phoneAddress).ToString() ||
                context.Session.GetString("pair") != key) return Results.BadRequest();
            try
            {
                var service = new Controller(context.Session.GetInt32("uid") ?? 0);
                data["action"] = action == "dashboard" ? "" : action;
                var response = service.Execute(data, customerOnly: true);
                if (service.UserId == 0) context.Session.Remove("uid");
                else context.Session.SetInt32("uid", service.UserId);
                return Results.Json(response);
            }
            catch (RuleException e) { return Results.Json(new { error = e.Message }); }
            catch (SqlException e)
            {
                app.Logger.LogError(e, "Database operation failed");
                var message = e.Number switch
                {
                    2601 or 2627 => "That email, name or transaction already exists.",
                    547 => "Check remaining stock and the selected records.",
                    _ => "Database operation failed. Refresh and try again."
                };
                return Results.Json(new { error = message });
            }
            catch (OverflowException) { return Results.Json(new { error = "Order or purchase amount is too large." }); }
        });
        await app.StartAsync();
        return app.Urls.Single() + path;
    }

    public async ValueTask DisposeAsync()
    {
        if (server is null) return;
        await server.StopAsync();
        await server.DisposeAsync();
    }
}
