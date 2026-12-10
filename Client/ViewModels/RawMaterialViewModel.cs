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

public partial class RawMaterialViewModel : ViewModelBase
{
    private readonly IGenericRepository<RawMaterial>? _repo;
    
    [ObservableProperty]
    private ObservableCollection<RawMaterialListDto> _rawMaterials = [];
    public RawMaterialViewModel() { }
    public RawMaterialViewModel(IGenericRepository<RawMaterial> repo)
    {
        _repo = repo;
        _ = LoadRawMaterials();
    }

    private async Task LoadRawMaterials()
    {
        var entities = await _repo!.ListAllAsync();
        RawMaterials = new ObservableCollection<RawMaterialListDto>(entities.Select(s => s.MapTo()));
    }


    
}
