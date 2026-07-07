using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace endmodule1.Models;

public partial class Employee
{
    public int Id { get; set; }

    [Required(ErrorMessage ="Name is required.")]
    [NameValidation(ErrorMessage ="Name length must be greater than 3")]
    //[EmailAddress(ErrorMessage ="")]
    public string Name { get; set; } = null!;

    [Required(ErrorMessage = "Address is required.")]
    public string Address { get; set; } = null!;
}

public class NameValidation : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        if(value!=null && value.ToString().Length >= 3)
        {
            return true;
        }
        return false;
    }
}
