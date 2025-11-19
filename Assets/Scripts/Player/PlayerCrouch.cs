using UnityEngine;

[RequireComponent(typeof(PlayerMover))]
[RequireComponent(typeof(CharacterController))]
public class PlayerCrouch : MonoBehaviour
{
    [SerializeField] private Camera cam;
    [SerializeField] private CharacterController cc;
    [SerializeField] private PlayerMover mover;

    [Header("Crouch")]
    [SerializeField] private KeyCode key1 = KeyCode.C;
    [SerializeField] private KeyCode key2 = KeyCode.LeftControl;
    [SerializeField] private float crouchSpeedMultiplier = 0.75f;
    [SerializeField] private float crouchHeightFactor = 0.5f;
    [SerializeField] private float cameraCrouchFactor = 0.5f;
    [SerializeField] private float smooth = 10f;

    private float originalHeight;
    private Vector3 camOriginalLocalPos;
    private bool isCrouched;

    void Reset()
    {
        cc = GetComponent<CharacterController>();
        mover = GetComponent<PlayerMover>();
        cam = GetComponentInChildren<Camera>();
    }

    void Start()
    {
        if (!cc) cc = GetComponent<CharacterController>();
        if (!mover) mover = GetComponent<PlayerMover>();
        if (!cam) cam = GetComponentInChildren<Camera>();

        originalHeight = cc.height;
        camOriginalLocalPos = cam.transform.localPosition;
    }

    void Update()
    {
        if (Input.GetKeyDown(key1) || Input.GetKeyDown(key2))
        {
            isCrouched = !isCrouched;
            mover.CurrentSpeedMultiplier = isCrouched ? crouchSpeedMultiplier : 1f;
        }

        float targetH = isCrouched ? originalHeight * crouchHeightFactor : originalHeight;
        cc.height = Mathf.Lerp(cc.height, targetH, Time.deltaTime * smooth);

        Vector3 targetCamPos = camOriginalLocalPos;
        if (isCrouched)
            targetCamPos.y = camOriginalLocalPos.y * cameraCrouchFactor;

        cam.transform.localPosition = Vector3.Lerp(cam.transform.localPosition, targetCamPos, Time.deltaTime * smooth);
    }
}


