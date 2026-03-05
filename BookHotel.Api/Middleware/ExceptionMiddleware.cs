using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Text.Json;

namespace BookHotelApi.Middlewares
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // On garde une référence du flux original
            var originalBodyStream = context.Response.Body;
            var newBodyStream = new MemoryStream();
            context.Response.Body = newBodyStream;

            try
            {
                await _next(context);

                // Formatage d'une erreur 400 (souvent des erreurs de validation de modèle)
                if (context.Response.StatusCode == StatusCodes.Status400BadRequest)
                {
                    newBodyStream.Seek(0, SeekOrigin.Begin);
                    var bodyText = await new StreamReader(newBodyStream).ReadToEndAsync();

                    string message = "Erreur de validation des données.";
                    try
                    {
                        var json = JsonDocument.Parse(bodyText);
                        if (json.RootElement.TryGetProperty("errors", out var errors))
                        {
                            var messages = new List<string>();
                            foreach (var property in errors.EnumerateObject())
                            {
                                foreach (var msg in property.Value.EnumerateArray())
                                    messages.Add(msg.GetString() ?? "");
                            }

                            message = string.Join(" ", messages);
                        }
                    }
                    catch
                    {
                        // ignore le parsing si le corps n’est pas JSON
                    }

                    var response = new
                    {
                        title = "Erreur de validation",
                        status = 400,
                        message
                    };

                    var options = new JsonSerializerOptions { WriteIndented = true };
                    var jsonResponse = JsonSerializer.Serialize(response, options);

                    context.Response.Body = originalBodyStream;
                    context.Response.ContentType = "application/json";
                    await context.Response.WriteAsync(jsonResponse);
                }
                else
                {
                    // Si tout va bien, on renvoie la réponse telle quelle
                    newBodyStream.Seek(0, SeekOrigin.Begin);
                    await newBodyStream.CopyToAsync(originalBodyStream);
                }
            }
            catch (Exception ex)
            {
                // Restaure le flux original avant d'écrire la réponse d'erreur
                context.Response.Body = originalBodyStream;
                await HandleExceptionAsync(context, ex);
            }
            finally
            {
                newBodyStream.Dispose();
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            string title;
            int status;
            string message;

            switch (ex)
            {
                case KeyNotFoundException:
                    title = "Ressource introuvable";
                    status = (int)HttpStatusCode.NotFound;
                    message = ex.Message;
                    break;
                case InvalidOperationException:
                case ValidationException:
                    title = "Erreur lors du traitement de la requête";
                    status = (int)HttpStatusCode.BadRequest;
                    message = ex.Message;
                    break;
                case UnauthorizedAccessException:
                    title = "Accès refusé";
                    status = (int)HttpStatusCode.Unauthorized;
                    message = ex.Message;
                    break;
                default:
                    title = "Erreur interne du serveur";
                    status = (int)HttpStatusCode.InternalServerError;
                    message = "Une erreur inattendue est survenue.";
                    Console.WriteLine($"[ExceptionMiddleware] Unhandled: {ex.GetType().Name}: {ex.Message}");
                    if (ex.InnerException != null)
                        Console.WriteLine($"[ExceptionMiddleware] Inner: {ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
                    break;
            }

            var response = new
            {
                title,
                status,
                message
            };

            context.Response.Clear();
            context.Response.StatusCode = status;
            context.Response.ContentType = "application/json";

            var json = JsonSerializer.Serialize(response, new JsonSerializerOptions { WriteIndented = true });
            await context.Response.WriteAsync(json);
        }
    }
}
