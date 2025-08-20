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
        /// <summary>
        /// Entry point for the very first game initialization.
        /// </summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void OnGameStart()
        {
            Debug.Log("[Bootstrap] Game start initialization running...");
            GameObject gameSetup = new GameObject("GameSetup");
            gameSetup.AddComponent<GameSetup>();
        }
    }
}
