#if ODIN_INSPECTOR
using Sirenix.OdinInspector;
#endif
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using static Alkibit.Collections.TargetSearch;

namespace Alkibit.Collections
{
    [Serializable]
#if ODIN_INSPECTOR
    [BoxGroup("Target")]
    [HideLabel]
#endif
    public struct Target
    {
        public TargetType type;
#if ODIN_INSPECTOR
        [ShowIf("type", TargetType.Vector)]
#endif
        public Vector3 vector;
        [SerializeField]
#if ODIN_INSPECTOR
        [ShowIf("type", TargetType.Transform)]
#endif
        public Transform transform;
#if ODIN_INSPECTOR
        [ShowIf("type", TargetType.NamedObject)]
#endif
        public string name;

        public Vector3 position { get { return GetTargetPosition(this); } }

        public override string ToString()
        {
            switch (type)
            {
                case TargetType.Vector:
                    return $"vector: {vector}";
                case TargetType.Transform:
                    return $"transform: {transform.name}";
                case TargetType.NamedObject:
                    return $"named object: {name}";
                case TargetType.Mouse:
                    return "mouse position";
                default:
                    return base.ToString();
            }
        }
    }

    public static class TargetSearch
    {
        private static readonly Dictionary<string, GameObject> namedObjectCache = new();

        public enum TargetType
        {
            Vector,
            Transform,
            NamedObject,
            Mouse,
        }

        public static GameObject FindGameObjectByName(string name, FindObjectsInactive foi = FindObjectsInactive.Exclude)
        {
            if (string.IsNullOrEmpty(name))
                throw new ArgumentException("Target name must not be null or empty.", nameof(name));

            if (namedObjectCache.TryGetValue(name, out GameObject cachedObject))
            {
                if (cachedObject == null)
                    namedObjectCache.Remove(name);
                else
                    return cachedObject;
            }

            GameObject foundObject = null;
            foreach (GameObject obj in UnityEngine.Object.FindObjectsByType<GameObject>(foi))
            {
                if (obj.name == name)
                {
                    foundObject = obj;
                    break;
                }
            }

            if (foundObject != null)
            {
                namedObjectCache[name] = foundObject;
                return foundObject;
            }

            throw new Exception($"TargetSearch: No GameObject found with name '{name}'");
        }

        public static Vector3 GetTargetPosition(Target target)
        {
            switch (target.type)
            {
                case TargetType.Vector:
                    return target.vector;
                case TargetType.Transform:
                    return target.transform.position;
                case TargetType.NamedObject:
                    return FindGameObjectByName(target.name).transform.position;
                case TargetType.Mouse:
                    if (Camera.main == null)
                    {
                        Debug.LogWarning("TargetSearch: Camera.main is null; cannot resolve mouse position.");
                        return Vector3.zero;
                    }

                    Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                    mousePosition.z = 0;
                    return mousePosition;
            }
            Debug.LogAssertion($"TargetSearch: Something went wrong searching '{target}'");
            return Vector3.zero;
        }
    }
}