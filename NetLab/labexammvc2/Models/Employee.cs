using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace labexammvc2.Models;

public partial class Employee
{
    public int Id { get; set; }

    [Required(ErrorMessage ="Name is Required!")]
    [MinLength(3,ErrorMessage ="Min Length of 3 is required")]
    [MaxLength(50,ErrorMessage ="Max length of 50 allowed")]
    public string? Name { get; set; }

    [Required(ErrorMessage = "Address is Required!")]
    [StringLength(50,MinimumLength =3,ErrorMessage ="Address length should be 3 to 50")]
    public string? Address { get; set; }
}
