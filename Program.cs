using Microsoft.EntityFrameworkCore;
using ScuolaMVC_aspnetcore.Data;
using ScuolaMVC_aspnetcore.Models;

//Questa riga costruisce l’applicazione web: carica configurazioni,
//logging, dependency injection e server.
//Tutto ciò che registriamo in builder.Services parte da qui.
//
var builder = WebApplication.CreateBuilder(args);

// Add MVC
//
//Questa riga abilita tutto il framework MVC: controller, viste Razor e routing.
//Senza essa il progetto non è più una WebApp MVC.
//
builder.Services.AddControllersWithViews();

// DbContext nel DI  -> aggiunge ScuolaContect come servizio
//
// Quando qualcuno (un controller, un repository) chiede ScuolaContext,lo crea e lo gestisce (lui).
// non dovremo più istanziare ogni volta: ->   var ctx = new ScuolaContext();
//
builder.Services.AddDbContext<ScuolaContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// Repository
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
// alcuni models hanno bisogno di metodi speciali  -- esempi:    List<Studente> GetStudentiConCorsi(); List<Studente> CercaPerCognome(string cognome);
builder.Services.AddScoped<IStudenteRepository, StudenteRepository>();


//Costruisce l’applicazione web vera e propria:
//Costruisce la pipeline HTTP
//Compila il container delle dipendenze
//Prepara il server Kestrel (porte. protocolli, HTTP/HTTPS)
//Crea l’oggetto WebApplication usato per app.UseRouting(); app.MapControllerRoute(...); app.Run();
var app = builder.Build();

/*
 * Questo blocco serve a comportarsi in modo diverso tra sviluppo e produzione.
 * In sviluppo ti mostra gli errori veri, comodi per programmare.
 * In produzione ti manda a una pagina di errore e protegge il sito con HTTPS automatico. */

// Errori e sicurezza
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
// ASP.NET Core NON manda subito tutto al controller !!!
// Middleware della pipeline HTTP -- sono componenti che processano seguendo una catena di responabilità
//
app.UseHttpsRedirection(); // “Se arriva una richiesta HTTP normale, reindirizzala automaticamente a HTTPS.”
app.UseStaticFiles();       // “Abilita l’uso di file statici (css, js, immagini) dalla cartella wwwroot.”
app.UseRouting();           // “Abilita il routing delle richieste HTTP verso i controller MVC.”
app.UseAuthorization();     // “Abilita l’autorizzazione (non usata in questo progetto).”

//Note per la pipeline HTTP:
//La pipeline è una catena di middleware.
//Ogni middleware riceve la richiesta, può modificarla, può bloccarla, oppure lasciarla proseguire.
//L’ordine con cui li metti decide come funziona tutta la tua applicazione


//“UseRouting prepara il sistema di routing, MapControllerRoute definisce lo schema degli URL
// ROUTE PRINCIPALE → studente/index
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Studente}/{action=Index}/{id?}");
/*
 * Questa riga dice a ASP.NET Core di usare il routing MVC.
 * pattern definisce lo schema degli URL:
 * 1. controller=Studente → se non c’è controller nell’URL, usa Studente come default
 * 2. action=Index → se non c’è action nell’URL, usa Index come default
 * 3. {id?} → id è opzionale (può esserci o no)
 * 
 * Quando arriva una richiesta come /Studente/Edit/5,
 * cerca la classe StudenteController,
 * trova il metodo Edit,
 * e passagli il parametro id = 5
 * 
 * Esempi di URL:
 * /Studente/Index      → StudenteController.Index()
 * /Studente/Details/5  → StudenteController.Details(5)
 * /Home/Privacy        → HomeController.Privacy()
 *
 */

app.Run();
