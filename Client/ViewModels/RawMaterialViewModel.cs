using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Client.DTOs;
using Client.Extensions;
using CommunityToolkit.Mvvm.ComponentModel;
using Core.Interfaces;

namespace Client.ViewModels;

public partial class RawMaterialViewModel : ViewModelBase
{
    private readonly IRawMaterialRepository? _repo;
    
    [ObservableProperty]
    private ObservableCollection<RawMaterialListDto> _rawMaterials = [];
    public RawMaterialViewModel() { }
    public RawMaterialViewModel(IRawMaterialRepository repo)
    {
        _repo = repo;
        _ = LoadRawMaterials();
    }

    private async Task LoadRawMaterials()
    {
        var entities = await _repo!.ListWithSupplierAsync();
        RawMaterials = new ObservableCollection<RawMaterialListDto>(entities.Select(s => s.MapTo()));
    }


    
}
