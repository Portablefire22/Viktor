using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Viktor.Data.Model;

[PrimaryKey(nameof(Id))]
public class Machine
{
    [Key] public int Id { get; set; }
    public string Name { get; set; }
}