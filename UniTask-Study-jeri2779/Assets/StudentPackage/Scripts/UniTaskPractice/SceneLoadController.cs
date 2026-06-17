using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using Cysharp.Threading.Tasks;
 

public class SceneLoadController : MonoBehaviour
{
    [SerializeField] private Button loadSceneButton;
    [SerializeField] private GameObject loadingCanvas;
    [SerializeField] private Slider progressSlider;
    [SerializeField] private TMP_Text progressText;
    [SerializeField] private string targetSceneName;
    [SerializeField] private float minimumLoadTime = 2f;

    private void Start()
    {
        loadingCanvas.SetActive(false);
        loadSceneButton.onClick.AddListener(() => LoadSceneWithFadeAsync().Forget(Debug.LogException));
    }

    // private async UniTask OnLoadSceneClicked()
    // {
    //     await FadeController.FadeOut();

    //    await LoadSceneAsync();

    //    await FadeController.FadeIn();
    // }
    // private async UniTask LoadSceneAsync()
    // {
    //     var progress = Progress.Create<float>(p => )

    //     var asyncOp = SceneManager.LoadSceneAsync(targetSceneName);
    //     asyncOp.allowSceneActivation = false;

    //     float startTime = Time.time;

    //     while(asyncOp.progress < 0.9f)
    //     {
    //         progress.Report(Mathf.Clamp01(asyncOp.progress / 0.9f));
    //         await UniTask.Yield();
    //     }

    //     float elapsed = Time.time - startTime;
    //     if(elapsed < minimumLoadTime)
    //     {
    //         await UniTask.Delay(TimeSpan.FromSeconds(minumumLoadTime.))
    //     }
    // }


    private async UniTask LoadSceneWithFadeAsync()
    {
        loadSceneButton.interactable = false;

        await FadeController.FadeIn();

        loadingCanvas.SetActive(true);

        AsyncOperation op = SceneManager.LoadSceneAsync(targetSceneName);
        op.allowSceneActivation = false;

        float startTime = Time.realtimeSinceStartup;

        while (true)
        {
            // allowSceneActivation=false 상태에서 progress는 0.9에서 멈춤 -> 0~1로 정규화
            float loadProgress = Mathf.Clamp01(op.progress / 0.9f);
            float timeProgress = Mathf.Clamp01((Time.realtimeSinceStartup - startTime) / minimumLoadTime);

            // 로딩과 최소 시간 중 느린 쪽을 표시
            float progress = Mathf.Min(loadProgress, timeProgress);

            progressSlider.value = progress;
            progressText.text = $"로딩중...{Mathf.FloorToInt(progress * 100)}%";

            if (loadProgress >= 1f && timeProgress >= 1f)
                break;

            await UniTask.Yield();
        }

        progressSlider.value = 1f;
        progressText.text = "100%";

        op.allowSceneActivation = true; // 씬 전환 (이 MonoBehaviour는 여기서 파괴됨)
    }
}
