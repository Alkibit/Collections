namespace Alkibit.Collections
{
    /// <summary>
    /// Allows making updates every frame, but only if game is unpaused in UpdateManager.
    /// </summary>
    public interface IOnUpdate
    {
        /// <summary>
        /// Called every frame, but only if game is unpaused in UpdateManager.
        /// </summary>
        public void OnUpdate();
    }

    /// <summary>
    /// Allows making updates every frame, if the component is enabled AND disabled.
    /// </summary>
    public interface IDisabledUpdate
    {
        /// <summary>
        /// Called every frame, even if the component is disabled.
        /// </summary>
        public void DisabledUpdate();
    }

    /// <summary>
    /// Allows making initilization, even if the component is disabled.
    public interface IInitializable
    {
        /// <summary>
        /// Is called at the start of the scene, even if the component is disabled.
        /// </summary>
        public void Initialize();
    }
}