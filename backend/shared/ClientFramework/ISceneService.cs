using System.Threading.Tasks;

namespace ProjectEclipse.ClientFramework
{
    public interface ISceneService
    {
        Task LoadSceneAsync(string sceneName, bool additive = false);
        Task UnloadSceneAsync(string sceneName);
    }
}
