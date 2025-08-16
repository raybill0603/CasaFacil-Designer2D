using System.Web.Http;
// si CORS sigue dando guerra, quítalo por ahora y lo ponemos al final
// using System.Web.Http.Cors;



public static class WebApiConfig
{
    public static void Register(HttpConfiguration config)
    {
        config.MapHttpAttributeRoutes();

        config.Routes.MapHttpRoute(
            name: "DefaultApi",
            routeTemplate: "api/{controller}/{id}",
            defaults: new { id = RouteParameter.Optional }
        );

        // Responder JSON por defecto (opcional)
        config.Formatters.Remove(config.Formatters.XmlFormatter);
    }
}






