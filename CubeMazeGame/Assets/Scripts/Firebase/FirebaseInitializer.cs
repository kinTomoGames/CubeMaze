using Firebase.Extensions;
using UnityEngine;
using Firebase;

public class FirebaseInitializer
{
#if !UNITY_EDITOR
    [RuntimeInitializeOnLoadMethod]
    static void Initialize()
    {
        Debug.Log("“ü‚Á‚½‚æ1");
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task => {
            Debug.Log("“ü‚Á‚½‚æ2");
            var dependencyStatus = task.Result;
            if (dependencyStatus == DependencyStatus.Available)
            {
                Debug.Log("“ü‚Á‚½‚æ3");
                FirebaseApp app = FirebaseApp.DefaultInstance;
            }
            else
            {
                Debug.Log("“ü‚Á‚½‚æ3");
                Debug.LogError(System.String.Format(
                  "Could not resolve all Firebase dependencies: {0}", dependencyStatus));
            }
        });
    }
#endif
}
