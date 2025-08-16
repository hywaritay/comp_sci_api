using CompSci.Domain;
using CompSci.Domain.Infrastructure;
using CompSci.Domain.Injector;
using CompSci.Domain.Middleware;
using CompSci.Domain.Provider.Jwt;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Logging;
using Microsoft.OpenApi.Models;
using Serilog;
using Swashbuckle.AspNetCore.SwaggerGen;

var builder = WebApplication.CreateBuilder(args);

IdentityModelEventSource.ShowPII = true;
/*builder.Services.AddDbContext<CompSciContext>(o => o.UseSqlServer(CompSciCrypto.Decrypt(builder.Configuration.GetConnectionString("comp_sci"))));*/
builder.Services.AddDbContext<CompSciContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("comp_sci")));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddHttpContextAccessor();
builder.Services.AddLogging(); 
builder.Services.AddHttpClient();

builder.Services.AddTransient<DbContext, CompSciContext>();
builder.Services.AddScoped<Functions>();

builder.Services.RegisterDependenciesApiCore();
builder.Services.AddSwaggerGen(d =>
{
    d.SwaggerDoc(Consts.SwaggerDocName.Other.Slug, new OpenApiInfo {Title = Consts.SwaggerDocName.Other.Title, Version = Consts.SwaggerDocName.Other.Version, Description = Consts.SwaggerDocName.Other.Description, Contact = new OpenApiContact { Name = Consts.SwaggerDocName.Other.Name }});
    d.SwaggerDoc(Consts.SwaggerDocName.Authenticate.Slug, new OpenApiInfo {Title = Consts.SwaggerDocName.Authenticate.Title, Version = Consts.SwaggerDocName.Authenticate.Version, Description = Consts.SwaggerDocName.Authenticate.Description, Contact = new OpenApiContact { Name = Consts.SwaggerDocName.Authenticate.Name }});
    d.SwaggerDoc(Consts.SwaggerDocName.SecureAdmin.Slug, new OpenApiInfo {Title = Consts.SwaggerDocName.SecureAdmin.Title, Version = Consts.SwaggerDocName.SecureAdmin.Version, Description = Consts.SwaggerDocName.SecureAdmin.Description, Contact = new OpenApiContact { Name = Consts.SwaggerDocName.SecureAdmin.Name }});
    d.SwaggerDoc(Consts.SwaggerDocName.SecureAlert.Slug, new OpenApiInfo {Title = Consts.SwaggerDocName.SecureAlert.Title, Version = Consts.SwaggerDocName.SecureAlert.Version, Description = Consts.SwaggerDocName.SecureAlert.Description, Contact = new OpenApiContact { Name = Consts.SwaggerDocName.SecureAlert.Name }});
    d.SwaggerDoc(Consts.SwaggerDocName.SecureCrypto.Slug, new OpenApiInfo {Title = Consts.SwaggerDocName.SecureCrypto.Title, Version = Consts.SwaggerDocName.SecureCrypto.Version, Description = Consts.SwaggerDocName.SecureCrypto.Description, Contact = new OpenApiContact { Name = Consts.SwaggerDocName.SecureCrypto.Name }});
    d.SwaggerDoc(Consts.SwaggerDocName.SecureOtp.Slug, new OpenApiInfo {Title = Consts.SwaggerDocName.SecureOtp.Title, Version = Consts.SwaggerDocName.SecureOtp.Version, Description = Consts.SwaggerDocName.SecureOtp.Description, Contact = new OpenApiContact { Name = Consts.SwaggerDocName.SecureOtp.Name }});
});
builder.Services.Configure<SwaggerGeneratorOptions>(options =>
{
    options.InferSecuritySchemes = true;
});

builder.Services.AddAuthorization(auth =>
{
    auth.AddPolicy(JwtBearerDefaults.AuthenticationScheme, new AuthorizationPolicyBuilder()
        .AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme)
        .RequireAuthenticatedUser().Build());
});
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
builder.Services.ConfigureOptions<JwtOptionsSetup>();
builder.Services.ConfigureOptions<JwtBearerOptionsSetup>();

builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
}
app.UseExceptionHandler("/Log");
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console() 
    .WriteTo.File("log/log-.log", rollingInterval: RollingInterval.Day) // Writes to file with daily rolling
    .CreateLogger();
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint($"/swagger/{Consts.SwaggerDocName.Other.Slug}/swagger.json", Consts.SwaggerDocName.Other.Name);
    c.SwaggerEndpoint($"/swagger/{Consts.SwaggerDocName.Authenticate.Slug}/swagger.json", Consts.SwaggerDocName.Authenticate.Name);
    c.SwaggerEndpoint($"/swagger/{Consts.SwaggerDocName.SecureAdmin.Slug}/swagger.json", Consts.SwaggerDocName.SecureAdmin.Name);
    c.SwaggerEndpoint($"/swagger/{Consts.SwaggerDocName.SecureAlert.Slug}/swagger.json", Consts.SwaggerDocName.SecureAlert.Name);
    c.SwaggerEndpoint($"/swagger/{Consts.SwaggerDocName.SecureCrypto.Slug}/swagger.json", Consts.SwaggerDocName.SecureCrypto.Name);
    c.SwaggerEndpoint($"/swagger/{Consts.SwaggerDocName.SecureOtp.Slug}/swagger.json", Consts.SwaggerDocName.SecureOtp.Name);
});

app.UseCors(policyBuilder =>
{
    policyBuilder.AllowAnyOrigin();
    policyBuilder.AllowAnyMethod();
    policyBuilder.AllowAnyHeader();
});
app.UseExceptionHandleMiddleware();
app.UseMiddleware<UserGuardMiddleware>();
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseRouting();
app.UseAuthorization();

app.MapControllers();

app.Run();
