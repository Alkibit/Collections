using System;
using UnityEngine;

namespace Alkibit.Collections
{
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
        /// Exponential tweening, with change speeding up at target
        /// </summary>
        Exponential,
    }
    public static class ClassTween
    {
        /// <summary>
        /// Tweens a Vector3 value from start to target by speed, using the specified tweening method
        /// </summary>
        /// <param name="tween">
        /// The start of the tween
        /// </param>
        /// <param name="tween">
        /// The target value of the tween
        /// </param>
        /// <param name="speed">
        /// The speed at which to tween the value
        /// </param>
        /// <param name="tween">
        /// The tweening method to use
        /// </param>
        /// <returns>
        /// The tweened value after applying the tweening method
        /// </returns>
        public static Vector3 TweenVector(Vector3 start, Vector3 target, float speed, Tween tween)
        {
            Vector3 change = Vector3.zero;
            switch (tween)
            {
                case Tween.Linear:
                    change = (target - start).normalized * speed; break;

                case Tween.Logarithmic:
                    change = (target - start) * speed; break;

                case Tween.Exponential:
                    float force = 1 / (target - start).magnitude * speed;
                    change = (target - start).normalized * force; break;
            }

            return start + change;
        }

        /// <summary>
        /// Tweens a float value from start to target by speed, using the specified tweening method
        /// </summary>
        /// <param name="tween">
        /// The start of the tween
        /// </param>
        /// <param name="tween">
        /// The target value of the tween
        /// </param>
        /// <param name="speed">
        /// The speed at which to tween the value
        /// </param>
        /// <param name="tween">
        /// The tweening method to use
        /// </param>
        /// <returns>
        /// The tweened value after applying the tweening method
        /// </returns>
        public static float TweenFloat(float start, float target, float speed, Tween tween)
        {
            float change = 0f;
            switch (tween)
            {
                case Tween.Linear:
                    if (target > start) change = speed;
                    else change = -speed;
                    break;

                case Tween.Logarithmic:
                    change = (target - start) * speed; break;

                case Tween.Exponential:
                    change = 1 / (target - start); break;
            }

            return start + change;
        }
    }
}
