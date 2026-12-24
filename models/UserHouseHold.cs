using System;
using System.ComponentModel.DataAnnotations;

namespace budget_tracker.models;

public class UserHouseHold
{
    public int HOUSEHOLD_ID {get;set;}
    public int USER_ID {get;set;}
    public required DateOnly JOINED_AT {get;set;}



}
