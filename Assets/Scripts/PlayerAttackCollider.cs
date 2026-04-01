using System.Collections;
using UnityEngine;

public class PlayerAttackCollider : MonoBehaviour
{
    private Vector3 _startPosition;
    private Camera _cam;
    private bool _isMoving;
    private const float MoveSpeed = 20f;
    private const float TravelDistance = 1.5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _startPosition = transform.position;
        _cam = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonUp(0) && !_isMoving)
        {
            StartCoroutine(MoveOutAndBack());
        }
    }
    
    private IEnumerator MoveOutAndBack()
    {
        _isMoving = true;

        _startPosition = transform.position;

        Vector3 mouseLocation = Input.mousePosition;
        mouseLocation.z = Mathf.Abs(_cam.transform.position.z);

        Vector3 mouseWorldLocation = _cam.ScreenToWorldPoint(mouseLocation);
        mouseWorldLocation.z = 0f;

        Vector3 direction = (mouseWorldLocation - _startPosition).normalized;
        Vector3 targetPosition = _startPosition + direction * TravelDistance;

        while (Vector3.Distance(transform.position, targetPosition) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPosition,
                MoveSpeed * Time.deltaTime
            );
            yield return null;
        }

        while (Vector3.Distance(transform.position, _startPosition) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                _startPosition,
                MoveSpeed * Time.deltaTime
            );
            yield return null;
        }

        transform.position = _startPosition;
        _isMoving = false;
    }

    void OnTriggerEnter(Collider other)
    {
        
    }
}
