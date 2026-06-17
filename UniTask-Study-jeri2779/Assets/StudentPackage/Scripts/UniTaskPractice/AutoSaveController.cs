using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AutoSaveController : MonoBehaviour
{

    [SerializeField] TMP_InputField inputField;

    [SerializeField] Button manualSaveButton;

    [SerializeField] TMP_Text lastSaveText;

    [SerializeField] TMP_Text statusText;

    [SerializeField] Toggle autoSaveToggle;

    [SerializeField ]private float saveDuration = 10;

    [SerializeField] private float autoSaveInterval = 10;

    [SerializeField] private float debounceInterval = 5f;

    private CancellationTokenSource debounceCts;

    private bool isSaving = false;
    private string saveData = string.Empty;


    private void Start()
    {
        manualSaveButton.onClick.AddListener(OnClickManualSave);
        inputField.onValueChanged.AddListener(OnInputChanged);
        autoSaveToggle.isOn = true;
        autoSaveToggle.onValueChanged.AddListener(OnAutoSaveToggleChanged);

        AutoSaveLoop().Forget();


    }

    private void OnDestroy()
    {
        debounceCts?.Cancel();
        debounceCts?.Dispose();
    }


    private void OnAutoSaveToggleChanged(bool value)
    {
        
        statusText.text = value ?  "자동저장 켜짐" : "자동저장 꺼짐";
    }

    private void OnClickManualSave()
    {
        SaveData("수동 저장").Forget();
    }
    private void OnInputChanged(string text)
    {
        debounceCts?.Cancel();
        debounceCts?.Dispose();
        debounceCts = new CancellationTokenSource();

        DebounceAndSave(debounceCts.Token).Forget();
    }



    private async UniTaskVoid DebounceAndSave(CancellationToken ct)
    {
        try
        {
            statusText.text = "추가 입력 대기중...";
            await UniTask.Delay(TimeSpan.FromSeconds(debounceInterval),cancellationToken: ct);
            await SaveData("디바운스 저장");
        }
        catch(OperationCanceledException)
        {
            
        }
        finally
        {
            
        }
    }
    private async UniTask AutoSaveLoop()
    {
        CancellationToken ct = this.GetCancellationTokenOnDestroy();
        try
        {
            while(true)
            {
                await UniTask.Delay(TimeSpan.FromSeconds(autoSaveInterval),cancellationToken: ct);
                if(autoSaveToggle.isOn)
                {
                    await SaveData("자동 저장");
                }
                
            }
        }
        catch(OperationCanceledException)
        {
            Debug.Log("Auto save loop Cancelled!");
        }
    }

    private async UniTask SaveData(string msg)
    {
        if(isSaving)
        {
            statusText.text = "저장중. 건너 뜀.";
            return;
        }
        isSaving = true;
        try
        {
            statusText.text = $"저장 중...";
            await UniTask.Delay(TimeSpan.FromSeconds(saveDuration));
            saveData = inputField.text;
            statusText.text = $"저장 완료";
            lastSaveText.text = $"마지막 저장 시간: {DateTime.Now:HH:mm:ss}";
        }
        catch(Exception ex)
        {
            statusText.text = "저장 실패!";
        }
        finally
        {
            isSaving = false;
        }
    }

   
    
}
