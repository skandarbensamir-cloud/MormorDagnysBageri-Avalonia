using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using System.Linq;
using System.Threading.Tasks;
using Client.DTOs;
using Client.Extensions;
using CommunityToolkit.Mvvm.ComponentModel;
using Core.Entities;
using Core.Interfaces;

namespace Client.ViewModels;

public partial class SupplierViewModel : ViewModelBase
{
    private readonly IGenericRepository<Supplier>? _repo;
    
    [ObservableProperty]
    private ObservableCollection<SupplierListDto> _suppliers = [];
    
    [ObservableProperty]
    private string _newSupplierName = string.Empty;
    
    [ObservableProperty]
    private SupplierListDto? _selectedSupplier;
    public SupplierViewModel() { }
    public SupplierViewModel(IGenericRepository<Supplier> repo)
    {
        _repo = repo;
        _ = LoadSuppliers();
    }

    private async Task LoadSuppliers()
    {
        var entities = await _repo!.ListAllAsync();
        Suppliers = new ObservableCollection<SupplierListDto>(entities.Select(s => s.MapTo()));
    }

    [RelayCommand]
    private async Task AddSupplier()
    {
        if (string.IsNullOrWhiteSpace(NewSupplierName)) return;
        if (Suppliers.Any(s => s.Name == NewSupplierName)) return;
        
        var supplier = new Supplier { Name = NewSupplierName };
        _repo!.Add(supplier);
        await _repo.SaveAllAsync();

        NewSupplierName = string.Empty;
        await LoadSuppliers();
    }

    [RelayCommand]
    private async Task DeleteSupplier()
    {
        if (SelectedSupplier is null) return;

        var supplier = await _repo!.FindByIdAsync(SelectedSupplier.Id);
        if (supplier is null) return;

        _repo.Delete(supplier);
        await _repo.SaveAllAsync();

        await LoadSuppliers();
    }
    
}
