using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PokemonMiniApi.dto;
using PokemonMiniApi.Service;

namespace PokemonMiniApi.Controller;

[Route("pokemon")]
[Authorize] 
[ApiController] 
[Route("api/[controller]")] 
public class PokemonController:ControllerBase
{
    private PokemonService pokemonService;
    public PokemonController(PokemonService pokemonService)
    {
        this.pokemonService = pokemonService;
    }
    
    [HttpGet]
    public ActionResult<List<ResponseDto>> getPokemons()
    {
        return Ok(pokemonService.getPokemons());
    }

    [HttpGet("{name}")]
    public ActionResult<Pokemon> getPokemon(string name)
    {
        var p = pokemonService.getPokemon(name);   
        return p is null ? NotFound() : Ok(p);
    }
    [Authorize]
    [HttpPost("/add")]
    public ActionResult<string> addPokemon(PokemonDto pokemondto)
    {
        var pokemon = new Pokemon(pokemondto.Name);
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