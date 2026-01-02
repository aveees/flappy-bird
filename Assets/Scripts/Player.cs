using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite[] sprites;
    private int spindex;

    private Vector3 direction;
    public float gravity = -9.8f;
    public float strength = 5f;

public AudioClip hitSound;
public AudioClip pointSound;

private AudioSource audioSource;
    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        if (sprites == null || sprites.Length == 0)
            return; // prevents runtime crash

        InvokeRepeating(nameof(AnimateSprite), 0.15f, 0.15f);
    }

    private void AnimateSprite()
    {
        spindex = (spindex + 1) % sprites.Length;
        spriteRenderer.sprite = sprites[spindex];
    }

    private void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame ||
            Mouse.current.leftButton.wasPressedThisFrame ||
            (Touchscreen.current != null &&
             Touchscreen.current.primaryTouch.press.wasPressedThisFrame))
        {
            direction = Vector3.up * strength;
        }

        direction.y += gravity * Time.deltaTime;
        transform.position += direction * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "Obstacle"){
            FindObjectOfType<GameManager>().GameOver();
            audioSource.PlayOneShot(hitSound);
        }else if (other.gameObject.tag == "Scoring")
        {
             FindObjectOfType<GameManager>().IncreaseScore();
             audioSource.PlayOneShot(pointSound);
        }

    }

    private void OnEnable()
    {
        Vector3 position = transform.position;
        position.y = 0f;
        transform.position = position;
        direction = Vector3.zero;
    }
}
