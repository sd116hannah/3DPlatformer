using System.Collections;
using UnityEngine;

public class StalkTarget : Target
{
    public AK.Wwise.Event StalkerSpawn;

    [Header("Stalk Settings")]
    [SerializeField] private Transform player;
    [SerializeField] private float stalkSpeed = 2f;
    [SerializeField] private float stopDistance = 2f;
    [SerializeField] private float startDistance = 10f;
    [SerializeField] private float spawnDelay = 0f;

    public GameObject Robot;
    public GameObject DamageCollider;

    public void Start()
    {
        Robot.SetActive(false);
        DamageCollider.SetActive(false);
        StartCoroutine(Spawn());
    }

    private IEnumerator Spawn()
    {
        yield return new WaitForSeconds(spawnDelay);
        Robot.SetActive(true);
        DamageCollider.SetActive(true);
        StalkerSpawn.Post(gameObject);
    }

    protected override void Move()
    {
        float dist = Vector3.Distance(transform.position, player.position);
        if (dist > startDistance) return;
        if (dist < stopDistance) return;

        Vector3 spot = new Vector3(player.position.x, transform.position.y, player.position.z);
        transform.LookAt(spot);
        transform.position = Vector3.MoveTowards(transform.position, spot, stalkSpeed * Time.deltaTime);
    }
}
