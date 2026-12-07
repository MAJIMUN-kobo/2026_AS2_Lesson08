using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Game2
{
    public class Player : MonoBehaviour, IPointerDownHandler
    {
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {

        }


        /// <summary>
        /// オブジェクトのクリックイベント
        /// </summary>
        public void OnPointerDown(PointerEventData eventData)
        {
            GameManager.Score++;    // スコアを1増やす
            Debug.Log($"ゲームスコア：{GameManager.Score}");
        }
    }
}
