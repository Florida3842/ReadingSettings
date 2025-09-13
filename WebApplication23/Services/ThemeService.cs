namespace WebApplication23.Services
{
    public class ThemeService
    {
        public interface IReadingSettingsService
        {
            void SaveTheme(HttpContext context, string theme);
            string GetTheme(HttpContext context);
        }

        public class ReadingSettingsService : IReadingSettingsService
        {
            private const string CookieName = "theme";

            public void SaveTheme(HttpContext context, string theme)
            {
                context.Response.Cookies.Append(CookieName, theme, new CookieOptions
                {
                    Expires = DateTimeOffset.UtcNow.AddDays(30)
                });
            }

            public string GetTheme(HttpContext context)
            {
                if (context.Request.Cookies.TryGetValue(CookieName, out var theme))
                    return theme;

                return "light";
            }
        }
    }
}
