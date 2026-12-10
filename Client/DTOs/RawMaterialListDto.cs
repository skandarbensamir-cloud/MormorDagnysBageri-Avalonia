using System;

namespace Client.DTOs;

public class RawMaterialListDto
{
   public int Id {get; set;}
   public string Name {get; set;} = string.Empty;
   public string ArticleNumber {get; set; } = string.Empty;
   public decimal PricePerKg {get; set;}
   public string SupplierName {get; set;} = string.Empty;

}
