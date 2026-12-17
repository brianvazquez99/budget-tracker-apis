using System;
using System.ComponentModel.DataAnnotations;

namespace budget_tracker;

public class HouseHold
{
    [Key]
    public int ID {get; set;}
    [Required]
    public required string NAME {get; set;}

}
