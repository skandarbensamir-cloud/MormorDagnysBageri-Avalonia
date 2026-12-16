using System.Collections.ObjectModel;
using Core.Specifications;
using System.Linq;
using System.Threading.Tasks;
using Client.DTOs;
using Client.Extensions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Entities;
using Core.Interfaces;

namespace Client.ViewModels;

public partial class RawMaterialViewModel : ViewModelBase
{
    private readonly IGenericRepository<RawMaterial>? _rawMaterialRepo;
    private readonly IGenericRepository<Supplier>? _supplierRepo;

    [ObservableProperty]
    private ObservableCollection<RawMaterialListDto> _rawMaterials = [];
    
    [ObservableProperty]
    private ObservableCollection<SupplierListDto> _suppliers = [];
    
    [ObservableProperty]
    private string _newArticleNumber = string.Empty;
    
    [ObservableProperty]
    private string _newName = string.Empty;
    
    [ObservableProperty]
    private decimal _newPricePerKg;
    
    [ObservableProperty]
    private SupplierListDto? _selectedSupplier;
    
    [ObservableProperty]
    private RawMaterialListDto? _selectedRawMaterial;
    public RawMaterialViewModel() { } 

    public RawMaterialViewModel(
    IGenericRepository<RawMaterial> rawMaterialRepo,
    IGenericRepository<Supplier> supplierRepo)
    {
        _rawMaterialRepo = rawMaterialRepo;
        _supplierRepo = supplierRepo;
        _ = LoadRawMaterials();
        _ = LoadSuppliers();
    }
    private async Task LoadRawMaterials()
    {
        var entities = await _rawMaterialRepo!.ListAsync(new RawMaterialWithSupplierSpecification());
        RawMaterials = new ObservableCollection<RawMaterialListDto>(entities.Select(r => r.MapTo()));
    }
    private async Task LoadSuppliers()
    {
        var entities = await _supplierRepo!.ListAllAsync();
        Suppliers = new ObservableCollection<SupplierListDto>(entities.Select(s => s.MapTo()));
    }

    public async Task LoadData()
    {
        await LoadRawMaterials();
        await LoadSuppliers();
    }

    [RelayCommand]
    private async Task AddRawMaterial()
    {
        if (string.IsNullOrWhiteSpace(NewArticleNumber) || string.IsNullOrWhiteSpace(NewName)) return;

        var rawMaterial = new RawMaterial
        {
            ArticleNumber = NewArticleNumber,
            Name = NewName,
            PricePerKg = NewPricePerKg,
            SupplierId = SelectedSupplier?.Id
        };
        _rawMaterialRepo!.Add(rawMaterial);
        await _rawMaterialRepo.SaveAllAsync();
        NewArticleNumber = string.Empty;
        NewName = string.Empty;
        NewPricePerKg = 0;
        SelectedSupplier = null;
        await LoadRawMaterials();
    }

    [RelayCommand]
    private async Task UpdatePrice()
    {
        if (SelectedRawMaterial is null) return;

        var rawMaterial = await _rawMaterialRepo!.FindByIdAsync(SelectedRawMaterial.Id);
        if (rawMaterial is null) return;

        rawMaterial.PricePerKg = NewPricePerKg;
        _rawMaterialRepo.Update(rawMaterial);
        await _rawMaterialRepo.SaveAllAsync();

        await LoadRawMaterials();
    }

    [RelayCommand]
    private async Task UpdateSupplier()
    {
        if (SelectedRawMaterial is null || SelectedSupplier is null) return;

        var rawMaterial = await _rawMaterialRepo!.FindByIdAsync(SelectedRawMaterial.Id);
        if (rawMaterial is null) return;

        rawMaterial.SupplierId = SelectedSupplier.Id;
        _rawMaterialRepo.Update(rawMaterial);
        await _rawMaterialRepo.SaveAllAsync();

        await LoadRawMaterials();
    }
}