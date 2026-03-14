using Sistema_Nominas_API.Data;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSingleton<SqlHelper>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();

// 🔍 DIAGNÓSTICO DEL ERROR
try
{
    Console.WriteLine("==================================================");
    Console.WriteLine("🔍 INTENTANDO MAPEAR CONTROLADORES...");
    Console.WriteLine($"🎯 Proyecto: {typeof(Program).Assembly.GetName().Name}");
    Console.WriteLine("==================================================");

    app.MapControllers();

    Console.WriteLine("✅ ¡CONTROLADORES MAPEADOS CORRECTAMENTE!");
    Console.WriteLine("==================================================");
}
catch (ReflectionTypeLoadException ex)
{
    Console.WriteLine("❌ ERROR DE REFLEXIÓN:");
    Console.WriteLine("==================================================");

    foreach (var loaderException in ex.LoaderExceptions)
    {
        if (loaderException != null)
        {
            Console.WriteLine($"➤ {loaderException.GetType().Name}");
            Console.WriteLine($"   Mensaje: {loaderException.Message}");

            if (loaderException is FileNotFoundException fnfEx)
            {
                Console.WriteLine($"   📁 Archivo faltante: {fnfEx.FileName}");
            }

            if (loaderException is FileLoadException flEx)
            {
                Console.WriteLine($"   📁 Problema cargando: {flEx.FileName}");
            }

            Console.WriteLine("--------------------------------------------------");
        }
    }

    Console.WriteLine("==================================================");
    throw;
}
catch (Exception ex)
{
    Console.WriteLine("❌ ERROR GENERAL:");
    Console.WriteLine($"   Tipo: {ex.GetType().Name}");
    Console.WriteLine($"   Mensaje: {ex.Message}");
    if (ex.InnerException != null)
    {
        Console.WriteLine($"   Error interno: {ex.InnerException.Message}");
    }
    throw;
}

app.Run();