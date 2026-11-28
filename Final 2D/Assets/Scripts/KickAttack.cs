using UnityEngine;

public class KickAttack : MonoBehaviour
{
    [SerializeField] public float _lifetime = 0.1f;
    [SerializeField] private Vector3 _kickAmount = Vector3.up;

    // Add a member variable to represent the timer.
    private float _timer;

    // ------------------------------------------------------------------------
    private void OnEnable()
    {
        // Setup timer
        _timer = _lifetime;
    }

    // ------------------------------------------------------------------------
    // Use a built-in Unity method that runs every frame...
    // Disable this GameObject when time runs out
    private void Update() 
    {
        _timer -= Time.deltaTime;

        if (_timer <= 0f) 
        {
            gameObject.SetActive(false);
        }
    }

    // ------------------------------------------------------------------------
    // Use a built-in Unity collision detection method...
    // Check if the colliding object has a Kickable component-
    //      if so, Kick it!
    private void OnTriggerEnter2D(Collider2D other) 
    {
        if (other.TryGetComponent<Kickable>(out Kickable kickable)) 
        {
            float direction = transform.localPosition.x > 0 ? 1f : -1f;
            Vector3 directionalkick = new Vector3(Mathf.Abs(_kickAmount.x) * direction, _kickAmount.y, 0f);

            kickable.Kick(directionalkick);

        }
    }
}