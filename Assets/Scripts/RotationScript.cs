using System.Collections;
using UnityEngine;
using Vuforia;

public class RotationAudioVuforia : MonoBehaviour
{
    public Vector3 targetRotation = new Vector3(30f, 90f, 0f);
    public float rotationDuration = 25f;

    public AudioSource narrationAudio;

    public float dragSpeed = 1.0f;
    public float zoomSpeed = 0.05f;
    public float minScale = 0.5f;
    public float maxScale = 6f;

    private bool rotateAnimation = false;
    private bool audioStartedDuringThisDetection = false;
    private static bool audioPlayedOnce = false;

    private float rotationTimer = 0f;
    private Quaternion startRotation;
    private Quaternion endRotation;

    private ObserverBehaviour observerBehaviour;

    void Awake()
    {
        observerBehaviour = GetComponentInParent<ObserverBehaviour>();
        if (observerBehaviour != null)
            observerBehaviour.OnTargetStatusChanged += OnTargetStatusChanged;

        if (narrationAudio == null)
            narrationAudio = GetComponent<AudioSource>();

        startRotation = transform.rotation;
        endRotation = Quaternion.Euler(targetRotation);

        gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        if (observerBehaviour != null)
            observerBehaviour.OnTargetStatusChanged -= OnTargetStatusChanged;
    }

    private void OnTargetStatusChanged(ObserverBehaviour behaviour, TargetStatus status)
    {
        if (status.Status == Status.TRACKED || status.Status == Status.EXTENDED_TRACKED)
        {
            gameObject.SetActive(true);

            if (!rotateAnimation && !audioPlayedOnce)
            {
                StartRotation();
            }
        }
        else
        {
            gameObject.SetActive(false);
            rotateAnimation = false;
        }
    }

    void Update()
    {
        if (rotateAnimation)
        {
            if (!audioStartedDuringThisDetection && !audioPlayedOnce)
            {
                narrationAudio.Play();
                audioStartedDuringThisDetection = true;
                audioPlayedOnce = true; 
            }

            rotationTimer += Time.deltaTime;
            float t = Mathf.Clamp01(rotationTimer / rotationDuration);
            transform.rotation = Quaternion.Lerp(startRotation, endRotation, t);

            if (t >= 1f)
                rotateAnimation = false;
        }
        else
        {
            HandleDrag();
            HandleZoom();
        }
    }

    public void StartRotation()
    {
        rotateAnimation = true;
        audioStartedDuringThisDetection = false;
        rotationTimer = 0f;

        startRotation = transform.rotation;
        endRotation = Quaternion.Euler(targetRotation);
    }

    void HandleDrag()
    {
        Vector3 pivot = transform.position;

        if (Input.GetMouseButton(0))
        {
            float rotX = Input.GetAxis("Mouse Y") * dragSpeed * 15;
            float rotY = Input.GetAxis("Mouse X") * dragSpeed * 15;

            transform.RotateAround(pivot, Vector3.up, -rotY);
            transform.RotateAround(pivot, Vector3.right, rotX);
        }
    }

    void HandleZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll != 0f)
        {
            Vector3 scale = transform.localScale;
            scale += Vector3.one * scroll * zoomSpeed * 100f;
            transform.localScale = ClampScale(scale);
        }

        if (Input.touchCount == 2)
        {
            Touch t1 = Input.GetTouch(0);
            Touch t2 = Input.GetTouch(1);

            Vector2 prevDist = (t1.position - t1.deltaPosition)
                              - (t2.position - t2.deltaPosition);
            Vector2 curDist = t1.position - t2.position;

            float diff = prevDist.magnitude - curDist.magnitude;

            Vector3 scale = transform.localScale;
            scale += Vector3.one * -diff * zoomSpeed;
            transform.localScale = ClampScale(scale);
        }
    }

    Vector3 ClampScale(Vector3 scale)
    {
        scale.x = Mathf.Clamp(scale.x, minScale, maxScale);
        scale.y = Mathf.Clamp(scale.y, minScale, maxScale);
        scale.z = Mathf.Clamp(scale.z, minScale, maxScale);
        return scale;
    }
}
