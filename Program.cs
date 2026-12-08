using FrontolLicenseApi.Configurations;
using FrontolLicenseApi.Services;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<FrontolConfiguration>(builder.Configuration.GetSection(FrontolConfiguration.SectionName));
builder.Services.Configure<LocalesConfiguration>(builder.Configuration.GetSection(LocalesConfiguration.SectionName));

builder.Services.AddDbContext<ApplicationDbContext>(opts => opts.UseSqlite("Data Source=data"));
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddHttpClient(FrontolLicenseFetcher.ClientKey, c =>
{
    c.BaseAddress = new Uri("https://lk.frontol.ru");
});
builder.Services.AddHostedService<FrontolLicenseFetcher>();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapOpenApi();
app.MapScalarApiReference();
app.MapControllers();

await app.RunAsync();
