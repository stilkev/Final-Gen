using System.Collections;
using UnityEngine;

public class IsometricCamera : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] float distance = 60f;
    [SerializeField] float smoothTime = 0.25f;
    [SerializeField] float lookAheadDistance = 1.5f;
    [SerializeField] float lookAheadSpeed = 3f;

    [Header("Cinemática Inicial")]
    [SerializeField] bool playIntroOnStart = true;
    [SerializeField] Vector3 overviewCenter = new Vector3(-2f, 2f, -6f);
    [SerializeField] float overviewOrthoSize = 23f;
    [SerializeField] float closeOrthoSize = 6.0f;
    [SerializeField] float gameplayOrthoSize = 9.5f;
    [SerializeField] float overviewHoldDuration = 1.8f;
    [SerializeField] float zoomInDuration = 2.6f;
    [SerializeField] float closeHoldDuration = 0.8f;
    [SerializeField] float zoomOutDuration = 2.4f;

    Vector3 velocity;
    Vector3 lastTargetPos;
    Vector3 lookAhead;
    Camera cam;
    bool introPlaying;

    public bool IsIntroPlaying => introPlaying;

    void Awake()
    {
        cam = GetComponent<Camera>();
    }

    void Start()
    {
        if (target != null) lastTargetPos = target.position;

        if (playIntroOnStart && cam != null && target != null)
        {
            StartCoroutine(PlayIntroSequence());
        }
        else if (cam != null && cam.orthographic)
        {
            cam.orthographicSize = gameplayOrthoSize;
        }
    }

    IEnumerator PlayIntroSequence()
    {
        introPlaying = true;
        Vector3 overviewCamPos = overviewCenter - transform.forward * distance;
        Vector3 targetCamPos = target.position - transform.forward * distance;

        transform.position = overviewCamPos;
        if (cam.orthographic) cam.orthographicSize = overviewOrthoSize;

        // 1. Mostrar el nivel completo al inicio
        yield return new WaitForSeconds(overviewHoldDuration);

        // 2. Acercar la cámara hacia el personaje
        float t = 0f;
        while (t < zoomInDuration)
        {
            t += Time.deltaTime;
            float s = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / zoomInDuration));
            targetCamPos = target.position - transform.forward * distance;
            transform.position = Vector3.Lerp(overviewCamPos, targetCamPos, s);
            if (cam.orthographic) cam.orthographicSize = Mathf.Lerp(overviewOrthoSize, closeOrthoSize, s);
            yield return null;
        }

        // Breve pausa cerca del personaje
        float hold = 0f;
        while (hold < closeHoldDuration)
        {
            hold += Time.deltaTime;
            transform.position = target.position - transform.forward * distance;
            yield return null;
        }

        // 3. Volver a alejar a un punto intermedio para el gameplay
        t = 0f;
        while (t < zoomOutDuration)
        {
            t += Time.deltaTime;
            float s = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / zoomOutDuration));
            transform.position = target.position - transform.forward * distance;
            if (cam.orthographic) cam.orthographicSize = Mathf.Lerp(closeOrthoSize, gameplayOrthoSize, s);
            yield return null;
        }

        if (cam.orthographic) cam.orthographicSize = gameplayOrthoSize;
        lastTargetPos = target.position;
        velocity = Vector3.zero;
        introPlaying = false;
    }

    void LateUpdate()
    {
        if (introPlaying || target == null) return;

        Vector3 move = target.position - lastTargetPos;
        move.y = 0f;
        lastTargetPos = target.position;

        Vector3 lookAheadGoal = move.sqrMagnitude > 0.00001f
            ? move.normalized * lookAheadDistance
            : Vector3.zero;

        lookAhead = Vector3.Lerp(lookAhead, lookAheadGoal, lookAheadSpeed * Time.deltaTime);

        Vector3 desired = target.position + lookAhead - transform.forward * distance;
        transform.position = Vector3.SmoothDamp(transform.position, desired, ref velocity, smoothTime);
    }
}
