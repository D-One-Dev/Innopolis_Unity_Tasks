using System.Collections;
using UnityEngine;

public class ReactiveTarget : MonoBehaviour
{
    private bool _hit;

    public void ReactToHit()
    {
        if (_hit) return;
        _hit = true;
        WanderingAI behavior = GetComponent<WanderingAI>();
        if (behavior != null) behavior.SetAlive(false);
        if (GameManager.Instance != null) GameManager.Instance.AddKill();
        
        StartCoroutine(Die());
    }

    private IEnumerator Die()
    {
        transform.Rotate(-75f, 0f, 0f);
        yield return new WaitForSeconds(1.5f);
        Destroy(gameObject);
    }
}
