namespace aparatura.entity.Dto;

public class ProductMonthStatisticDto
{
 public   Guid ProductId { get; set; }
 public   string ProductName  { get; set; }
 public int   ViewCount  { get; set; }
  public  int Percentage { get; set; }
  public int Month { get; set; }
}