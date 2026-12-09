using UnityEngine;


[RequireComponent(typeof(Collider2D))]
public class Goal : MonoBehaviour
{
    public enum Side
    {
        Left,   
        Right   
    }

    [SerializeField] private Side side = Side.Left;

    private void Reset()
    {
        
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.TryGetComponent(out Ball _)) return;
        if (GameManager.Instance == null) return;

        GameManager.Instance.OnGoal(side);
    }
}
