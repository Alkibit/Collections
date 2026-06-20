using System;
using UnityEngine;

namespace Alkibit.Collections
{
    /// <summary>
    /// The how to tween an object
    /// </summary>
    [Serializable]
    public enum Tween
    {
        /// <summary>
        /// Linear tweening with constant change
        /// </summary>
        Linear,
        /// <summary>
        /// Logarithmic tweening, with change slowing down at target
        /// </summary>
        Logarithmic,
        /// <summary>
        /// Exponential tweening, with change speeding up near the target
        /// </summary>
        Exponential,
    }

    public static class ClassTween
    {
        /// <summary>
        /// Tweens a Vector3 value from start to target by speed, using the specified tweening method
        /// </summary>
        public static Vector3 TweenVector(Vector3 start, Vector3 target, float speed, Tween tween)
        {
            Vector3 change = Vector3.zero;
            switch (tween)
            {
                case Tween.Linear:
                    change = (target - start).normalized * speed;
                    break;

                case Tween.Logarithmic:
                    change = (target - start) * speed;
                    break;

                case Tween.Exponential:
                    float distance = (target - start).magnitude;
                    float force = speed / Mathf.Max(distance, 0.0001f);
                    change = (target - start).normalized * force;
                    break;
            }

            return start + change;
        }

        /// <summary>
        /// Tweens a float value from start to target by speed, using the specified tweening method
        /// </summary>
        public static float TweenFloat(float start, float target, float speed, Tween tween)
        {
            float change = 0f;
            switch (tween)
            {
                case Tween.Linear:
                    change = Mathf.Sign(target - start) * speed;
                    break;

                case Tween.Logarithmic:
                    change = (target - start) * speed;
                    break;

                case Tween.Exponential:
                    float difference = target - start;
                    float force = speed / Mathf.Max(Mathf.Abs(difference), 0.0001f);
                    change = Mathf.Sign(difference) * force;
                    break;
            }

            return start + change;
        }
    }
}
