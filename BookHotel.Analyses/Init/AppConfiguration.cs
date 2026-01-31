namespace BookHotelAnalyses.Init
{
    public class AppConfiguration
    {
        public string ConnectionString { get; private set; } = string.Empty;
        public string GatewayUrl { get; private set; } = string.Empty;
        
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

            // --- Gateway ---
            var gatewaydUrl = Environment.GetEnvironmentVariable("BACKEND_GATEWAY_URL");
            if (string.IsNullOrWhiteSpace(gatewaydUrl))
                throw new InvalidOperationException("La variable pour le Gateway est manquante.");

            config.GatewayUrl = gatewaydUrl;

            return config;
        }
    }
}