namespace BookHotelApi.Init
{
    public class AppConfiguration
    {
        public string ConnectionString { get; private set; } = string.Empty;
        public string frontendUrl { get; private set; } = string.Empty;
        public string jwtIssuer { get; private set; } = string.Empty;
        public string jwtAudience { get; private set; } = string.Empty;
        public string jwtSecret { get; private set; } = string.Empty;
        public string backendAnalysesUrl { get; private set; } = string.Empty;
        
        public static AppConfiguration LoadFromEnvironment()
        {
            var config = new AppConfiguration();

            // --- BDD ---
            var defaultConn = Environment.GetEnvironmentVariable("DEFAULT_CONNECTION");


            if (string.IsNullOrWhiteSpace(defaultConn))
                throw new InvalidOperationException("La variable pour la Base De Donnée est manquante.");

            config.ConnectionString = defaultConn;

            // --- Cors Url ---
            var frontendUrl = Environment.GetEnvironmentVariable("FRONTEND_URL");
            if (string.IsNullOrWhiteSpace(frontendUrl))
                throw new InvalidOperationException("La variable pour le Gateway est manquante.");

            config.frontendUrl = frontendUrl;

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

            var backendAnalysesUrl = Environment.GetEnvironmentVariable("BACKEND_ANALYSES_URL");
            if (string.IsNullOrWhiteSpace(backendAnalysesUrl))
                throw new InvalidOperationException("La variable BACKEND_ANALYSES_URL manquante.");
            
            config.backendAnalysesUrl = backendAnalysesUrl;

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