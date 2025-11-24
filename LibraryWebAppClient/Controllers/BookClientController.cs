using System.Text.Json;
using LibraryWebAppClient.Models;
using Microsoft.AspNetCore.Mvc;

public class BookClientController : Controller
{
    public async Task<IActionResult> GetAllBooks()
    {
        using var client = new HttpClient();
        client.BaseAddress = new Uri("https://localhost:7299/");
       
        client.DefaultRequestHeaders.Accept.Clear();
        client.DefaultRequestHeaders.Accept.Add(
            new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));

        try
        {
            var response = await client.GetAsync("api/Books/Get-all-books"); // chemin complet relatif
            var content = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                var books = JsonSerializer.Deserialize<IEnumerable<BookClient>>(
                    content,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                );
                return View(books);
            }
            else
            {
                ViewBag.ApiError = $"API Error: {(int)response.StatusCode} {response.ReasonPhrase}. Content: {content}";
                // retourner une liste vide pour que la table soit vide mais la page affiche l'erreur
                return View(Enumerable.Empty<BookClient>());
            }
        }
        catch (Exception ex)
        {
            ViewBag.ApiError = "Exception contacting API: " + ex.Message;
            return View(Enumerable.Empty<BookClient>());
        }
    }
}
