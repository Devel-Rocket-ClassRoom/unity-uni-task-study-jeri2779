using UnityEngine;
using Cysharp.Threading.Tasks;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;


public class FadeController : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup; //페이드 효과를 적용할 CanvasGroup입니다.
    //unitask를 이용하여 페이드 인, 아웃을 구현하는 스크립트입니다.
    
    [SerializeField] private float fadeDuration = 1f; //페이드 효과의 지속 시간입니다.

    private static FadeController instance;

    private void Awake()
    {
        //싱글톤 패턴을 적용하여 인스턴스를 관리합니다.
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); //씬 전환 시에도 이 오브젝트가 파괴되지 않도록 설정합니다.
            canvasGroup.alpha = 0f; //초기에는 완전히 투명하게 설정합니다.
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject); //이미 인스턴스가 존재하면 중복 생성 방지
        }


    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            instance = null;
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (canvasGroup.alpha > 0f)
            FadeOut().Forget();
    }
    
    public static async UniTask FadeIn(float duration = -1f)
    {
        if (instance == null)
        {
            Debug.LogError("FadeController 인스턴스가 존재하지 않습니다.");
            return;
        }
        float d = duration < 0f ? instance.fadeDuration : duration;
        await instance.FadeAsync(instance.canvasGroup, 0f, 1f, d);
    }

    public static async UniTask FadeOut(float duration = -1f)
    {
        if (instance == null)
        {
            Debug.LogError("FadeController 인스턴스가 존재하지 않습니다.");
            return;
        }
        float d = duration < 0f ? instance.fadeDuration : duration;
        await instance.FadeAsync(instance.canvasGroup, 1f, 0f, d);
    }

    private async UniTask FadeAsync(CanvasGroup targetCanvasGroup, float from, float to, float duration)
    {
        targetCanvasGroup.alpha = from;
        float elapsedTime = 0f;
        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            targetCanvasGroup.alpha = Mathf.Lerp(from, to, elapsedTime / duration);
            await UniTask.Yield();
        }
        targetCanvasGroup.alpha = to;
    }


 
}
