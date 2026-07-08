using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace labpractice2.Models;

public partial class Emp
{
    public int Id { get; set; }


    [Required(ErrorMessage ="Name Is Required!")]
    [MinLength(3, ErrorMessage = "Name Must be atleast 3 characters")]
    [MaxLength(50, ErrorMessage = "Name Must be maximum 50 characters")]
    public string? Name { get; set; }



    [MinLength(3,ErrorMessage = "Address Must be atleast 3 characters")]
    [MaxLength(50, ErrorMessage = "Address Must be maximum 50 characters")]
    [Required(ErrorMessage = "Address Is Required!")]
    public string? Address { get; set; }


    [Required(ErrorMessage = "Dob Is Required!")]
    public DateOnly? Dob { get; set; }
}
