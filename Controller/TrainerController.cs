using Microsoft.AspNetCore.Mvc;
using PokemonMiniApi.Service;

namespace PokemonMiniApi.Controller;
[ApiController]
[Route("/api/trainers")]
public class TrainerController:ControllerBase
{
    private TrainerService trainerService;
    public TrainerController(TrainerService trainerService)
    {
        this.trainerService = trainerService;
    }
    [HttpPost]
    public ActionResult<string> SaveTrainer(Trainer trainer)
    {
        return Ok(trainerService.SaveTrainer(trainer));
    }

    [HttpGet]
    public ActionResult<List<Trainer>> getTrainers()
    {
        return Ok(trainerService.getTrainers());
    }

    [HttpGet("{id}")]
    public ActionResult<Trainer> getTrainer(int id)
    {
        var p = trainerService.getTrainer(id);
        return p is null ?  NotFound():Ok(p);
    }

    [HttpPost("{id}/pokemon/{pokemonName} ")]
    public ActionResult<List<string>> assignPokemon(int id, string pokemonname)
    {
        var p = trainerService.assignPokemon(id, pokemonname); 
        return p is null ? NotFound():Ok(p);
    }
    
}