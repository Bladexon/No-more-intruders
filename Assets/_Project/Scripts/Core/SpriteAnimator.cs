using UnityEngine;

// Animación cuadro por cuadro muy sencilla: cambia el sprite del SpriteRenderer cada cierto tiempo.
// Sirve para el pixel art sin tener que crear Animator ni Animation Clips.
// Para cambiar la animación, arrastra otros sprites a la lista "Frames" en el Inspector.
[RequireComponent(typeof(SpriteRenderer))]
public class SpriteAnimator : MonoBehaviour
{
    [Tooltip("Cuadros de la animación, en orden.")]
    public Sprite[] frames;

    [Tooltip("Cuadros por segundo.")]
    [Min(0.1f)] public float fps = 6f;

    [Tooltip("Empieza en un cuadro al azar para que no todos los invasores se muevan igual.")]
    public bool randomStart = true;

    private SpriteRenderer sr;
    private float time;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        if (randomStart) time = Random.value * 10f;
    }

    private void Update()
    {
        if (frames == null || frames.Length == 0) return;
        time += Time.deltaTime;
        int index = (int)(time * fps) % frames.Length;
        sr.sprite = frames[index];
    }
}
