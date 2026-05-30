using System.Collections.Generic;
using UnityEngine;

namespace Alkibit.Collections.Samples
{
    public class ObjectSpawner : MonoBehaviour, IOnUpdate
    {

        [System.Serializable]
        public struct SpawningData
        {
            public GameObject prefab;
            public int times;
        }

        public SpawningData[] data;

        private List<GameObject> prefabs = new();
        public Transform points;

        public Curve curve;
        public bool usesTimer = true;

        [Space(16)]

        public int round;

        private LoopingTimer timer;

        private void Start()
        {
            timer = new LoopingTimer();
            timer.Reset();
            round = 0;
            timer.startTime = curve.curve.Evaluate(round);

            foreach (SpawningData sd in data)
            {
                for (int i = 0; i < sd.times; i++)
                    prefabs.Add(sd.prefab);
            }
        }

        public void OnUpdate()
        {
            if (usesTimer) if(timer.Tick(Time.deltaTime)) Spawn();
        }

        void Spawn()
        {
            Transform[] children = new Transform[points.childCount];

            int index = 0;

            foreach (Transform t in points)
            {
                children.SetValue(t, index);
                index++;
            }

            Summon(children.GetRandomItem().position);

            if (usesTimer)
            {
                round++;
                timer.startTime = curve.curve.Evaluate(round);
                timer.Reset();
            }
        }

        void Summon(Vector3 position)
        {
            GameObject prefab = prefabs.GetRandomItem();
            GameObject go = Instantiate(prefab);

            go.transform.position += position;
            go.name = prefab.name;
        }

        [ContextMenu("Set Curve")]
        public void SetCurve()
        {
            curve.SetCurve();
        }
    }
}