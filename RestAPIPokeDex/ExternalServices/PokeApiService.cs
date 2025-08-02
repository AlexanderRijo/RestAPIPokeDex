using Newtonsoft.Json;
using RestAPIPokeDex.Models;

namespace RestAPIPokeDex.ExternalServices
{
    public class PokeApiService
    {
        private readonly HttpClient _client = new HttpClient();

        public async Task<Pokemon> GetPokemonAsync(string name)
        {
            string url = $"https://pokeapi.co/api/v2/pokemon/{name.ToLower().Trim()}";
            string json = await _client.GetStringAsync(url);
            return JsonConvert.DeserializeObject<Pokemon>(json);
        }
    }
}
