using UnityEngine;

[CreateAssetMenu(menuName = "Enemies/Soldier")]
public class Soldier : ScriptableObject
{
    [Header("MOV")]
    public float walkSpeed = 2f;
    public float chaseSpeed = 3.5f;

    [Header("VISION")]
    public float viewDistance = 12f;
    public float viewAngle = 60f; 
    public LayerMask obstacleMask;

    [Header("COMBATE")]
    public int touchDamage = 1;
    public float attackInterval = 1.0f;

    [Header("SALUD")]
    public int maxHP = 3;
}

