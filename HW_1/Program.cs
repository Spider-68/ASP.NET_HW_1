using System.Runtime.InteropServices;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// HTML тегом цікавіше :)
app.MapGet("/", () => Results.Content("<h1>HelloWorld(\"print\")</h1>", "text/html", System.Text.Encoding.UTF8));

//  System.Net.WebUtility.HtmlEncode(name) для захисту від XSS, без нього якщо користувач введе html тег, або то він виконається як тег, наприклад <i>Name вивело б name курсивомя
app.MapGet("/hello/{name}", (string name) => Results.Content($"<div style=\"color:red; font-size:48px\">Hello {System.Net.WebUtility.HtmlEncode(name)}</div>", "text/html", System.Text.Encoding.UTF8));
app.MapGet("/api/status", () => new { Message = "Добрий ранок/день/вечір/ніч", time=DateTime.Now });

app.MapGet("/youtube", () => Results.Content("<iframe width=\"1305\" height=\"734\" src=\"https://www.youtube.com/embed/sHA_4wfQhE8\" title=\"DnD Calm Fantasy Music for Adventure and Exploration | 3 Hour Mix for Dungeons &amp; Dragons\" frameborder=\"0\" allow=\"accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture; web-share\" referrerpolicy=\"strict-origin-when-cross-origin\" allowfullscreen></iframe>", "text/html", System.Text.Encoding.UTF8));
app.MapGet("api/hardware", () => new { OS = RuntimeInformation.OSDescription, Name=Environment.MachineName, x64_OS = Environment.Is64BitOperatingSystem});

// Музика
const string songs = "<iframe data-testid=\"embed-iframe\" style=\"border-radius:12px\" src=\"https://open.spotify.com/embed/track/57bgtoPSgt236HzfBOd8kj?utm_source=generator&si=a00187928e134c8d\" width=\"100%\" height=\"352\" frameBorder=\"0\" allowfullscreen=\"\" allow=\"autoplay; clipboard-write; encrypted-media; fullscreen; picture-in-picture\" loading=\"lazy\"></iframe><iframe data-testid=\"embed-iframe\" style=\"border-radius:12px\" src=\"https://open.spotify.com/embed/track/1a8JpAL3vbAdXYrEABvOtb?utm_source=generator&si=1f090dc5a2534a02\" width=\"100%\" height=\"352\" frameBorder=\"0\" allowfullscreen=\"\" allow=\"autoplay; clipboard-write; encrypted-media; fullscreen; picture-in-picture\" loading=\"lazy\"></iframe><iframe data-testid=\"embed-iframe\" style=\"border-radius:12px\" src=\"https://open.spotify.com/embed/track/6vQT1Y3MTGCpc31VIF5Ela?utm_source=generator&si=1c1bad058ac84ea1\" width=\"100%\" height=\"352\" frameBorder=\"0\" allowfullscreen=\"\" allow=\"autoplay; clipboard-write; encrypted-media; fullscreen; picture-in-picture\" loading=\"lazy\"></iframe>";
app.MapGet("/song", () => Results.Content(songs, "text/html", System.Text.Encoding.UTF8));

app.Run();
 