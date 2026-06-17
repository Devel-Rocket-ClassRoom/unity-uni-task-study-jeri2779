using UnityEngine;
using UnityEngine.UI;
using Cysharp.Threading.Tasks;
using TMPro;
using System.Threading;
using System;


public class ParallelResourceLoader : MonoBehaviour
{
    [SerializeField] Button resourceLoadButton;
    [SerializeField] Button cancelButton;

    [SerializeField] TMP_Text resourceText1;
    [SerializeField] TMP_Text resourceText2;
    [SerializeField] TMP_Text resourceText3;
    [SerializeField] TMP_Text resourceTextAll;
    [SerializeField] TMP_Text statusText;

    [SerializeField] Slider resourceSlider1;
    [SerializeField] Slider resourceSlider2;
    [SerializeField] Slider resourceSlider3;
    [SerializeField] Slider resourceSliderAll;

    private CancellationTokenSource cancelCts;
    private CancellationTokenSource timeoutCts;

    private void Start()
    {
        ResetSliders();
        resourceLoadButton.onClick.AddListener(() => OnLoadClicked().Forget());
        cancelButton.onClick.AddListener(OnCancelClicked);
    }

    private void OnDestroy()
    {
        cancelCts?.Cancel();
        cancelCts?.Dispose();
        if (timeoutCts != null && !timeoutCts.IsCancellationRequested)
            timeoutCts.Cancel();
        timeoutCts?.Dispose();
    }

    private void ResetSliders()
    {
        Slider[] sliders = { resourceSlider1, resourceSlider2, resourceSlider3, resourceSliderAll };
        foreach (var slider in sliders)
            slider.value = 0f;
    }

    private async UniTaskVoid OnLoadClicked()
    {
        cancelCts?.Cancel();
        cancelCts?.Dispose();
        timeoutCts?.Cancel();
        timeoutCts?.Dispose();

        cancelCts = new CancellationTokenSource();
        timeoutCts = new CancellationTokenSource();
        var timeoutTimer = timeoutCts.CancelAfterSlim(TimeSpan.FromSeconds(10));

        var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(cancelCts.Token, timeoutCts.Token);

        ResetSliders();
        statusText.text = "로딩 중...";

        var p1 = Progress.Create<float>(v =>
        {
            resourceSlider1.value = v;
            resourceText1.text = $"{(int)(v * 100)}";
        });
        var p2 = Progress.Create<float>(v =>
        {
            resourceSlider2.value = v;
            resourceText2.text = $"{(int)(v * 100)}";
        });
        var p3 = Progress.Create<float>(v =>
        {
            resourceSlider3.value = v;
            resourceText3.text = $"{(int)(v * 100)}";
        });

        float r1 = 0f, r2 = 0f, r3 = 0f;
        var pAll = Progress.Create<float>(v =>
        {
            resourceSliderAll.value = (r1 + r2 + r3) / 3f;
            resourceTextAll.text = $"{(int)(resourceSliderAll.value * 100)}";
        });

        try
        {
            await UniTask.WhenAll(
                ProgressBarLoad(linkedCts.Token, 3f, Progress.Create<float>(v => { r1 = v; p1.Report(v); pAll.Report(0); })),
                ProgressBarLoad(linkedCts.Token, 5f, Progress.Create<float>(v => { r2 = v; p2.Report(v); pAll.Report(0); })),
                ProgressBarLoad(linkedCts.Token, 4f, Progress.Create<float>(v => { r3 = v; p3.Report(v); pAll.Report(0); }))
            );
            statusText.text = "로딩 완료!";
        }
        catch (OperationCanceledException)
        {
            if (cancelCts.IsCancellationRequested)
                statusText.text = "사용자 취소";
            else if (timeoutCts.IsCancellationRequested)
                statusText.text = "타임아웃";
        }
        finally
        {
            timeoutTimer.Dispose();
            timeoutCts?.Dispose();
            timeoutCts = null;
            linkedCts.Dispose();
        }
    }

    private void OnCancelClicked()
    {
        if (cancelCts != null && !cancelCts.IsCancellationRequested)
            cancelCts.Cancel();
    }

    private async UniTask ProgressBarLoad(CancellationToken ct, float duration, IProgress<float> progress)
    {
        float elapsed = 0f;
        float current = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float target = Mathf.Clamp01(elapsed / duration);
            current = Mathf.Lerp(current, target, Time.deltaTime * 8f);
            progress.Report(current);
            await UniTask.Yield(PlayerLoopTiming.Update, cancellationToken: ct);
        }

        progress.Report(1f);
    }
}
