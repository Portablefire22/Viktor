namespace Viktor.Data.Model;

public class PowerDTO
{
   public string? Token { get; set; }
   
   public int MachineId { get; set; }
   public double MaxStorage { get; set; }
   public double CurrentStorage { get; set; }
   public double Input { get; set; }
   public double Output { get; set; }
    
   public DateTime? Time { get; set; }
}