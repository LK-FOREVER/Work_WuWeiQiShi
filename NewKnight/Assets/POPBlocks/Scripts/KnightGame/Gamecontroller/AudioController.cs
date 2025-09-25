using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioController : MonoBehaviour
{
    public AudioSource audioSource;
    public List<AudioClip> soundEffects = new List<AudioClip>();

    // 私有静态变量，用于存储单例实例
    private static AudioController _instance;

    // 公开静态属性，用于访问单例实例
    public static AudioController Instance
    {
        get
        {
            // 如果实例不存在，则查找它
            if (_instance == null)
            {
                // 在所有加载的场景中查找AudioController组件
                _instance = FindObjectOfType<AudioController>();

                // 如果没有找到，则创建一个新的（通常不推荐在运行时动态创建单例，除非确实需要）
                // 为了避免这种情况，可以在编辑器中预先创建一个带有AudioController组件的GameObject，并将其设置为“Don't Destroy On Load”
                if (_instance == null)
                {
                    GameObject obj = new GameObject("AudioController");
                    _instance = obj.AddComponent<AudioController>();
                    DontDestroyOnLoad(obj); // 确保AudioController在所有场景中都不会被销毁
                }
            }

            return _instance;
        }
    }

    // 私有构造函数，防止外部通过new创建实例
    private AudioController() { }

    void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject); // 保证单例不被销毁
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
        }
    }

    //根据音效名称播放
    public void PlaySoundByName(string name)
    {
        AudioClip clip = soundEffects.Find(c => c.name == name);
        if (clip != null && audioSource != null)
        {
            audioSource.clip = clip;
            audioSource.Play();
        }
        else
        {
            Debug.LogError("未找到名为 " + name + " 的音效！");
        }
    }
}
