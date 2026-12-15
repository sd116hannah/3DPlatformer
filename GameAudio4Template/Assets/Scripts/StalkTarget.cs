using UnityEngine;

public class StalkTarget : Target
{
    [Header("Stalk Settings")]
    [SerializeField] private Transform player;
    [SerializeField] private float stalkSpeed = 2f;
    [SerializeField] private float stopDistance = 2f;
    [SerializeField] private float startDistance = 10f;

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
