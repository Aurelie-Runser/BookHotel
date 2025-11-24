namespace BookHotelApi.Init
{
    public class AppConfiguration
    {
        public string ConnectionString { get; private set; } = string.Empty;
        public string FrontendUrl { get; private set; } = string.Empty;

        public static AppConfiguration LoadFromEnvironment()
        {
            var config = new AppConfiguration();

            // --- BDD ---
            var defaultConn = Environment.GetEnvironmentVariable("DEFAULT_CONNECTION");
            var scalingoUrl = Environment.GetEnvironmentVariable("SCALINGO_POSTGRESQL_URL");

            if (!string.IsNullOrWhiteSpace(scalingoUrl))
            {
                var uri = new Uri(scalingoUrl);
                var userInfo = uri.UserInfo.Split(':');

                config.ConnectionString =
                    $"Host={uri.Host};Port={uri.Port};Database={uri.AbsolutePath.TrimStart('/')};Username={userInfo[0]};Password={userInfo[1]};SslMode=Prefer";
            }
            else if (!string.IsNullOrWhiteSpace(defaultConn))
            {
                config.ConnectionString = defaultConn;
            }

            if (string.IsNullOrWhiteSpace(config.ConnectionString))
                throw new InvalidOperationException("La variable DEFAULT_CONNECTION ou SCALINGO_POSTGRESQL_URL est manquante.");

            // --- Frontend ---
            var frontendUrl = Environment.GetEnvironmentVariable("FRONTEND_URL");
            if (string.IsNullOrWhiteSpace(frontendUrl))
                throw new InvalidOperationException("La variable FRONTEND_URL est manquante.");

            config.FrontendUrl = frontendUrl;

            // Check variables JWT_???
            var jwt_issuer = Environment.GetEnvironmentVariable("JWT_ISSUER");
            if (string.IsNullOrWhiteSpace(jwt_issuer))
                throw new InvalidOperationException("La variable JWT_ISSUER manquant.");

            var jwt_audience = Environment.GetEnvironmentVariable("JWT_AUDIENCE");
            if (string.IsNullOrWhiteSpace(jwt_audience))
                throw new InvalidOperationException("La variable JWT_KEY manquante.");

            var jwt_secret = Environment.GetEnvironmentVariable("JWT_KEY");
            if (string.IsNullOrWhiteSpace(jwt_secret))
                throw new InvalidOperationException("La variable JWT_KEY manquante.");

            return config;
        }
    }
}