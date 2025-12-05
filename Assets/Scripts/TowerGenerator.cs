using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TowerGenerator : MonoBehaviour
{
    public GameObject defenseMonsterPrefab;
    public Transform crosshair;
    public int towerPoolSize = 30;
    public static List<GameObject> towerPool = new List<GameObject>();

    public float createTime = 0.1f;
    float currentTime = 0;

    // Platform Layer
    public LayerMask platformLayer;

    // 현재 Hover 중인 PlatformSlot
    PlatformSlot currentHoverSlot = null;

    void Start()
    {
        for (int i = 0; i < towerPoolSize; i++)
        {
            GameObject tower = Instantiate(defenseMonsterPrefab);
            tower.SetActive(false);
            towerPool.Add(tower);
        }
    }

    void Update()
    {
        ARAVRInput.DrawCrosshair(crosshair);

        // 항상 Hover 감지
        HandleHoverRaycast();

        // 버튼 One → 설치 시도
        if (ARAVRInput.GetDown(ARAVRInput.Button.One))
        {
            TryPlaceTower();
        }
    }

    // ============================
    //  플랫폼 Hover 처리 (변경됨)
    // ============================
    void HandleHoverRaycast()
    {
        Ray ray = new Ray(ARAVRInput.RHandPosition, ARAVRInput.RHandDirection);
        RaycastHit hitInfo;

        if (Physics.Raycast(ray, out hitInfo, 200f, platformLayer))
        {
            PlatformSlot slot = hitInfo.collider.GetComponent<PlatformSlot>();

            if (slot != null)
            {
                slot.OnHover();   // ✔ Hover 이벤트만 전달
            }
        }
    }


    // ============================
    //  타워 설치
    // ============================
    void TryPlaceTower()
    {
        Ray ray = new Ray(ARAVRInput.RHandPosition, ARAVRInput.RHandDirection);
        RaycastHit hitInfo;

        if (!Physics.Raycast(ray, out hitInfo, 200f, platformLayer))
            return;

        PlatformSlot slot = hitInfo.collider.GetComponent<PlatformSlot>();

        if (slot == null)
        {
            Debug.LogWarning("PlatformSlot 스크립트가 플랫폼에 없습니다.");
            return;
        }

        if (slot.isOccupied)
        {
            Debug.Log("❌ 이미 설치된 플랫폼입니다! 추가 설치 불가.");
            return;
        }

        Transform location = slot.transform.Find("platform_location");
        if (location == null)
        {
            Debug.LogWarning("platform_location 이 존재하지 않습니다.");
            return;
        }

        GameObject tower;
        if (towerPool.Count > 0)
        {
            tower = towerPool[0];
            tower.SetActive(true);
            towerPool.RemoveAt(0);
        }
        else
        {
            tower = Instantiate(defenseMonsterPrefab);
        }

        tower.transform.position = location.position;
        slot.isOccupied = true;

        Debug.Log("타워 설치 완료!");
    }
}
