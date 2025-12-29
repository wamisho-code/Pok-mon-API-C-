namespace PokemonMiniApi.Service;

public class TrainerService
{
    private static List<Trainer> trainers = new List<Trainer>();
   
    public string SaveTrainer(Trainer trainer)
    {
        trainers.Add(trainer);
        return (trainer.Name+" has been saved!");
    }
    
    public List<Trainer> getTrainers()
    {
        return trainers;
    }
    
    public Trainer getTrainer(int id)
    {
        return trainers.FirstOrDefault(x => x.Id == id);
    }
    
    public List<string> assignPokemon(int id, string pokemonname)
    {
        Trainer t = trainers.FirstOrDefault(x => x.Id == id);
        t.PokemonNames.Add(pokemonname);
        return t.PokemonNames;
    }

}