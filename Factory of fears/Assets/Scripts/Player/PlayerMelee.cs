using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

// quick melee on V, smacks whatever zombie is right in front of u
public class PlayerMelee : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionReference meleeAction;

    [Header("Melee")]
    [SerializeField] private int damage = 25;
    [SerializeField] private float range = 2f;
    [SerializeField] private float radius = 0.5f; // fat ray so u dont need perfect aim up close
    [SerializeField] private float cooldown = 0.8f;

    [Header("Jab")]
    [SerializeField] private Transform weaponHolder;
    [SerializeField] private float jabDistance = 0.25f;
    [SerializeField] private float jabTime = 0.1f;

    [Header("Sound (optional)")]
    [SerializeField] private AudioClip swingSound;
    [SerializeField] private AudioClip hitSound;

    private Camera cam;
    private float nextMelee;
    private bool jabbing;

    private void Awake()
    {
        cam = GetComponentInChildren<Camera>();
        if (cam == null) cam = Camera.main;
    }

    private void OnEnable() { meleeAction.action.Enable(); }
    private void OnDisable() { meleeAction.action.Disable(); }

    private void Update()
    {
        if (Time.timeScale == 0) return;

        if (meleeAction.action.WasPressedThisFrame() && Time.time >= nextMelee)
        {
            nextMelee = Time.time + cooldown;
            Melee();
        }
    }

    private void Melee()
    {
        if (weaponHolder != null && !jabbing) StartCoroutine(Jab());
        PlaySound(swingSound);

        RaycastHit[] hits = Physics.SphereCastAll(cam.transform.position, radius, cam.transform.forward, range, ~0, QueryTriggerInteraction.Ignore);
        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        foreach (RaycastHit hit in hits)
        {
            if (hit.transform.IsChildOf(transform)) continue;

            EnemyBase enemy = hit.collider.GetComponentInParent<EnemyBase>();
            if (enemy == null) return; 

            enemy.TakeDamage(damage);
            PlaySound(hitSound);
            Debug.Log("melee hit " + enemy.name);
            return; // one zombie per swing
        }
    }

    // shove the gun forward then pull it back since we got no melee anim
    private IEnumerator Jab()
    {
        jabbing = true;
        Vector3 start = weaponHolder.localPosition;
        Vector3 forward = start + Vector3.forward * jabDistance;

        for (float t = 0; t < jabTime; t += Time.deltaTime)
        {
            weaponHolder.localPosition = Vector3.Lerp(start, forward, t / jabTime);
            yield return null;
        }
        for (float t = 0; t < jabTime; t += Time.deltaTime)
        {
            weaponHolder.localPosition = Vector3.Lerp(forward, start, t / jabTime);
            yield return null;
        }

        weaponHolder.localPosition = start;
        jabbing = false;
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null) AudioSource.PlayClipAtPoint(clip, transform.position);
    }
}