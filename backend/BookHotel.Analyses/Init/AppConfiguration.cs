namespace BookHotelAnalyses.Init
{
    public class AppConfiguration
    {
        public string ConnectionString { get; private set; } = string.Empty;
        public string backendApiUrl { get; private set; } = string.Empty;
        
        public static AppConfiguration LoadFromEnvironment()
        {
            var config = new AppConfiguration();

            // --- BDD ---
            var defaultConn = Environment.GetEnvironmentVariable("DEFAULT_CONNECTION");

            if (string.IsNullOrWhiteSpace(defaultConn))
                throw new InvalidOperationException("La variable pour la Base De Donnée est manquante.");
            
            config.ConnectionString = defaultConn;

            // --- cors ---
            var backendApiUrl = Environment.GetEnvironmentVariable("BACKEND_API_URL");
            if (string.IsNullOrWhiteSpace(backendApiUrl))
                throw new InvalidOperationException("La variable pour le cors est manquante.");

            config.backendApiUrl = backendApiUrl;

            return config;
        }
    }
}