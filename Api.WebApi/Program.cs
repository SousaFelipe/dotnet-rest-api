using Api.Domain.Extensions;
using Api.Infrastructure.Data.Extensions;
using Api.IoC.Dependencies;
using Api.WebApi.Middlewares;


WebApplicationBuilder builder = WebApplication.CreateBuilder(args);


builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ExcpetionHandler>();

builder.Services.AddDataBase(builder.Configuration);
builder.Services.AddMigrations(builder.Configuration);
builder.Services.AddJwt(builder.Configuration);
builder.Services.AddServices(builder.Configuration);
builder.Services.AddRepositories();

builder.Services.AddAuthorization();
builder.Services.AddControllers();

builder.Services.Configure<RouteOptions>(options =>
{
    options.LowercaseUrls = true;
});

builder.Services.AddSwaggerGen(options =>
{
    SwaggerOptions.SetupSwaggerDoc(options);
    SwaggerOptions.SetupSecurityDefinitions(options);
    SwaggerOptions.SetupSecurityRequirements(options);
});


WebApplication app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.Services.AddMigrationsRunner(args);
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseExceptionHandler();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();