using System.ComponentModel.DataAnnotations;

namespace PokemonMiniApi.dto;

public class ResponseDto
{
    [Required]
    [MinLength(3)]
    public string ? Id { get; private set; }
    public string Name { get; set; }
    public int Level { get; private  set; }
}