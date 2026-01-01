using System.ComponentModel.DataAnnotations;

namespace PokemonMiniApi.dto;

public class PokemonDto
{
    [Required]
    [MinLength(3)]
    public string Name { get; set; }
    
    
}