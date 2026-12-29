using System.Collections;
using UnityEngine;

public class PortalVFXController : MonoBehaviour
{
    [Header("Flipbook Textures")]
    [SerializeField] private Texture2D openFlipbook;
    [SerializeField] private Texture2D loopFlipbook;

    [Header("Playback Settings")]
    [SerializeField] private float openDuration = 1.5f;
    [SerializeField] private bool playOpenOnStart = true;

    private static readonly int MainTexId = Shader.PropertyToID("_MainTex");
    private static readonly int UseManualId = Shader.PropertyToID("_UseManualProgress");
    private static readonly int ManualProgressId = Shader.PropertyToID("_ManualProgress");

    private Material _portalMat;
    private Coroutine _activeRoutine;

    private void Awake()
    {
        foreach (Renderer r in GetComponentsInChildren<Renderer>(true))
        {
            Material[] mats = r.materials;
            for (int i = 0; i < mats.Length; i++)
            {
                if (mats[i] != null && mats[i].shader != null && mats[i].shader.name == "ShadowsOfRiralds/PortalVFX")
                {
                    _portalMat = mats[i];
                    return;
                }
            }
        }
    }

    private void Start()
    {
        if (playOpenOnStart)
            OpenPortal();
    }

    public void OpenPortal()
    {
        if (_portalMat == null || openFlipbook == null) return;
        if (_activeRoutine != null) StopCoroutine(_activeRoutine);
        _activeRoutine = StartCoroutine(PlayOpenThenLoop());
    }

    public void ClosePortal()
    {
        if (_portalMat == null || openFlipbook == null) return;
        if (_activeRoutine != null) StopCoroutine(_activeRoutine);
        _activeRoutine = StartCoroutine(PlayClose());
    }

    private IEnumerator PlayOpenThenLoop()
    {
        _portalMat.SetTexture(MainTexId, openFlipbook);
        _portalMat.SetFloat(UseManualId, 1f);

        float elapsed = 0f;
        while (elapsed < openDuration)
        {
            elapsed += Time.deltaTime;
            _portalMat.SetFloat(ManualProgressId, Mathf.Clamp01(elapsed / openDuration));
            yield return null;
        }

        if (loopFlipbook != null)
        {
            _portalMat.SetTexture(MainTexId, loopFlipbook);
            _portalMat.SetFloat(UseManualId, 0f);
        }
        _activeRoutine = null;
    }

    private IEnumerator PlayClose()
    {
        _portalMat.SetTexture(MainTexId, openFlipbook);
        _portalMat.SetFloat(UseManualId, 1f);

        float elapsed = 0f;
        while (elapsed < openDuration)
        {
            elapsed += Time.deltaTime;
            _portalMat.SetFloat(ManualProgressId, 1f - Mathf.Clamp01(elapsed / openDuration));
            yield return null;
        }

        _portalMat.SetFloat(ManualProgressId, 0f);
        _activeRoutine = null;
    }
}
