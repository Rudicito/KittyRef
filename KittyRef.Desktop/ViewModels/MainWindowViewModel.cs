using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using KittyRef.Desktop.Interfaces;

namespace KittyRef.Desktop.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    [ObservableProperty]
    public partial CommunityToolkit.Mvvm.ComponentModel.ObservableObject? Page { get; set; }

    [ObservableProperty]
    public partial IModal? Modal { get; set; }

    public void ChangePage(CommunityToolkit.Mvvm.ComponentModel.ObservableObject newPage)
    {
        Page = newPage;
    }

    public async Task<T?> ShowModal<T>(IModal<T?> modal)
    {
        await ShowModal((IModal)modal);
        return await modal.Result;
    }

    public async Task ShowModal(IModal modal)
    {
        Modal?.Dispose();
        Modal = modal;

        try
        {
            await modal.Closed;
        }
        finally
        {
            if (Modal == modal) Modal = null;
            modal.Dispose();
        }
    }

    public void CloseModal() => Modal?.Dispose();

    [RelayCommand]
    private void tryClose() => Modal?.TryClose();
}
