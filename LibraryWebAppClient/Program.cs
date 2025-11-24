using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews()
   .AddJsonOptions(options =>
    {
        // Rendre insensible à la casse les noms de propriétés.
        // C'est ce qui permet de mapper "author" du JSON à la propriété 'author' du modèle C#.
        options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;

        // Optionnel mais bonne pratique: utilise la convention camelCase pour les sorties
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=BookClient}/{action=GetAllBooks}/{id?}");

app.Run();
