using UnityEngine;
using UnityEngine.Rendering.Universal;

public class PillerFade : MonoBehaviour
{
    public GameObject piller;
    public LayerMask unsichtbarMask;
    public Material solidMaterial;
    public Material fadeMaterial;
    public float targetHeight = 1.2f;
    
    private Renderer[] _renderers;
    private Transform _player;
    private bool _isFaded;

    void Start()
    {
        _renderers = piller.GetComponentsInChildren<Renderer>();
    }

    void Update()
    {
        if (_player == null)
        {
            GameObject found = GameObject.FindGameObjectWithTag("Player");
            if (found != null) return;
            _player = found.transform;
        }
        
        Vector3 target = _player.position + Vector3.up * targetHeight;
        bool blocked = Physics.Linecast(transform.position, target, unsichtbarMask);
        Debug.DrawLine(transform.position, target, Color.red);
        
        if (blocked != _isFaded)
        {
            _isFaded = blocked;
            SetMaterial(blocked ? fadeMaterial : solidMaterial);
        }
    }

    void SetMaterial(Material mat)
    {
        foreach (Renderer r in _renderers)
        {
            r.material = mat;
        }
    }
}
    
