using FitCRBlazor.Components;
using FitCRController;

internal class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddRazorComponents()
            .AddInteractiveServerComponents();

        builder.Services.AddScoped(_ => CrearServicio());
        builder.Services.AddScoped<LoginController>();

        var app = builder.Build();

        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Error", createScopeForErrors: true);
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseAntiforgery();
        app.MapStaticAssets();
        app.MapRazorComponents<App>()
            .AddInteractiveServerRenderMode();

        app.Run();
    }

    /// <summary>
    /// Arma el mismo servicio que la ventana de escritorio, leyendo la base SQLite.
    /// Cada navegador recibe el suyo, porque UsuarioActual pertenece a quien ingresó.
    /// </summary>
    private static InformationService CrearServicio()
    {
        BaseDeDatos.Preparar();
        return new InformationService(
            new SqliteUsuarioHandler(),
            Configuration.RutaUsuarios,
            new SqliteEntrenadorHandler(),
            Configuration.RutaEntrenadores,
            new SqliteRutinaHandler(),
            Configuration.RutaRutinas,
            new SqliteEjercicioHandler(),
            Configuration.RutaEjercicios,
            new SqliteProgresoHandler(),
            Configuration.RutaProgresos,
            new SqliteVisitaHandler(),
            Configuration.RutaVisitas,
            new SqliteMedicionHandler(),
            Configuration.RutaMediciones,
            new SqliteObjetivoHandler(),
            Configuration.RutaObjetivos,
            new SqliteInsigniaHandler(),
            Configuration.RutaInsignias,
            new SqliteClaseHandler(),
            Configuration.RutaClases,
            new SqliteNotificacionHandler(),
            Configuration.RutaNotificaciones,
            new SqliteMensualidadHandler(),
            Configuration.RutaMensualidades,
            new SqliteFacturaHandler(),
            Configuration.RutaFacturas);
    }
}
