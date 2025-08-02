using RestAPIPokeDex.ExternalServices;
using RestAPIPokeDex.Models;

namespace RestAPIPokeDex
{
    public partial class PokeDex : Form
    {
        private readonly PokeApiService _pokemonService = new PokeApiService();

        public PokeDex()
        {
            InitializeComponent();
        }

        private async void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                string nombre = txtPokemon.Text;
                Pokemon pokemon = await _pokemonService.GetPokemonAsync(nombre);

                lblNombre.Text =pokemon.name;
                lblAltura.Text =pokemon.height + " ft";
                lblPeso.Text =pokemon.weight + " hg";

                picPokemon.Load(pokemon.sprites.front_default);

                lstTipos.Items.Clear();

                foreach (var tipo in pokemon.types)
                {
                    lstTipos.Items.Add(tipo.type.name);
                }


            }
            catch (HttpRequestException)
            {
                MessageBox.Show("El pokémon no fue encontrado");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void PokeDex_Load(object sender, EventArgs e)
        {

        }
    }
}
