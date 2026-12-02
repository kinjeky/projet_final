using UnityEngine;
using TMPro;
using ColliderEventSystem;

// Affiche dans le HUD combien d'ennemis il reste à tuer dans le niveau.
// Lit la variable CES qui compte les morts (ex. : badGuyDeathCount) : rien à brancher sur les ennemis.
public class CompteurEnnemis : MonoBehaviour
{
    [Tooltip("Variable CES qui compte les ennemis tués dans ce niveau")]
    public IntVariable morts;

    [Tooltip("Nombre total d'ennemis à tuer dans ce niveau")]
    public int total = 10;

    [Tooltip("Texte du HUD")]
    public TMP_Text texte;

    [Tooltip("{0} = ennemis restants, {1} = total")]
    public string format = "Ennemis restants : {0}";

    [Tooltip("Texte affiché quand il ne reste plus personne (vide = garde le format)")]
    public string texteTermine = "Zone sécurisée !";

    int dernierAffiche = -1;

    void Update()
    {
        if (morts == null || texte == null) return;

        int restants = Mathf.Max(0, total - morts.RuntimeValue);
        if (restants == dernierAffiche) return; // Met à jour seulement quand ça change
        dernierAffiche = restants;

        if (restants == 0 && !string.IsNullOrEmpty(texteTermine))
            texte.text = texteTermine;
        else
            texte.text = string.Format(format, restants, total);
    }
}
