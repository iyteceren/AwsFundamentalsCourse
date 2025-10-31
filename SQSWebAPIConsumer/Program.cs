using SQSWebAPIConsumer;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddSingleton<ReceiveMessage>();
builder.Services.AddHostedService<BackgroundServiceForSQS>();
var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();



app.Run();


