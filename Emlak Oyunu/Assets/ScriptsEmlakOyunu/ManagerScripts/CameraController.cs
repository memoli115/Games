using UnityEngine;
using UnityEngine.UI;

public class CameraController : MonoBehaviour
{
    [Header("Camera")]
    [SerializeField] private Camera cam;

    [Header("Zoom")]
    private float minZoom = 15f;
    private float maxZoom = 200f;
    private float zoomSpeed = 0.04f;

    [Header("Rotation")]
    private float rotationSpeed = 0.4f;
    private float verticalRotationSpeed = 0.07f;

    [Header("Vertical Angle")]
    private float verticalAngle = 60f;
    private float minVerticalAngle = 10f;
    private float maxVerticalAngle = 90f;

    [Header("Position")]
    private float moveSpeed = 0.04f;

    [Header("Position Limits")]
    private float minX = -80f;
    private float maxX = 80f;
    private float minZ = -80f;
    private float maxZ = 80f;

    [Header("UIObjects")]
    [SerializeField] private Button btnCameraDefault;

    [Header("Default Camera")]
    private Vector3 defaultPivotPosition = new(0f, 0f, -10f);
    private float defaultZoom = 85f;
    private float defaultRotation = 0f;
    private float defaultVerticalAngle = 60f;

    private Vector3 defaultPosition = new(0f, 0f, -10f);

    // Current camera distance
    private float currentZoom = 85f;

    // Horizontal camera rotation
    private float currentRotation;


    // Previous touch positions
    private Vector2 previousTouch1;
    private Vector2 previousTouch2;

    // Used to initialize two-finger gesture
    private bool twoFingerInitialized;


    private void Start()
    {
        if (cam == null)
            cam = Camera.main;

        currentZoom = Mathf.Clamp(
            currentZoom,
            minZoom,
            maxZoom
        );

        verticalAngle = Mathf.Clamp(
            verticalAngle,
            minVerticalAngle,
            maxVerticalAngle
        );

        currentRotation = defaultRotation;

        transform.position = defaultPosition;

        UpdateCamera();
        btnCameraDefault.interactable = false;
        btnCameraDefault.onClick.AddListener(SetDefaultCamera);

    }


    private void Update()
    {
        if (UIManager.Instance.IsAnyPanelActive()) return;


        // =====================================================
        // ONE FINGER
        // =====================================================

        if (Input.touchCount == 1)
        {
            twoFingerInitialized = false;

            HandleSingleFinger();
        }


        // =====================================================
        // TWO FINGERS
        // =====================================================

        else if (Input.touchCount == 2)
        {
            HandleTwoFingers();
        }


        // =====================================================
        // NO / MORE THAN TWO FINGERS
        // =====================================================

        else
        {
            twoFingerInitialized = false;
        }


        UpdateCamera();

        btnCameraDefault.interactable = IsCameraMoved();
    }


    // =========================================================
    // SINGLE FINGER
    // =========================================================

    private void HandleSingleFinger()
    {
        Touch touch = Input.GetTouch(0);

        if (touch.phase != TouchPhase.Moved)
            return;


        float deltaY = touch.deltaPosition.y;


        // -----------------------------------------------------
        // VERTICAL CAMERA ANGLE
        // -----------------------------------------------------
        //
        // Parmak yukarı:
        // deltaY > 0
        // verticalAngle azalır
        //
        // Parmak aşağı:
        // deltaY < 0
        // verticalAngle artar
        //

        verticalAngle -= deltaY * verticalRotationSpeed;


        verticalAngle = Mathf.Clamp(
            verticalAngle,
            minVerticalAngle,
            maxVerticalAngle
        );
    }


    // =========================================================
    // TWO FINGERS
    // =========================================================

