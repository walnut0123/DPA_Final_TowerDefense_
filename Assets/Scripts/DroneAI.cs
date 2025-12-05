using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;
using System.Collections;

public class DroneAI : MonoBehaviour
{
    enum DroneState
    {
        Idle,
        Move,
        Attack,
        Damage,
        Die
    }

    DroneState state = DroneState.Idle;

    public float idleDelayTime = 2;
    float currentTime;

    public float moveSpeed = 1;
    Transform tower;
    NavMeshAgent agent;

    public float attackRange = 3;
    public float attackDelayTime = 2;

    // -----------------------------
    // ★ 추가: 드론 HP UI 연동
    // -----------------------------
    [SerializeField] int hp = 3;           // 현재 체력
    public int maxHP = 3;                  // 최대 체력 (슬라이더 기준)
    public Slider hpSlider;                // HP Bar UI
    // -----------------------------


    void Start()
    {
        tower = GameObject.Find("Tower").transform;
        agent = GetComponent<NavMeshAgent>();
        agent.enabled = false;
        agent.speed = moveSpeed;

        // ★ 시작 시 HPBar 표시 초기화
        if (hpSlider != null)
            hpSlider.value = 1f; // 처음 체력 100%
    }

    void Update()
    {
        switch (state)
        {
            case DroneState.Idle: Idle(); break;
            case DroneState.Move: Move(); break;
            case DroneState.Attack: Attack(); break;
            case DroneState.Damage: break;
            case DroneState.Die: Die(); break;
        }
    }


    private void Idle()
    {
        currentTime += Time.deltaTime;
        if (currentTime > idleDelayTime)
        {
            state = DroneState.Move;
            agent.enabled = true;
        }
    }

    private void Move()
    {
        agent.SetDestination(tower.position);

        if (Vector3.Distance(transform.position, tower.position) < attackRange)
        {
            state = DroneState.Attack;
            agent.enabled = false;
            currentTime = attackDelayTime;
        }
    }

    private void Attack()
    {
        currentTime += Time.deltaTime;
        if (currentTime > attackDelayTime)
        {
            Tower.Instance.HP--;   // 타워 공격
            currentTime = 0;
            Destroy(gameObject);   // 공격 후 자폭
        }
    }


    // ------------------------------------------------------------------
    // ★ Damage 처리: 색상 깜빡임 + HP 감소 + 슬라이더 갱신 + 0이면 Destroy
    // ------------------------------------------------------------------
    IEnumerator Damage()
    {
        Debug.Log("Drone took damage");

        agent.enabled = false;

        Material mat = GetComponentInChildren<MeshRenderer>().material;
        Color originalColor = mat.color;

        mat.SetColor("_Color", Color.red);
        yield return new WaitForSeconds(0.1f);
        mat.SetColor("_Color", originalColor);

        currentTime = 0;

        // 체력 0 이하인지 검사
        if (hp <= 0)
        {
            state = DroneState.Die;
            Die();
        }
        else
        {
            // 아직 살아있으면 다시 이동 상태로 돌아감
            state = DroneState.Move;
            agent.enabled = true;
        }
    }

    private void Die()
    {
        if (WaveManager.Instance != null)
        WaveManager.Instance.DroneDead();

        Destroy(gameObject);
    }


    // ------------------------------------------------------------------
    // ★ 드론에게 데미지를 줄 때 호출되는 함수
    // ------------------------------------------------------------------
    public void OnDamageProcess()
    {
        hp--;

        // ★ HPBar UI 갱신
        if (hpSlider != null)
            hpSlider.value = (float)hp / maxHP;

        if (hp > 0)
        {   
            // 데미지 애니메이션 실행
            state = DroneState.Damage;
            StopAllCoroutines();
            StartCoroutine(Damage());
        }
        else
        {
            // 체력 0 → 즉시 파괴
            state = DroneState.Die;
            Die();
        }
    }
}
