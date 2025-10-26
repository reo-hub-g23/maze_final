using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class BackToTitle : MonoBehaviour
{
    [Header("サウンド設定")]
   [SerializeField] private AudioSource itemSound;

    
    private void Start()
    {
        var button = GetComponent<Button>();
        button.onClick.AddListener(() =>
        {
        // 効果音を鳴らす
                if (itemSound != null)
                {
                   itemSound.Play();
                }
        SceneManager.LoadScene("TitleScene");
         });
    }

    
  
}


