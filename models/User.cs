using System;
using System.ComponentModel.DataAnnotations;

namespace budget_tracker.models;

public class User
{
    [Key]
    public int ID {get;set;}
    public required string USERNAME {get;set;}
    public required string PASSWORD_HASH {get;set;}
    


}
