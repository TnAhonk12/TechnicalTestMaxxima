using UnityEngine;

namespace SpinMotion
{
    [RequireComponent(typeof(Collider))]
    public class CarEnterExit : MonoBehaviour
    {
        [Header("Car components")]
        [Tooltip("CarUserControl on the car (drive script). Should be disabled by default in inspector.")]
        public CarUserControl carUserControl;
        [Tooltip("Optional CarFreeze script on the car.")]
        public CarFreeze carFreeze;

        [Header("Driver / Player")]
        [Tooltip("Transform where player will be placed when entering (empty child at driver seat).")]
        public Transform driverSeatTransform;
        [Tooltip("Root GameObject of player's visible model to hide when inside car (optional).")]
        public GameObject playerModelRoot;

        [Header("Car camera")]
        [Tooltip("The GameObject that has PlayerCarCameraController (usually the car camera GameObject).")]
        public PlayerCarCameraController carCameraController;

        [Header("Settings")]
        public float enterExitDelay = 0.15f;
        public float exitOffsetRight = 2f;
        public float exitOffsetUp = 0.1f;

        // runtime
        bool playerIsNear = false;
        bool isInCar = false;
        GameObject player;
        PlayerMovement playerMovement;
        CharacterController playerCharacterController;
        Camera playerCamera;
        float lastToggleTime = -10f;

        private void Reset()
        {
            // ensure collider is trigger
            Collider c = GetComponent<Collider>();
            if (c != null) c.isTrigger = true;
        }

        private void Start()
        {
            // ensure car control is disabled until a player enters
            if (carUserControl != null) carUserControl.enabled = false;

            // ensure car camera GameObject is disabled initially (if provided)
            if (carCameraController != null && carCameraController.gameObject != null)
            {
                carCameraController.gameObject.SetActive(false);
            }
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
                // only clear refs when not inside (so we still keep refs while driving)
                if (!isInCar) ClearPlayerRefs();
            }
        }

        private void CachePlayerReferences(GameObject p)
        {
            player = p;
            playerMovement = player.GetComponent<PlayerMovement>();
            playerCharacterController = player.GetComponent<CharacterController>();
            // try to get player's camera from PlayerMovement
            if (playerMovement != null) playerCamera = playerMovement.playerCamera;
            if (playerCamera == null)
            {
                // fallback: main camera
                playerCamera = Camera.main;
            }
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

            if (!isInCar)
            {
                if (playerIsNear && Input.GetKeyDown(KeyCode.E) && player != null)
                {
                    EnterCar();
                    lastToggleTime = Time.time;
                }
            }
            else
            {
                if (Input.GetKeyDown(KeyCode.E))
                {
                    ExitCar();
                    lastToggleTime = Time.time;
                }
            }
        }

        void EnterCar()
        {
            if (player == null)
            {
                Debug.LogWarning("No player cached to enter car.");
                return;
            }

            // disable player movement
            if (playerMovement != null) playerMovement.SetCanMove(false);

            // disable CharacterController to avoid collision while parented
            if (playerCharacterController != null) playerCharacterController.enabled = false;

            // store current player camera and disable it
            if (playerCamera != null) playerCamera.gameObject.SetActive(false);

            // parent player to driver seat (or to car if seat not set) and snap position
            Transform parentTo = driverSeatTransform != null ? driverSeatTransform : this.transform;
            player.transform.SetParent(parentTo);
            player.transform.localPosition = Vector3.zero;
            player.transform.localRotation = Quaternion.identity;

            // hide player model if provided
            if (playerModelRoot != null) playerModelRoot.SetActive(false);

            // enable car camera (carCameraController GameObject)
            if (carCameraController != null && carCameraController.gameObject != null)
            {
                carCameraController.gameObject.SetActive(true);
            }

            // enable car control
            if (carUserControl != null) carUserControl.enabled = true;

            // unfreeze car if CarFreeze exists
            if (carFreeze != null) carFreeze.OnToggleCarFreeze(false);

            // lock cursor if you want driving feel
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            isInCar = true;
        }

        void ExitCar()
        {
            // unparent player
            if (player != null)
            {
                player.transform.SetParent(null);

                // attempt to place player to the right side of car to avoid clipping
                Vector3 exitPos = transform.position + transform.right * exitOffsetRight + Vector3.up * exitOffsetUp;
                player.transform.position = exitPos;
            }

            // enable CharacterController & player movement
            if (playerCharacterController != null) playerCharacterController.enabled = true;
            if (playerMovement != null) playerMovement.SetCanMove(true);

            // show player model
            if (playerModelRoot != null) playerModelRoot.SetActive(true);

            // disable car control
            if (carUserControl != null) carUserControl.enabled = false;

            // optional: re-freeze car
            if (carFreeze != null) carFreeze.OnToggleCarFreeze(true);

            // disable car camera
            if (carCameraController != null && carCameraController.gameObject != null)
            {
                carCameraController.gameObject.SetActive(false);
            }

            // re-enable player camera
            if (playerCamera != null) playerCamera.gameObject.SetActive(true);

            // unlock cursor for player control (if desired)
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            isInCar = false;

            // clear refs if player not inside trigger area
            if (!playerIsNear) ClearPlayerRefs();
        }
    }
}
