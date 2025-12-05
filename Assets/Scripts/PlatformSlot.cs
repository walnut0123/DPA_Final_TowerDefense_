using System.Collections;
using UnityEngine;

public class PlatformSlot : MonoBehaviour
{
    public bool isOccupied = false;

    Renderer rend;
    Material originalMat;

    Coroutine hoverRoutine;

    // Hover 유지 시간
    public float hoverDuration = 0.1f;

    void Start()
    {
        rend = GetComponent<MeshRenderer>();
        originalMat = rend.material;
    }

    public void OnHover()
    {
        // 기존에 실행 중인 코루틴이 있으면 리셋
        if (hoverRoutine != null)
            StopCoroutine(hoverRoutine);

        hoverRoutine = StartCoroutine(HoverEffect());
    }

    // ==============================
    //      색 변경 + 0.1초 후 복귀
    // ==============================
    IEnumerator HoverEffect()
    {
        // 색 변경
        rend.material.color = Color.green;

        // 0.1초 기다림
        yield return new WaitForSeconds(hoverDuration);

        // 호출이 더 이상 오지 않는다면 자동 복귀
        rend.material = originalMat;
        rend.material.color = Color.white;
    }
}
