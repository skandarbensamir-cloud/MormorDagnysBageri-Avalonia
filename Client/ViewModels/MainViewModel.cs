using Client.Views;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Client.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    public SupplierViewModel SupplierViewModel {get;}
    public MainViewModel(SupplierViewModel supplierViewModel)
    {
        SupplierViewModel = supplierViewModel;
    }
}
