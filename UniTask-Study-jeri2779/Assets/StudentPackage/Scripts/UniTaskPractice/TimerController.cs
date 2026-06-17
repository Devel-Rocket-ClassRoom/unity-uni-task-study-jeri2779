using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Cysharp.Threading.Tasks;
using System.Threading;
using System;

public class TimerController : MonoBehaviour
{
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private Button startButton;
    [SerializeField] private Button pauseButton;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button resetButton;
    [SerializeField] private int initialTime = 60;

    private int remainingTime;
    private bool isRunning = false;
    private CancellationTokenSource timerCts;

    private void Start()
    {
        remainingTime = initialTime;
        UpdateTimerText();

        startButton.onClick.AddListener(StartTimer);
        pauseButton.onClick.AddListener(PauseTimer);
        resumeButton.onClick.AddListener(ResumeTimer);
        resetButton.onClick.AddListener(ResetTimer);
    }

    private void OnDestroy()
    {
        timerCts?.Cancel();
        timerCts?.Dispose();
    }

    private void StartTimer()
    {
        if (isRunning) return;
        isRunning = true;
        timerCts = new CancellationTokenSource();
        RunTimerAsync().Forget();
    }

    private void PauseTimer()
    {
        if (!isRunning) return;
        timerCts?.Cancel();
        isRunning = false;
        SetStatus("일시정지", pauseButton);
    }

    private void ResumeTimer()
    {
        if (isRunning || remainingTime <= 0) return;
        isRunning = true;
        timerCts = new CancellationTokenSource();
        RunTimerAsync().Forget();
        SetStatus("재개", resumeButton);
    }

    private void ResetTimer()
    {
        timerCts?.Cancel();
        isRunning = false;
        remainingTime = initialTime;
        UpdateTimerText();
        SetStatus("리셋", resetButton); 
    }

    private async UniTaskVoid RunTimerAsync()
    {
       
        SetStatus("실행 중", startButton);
        int delayTime = 1000;
        try
        {
            while (remainingTime > 0)
            {
                await UniTask.Delay(delayTime, cancellationToken: timerCts.Token);
                remainingTime--;
                UpdateTimerText();
            }
            SetStatus("종료", resetButton);
            isRunning = false;
        }
        catch (OperationCanceledException) { }
    }

    private void UpdateTimerText()
    {
        timerText.text = $"{remainingTime / 60:D2}:{remainingTime % 60:D2}";
    }

    private void SetStatus(string text, Button btn)
    {
        statusText.text = text;
        statusText.color = btn.GetComponent<Image>().color;
    }
}
