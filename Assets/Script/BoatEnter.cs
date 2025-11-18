using UnityEngine;

[RequireComponent(typeof(Collider))]
public class BoatEnter : MonoBehaviour
{
    [Header("Boat components")]
    [Tooltip("BoatController script on the boat. Should be disabled by default.")]
    public BoatControl boatController; // use MonoBehaviour to support BoatController or BoatControllerArcade

    [Header("Pilot / Player")]
    [Tooltip("Empty transform at pilot seat (where player will be parented).")]
    public Transform pilotSeatTransform;
    [Tooltip("Root GameObject of player's visible model to hide when inside boat (optional).")]
    public GameObject playerModelRoot;

    [Header("Boat camera")]
    [Tooltip("Camera GameObject to enable while piloting. Should be disabled at start.")]
    public GameObject boatCameraObject;

    [Header("Settings")]
    public float enterExitDelay = 0.15f;
    public float exitOffsetRight = 3f;
    public float exitOffsetForward = 1f;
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
        Collider c = GetComponent<Collider>();
        if (c != null) c.isTrigger = true;
    }

    private void Start()
    {
        // ensure boat control is disabled until player enters
        if (boatController != null) boatController.enabled = false;

        // ensure boat camera is disabled at start
        if (boatCameraObject != null) boatCameraObject.SetActive(false);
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
                EnterBoat();
                lastToggleTime = Time.time;
            }
        }
        else
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                ExitBoat();
                lastToggleTime = Time.time;
            }
        }
    }

    void EnterBoat()
    {
        if (player == null) return;

        // disable player movement (if available)
        if (playerMovement != null) playerMovement.SetCanMove(false);

        // disable CharacterController so player won't interfere while parented
        if (playerCharacterController != null) playerCharacterController.enabled = false;

        // disable player camera
        if (playerCamera != null) playerCamera.gameObject.SetActive(false);

        // parent to pilot seat (or to boat root if seat not assigned)
        Transform parentTo = (pilotSeatTransform != null) ? pilotSeatTransform : this.transform;
        player.transform.SetParent(parentTo);
        player.transform.localPosition = Vector3.zero;
        player.transform.localRotation = Quaternion.identity;

        // hide player model if provided
        if (playerModelRoot != null) playerModelRoot.SetActive(false);

        // enable boat camera
        if (boatCameraObject != null) boatCameraObject.SetActive(true);

        // enable boat controller (if provided)
        if (boatController != null) boatController.enabled = true;

        // optionally lock cursor for piloting feel
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        isPiloting = true;
    }

    void ExitBoat()
    {
        // unparent player
        if (player != null)
        {
            player.transform.SetParent(null);

            // place player to the right-forward side of boat to avoid clipping
            Vector3 exitPos = transform.position
                              + transform.right * exitOffsetRight
                              + transform.forward * exitOffsetForward
                              + Vector3.up * exitOffsetUp;
            player.transform.position = exitPos;
        }

        // enable player character controller & movement
        if (playerCharacterController != null) playerCharacterController.enabled = true;
        if (playerMovement != null) playerMovement.SetCanMove(true);

        // show player model
        if (playerModelRoot != null) playerModelRoot.SetActive(true);

        // disable boat control
        if (boatController != null) boatController.enabled = false;

        // disable boat camera
        if (boatCameraObject != null) boatCameraObject.SetActive(false);

        // re-enable player camera
        if (playerCamera != null) playerCamera.gameObject.SetActive(true);

        // unlock cursor (or set to your project's preferred state)
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        isPiloting = false;

        if (!playerIsNear) ClearPlayerRefs();
    }
}
