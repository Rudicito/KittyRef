using System.Threading.Tasks;

namespace KittyRef.Desktop.Interfaces
{
    public interface IModalHost
    {
        Task ShowModal(IModal modal);
        Task<T?> ShowModal<T>(IModal<T> modal);
    }
}
