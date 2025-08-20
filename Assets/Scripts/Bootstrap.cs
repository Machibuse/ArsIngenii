using UnityEngine;
using UnityEngine.Events;

namespace ArsIngenii
{
    /// <summary>
    /// Bootstrap component responsible for the very first initialization of the game.
    /// Attach this to a GameObject in the first scene to control startup logic.
    /// </summary>
    public class Bootstrap : MonoBehaviour
    {

        private void Awake()
        {
            Debug.Log("[Bootstrap] Awake called...");
            // Place any pre-start preparations here if needed later.
        }

        /// <summary>
        /// Entry point for the very first game initialization.
        /// Can be called manually (e.g., from UI) or automatically if autoStart is true.
        /// Guarded to run only once.
        /// </summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void OnGameStart()
        {
            Debug.Log("[Bootstrap] Game start initialization running...");
            GameObject bootstrapper = new GameObject("GameSetup");
            bootstrapper.AddComponent<GameSetup>();
        }
    }
}
