using Azure.Identity;

using ReadAzureAppConfigsWebApp;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

//read the endpoint from the configuration file
string endpoint = builder.Configuration["Endpoints:AppConfiguration"] ?? throw new InvalidOperationException("AppConfig:Endpoint is not configured.");

//load configuration from Azure App Configuration
builder.Configuration.AddAzureAppConfiguration(options =>
{
    options.Connect(new Uri(endpoint), new DefaultAzureCredential()).
           ConfigureClientOptions(clientOptions =>
           {
               // Increase retry timeouts for slow network connections
               clientOptions.Retry.NetworkTimeout = TimeSpan.FromSeconds(300);
           }); ;

});
//bind the configuration section to the ExternalServices class
builder.Services.Configure<ExternalServices>(builder.Configuration.GetSection("ExternalServices"));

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
