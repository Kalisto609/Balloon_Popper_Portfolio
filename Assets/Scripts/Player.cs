
using UnityEngine;
using TMPro;

public class Player : MonoBehaviour
{
    public float UpSpeed;
    int scr = 0;
    AudioSource audioSource;
    bool gameSt = false;

    public TextMeshProUGUI ScoreText;
    public TextMeshProUGUI GameStTxt;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        // Reset balloon if it goes too high
        if (transform.position.y >= 6.2f)
        {
            ResetPos();
            scr = 0;
            ScoreText.text = scr.ToString();
        }

        // Start game on any key (PC)
    if (gameSt==false && Input.anyKeyDown)
    {
        GameStTxt.gameObject.SetActive(false);
        gameSt = true;
    }

    // Start game on touch (Mobile)
    if (gameSt==false && Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
    {
        GameStTxt.gameObject.SetActive(false);
        gameSt = true;
    }

    // Balloon interaction only if game started
    if (gameSt==true)
    {
        // Mouse click (PC)
        if (Input.GetMouseButtonDown(0))
            HandleInput1(Input.mousePosition);

        // Touch tap (Mobile)
        else if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
            HandleInput2(Input.GetTouch(0).position);
    }

    }

    private void FixedUpdate()
    {
        if(gameSt==true)
        {
            transform.Translate(0, UpSpeed, 0);
        }
        
    }

    // 🔹 Unified input handler
    private void HandleInput1(Vector3 screenPos)
    {
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(screenPos);
        Vector2 worldPos2D = new Vector2(worldPos.x, worldPos.y);

        RaycastHit2D hit = Physics2D.Raycast(worldPos2D, Vector2.zero);

        if (hit.collider != null && hit.collider.transform == transform)
        {
            scr++;
            ScoreText.text = scr.ToString();
            audioSource.Play();
            ResetPos();
        }

    }
    
    private void HandleInput2(Vector3 screenPos)
    {
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(screenPos);
     Vector2 worldPos2D = new Vector2(worldPos.x, worldPos.y);

     RaycastHit2D hit = Physics2D.Raycast(worldPos2D, Vector2.zero);

     if (hit.collider != null && hit.collider.transform == transform)
     {
        scr++;
        ScoreText.text = scr.ToString();
        audioSource.Play();
        ResetPos();
     }

    }

    private void ResetPos()
    {
        float randomX = Random.Range(-8.2f, 8.2f);
        transform.position = new Vector2(randomX, -6.2f);
    }
}