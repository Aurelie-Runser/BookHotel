try
{
    var builder = WebApplication.CreateBuilder(args);

    // Ajouter les services nécessaires
    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();

    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowAll", policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
    });

    var app = builder.Build();

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseCors("AllowAll");
    app.UseHttpsRedirection();

    // Mapper tous les contrôleurs
    app.MapControllers();

    app.Run();
}
catch (Exception ex)
{
    Console.Error.WriteLine("Application failed unexpectedly:");
    Console.Error.WriteLine(ex);

    Environment.Exit(1);
}
