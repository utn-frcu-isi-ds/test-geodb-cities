namespace TestGeodbCities
{
    class Program
    {
        private static readonly string apiKey = "1b87288382msh04081de1250362fp1acf94jsn6c66e7e31d14";
        private static readonly string baseUrl = "https://wft-geo-db.p.rapidapi.com/v1/geo";

        static async Task Main(string[] args)
        {
            Console.WriteLine("Ingrese el nombre de la ciudad a buscar:");
            string cityName = Console.ReadLine();

            await BuscarCiudad(cityName);
        }

        static async Task BuscarCiudad(string city)
        {
            using (HttpClient client = new HttpClient())
            {
                // Configuración de Headers
                client.DefaultRequestHeaders.Add("X-RapidAPI-Key", apiKey);
                client.DefaultRequestHeaders.Add("X-RapidAPI-Host", "wft-geo-db.p.rapidapi.com");

                // Endpoint con query params
                string url = $"{baseUrl}/cities?namePrefix={Uri.EscapeDataString(city)}&limit=5";

                HttpResponseMessage response = await client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    string jsonResult = await response.Content.ReadAsStringAsync();
                    Console.WriteLine("Resultado:");
                    Console.WriteLine(jsonResult);
                }
                else
                {
                    Console.WriteLine($"Error: {response.StatusCode}");
                }
            }
        }
    }
}