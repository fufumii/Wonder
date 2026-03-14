using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    public Transform firePoint;
    public float shootCooldown = 1f;

    private float lastShootTime;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && Time.time >= lastShootTime)
        {
            Shoot();
            lastShootTime = Time.time + shootCooldown;
        }
    }

    void Shoot()
    {
        GameObject fireball = FireballPool.Instance.GetFireball();

        if (fireball != null)
        {
            fireball.transform.position = firePoint.position;

            float direction = Mathf.Sign(transform.localScale.x);

            fireball.GetComponent<Fireball>().Shoot(direction);
        }
    }
}