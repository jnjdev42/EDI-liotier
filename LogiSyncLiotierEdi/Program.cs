using LogiSyncLiotierEdi.IServices;
using LogiSyncLiotierEdi.Services;
using LogiSyncLiotierEdi.Utils;
using LogiSyncLiotierEdi.Watchers;
using LogiSyncLiotierEdi.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;


var builder = WebApplication.CreateBuilder(args);


var configuration = builder.Configuration;

builder.Services.AddDbContext<LogiSyncLiotierEdiDbContext>(options =>
    options.UseSqlServer(configuration.GetValue<string>("ConnectionStrings:DefaultConnection")));



var allowedOrigins = configuration.GetValue<string>("AllowedOrigins")?.Split(",") ?? new string[0];


builder.Services.AddHttpContextAccessor();
builder.Services.AddHttpClient();
builder.Services.AddAuthorization(); 
builder.Services.AddControllers();

builder.Services.AddHostedService<EdiCarrefourWatcher>();
builder.Services.AddTransient<IEdiCarrefourService, EdiCarrefourService>();
builder.Services.AddTransient<ITransportService, TransportService>();

//builder.Services.AddMessagingServices(builder.Configuration);

var app = builder.Build();


AppSettingsUtils.AppSettingsConfigure(app.Services.GetRequiredService<IConfiguration>());

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseAuthorization();
app.UseRouting();


app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers();
});
app.Run();
