using Microsoft.AspNetCore.Mvc;
using PokemonMiniApi.Service;

namespace PokemonMiniApi.Controller;
[ApiController]
[Route("pokemon")]
public class PokemonController:ControllerBase
{
    private PokemonService pokemonService;
    public PokemonController(PokemonService pokemonService)
    {
        this.pokemonService = pokemonService;
    }
    
    [HttpGet]
    public ActionResult<List<Pokemon>> getPokemons()
    {
        return Ok(pokemonService.getPokemons());
    }

    [HttpGet("{name}")]
    public ActionResult<Pokemon> getPokemon(string name)
    {
        var p = pokemonService.getPokemon(name);   
        return p is null ? NotFound() : Ok(p);
    }

    [HttpPost("/add")]
    public ActionResult<string> addPokemon(Pokemon pokemon)
    {
        return Ok(pokemonService.addPokemon(pokemon));
    }
    [HttpPut("train/{id}/{name}/{amount}")]
    public ActionResult<Pokemon> updatePokemon(string id,string  name,int amount)
    {
        var p = pokemonService.updatePokemon(name,id,amount);
        return Ok(p);
    }

    [HttpDelete("delete/{id}")]
    public ActionResult<string> deletePokemon(string id)
    {
        return Ok(pokemonService.deletePokemon(id));
    }

}