using UnityEngine;
using System;

public class WeaponGun : MonoBehaviour
{
    public event Action<int, int> OnAmmoChanged;

    [Header("Refs")]
    [SerializeField] private Camera cam;

    [Header("Arma")]
    [SerializeField] private int magSize = 15;
    [SerializeField] private float fireRate = 8f;
    [SerializeField] private float range = 100f;
    [SerializeField] private int damage = 1;
    [SerializeField] private LayerMask hitMask;

    private int ammoInMag;
    private float nextFire;

    void Start()
    {
        ammoInMag = magSize;
        RaiseAmmoEvent();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0)) TryShoot();
        if (Input.GetKeyDown(KeyCode.R)) TryReload();
    }

    void TryShoot()
    {
        if (Time.time < nextFire) return;
        if (ammoInMag <= 0) return;

        nextFire = Time.time + 1f / fireRate;
        ammoInMag--;
        RaiseAmmoEvent();

        if (Physics.Raycast(cam.transform.position, cam.transform.forward, out RaycastHit hit, range, hitMask, QueryTriggerInteraction.Ignore))
        {
            var h = hit.collider.GetComponentInParent<Health>();
            if (h) h.ApplyDamage(damage);
        }
    }

    void TryReload()
    {
        if (ammoInMag == magSize) return;
        ammoInMag = magSize;
        RaiseAmmoEvent();
    }

    void RaiseAmmoEvent()
    {
        OnAmmoChanged?.Invoke(ammoInMag, magSize);
    }
}

