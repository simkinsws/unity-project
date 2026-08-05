namespace ProjectEclipse.ClientFramework.UI
{
    public interface IWindow
    {
        void Open();
        void Close();
        bool IsOpen { get; }
    }
}
