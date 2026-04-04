using UnityEngine;

public class DamagePopupTest : MonoBehaviour
{
public int testDamage = 10;

private void Update()
{
if (Input.GetKeyDown(KeyCode.T))
{
if (DamagePopupSpawner.Instance != null)
{
DamagePopupSpawner.Instance.ShowDamage(testDamage, transform.position + Vector3.up);
}
}
}
}