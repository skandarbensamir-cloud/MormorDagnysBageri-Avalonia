using CommunityToolkit.Mvvm.ComponentModel;

namespace Client.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    public SupplierViewModel SupplierViewModel {get;}
    public RawMaterialViewModel RawMaterialViewModel {get;}
    public MainViewModel(SupplierViewModel supplierViewModel, RawMaterialViewModel rawMaterialViewModel)
    {
        SupplierViewModel = supplierViewModel;
        RawMaterialViewModel = rawMaterialViewModel;
    }
}
