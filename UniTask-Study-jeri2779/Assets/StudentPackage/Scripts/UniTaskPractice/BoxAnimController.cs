using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Button = UnityEngine.UI.Button;

public class BoxAnimController : MonoBehaviour
{
   
    [SerializeField] private RectTransform boxRect;
    [SerializeField] private CanvasGroup boxCanvasGroup;
    [SerializeField] private Button playButton;
    [SerializeField] private Button resetButton;
    [SerializeField] private Button cancelButton;
    [SerializeField] private TextMeshProUGUI statusText;

    
    [SerializeField] private float fadeDuration = 0.5f;
    [SerializeField] private float moveDuration = 0.5f;
    [SerializeField] private float moveDistance = 200f;
    [SerializeField] private float scaleDuration = 0.5f;
    [SerializeField] private float scaleMultiplier = 1.5f;
    [SerializeField] private float rotateDuration = 0.5f;

    private Vector2 originalPosition;
    private Vector3 originalScale;
    private CancellationTokenSource cts;

    private void Start()
    {
        originalPosition = boxRect.anchoredPosition;
        originalScale = boxRect.localScale;

        playButton.onClick.AddListener(OnPlayClicked);
        resetButton.onClick.AddListener(OnResetClicked);
        cancelButton.onClick.AddListener(OnCancelClicked);
    }

    private void OnDestroy()
    {
        cts?.Cancel();
        cts?.Dispose();
    }

    private void OnPlayClicked()
    {
        cts?.Cancel();
        cts?.Dispose();
        cts = new CancellationTokenSource();
        PlaySequenceAsync().Forget();
    }

    private void OnResetClicked()
    {
        cts?.Cancel();
        Reset();
    }

    private void OnCancelClicked()
    {
        cts?.Cancel();

    }

    private async UniTask PlaySequenceAsync()
    {
        try
        {
        SetStatus("페이드 인...", playButton);
        await FadeInAsync();

        SetStatus("오른쪽 이동...", playButton);
        await MoveRightAsync();

        SetStatus("확대...", playButton);
        await ScaleUpAsync();

        SetStatus("회전...", playButton);
        await RotateAsync();

        SetStatus("완료!", playButton);
            
        }
        catch(OperationCanceledException)
        {
            SetStatus("취소됨", cancelButton);
            Reset();
        }
    }

    private async UniTask FadeInAsync()
    {
        float elapsed = 0f;
        boxCanvasGroup.alpha = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fadeDuration;
            boxCanvasGroup.alpha = Mathf.Lerp(0f, 1f, t);
            await UniTask.Yield(cts.Token);
        }
        boxCanvasGroup.alpha = 1f;
    }

    private async UniTask MoveRightAsync()
    {
        Vector2 from = boxRect.anchoredPosition;
        Vector2 to = from + Vector2.right * moveDistance;
        float elapsed = 0f;
        while (elapsed < moveDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / moveDuration;
            boxRect.anchoredPosition = Vector2.Lerp(from, to, t);
            await UniTask.Yield(cts.Token);
        }
        boxRect.anchoredPosition = to;
    }

    private async UniTask ScaleUpAsync()
    {
        Vector3 from = boxRect.localScale;
        Vector3 to = originalScale * scaleMultiplier;
        float elapsed = 0f;
        while (elapsed < scaleDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / scaleDuration;
            boxRect.localScale = Vector3.Lerp(from, to, t);
            await UniTask.Yield(cts.Token);
        }
        boxRect.localScale = to;
    }

    private async UniTask RotateAsync()
    {
        float startAngle = boxRect.eulerAngles.z;
        float elapsed = 0f;
        while (elapsed < rotateDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / rotateDuration;
            float angle = Mathf.Lerp(startAngle, startAngle + 360f, t);
            boxRect.rotation = Quaternion.Euler(0f, 0f, angle);
            await UniTask.Yield(cts.Token);
        }
        boxRect.rotation = Quaternion.Euler(0f, 0f, startAngle);
    }

    private void Reset()
    {
        boxRect.anchoredPosition = originalPosition;
        boxRect.localScale = originalScale;
      
      
        SetStatus("", resetButton);
    }

    private void SetStatus(string msg, Button btn)
    {
        statusText.text = msg;
        statusText.color = btn.GetComponent<Image>().color;
    }
}
