using UnityEngine;


public class GameManager : MonoBehaviour
{
    public Player player;
    public Player player2;

    Game2.GameManager game2Manager;

    void Start()
    {
        // Playerクラスのインスタンスを生成する
        player = new Player("Player");
        player.CreateShape();           // 形を生成する

        // Playerクラスのインスタンスを生成する
        player2 = new Player("Player2");
        player2.CreateShape();          // 形を生成する
    }


    void Update()
    {
        player.Update();
        player2.Update();

        player.Position += new Vector3(5 * Time.deltaTime, 0, 0);
        player2.Position += new Vector3(-5 * Time.deltaTime, 0, 0);
    }
}
