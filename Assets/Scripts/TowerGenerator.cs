using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TowerGenerator : MonoBehaviour
{

    //변수선언
    public GameObject defenseMonsterPrefab;
    public Transform crosshair;
    public int towerPoolSize = 20 ;
    public static List<GameObject> towerPool = new List<GameObject>();

    //타워 생성 주기
    public float createTime = 0.1f;
    float currentTime = 0;
    
    //타워 레이어
    public LayerMask platformLayer;

    // Start is called before the first frame update
    void Start()
    {
        for ( int i=0; i < towerPoolSize; i++)
        {
            GameObject tower = Instantiate(defenseMonsterPrefab);
            tower.SetActive(false);
            towerPool.Add(tower);
        }
    }

    // Update is called once per frame
    void Update()
    {
        ARAVRInput.DrawCrosshair(crosshair);
        if (ARAVRInput.Get(ARAVRInput.Button.One)) //@버튼 바꾸기
        {
            currentTime += Time.deltaTime;
            if(currentTime > createTime) //@일정 시간마다 실행, 이후로 값을 조정
            {
                //Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                Ray ray = new Ray(ARAVRInput.RHandPosition,ARAVRInput.RHandDirection);
                RaycastHit hitInfo = new RaycastHit();
                if(Physics.Raycast(ray,out hitInfo,platformLayer)) //@마우스가 바닥에 위치해있다면 >> 마우스가 바닥에 위치해있으며, 특정 레이어인 점이 확인되었다면 실행
                {
                    print("Ray hit Platform!");
                    Transform platformLocation = hitInfo.collider.transform.Find("platform_location"); //타워가 배치될 위치 설정
                    if(towerPool.Count > 0)
                    {
                        GameObject tower = towerPool[0];
                        tower.SetActive(true);
                        tower.GetComponent<Renderer>().material.color = new Color(Random.value,Random.value,Random.value);
                        tower.transform.position = platformLocation.position; //위치를 해당 오브젝트 속 발판 위치로 수정
                        towerPool.RemoveAt(0);
                        currentTime = 0;

                    }
                    else
                    {
                        GameObject tower = Instantiate(defenseMonsterPrefab);
                        tower.transform.position = hitInfo.point;
                    }

                }
            }
            
        }
    }
}
