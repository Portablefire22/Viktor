using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Viktor.Data.Model;

[PrimaryKey(nameof(Id))]
public class TokenModel
{
    [Key] public int Id { get; set; }
    public string Token { get; set; }
}