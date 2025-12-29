using Microsoft.Extensions.Options;
using MongoDB.Driver;
using PokemonMiniApi.dataBaseClass;

namespace PokemonMiniApi.Service;

public class PokemonService
{
    private readonly IMongoCollection<Pokemon> _pokemonCollection;
    public PokemonService(IOptions<DataBaseSetting> dbSettings)
    {
        var mongoClient= new MongoClient(dbSettings.Value.ConnectionString); 
        var database= mongoClient.GetDatabase(dbSettings.Value.DatabaseName); 
        _pokemonCollection= database.GetCollection<Pokemon>("Pokemon"); 
    } 
    private List<Pokemon> pokemons = new List<Pokemon>
    {
        new Pokemon("Abebe"),
        new Pokemon("kebede")
    };

    public List<Pokemon> getPokemons()
    {
        return _pokemonCollection.Find(_ => true).ToList();
    }
    public Pokemon getPokemon(string name)
    {
        var pokemon = _pokemonCollection.Find(p => p.Name == name).FirstOrDefault();;
        return pokemon ;
    }
    public string addPokemon(Pokemon pokemon)
    {
        _pokemonCollection.InsertOne(pokemon);
        return pokemon.Name + " is saved";
    }
    public Pokemon updatePokemon(string  name,string id,int amount)
    {
        var pokemon = _pokemonCollection.Find(p => p.Id == id).FirstOrDefault();
        pokemon.GainExperience(amount);
        _pokemonCollection.ReplaceOne(p => p.Id == id, pokemon);
        return pokemon;
    }

    public string deletePokemon(string id)
    {
        var p =  _pokemonCollection.Find(p => p.Id == id).FirstOrDefault();
        if (p is null)
            return $"Pokemon with id '{id}' does not exist.";

        _pokemonCollection.DeleteOne(p => p.Id == id); 
        return "Pokemon deleted";
    }
}