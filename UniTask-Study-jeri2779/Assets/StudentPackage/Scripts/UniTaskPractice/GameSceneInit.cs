 using Cysharp.Threading.Tasks;
using UnityEngine;

public class GameSceneInit : MonoBehaviour
{
    private async void Start()
    {
        await FadeController.FadeOut(); // 오버레이를 걷어냄
    }
}
