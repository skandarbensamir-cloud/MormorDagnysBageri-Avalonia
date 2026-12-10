using System;

namespace Client.DTOs;

public class SupplierListDto
{
    public int Id {get; set;}
    public string ArticleNumber {get; set;} = string.Empty;
    public string Name {get; set;} = string.Empty;
    public decimal PricePerKg {get; set;}
    public string SupplierName {get; set;} = string.Empty;
}