    private void HandleTwoFingers()
    {
        Touch touch1 = Input.GetTouch(0);
        Touch touch2 = Input.GetTouch(1);


        Vector2 currentTouch1 = touch1.position;
        Vector2 currentTouch2 = touch2.position;


        // -----------------------------------------------------
        // INITIALIZE
        // -----------------------------------------------------

        if (!twoFingerInitialized)
        {
            previousTouch1 = currentTouch1;
            previousTouch2 = currentTouch2;

            twoFingerInitialized = true;

            return;
        }


        // =====================================================
        // ZOOM
        // =====================================================

        float currentDistance =
            Vector2.Distance(
                currentTouch1,
                currentTouch2
            );


        float previousDistance =
            Vector2.Distance(
                previousTouch1,
                previousTouch2
            );


        float distanceDifference =
            currentDistance - previousDistance;


        // Parmaklar uzaklaşıyor:
        // distanceDifference > 0
        // currentZoom azalır
        // Kamera yaklaşır.
        //
        // Parmaklar yaklaşıyor:
        // distanceDifference < 0
        // currentZoom artar
        // Kamera uzaklaşır.

        currentZoom -=
            distanceDifference * zoomSpeed;


        currentZoom = Mathf.Clamp(
            currentZoom,
            minZoom,
            maxZoom
        );


        // =====================================================
        // ROTATION
        // =====================================================

        Vector2 currentVector =
            currentTouch2 - currentTouch1;


        Vector2 previousVector =
            previousTouch2 - previousTouch1;


        float currentAngle =
            Mathf.Atan2(
                currentVector.y,
                currentVector.x
            ) * Mathf.Rad2Deg;


        float previousAngle =
            Mathf.Atan2(
                previousVector.y,
                previousVector.x
            ) * Mathf.Rad2Deg;


        float angleDifference =
            Mathf.DeltaAngle(
                previousAngle,
                currentAngle
            );


        // Parmaklar saat yönünde:
        // Kamera saat yönünün tersine
        //
        // Parmaklar saat yönünün tersine:
        // Kamera saat yönüne

        currentRotation +=
            angleDifference * rotationSpeed;


        // =====================================================
        // POSITIONAL MOVEMENT
        // =====================================================

        Vector2 currentCenter =
            (currentTouch1 + currentTouch2) / 2f;


        Vector2 previousCenter =
            (previousTouch1 + previousTouch2) / 2f;


        Vector2 centerDelta =
            currentCenter - previousCenter;


        // Kameranın sağ ve ileri yönünü alıyoruz.

        Vector3 right =
            transform.right;

        Vector3 forward =
            transform.forward;


        // Hareket sadece X-Z düzleminde olsun.

        right.y = 0f;
        forward.y = 0f;


        right.Normalize();
        forward.Normalize();


        // -----------------------------------------------------
        // POSITION DIRECTION
        // -----------------------------------------------------
        //
        // Parmaklar SAĞA:
        // Kamera SOLA
        //
        // Parmaklar SOLA:
        // Kamera SAĞA
        //
        // Parmaklar YUKARI:
        // Kamera GERİ
        //
        // Parmaklar AŞAĞI:
        // Kamera İLERİ
        //

        Vector3 movement =
            (-right * centerDelta.x
             - forward * centerDelta.y)
            * moveSpeed;


        transform.position += movement;


        // =====================================================
        // POSITION LIMITS
        // =====================================================

        Vector3 position =
            transform.position;


        position.x = Mathf.Clamp(
            position.x,
            minX,
            maxX
        );


        position.z = Mathf.Clamp(
            position.z,
            minZ,
            maxZ
        );


        transform.position = position;


        // =====================================================
        // SAVE TOUCH POSITIONS
        // =====================================================

        previousTouch1 = currentTouch1;
        previousTouch2 = currentTouch2;
    }


    // =========================================================
    // CAMERA UPDATE
    // =========================================================

    private void UpdateCamera()
    {
        Quaternion rotation =
            Quaternion.Euler(
                verticalAngle,
                currentRotation,
                0f
            );


        Vector3 direction =
            rotation * Vector3.forward;


        // Camera, pivotdan currentZoom kadar uzakta.

        cam.transform.position =
            transform.position -
            direction * currentZoom;


        cam.transform.rotation =
            rotation;


        cam.transform.position += Vector3.back * 5;
    }

    // ======================================================
    //  SET CAMERA DEFAULT
    // ======================================================

    public void SetDefaultCamera()
    {
        transform.position = defaultPivotPosition;

        currentZoom = defaultZoom;
        currentRotation = defaultRotation;
        verticalAngle = defaultVerticalAngle;

        UpdateCamera();
    }
    public bool IsCameraMoved()
    {
        if (Vector3.Distance(transform.position, defaultPivotPosition) > 0.01f)
            return true;

        if (Mathf.Abs(currentZoom - defaultZoom) > 0.01f)
            return true;

        if (Mathf.Abs(
                Mathf.DeltaAngle(currentRotation, defaultRotation)
            ) > 0.01f)
            return true;

        if (Mathf.Abs(verticalAngle - defaultVerticalAngle) > 0.01f)
            return true;

        return false;
    }
}