
using Microsoft.EntityFrameworkCore;
using Liberary.Infrastructure.Data;
using Liberary.Api.Liberary.Mapping;
using Liberary.Domain.Interface;
using Liberary.Infrastructure.Repository;
using Liberary.Application.Services;
using System.Threading.Tasks;
using Liberary.Domain.Entites;




namespace Liberary.Api
{
    public  class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            //Register Service
            builder.Services.AddScoped<IGenericRepository<Book>, GenericRepository<Book>>();
            builder.Services.AddScoped<IBookService, BookService>();
            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            //builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

            //Mapping Profile
            builder.Services.AddAutoMapper(typeof(MappingProfile));

            //Database
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("Default"))
                );


          

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                var context = services.GetRequiredService<AppDbContext>(); 
                context.Database.Migrate();
                await LibDataSeed.SeedAsync(context);
            }

                // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
