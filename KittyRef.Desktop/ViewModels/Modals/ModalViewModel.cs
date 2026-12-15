using System.Threading.Tasks;
using KittyRef.Desktop.Interfaces;

namespace KittyRef.Desktop.ViewModels.Modals
{
    public abstract class ModalViewModel : ViewModelBase, IModal
    {
        private readonly TaskCompletionSource tcs = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public abstract string Title { get; }
        public virtual int Width => 400;
        public virtual int Height => 300;

        public Task Closed => tcs.Task;

        protected void Close() => tcs.TrySetResult();

        protected virtual bool CanClose => true;

        public void TryClose(bool force = false)
        {
            if (force || CanClose)
                Close();
        }

        public virtual void Dispose()
        {
            Close();
        }
    }

    public abstract class ModalViewModel<T> : ViewModelBase, IModal<T>
    {
        private readonly TaskCompletionSource<T?> tcs = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public abstract string Title { get; }
        public virtual int Width => 400;
        public virtual int Height => 300;

        public Task<T?> Result => tcs.Task;

        protected void Complete(T? value = default) => tcs.TrySetResult(value);
        protected void Close() => Complete();

        protected virtual bool CanClose => true;

        public void TryClose(bool force = false)
        {
            if (force || CanClose)
                Close();
        }

        public virtual void Dispose()
        {
            Close();
        }
    }
}
