using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class StartButton : MonoBehaviour
{

    [Header("サウンド設定")]
   [SerializeField] private AudioSource itemSound;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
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
        SceneManager.LoadScene("New Scene");
         });
    }

    
  
}


