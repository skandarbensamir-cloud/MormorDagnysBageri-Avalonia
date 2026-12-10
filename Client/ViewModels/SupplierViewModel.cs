using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Client.DTOs;
using Client.Extensions;
using CommunityToolkit.Mvvm.ComponentModel;
using Core.Entities;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Client.ViewModels;

public partial class SupplierViewModel : ViewModelBase
{
    private readonly IGenericRepository<Supplier>? _repo;
    
    [ObservableProperty]
    private ObservableCollection<SupplierListDto> _suppliers = [];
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


    
}
