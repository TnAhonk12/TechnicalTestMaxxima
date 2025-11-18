using UnityEngine;

[RequireComponent(typeof(Collider))]
public class PlaneEnter : MonoBehaviour
{
    [Header("Plane components")]
    [Tooltip("PlaneController script on the plane. Should be disabled by default.")]
    public PlaneController planeController;

    [Header("Pilot / Player")]
    [Tooltip("Empty transform at pilot seat (where player will be parented).")]
    public Transform pilotSeatTransform;
    [Tooltip("Root GameObject of player's visible model to hide when inside plane (optional).")]
    public GameObject playerModelRoot;

    [Header("Plane camera")]
    [Tooltip("Camera GameObject to enable while piloting. Should be disabled at start.")]
    public GameObject planeCameraObject;

    [Header("Settings")]
    public float enterExitDelay = 0.15f;
    public float exitOffsetRight = 3f;
    public float exitOffsetUp = 0.5f;

    // runtime
    bool playerIsNear = false;
    bool isPiloting = false;
    GameObject player;
    PlayerMovement playerMovement;
    CharacterController playerCharacterController;
    Camera playerCamera;
    float lastToggleTime = -10f;

    private void Reset()
    {
        // ensure this collider is trigger by default
        Collider c = GetComponent<Collider>();
        if (c != null) c.isTrigger = true;
    }

    private void Start()
    {
        // ensure plane control is disabled until player enters
        if (planeController != null) planeController.enabled = false;

        // ensure plane camera is disabled at start
        if (planeCameraObject != null) planeCameraObject.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerIsNear = true;
            CachePlayerReferences(other.gameObject);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerIsNear = false;
            if (!isPiloting) ClearPlayerRefs();
        }
    }

    private void CachePlayerReferences(GameObject p)
    {
        player = p;
        playerMovement = player.GetComponent<PlayerMovement>();
        playerCharacterController = player.GetComponent<CharacterController>();
        if (playerMovement != null) playerCamera = playerMovement.playerCamera;
        if (playerCamera == null) playerCamera = Camera.main;
    }

    private void ClearPlayerRefs()
    {
        player = null;
        playerMovement = null;
        playerCharacterController = null;
        playerCamera = null;
    }

    private void Update()
    {
        if (Time.time - lastToggleTime < enterExitDelay) return;

        if (!isPiloting)
        {
            if (playerIsNear && Input.GetKeyDown(KeyCode.E) && player != null)
            {
                EnterPlane();
                lastToggleTime = Time.time;
            }
        }
        else
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                ExitPlane();
                lastToggleTime = Time.time;
            }
        }
    }

    void EnterPlane()
    {
        if (player == null) return;

        // disable player movement
        if (playerMovement != null) playerMovement.SetCanMove(false);

        // disable CharacterController so player won't interfere with plane physics while parented
        if (playerCharacterController != null) playerCharacterController.enabled = false;

        // disable player camera
        if (playerCamera != null) playerCamera.gameObject.SetActive(false);

        // parent to pilot seat (or to plane root if seat not assigned)
        Transform parentTo = (pilotSeatTransform != null) ? pilotSeatTransform : this.transform;
        player.transform.SetParent(parentTo);
        player.transform.localPosition = Vector3.zero;
        player.transform.localRotation = Quaternion.identity;

        // hide player model if provided
        if (playerModelRoot != null) playerModelRoot.SetActive(false);

        // enable plane camera
        if (planeCameraObject != null) planeCameraObject.SetActive(true);

        // enable plane controller
        if (planeController != null) planeController.enabled = true;

        // lock cursor for piloting feel
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        isPiloting = true;
    }

    void ExitPlane()
    {
        // unparent player
        if (player != null)
        {
            player.transform.SetParent(null);

            // put player to the right side of plane to avoid clipping
            Vector3 exitPos = transform.position + transform.right * exitOffsetRight + Vector3.up * exitOffsetUp;
            player.transform.position = exitPos;
        }

        // enable player character controller & movement
        if (playerCharacterController != null) playerCharacterController.enabled = true;
        if (playerMovement != null) playerMovement.SetCanMove(true);

        // show player model
        if (playerModelRoot != null) playerModelRoot.SetActive(true);

        // disable plane control
        if (planeController != null) planeController.enabled = false;

        // disable plane camera
        if (planeCameraObject != null) planeCameraObject.SetActive(false);

        // re-enable player camera
        if (playerCamera != null) playerCamera.gameObject.SetActive(true);

        // unlock cursor if you want (keep locked if your player still uses it)
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        isPiloting = false;

        if (!playerIsNear) ClearPlayerRefs();
    }
}
