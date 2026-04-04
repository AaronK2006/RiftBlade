using UnityEngine;

public class DamagePopupSpawner : MonoBehaviour
{
public static DamagePopupSpawner Instance;

[SerializeField] private DamagePopup damagePopupPrefab;

private void Awake()
{
if (Instance == null)
{
Instance = this;
}
else
{
Destroy(gameObject);
}
}

public void ShowDamage(int damageAmount, Vector3 worldPosition)
{
if (damagePopupPrefab == null)
{
Debug.LogWarning("Damage popup prefab is not assigned.");
return;
}

DamagePopup popup = Instantiate(damagePopupPrefab, worldPosition, Quaternion.identity);
popup.Setup(damageAmount);
}
}
