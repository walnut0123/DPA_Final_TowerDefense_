using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Tower : MonoBehaviour
{
    public Transform damageUI;
    public Image damageImage;

    public int initialHP = 10;   // 게임 시작 시 설정되는 초기 체력
    int _hp = 0;                 // 실제 내부에서 사용되는 현재 체력 값 (private 역할)

    public Slider hpSlider;      // HP Bar UI (슬라이더)
    public int maxHP = 10;       // HP Bar 비율 계산용 최대 체력값

    public float damageTime = 0.1f;

    //타워 HP바
    [Header("Health")]
    [SerializeField] Transform hp;
    [SerializeField] Camera cam;



    IEnumerator DamageEvent()
    {
        damageImage.enabled = true;
        yield return new WaitForSeconds(damageTime);
        damageImage.enabled = false;
    }


    public int HP
    {
        get { return _hp; }
        set
        {
            _hp = value;

            // HPBar UI 업데이트
            if (hpSlider != null)
            {
                hpSlider.value = (float)_hp / maxHP;
            }

            // 화면 데미지 이펙트
            StopAllCoroutines();
            StartCoroutine(DamageEvent());

            // 체력이 0 이하일 때 타워 파괴
            if (_hp <= 0)
            {
                Destroy(gameObject);
            }
        }
    }


    void Start()
    {
        damageImage.enabled = true;

        _hp = initialHP;   // 현재 체력을 초기 체력으로 설정
        maxHP = initialHP; // 슬라이더 계산을 위해 최대 체력 또한 동일 값으로 설정

        // ★ 시작 시 HP Bar 초기화
        if (hpSlider != null)
        {
            hpSlider.value = 1f;
        }

        float z = Camera.main.nearClipPlane + 0.05f;
        damageUI.parent = Camera.main.transform;
        damageUI.localPosition = new Vector3(0, 0, z);
        damageUI.localRotation = Quaternion.identity;
        damageImage.enabled = false;
        cam = GameObject.Find("OVRCameraRig/TrackingSpace/CenterEyeAnchor").GetComponent<Camera>(); // HP바 각도 설정을 위한 컴포넌트 읽기
    }


    public static Tower Instance;
    void Awake()
    {
        if (Instance == null)
            Instance = this;
    }

    void Update()
    {
        Quaternion q_hp = Quaternion.LookRotation(hp.transform.position - cam.transform.position);
        Vector3 hp_angle = Quaternion.RotateTowards(hp.rotation,q_hp,500).eulerAngles;
        hp.rotation = Quaternion.Euler(0,hp_angle.y,0);
    }
}
