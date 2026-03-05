namespace BookHotelApi.Init
{
    public class AppConfiguration
    {
        public string ConnectionString { get; private set; } = string.Empty;
        public string corsUrlAuthorize { get; private set; } = string.Empty;
        public string jwtIssuer { get; private set; } = string.Empty;
        public string jwtAudience { get; private set; } = string.Empty;
        public string jwtSecret { get; private set; } = string.Empty;
        public string serviceAnalysesUrl { get; private set; } = string.Empty;
        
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
                throw new InvalidOperationException("La variable pour la Base De Donnée est manquante.");

            // --- Cors Url ---
            var corsUrlAuthorize = Environment.GetEnvironmentVariable("CORS_URL_AUTHORIZE");
            if (string.IsNullOrWhiteSpace(corsUrlAuthorize))
                throw new InvalidOperationException("La variable pour le Gateway est manquante.");

            config.corsUrlAuthorize = corsUrlAuthorize;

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
            
            config.jwtIssuer = jwt_issuer;
            config.jwtAudience = jwt_audience;
            config.jwtSecret = jwt_secret;

            var service_analyses_url = Environment.GetEnvironmentVariable("SERVICE_ANALYSES_URL");
            if (string.IsNullOrWhiteSpace(service_analyses_url))
                throw new InvalidOperationException("La variable SERVICE_ANALYSES_URL manquante.");
            
            config.serviceAnalysesUrl = service_analyses_url;

            var stripe_secrete_key = Environment.GetEnvironmentVariable("STRIPE_SECRET_KEY");
            if (string.IsNullOrWhiteSpace(stripe_secrete_key))
                throw new InvalidOperationException("La variable STRIPE_SECRET_KEY manquante.");
            
            var stripe_publichable_key = Environment.GetEnvironmentVariable("STRIPE_PUBLISHABLE_KEY");
            if (string.IsNullOrWhiteSpace(stripe_publichable_key))
                throw new InvalidOperationException("La variable STRIPE_PUBLISHABLE_KEY manquante.");
            
            return config;
        }
    }
}