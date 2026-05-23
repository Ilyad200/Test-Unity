using UnityEngine;

public class EnemyHPBar : HPBar
{
    [SerializeField] private float yOffset = 1f;
    [SerializeField] private Transform camera;

    protected override void Awake()
    {
        base.Awake();
        transform.localPosition = new Vector3(0, yOffset, 0);
    }
    protected override void Start()
    {
        base.Start();
        if (camera == null)
        {
            camera = Camera.main.transform;
        }
        if (camera == null)
        {
            Debug.Log($"{name} couldn't find Camera");
        }
    }
    private void LateUpdate()
    {
        if (camera == null) return;

        transform.rotation = Quaternion.LookRotation(transform.position - camera.position, Vector3.up);
    }
}
