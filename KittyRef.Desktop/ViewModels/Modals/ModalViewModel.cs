using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using KittyRef.Desktop.Interfaces;

namespace KittyRef.Desktop.ViewModels.Modals
{
    public abstract class ModalViewModel : ObservableValidator, IModal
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

    public abstract class ModalViewModel<T> : ObservableObject, IModal<T>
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

    public abstract class ValidatorModalViewModel : ObservableValidator, IModal
    {
        private readonly TaskCompletionSource tcs = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public abstract string Title { get; }
        public virtual int Width => 400;
        public virtual int Height => 300;

        public Task Closed => tcs.Task;

        protected virtual bool Validate()
        {
            ValidateAllProperties();
            return !HasErrors;
        }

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

    public abstract class ValidatorModalViewModel<T> : ObservableValidator, IModal<T>
    {
        private readonly TaskCompletionSource<T?> tcs = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public abstract string Title { get; }
        public virtual int Width => 400;
        public virtual int Height => 300;

        public Task<T?> Result => tcs.Task;

        protected virtual bool Validate()
        {
            ValidateAllProperties();
            return !HasErrors;
        }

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
