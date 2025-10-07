using DisneydleApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
					   ?? Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection");


// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddDbContext<DisneydleDbContext>(
	options =>
		options.UseSqlServer(connectionString)
);

builder.Services.AddCors(
	options =>
	{
		options.AddPolicy("CorsPolicy",
			policy =>
			{
				policy.WithOrigins("http://127.0.0.1.5500")
						.AllowAnyHeader()
						.AllowAnyMethod();
			}
		);
	}
);

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())

{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//Use Cors
app.UseCors("CorsPolicy");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
