using UnityEngine.InputSystem;
using UnityEngine;
using Unity.VisualScripting;
using TMPro;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;

    [Header("Cheats")]
    public bool noClip = false;
    public bool isInvincible = false;
    public bool godMode = false;

    [Header("Bomberman")]
    public GameObject bombPrefab;
    public Transform bombSpawnPoint;
    public WorldGrid worldGrid;
    public int playerLevel = 1;

    private PlayerControls playerControls;
    public Rigidbody2D rb;
    private Animator animator;
    private Collider2D playerCollider;

    private Vector2 moveInput;

    private WorldVisualsManager worldVisualsManager;
    private BiomeType currentBiome;
    private BiomeType previousBiome;

    public Camera mainCamera;
    public Vector3 cameraOffset = new(0, 2, 0);
    public GameObject backgroundObject;

    public TextMeshProUGUI levelText;
    public GameObject gameOverPanel;
    public TextMeshProUGUI gameOverText;



    private void Start()
    {
        UpdateLevelText();
    }
    private void Awake()
    {
        playerControls = new PlayerControls();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        playerCollider = GetComponent<Collider2D>();

        playerControls.Player.DropBomb.performed += ctx => DropBomb();
        playerControls.Player.Move.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        playerControls.Player.Move.canceled += ctx => moveInput = Vector2.zero;


        playerControls.Player.NoClip.performed += ctx => ToggleNoClip(); //Entferne Kollision
        worldVisualsManager = FindAnyObjectByType<WorldVisualsManager>();
        previousBiome = BiomeType.BUW; //Erzwinge biome-read für BUW.
    }

    public void OnWorldComplete()
    {
        if (worldGrid != null)
        {
            currentBiome = BiomeType.BUW;//Erzwinge biome-read für BUW.
            if (MusicManager.instance != null)
            {
                BiomeData biomeData = worldVisualsManager.worldConfig.GetBiomeData(currentBiome);
                if (biomeData != null)
                {
                    MusicManager.instance.ChangeBgMusic(biomeData.bgMusic);
                    MusicManager.instance.ToggleMusic();
                }
            }

            UpdateVisualsForBiome(currentBiome);
            previousBiome = currentBiome;
        }
    }

    public void AddLevel(int level)
    {
        playerLevel += level;

        if (playerLevel < 1)
        {
            GameOver();
        }
        UpdateLevelText();
    }

    private void UpdateLevelText()
    {
        if (levelText != null)
        {
            levelText.text = "Level: " + playerLevel;
        }
    }
    
    private void GameOver()
    {
        if (gameOverText != null)
        {
            gameOverPanel.SetActive(true);
            if (gameOverPanel != null)
            {
                gameOverText.text = "Kritisches Level, findest du keine Truhe musst du einen neuen Weg finden!";
            }
        }
    }


    private void OnEnable()
    {
        playerControls.Player.Enable();
    }

    void OnDisable()
    {
        playerControls.Player.Disable();
    }

    private void Update()
    {
        if (!noClip)
        {
            float ySpeed = moveInput.y != 0 ? moveInput.y * moveSpeed : rb.linearVelocity.y;
            rb.linearVelocity = new Vector2(moveInput.x * moveSpeed, ySpeed);
            animator.SetFloat("Speed", Mathf.Abs(moveInput.magnitude));
        }
        else
        {
            rb.linearVelocity = moveInput * moveSpeed;
            animator.SetFloat("Speed", moveInput.magnitude);
        }

        if (moveInput != Vector2.zero)
        {
            //Berechne Winkel in Grad, und Rotiere den Sprite um den Winkel.
            float angle = Mathf.Atan2(moveInput.y, moveInput.x) * Mathf.Rad2Deg;

            transform.rotation = Quaternion.Euler(0, 0, angle);

            if (moveInput.x > 0)
            {
                transform.localScale = new Vector3(1, 1, 1);
            }
            else if (moveInput.x < 0)
            {
                transform.localScale = new Vector3(1, -1, 1);
            }
        }

        CheckBiome();
        UpdateCameraPosition();

        if (playerLevel >= 1) //Falls der Spieler es schafft sich wiederzubeleben, geht es weiter.
        {
            gameOverPanel.SetActive(false);
            gameOverText.text = "";


        }
        if (gameOverPanel.activeInHierarchy) //Man kann nur restarten wenn man verloren hat.
        {
            playerControls.Player.Restart.performed += ctx => RestartGame();
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    /// <summary>
    /// Ändere Musik, Bomben, und Background beim Betreten eines neuen Biomes.
    /// </summary>
    private void CheckBiome()
    {
        BiomeType newBiome = worldGrid.GetBiomeAtPosition(transform.position);

        if (newBiome != previousBiome)
        {
            currentBiome = newBiome;
            previousBiome = newBiome;
            UpdateVisualsForBiome(currentBiome);
            BiomeData biomeData = worldVisualsManager.worldConfig.GetBiomeData(currentBiome);
            MusicManager.instance.ChangeBgMusic(biomeData.bgMusic);
        }
    }

    private void UpdateVisualsForBiome(BiomeType biome)
    {
        BiomeData biomeData = worldVisualsManager.worldConfig.GetBiomeData(biome);
        if (biomeData != null)
        {
            backgroundObject.GetComponent<SpriteRenderer>().sprite = biomeData.backgroundSprite;
        }
    }
    private void UpdateCameraPosition()
    {
        Vector3 targetCameraPosition = new Vector3(transform.position.x, transform.position.y, mainCamera.transform.position.z) + cameraOffset;
        mainCamera.transform.position = targetCameraPosition;

        if (backgroundObject != null)
        {
            backgroundObject.transform.position = new Vector3(targetCameraPosition.x, targetCameraPosition.y, backgroundObject.transform.position.z);
        }

    }
    private void ToggleNoClip()
    {
        noClip = !noClip;
        playerCollider.enabled = !noClip;
        rb.gravityScale = noClip ? 0 : 1;
    }

    private void DropBomb()
    {
        if (bombPrefab == null || bombSpawnPoint == null)
        {
            return;
        }

        GameObject bombGO = Instantiate(bombPrefab, bombSpawnPoint.position, Quaternion.identity);
        
        if (bombGO.TryGetComponent<Bomb>(out var bombScript))
        {
            BiomeType currentBiome = worldGrid.GetBiomeAtPosition(transform.position);

            bombScript.Initialize(worldGrid, playerLevel, currentBiome);
        }
    }
}
