using Microsoft.EntityFrameworkCore;
using VenueAutomationAPI.BackgroundServices;
using VenueAutomationAPI.Data;
using VenueAutomationAPI.DataSources;
using VenueAutomationAPI.Mappings;
using VenueAutomationAPI.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddMaps(typeof(VenueProfile).Assembly);
});

//quitar el líneas de comentario para que funcione el proceso automatizado
//builder.Services.AddHostedService<VenueSyncBackgroundService>();

builder.Services.AddScoped<IVenueService, VenueService>();
builder.Services.AddScoped<IVenueIngestionService, VenueIngestionService>();
builder.Services.AddScoped<MockVenueSource>();
builder.Services.AddScoped<IVenueDuplicateDetector, AiVenueDuplicateDetector>();

builder.Services.AddHttpClient<AiVenueDuplicateDetector>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
