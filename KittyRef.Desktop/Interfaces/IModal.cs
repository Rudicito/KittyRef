using System;
using System.Threading.Tasks;

namespace KittyRef.Desktop.Interfaces
{
    public interface IModal : IDisposable
    {
        string Title { get; }
        int Width { get; }
        int Height { get; }

        Task Closed { get; }
        void TryClose(bool force = false);
    }

    public interface IModal<T> : IModal
    {
        Task<T?> Result { get; }
        Task IModal.Closed => Result;
    }
}
