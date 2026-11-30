using UnityEngine;

/// <summary>
/// struct 👉 構造体
/// -----------------------
/// structは「値型」の構造体
/// 
/// </summary>
public struct Player : CharacterUnit
{
    // 👇プロパティ(Property)
    // Getter / Setter の役割をもつメンバー
    public string Name { get; set; }
    public Vector3 Position { get; set; }
    public Vector3 Angles { get; set; }
    public Vector3 Scale { get; set; }
    public GameObject Shape { get; set; }
    public Rigidbody Rigidbody { get; set; }


    /// <summary>
    /// コンストラクタ
    /// -------------------
    /// 構造体を初期化するためのメンバー
    /// </summary>
    public Player(string name)
    {
        Name = name;
        Position = Vector3.zero;
        Angles = Vector3.zero;
        Scale = Vector3.one;
        Shape = null;
        Rigidbody = null;
    }


    /// <summary>
    /// 見た目（ゲームオブジェクト）を生成する
    /// </summary>
    public void CreateShape()
    {
        Shape = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Shape.transform.position = Position;
        Shape.transform.eulerAngles = Angles;
        Shape.transform.localScale = Scale;
        Shape.name = Name;

        // コンポーネントを付ける
        Rigidbody = Shape.AddComponent<Rigidbody>();
    }


    /// <summary>
    /// 更新処理
    /// </summary>
    public void Update()
    {
        // Rigidbodyの移動を足す
        Position += Rigidbody.linearVelocity;

        // Transform情報の更新
        Shape.transform.position = Position;
        Shape.transform.eulerAngles = Angles;
        Shape.transform.localScale = Scale;
    }
}
