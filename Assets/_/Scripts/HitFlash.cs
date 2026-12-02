using System.Collections;
using UnityEngine;

// Fait clignoter un personnage (blanc ou rouge) quand il est touché.
// À placer sur la racine de l'ennemi. Appeler Flash() depuis un Invoke Events du Collider Event System.
public class HitFlash : MonoBehaviour
{
    [Tooltip("Matériau affiché pendant le clignotement (ex. : URP/Unlit blanc)")]
    public Material materiauFlash;

    [Tooltip("Durée du clignotement, en secondes")]
    public float duree = 0.1f;

    Renderer[] renderers;
    Material[][] originaux;
    Coroutine enCours;

    void Start()
    {
        // Tous les renderers du personnage, sauf les effets (particules, traînées)
        renderers = GetComponentsInChildren<Renderer>(true);
        originaux = new Material[renderers.Length][];
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] is ParticleSystemRenderer || renderers[i] is TrailRenderer) continue;
            originaux[i] = renderers[i].sharedMaterials;
        }
    }

    public void Flash()
    {
        if (materiauFlash == null || renderers == null) return;

        // Si un clignotement est déjà en cours, on le relance simplement (les originaux restent intacts)
        if (enCours != null) StopCoroutine(enCours);
        enCours = StartCoroutine(Clignoter());
    }

    IEnumerator Clignoter()
    {
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] == null || originaux[i] == null) continue;
            Material[] flash = new Material[originaux[i].Length];
            for (int j = 0; j < flash.Length; j++) flash[j] = materiauFlash;
            renderers[i].sharedMaterials = flash;
        }

        yield return new WaitForSeconds(duree);

        Restaurer();
        enCours = null;
    }

    void Restaurer()
    {
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] == null || originaux[i] == null) continue;
            renderers[i].sharedMaterials = originaux[i];
        }
    }

    // Sécurité : si l'ennemi est désactivé pendant un clignotement, il ne reste pas blanc
    void OnDisable()
    {
        if (originaux != null) Restaurer();
        enCours = null;
    }
}
