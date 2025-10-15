namespace CaixaApi;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder();

        // Registro das Dependências (Dependency Injection)
        builder.Services.AddRazorPages();
        builder.Services.AddSignalR();
        builder.Services.AddControllers();

        var app = builder.Build();

        // Minimal APIs
        app.MapGet("/", () => "Olá Mundo Get!");
        app.MapPost("/", () => "Olá Mundo Post!");
        app.MapDelete("/", () => "Olá Mundo Delete!");
        app.MapPut("/", () => "Olá Mundo Put!");

        app.MapRazorPages();
        app.MapHub<ChatHub>("/chathub");
        app.MapControllers();

        app.Run();

    }
}
