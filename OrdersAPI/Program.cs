using MassTransit;
using Microsoft.EntityFrameworkCore;
using OrdersAPI.Data;
using OrdersAPI.Consumer;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<ProductCreatedConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("localhost", 5672, "/", h =>
        {
            h.Username("guest");
            h.Password("guest");
        });

        // 📌 IMPORTANT : Lier la queue à l'évènement ProductCreated !
        cfg.ReceiveEndpoint("product-created-queue", e =>
        {
            e.ConfigureConsumer<ProductCreatedConsumer>(context);

            // ❗ ROUTING DIRECT SUR L'ÉVÈNEMENT PRODUIT PAR ProductsAPI
            e.Bind("Shared.Models:ProductCreated", s =>
            {
                s.RoutingKey = "";
                s.ExchangeType = "fanout";
            });
        });
    });
});
builder.Services.AddDbContext<OrdersAPIContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("OrdersAPIContext"))
);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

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
