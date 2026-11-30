namespace WSCookBook
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // --- להוסיף כאן (לפני var app = builder.Build()) ---
            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession();
            // ----------------------------------------------------

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            // --- להוסיף כאן (לפני app.MapControllers()) ---
            app.UseSession();
            // -----------------------------------------------

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
