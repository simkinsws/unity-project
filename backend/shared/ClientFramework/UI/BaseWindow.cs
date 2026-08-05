using System;

namespace ProjectEclipse.ClientFramework.UI
{
    /// <summary>
    /// Minimal cross-platform window base for non-Unity logic. In Unity, derive from MonoBehaviour windows.
    /// </summary>
    public abstract class BaseWindow : IWindow
    {
        public bool IsOpen { get; protected set; }

        public virtual void Open()
        {
            IsOpen = true;
            OnOpen();
        }

        public virtual void Close()
        {
            IsOpen = false;
            OnClose();
        }

        protected virtual void OnOpen() { }
        protected virtual void OnClose() { }
    }
}
