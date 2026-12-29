using DataverseMVCIntegration.Authentication;
using DataverseMVCIntegration.Configuration;
using DataverseMVCIntegration.Services;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.Configure<DataverseOptions>(
    builder.Configuration.GetSection(DataverseOptions.SectionName));

builder.Services.AddSingleton<IDataverseTokenProvider, DataverseTokenProvider>();
builder.Services.AddHttpClient<IDataverseService, DataverseService>((serviceProvider, httpClient) =>
{
    var options = serviceProvider
        .GetRequiredService<IOptions<DataverseOptions>>()
        .Value;

    httpClient.BaseAddress = new Uri(
        options.IsConfigured
            ? options.BaseUrl.TrimEnd('/') + "/"
            : "https://localhost/");
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
