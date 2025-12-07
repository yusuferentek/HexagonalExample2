using HexagonalExample2.Application.UseCases.BookUseCases;
using HexagonalExample2.Persistence.DependencyResolvers;
using HexagonalExample2.Persistence.EFData;
using HexagonalExample2.WebApi.Controllers;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

//Bu proje bizim Composition root, run => gercek uygulama...

//HexagonalExample2.WebApi => Sadece bir Controller kütüphanesidir...Yani gizli ama gerçek API katmanı...Artık gerçek entry point sizin Host'unuz oldugu icin normal API katmanı projeniz cok daha serbestlik kazanır...

// Add services to the container.

builder.Services.AddRepositoryService();
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CreateBookHandler).Assembly));
builder.Services.AddDbContext<MyContext>(opt => opt.UseSqlServer(builder.Configuration.GetConnectionString("MyConnection")));



builder.Services.AddControllers().AddApplicationPart(typeof(BookController).Assembly); //burası cok önemli.Cünkü Controller'larin bulundugu assembly'i tanıtıyoruz ki API cagrılarında Controller'lar nerede bulunabilsin...Burada Asp .Net Core'a sunu demiş oluyoruz : "HexagonalExample2.WebApi icindeki Controllerları da kullan"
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

app.UseAuthorization();

app.MapControllers();

app.Run();
