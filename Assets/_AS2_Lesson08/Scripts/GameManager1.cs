using UnityEngine;
using MyGameMaker;

// namespace（名前空間）
// -----------------------
// 名前空間毎にクラスや構造体をまとめることができる
namespace Game2
{
    public class GameManager : MonoBehaviour
    {
        // プロパティ（Property）
        public static int Score { get; set; }


        void Start()
        {
            Debug.Log($"足し算メソッドの実行 => {MyMath.Add(5f, 5f)}");
        }


        void Update()
        {
            Player player = FindAnyObjectByType<Player>();
            Debug.Log($"プレイヤーとカメラの距離 => {MyMath.Distance(player.transform, Camera.main.transform)}");
        }
    }
}
