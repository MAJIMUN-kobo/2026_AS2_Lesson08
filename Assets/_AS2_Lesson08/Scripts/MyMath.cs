using UnityEngine;

namespace MyGameMaker
{
    public static class MyMath
    {
        /// <summary>
        /// 足し算メソッド（静的）
        /// </summary>
        public static float Add(float a, float b)
        {
            return a + b;
        }

        public static float Distance(Transform a, Transform b)
        {
            return Vector3.Distance(a.position, b.position);
        }

        public static float Distance(GameObject a, GameObject b)
        {
            return Vector3.Distance(a.transform.position, b.transform.position);
        }

        public static bool IsCollided(CharacterUnit a, CharacterUnit b, float threshold)
        {
            return Vector3.Distance(a.Position, b.Position) < threshold;
        }
    }
}
