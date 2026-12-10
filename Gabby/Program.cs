using Microsoft.AspNetCore.ResponseCompression;
using Gabby.Hubs;
using Gabby.Components;
using Microsoft.EntityFrameworkCore;
using Gabby.Data;
using Gabby.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ChatMessageContext>(options => options.UseSqlite(builder.Configuration.GetConnectionString("chat")));

builder.Services.AddRazorComponents()
    .AddInteractiveWebAssemblyComponents();

builder.Services.AddSignalR();

builder.Services.AddResponseCompression(opts =>
{
    opts.MimeTypes = ResponseCompressionDefaults.MimeTypes.Concat(
        ["application/octet-stream"]);
});

var app = builder.Build();

app.UseResponseCompression();

if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(Gabby.Client._Imports).Assembly);

app.MapHub<ChatHub>("/chathub");

app.MapMessagesEndpoint();
app.MapUsersEndpoint();
app.MigrateDb();

app.Run();