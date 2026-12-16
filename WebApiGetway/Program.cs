using AuthService.Protos;
using WebApiGetway.Endpoints;
using WebApiGetway.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddGrpc();
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));

var corsOrigins = builder.Configuration.GetSection("Cors:Origins").Get<string[]>()
    ?? new[] { "http://localhost:5173" };

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
        policy.WithOrigins(corsOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var authServiceUrl = builder.Configuration["GrpcServices:AuthService"] ?? "http://authservice";
builder.Services.AddGrpcClient<Auth.AuthClient>(o => o.Address = new Uri(authServiceUrl));

var app = builder.Build();

app.UseCors("Frontend");

app.MapGrpcService<WebApiServiceImp>();
app.MapAuthEndpoints();

app.MapGet("/", () => "WebApiGetway is running (HTTP/1.1 REST + HTTP/2 gRPC).");

app.Run();