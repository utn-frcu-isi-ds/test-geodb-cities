namespace TestTicketMaster
{
    class Program
    {
        private static readonly string ticketmasterApiKey = "pis6jNIILZnLRYvDksINQffc2FYx3G8C";
        private static readonly string ticketmasterBaseUrl = "https://app.ticketmaster.com/discovery/v2/events.json";

        static async Task Main(string[] args)
        {
            Console.WriteLine("Ingrese la ciudad para buscar eventos:");
            string city = Console.ReadLine();

            await BuscarEventos(city);
        }

        static async Task BuscarEventos(string city)
        {
            using (HttpClient client = new HttpClient())
            {
                string url = $"{ticketmasterBaseUrl}?apikey={ticketmasterApiKey}&city={Uri.EscapeDataString(city)}";

                HttpResponseMessage response = await client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    string jsonResult = await response.Content.ReadAsStringAsync();
                    Console.WriteLine("Eventos encontrados:");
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