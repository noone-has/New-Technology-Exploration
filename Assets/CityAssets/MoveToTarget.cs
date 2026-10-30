using UnityEngine;

public class MoveToTarget : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Transform _target;
    public float _speed;
    public Transform _start;


    // Update is called once per frame
    private void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, _target.position, _speed * Time.deltaTime);
        if (transform.position == _target.position)
        {
            transform.position = _start.position;
        }
    }
}

