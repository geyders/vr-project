using UnityEngine;

public class Footsteps : MonoBehaviour
{
    [SerializeField] private AudioSource source;
    [SerializeField] private Transform target;   // Main Camera
    [SerializeField] private AudioClip woodClip;
    [SerializeField] private float minSpeed = 0.1f;
    [SerializeField] private float maxSpeed = 5f; // ігнорує телепортацію

    private Vector3 lastPosition;

    private void Start()
    {
        if (source == null) source = GetComponent<AudioSource>();
        source.clip = woodClip;
        source.loop = true;
        lastPosition = Flatten(target.position);
    }

    private void Update()
    {
        if (Time.deltaTime <= 0f) return;

        Vector3 position = Flatten(target.position);
        float speed = (position - lastPosition).magnitude / Time.deltaTime;
        lastPosition = position;

        bool isMoving = speed > minSpeed && speed < maxSpeed;

        if (isMoving && !source.isPlaying)
            source.Play();
        else if (!isMoving && source.isPlaying)
            source.Pause();
    }

    private static Vector3 Flatten(Vector3 position)
    {
        position.y = 0f;
        return position;
    }
}