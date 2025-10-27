namespace MyMFEApp3.Server.Config
{
    public static class BFFConfig
    {
        public static void AddMyAPIBff(this IServiceCollection services)
        {
            services
                .AddBff()
                .AddServerSideSessions()
                ;
        }
    }
}
