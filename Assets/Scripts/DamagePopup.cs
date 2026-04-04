using TMPro;
using UnityEngine;

public class DamagePopup : MonoBehaviour
{
public float moveSpeed = 1.5f;
public float lifetime = 0.8f;
public Vector3 randomOffsetRange = new Vector3(0.3f, 0.2f, 0f);

private TextMeshPro textMesh;
private Color startColor;
private float timer;

private void Awake()
{
textMesh = GetComponent<TextMeshPro>();
}

public void Setup(int damageAmount)
{
if (textMesh == null)
{
textMesh = GetComponent<TextMeshPro>();
}

textMesh.text = damageAmount.ToString();
timer = lifetime;
startColor = textMesh.color;

float randomX = Random.Range(-randomOffsetRange.x, randomOffsetRange.x);
float randomY = Random.Range(0f, randomOffsetRange.y);
transform.position += new Vector3(randomX, randomY, 0f);
}

private void Update()
{
transform.position += Vector3.up * moveSpeed * Time.deltaTime;

timer -= Time.deltaTime;

if (textMesh != null)
{
float alpha = Mathf.Clamp01(timer / lifetime);
Color currentColor = startColor;
currentColor.a = alpha;
textMesh.color = currentColor;
}

if (timer <= 0f)
{
Destroy(gameObject);
}
}
}
