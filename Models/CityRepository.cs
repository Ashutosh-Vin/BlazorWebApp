
namespace BlazorWebApp.Models
{
    public static class CityRepository
    {
        private static List<string> cities = new List<string>
        {
            "Calgary",
            "Halifax",
            "Ottawa",
            "montreal",
            "toronto"
            // "eu-west",
            // "ap-northeast",
            // "sa-east",
            // "me-south",
            // "San Jose"
        };

        public static List<string> GetAllCities()=> cities;
    }
}