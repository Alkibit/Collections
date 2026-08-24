#if ODIN_INSPECTOR
using Sirenix.OdinInspector;
#endif
using UnityEngine;

namespace Alkibit.Collections
{
    /// <summary>
    /// Manager that updates all updatable objects using IOnUpdate, IDisabledUpdate and IInitializable interfaces.
    /// </summary>
    public class UpdateManager : MonoBehaviour
    {
#if ODIN_INSPECTOR
        [Title("Update Manager","The center of all updates")]
#else
        [Header("UpdateManager")]
#endif

#if ODIN_INSPECTOR
        [EnableIf("@controlPause")]
#endif
        [SerializeField]
        private bool isPaused;
        [SerializeField]
        private bool controlPause = false;
        public static bool IsPaused { get; private set; }
        public static UpdateManager Instance { get; private set; }

        private void Awake()
        {
            Instance = this;
            isPaused = IsPaused;

            foreach (MonoBehaviour behaviour in FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include))
            {
                if (behaviour is IInitializable init)
                {
                    init.Initialize();
                }
            }
        }

        private void Update()
        {
            if (controlPause)
                IsPaused = isPaused;
            else
                isPaused = IsPaused;

            foreach (MonoBehaviour behaviour in FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include))
            {
                if (behaviour is IDisabledUpdate disabled)
                    disabled.DisabledUpdate();

                if (behaviour is IOnUpdate update && behaviour.enabled && !IsPaused && behaviour.gameObject.activeSelf)
                    update.OnUpdate();
            }
        }

        private void FixedUpdate()
        {
            if (IsPaused) return;

            Physics2D.Simulate(Time.fixedDeltaTime);
        }

        private void OnApplicationPause(bool pause) { if (pause) { Pause(); } }

        /// <summary>
        /// Pauses the game
        /// </summary>
        public static void Pause() =>
            IsPaused = true;

        /// <summary>
        /// Resumes the game
        /// </summary>
        public static void Resume() =>
            IsPaused = false;

        /// <summary>
        /// Toggles the pause state of the game
        /// </summary>
        public static void TogglePause() =>
            IsPaused = !IsPaused;
    }
}