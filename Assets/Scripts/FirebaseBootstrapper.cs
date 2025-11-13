using System.Threading.Tasks;
using UnityEngine;
using Firebase;
using Firebase.Extensions;

public class FirebaseBootstrapper : MonoBehaviour
{
    public static bool Ready { get; private set; }

    private async void Awake()
    {
        if (Ready) { Destroy(gameObject); return; }
        DontDestroyOnLoad(gameObject);

        var dep = await FirebaseApp.CheckAndFixDependenciesAsync();
        if (dep == DependencyStatus.Available)
        {
            Ready = true;
            Debug.Log("[Firebase] Ready");
        }
        else
        {
            Debug.LogError($"[Firebase] Dependency error: {dep}");
        }
    }
}
