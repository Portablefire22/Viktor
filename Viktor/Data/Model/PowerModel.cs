using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Viktor.Data.Model;

[PrimaryKey(nameof(Id))]
public class PowerModel
{
    [Key]
    public int Id;
    [ForeignKey(nameof(Machine))]
    public int MachineId { get; set; }
    public double MaxStorage { get; set; }
    public double CurrentStorage { get; set; }
    public double Input { get; set; }
    public double Output { get; set; }
    
    [DataType(DataType.DateTime)]
    [Column(TypeName = "TEXT")]
    public DateTime Time { get; set; }
}