using CommunityToolkit.Mvvm.ComponentModel;

namespace Client.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    public SupplierViewModel SupplierViewModel {get;}
    public RawMaterialViewModel RawMaterialViewModel {get;}

    [ObservableProperty]
    private int _selectedTabIndex;

    public MainViewModel(SupplierViewModel supplierViewModel, RawMaterialViewModel rawMaterialViewModel)
    {
        SupplierViewModel = supplierViewModel;
        RawMaterialViewModel = rawMaterialViewModel;
    }

    partial void OnSelectedTabIndexChanged(int value)
    {
        if (value == 0) _ = SupplierViewModel.LoadSuppliers();
        if (value == 1) _ = RawMaterialViewModel.LoadData();
    }

}
