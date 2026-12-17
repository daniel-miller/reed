using System.Web.Routing;

using Microsoft.AspNet.FriendlyUrls;

namespace Reed
{
    public static class RouteConfiguration
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            var settings = new FriendlyUrlSettings
            {
                AutoRedirectMode = RedirectMode.Permanent
            };

            routes.EnableFriendlyUrls(settings);
        }
    }
}