using UnityEngine;
using TMPro;

public class EnemyAI : MonoBehaviour
{
    public enum State { Normal, Chase, Damage, Dead }

    [Header("Config")]
    [SerializeField] private Soldier config;
    [SerializeField] private Transform eye;
    [SerializeField] private TextMeshPro stateText;
    [SerializeField] private Health health;

    [Header("Stamina / Alcance")]
    [SerializeField] private float staminaRange = 5f;
    [SerializeField] private float staminaTickInterval = 1f;

    private Rigidbody rb;
    private Transform player;
    private PlayerStamina playerStamina;
    private State state = State.Normal;
    private float lastAttack;
    private float lastStaminaTick;

    private Vector3 spawnPosition;
    private Quaternion spawnRotation;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (!health) health = GetComponent<Health>();
    }

    void Start()
    {
        spawnPosition = transform.position;
        spawnRotation = transform.rotation;

        var playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj)
        {
            player = playerObj.transform;
            playerStamina = playerObj.GetComponent<PlayerStamina>();
        }

        UpdateUI();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F3)) Respawn();

        if (state == State.Dead || player == null) return;

        switch (state)
        {
            case State.Normal:
                if (CanSeePlayer()) EnterChase();
                break;

            case State.Chase:
                ChasePlayer();
                break;

            case State.Damage:
                state = State.Chase;
                UpdateUI();
                break;
        }
    }

    bool CanSeePlayer()
    {
        if (!player || !eye || config == null) return false;

        Vector3 toPlayer = player.position - eye.position;
        if (toPlayer.sqrMagnitude > config.viewDistance * config.viewDistance) return false;

        float angle = Vector3.Angle(eye.forward, toPlayer.normalized);
        if (angle > config.viewAngle) return false;

        if (Physics.Raycast(eye.position, toPlayer.normalized, out RaycastHit hit, config.viewDistance))
        {
            if (!hit.collider.CompareTag("Player")) return false;
        }

        return true;
    }

    void EnterChase()
    {
        state = State.Chase;
        UpdateUI();
    }

    void ChasePlayer()
    {
        if (!player || rb == null) return;

        Vector3 toPlayer = player.position - transform.position;
        toPlayer.y = 0f;

        float distance = toPlayer.magnitude;
        if (distance < 0.01f) return;

        Vector3 dir = toPlayer.normalized;

        transform.rotation = Quaternion.LookRotation(dir, Vector3.up);

        Vector3 targetPos = transform.position + dir * config.chaseSpeed * Time.deltaTime;
        rb.MovePosition(targetPos);

        if (distance < 1.3f && Time.time - lastAttack > config.attackInterval)
        {
            lastAttack = Time.time;
            var playerHealth = player.GetComponent<Health>();
            if (playerHealth) playerHealth.ApplyDamage(config.touchDamage);
        }

        HandleStamina(distance);
    }

    void HandleStamina(float distanceToPlayer)
    {
        if (playerStamina == null) return;

        if (distanceToPlayer <= staminaRange)
        {
            playerStamina.IsDraining = true;

            if (Time.time - lastStaminaTick >= staminaTickInterval)
            {
                lastStaminaTick = Time.time;
                playerStamina.Drain(1);
            }
        }
        else
        {
            StopDrainingStamina();
        }
    }

    void StopDrainingStamina()
    {
        if (playerStamina != null)
            playerStamina.IsDraining = false;
    }

    void UpdateUI()
    {
        if (stateText) stateText.text = state.ToString();
        Debug.Log($"Enemy state: {state}");
    }

    void OnDied()
    {
        state = State.Dead;
        UpdateUI();

        if (rb != null) rb.isKinematic = true;

        var col = GetComponent<Collider>();
        if (col) col.enabled = false;

        StopDrainingStamina();
    }

    public void OnDamaged()
    {
        if (state == State.Dead) return;
        state = State.Damage;
        UpdateUI();
    }

    void Respawn()
    {
        transform.position = spawnPosition;
        transform.rotation = spawnRotation;

        if (rb != null) rb.isKinematic = false;

        var col = GetComponent<Collider>();
        if (col) col.enabled = true;

        if (health != null) health.ResetHealth();

        state = State.Normal;
        UpdateUI();
    }
}
