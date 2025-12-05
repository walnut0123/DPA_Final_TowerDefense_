using UnityEngine;

public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance;

    public int clearCount = 0;     // 현재 죽은 드론 수
    public int needClearCount = 4; // 클리어 조건 (4마리)

    public GameObject clearUI;     // Canvas 내 클리어 이미지 UI

    private void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (clearUI != null)
            clearUI.SetActive(false); // 초기 비활성화
    }

    // ✨ 드론이 사망할 때 호출될 함수
    public void DroneDead()
    {
        clearCount++;

        Debug.Log("드론 사망! 현재 카운트 = " + clearCount);

        if (clearCount >= needClearCount)
        {
            RoundClear();
        }
    }

    // ✨ 라운드 클리어 처리
    private void RoundClear()
    {
        Debug.Log("ROUND CLEAR!");

        if (clearUI != null)
            clearUI.SetActive(true);
    }
}
