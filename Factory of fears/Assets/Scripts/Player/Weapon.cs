using UnityEngine;

public class Weapon : MonoBehaviour
{
    [Header("Gun")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float bulletSpeed = 40f;
    [SerializeField] private float fireRate = 0.2f; //seconds between shots
    [SerializeField] private int bulletsPerShot = 1; //more than 1 for shotgun
    [SerializeField] private float spread = 0f; //0 is perfectly straight, 0.1 is a wide shotgun

    [Header("Ammo")]
    [SerializeField] public int magazineSize = 12;
    [SerializeField] public int ammo = 12;
    [SerializeField] public int reserveAmmo = 60;
    [SerializeField] private float reloadTime = 1.5f;

    [Header("Animation")]
    [SerializeField] private Animator animator;

    
    [Header("Sounds")]
    [SerializeField] private AudioClip fireSound;
    [SerializeField] private AudioClip emptySound;
    [SerializeField] private AudioClip reloadSound;
    [SerializeField] private AudioClip reloadEmptySound;
    private AudioSource audioSource;

    private UIManager uiCanvas;
    private float fireTimer;
    private float reloadTimer;
    private bool reloading = false;

    private void Awake()
    {
        uiCanvas = FindAnyObjectByType<UIManager>();
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
    }
    private void Start()
    {
        ammo = magazineSize;
        uiCanvas.GetAmmo(ammo, reserveAmmo);
    }

    private void Update()
    {
        fireTimer -= Time.deltaTime;

        if (reloading)
        {
            reloadTimer -= Time.deltaTime;
            if (reloadTimer <= 0)
            {
                FinishReload();
            }
        }
    }

    public void Shoot()
    {
        if (reloading || fireTimer > 0)
        {
            return;
        }

        if (ammo <= 0)
        {
            PlaySound(emptySound);
            fireTimer = fireRate;
            StartReload(); 
            return;
        }

        for (int i = 0; i < bulletsPerShot; i++)
        {
            SpawnBullet();
        }
        PlaySound(fireSound);

        ammo--;
        fireTimer = fireRate;
        uiCanvas.GetAmmo(ammo, reserveAmmo);
    }

    private void SpawnBullet()
    {
        Vector3 direction = firePoint.forward;
        direction += firePoint.right * Random.Range(-spread, spread);
        direction += firePoint.up * Random.Range(-spread, spread);

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
        Rigidbody bulletBody = bullet.GetComponent<Rigidbody>();
        bulletBody.linearVelocity = direction.normalized * bulletSpeed;
    }

    public void StartReload()
    {
        if (reloading || ammo == magazineSize || reserveAmmo <= 0)
        {
            return;
        }

        reloading = true;
        reloadTimer = reloadTime;
        PlaySound(ammo > 0 ? reloadSound : reloadEmptySound);

        if (animator != null)
        {
            if (ammo > 0)
            {
                animator.Play("Reload", 0, 0f);
            }
            else
            {
                animator.Play("Reload Empty", 0, 0f);
            }
        }

        Debug.Log("Reloading");
    }

    private void FinishReload()
    {
        int needed = magazineSize - ammo;

        if (needed > reserveAmmo)
        {
            needed = reserveAmmo;
        }

        ammo += needed;
        reserveAmmo -= needed;
        reloading = false;
        uiCanvas.GetAmmo(ammo, reserveAmmo);
    }

    public void AddAmmo(int amount)
    {
        reserveAmmo += amount;
        uiCanvas.GetAmmo(ammo, reserveAmmo);
    }

    public void RefreshUI()
    {
        uiCanvas.GetAmmo(ammo, reserveAmmo);
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null) audioSource.PlayOneShot(clip);
    }

    private void OnDisable()
    {
        reloading = false;
    }
}