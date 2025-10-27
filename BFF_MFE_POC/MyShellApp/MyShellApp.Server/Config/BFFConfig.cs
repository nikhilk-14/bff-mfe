namespace MyShellApp.Server.Config
{
    public static class BFFConfig
    {
        public static void AddMyAPIBff(this IServiceCollection services, string? licenseKey = null)
        {
            services
                .AddBff()
                .AddServerSideSessions()
                ;
        }
    }
}
