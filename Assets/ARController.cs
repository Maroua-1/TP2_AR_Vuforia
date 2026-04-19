using UnityEngine;
using TMPro;
using System.Collections;

public class ARController : MonoBehaviour
{
    public TextMeshProUGUI displayText;
    private bool hasAsked = false;

   void Start()
{
    if (displayText != null)
        displayText.text = "Pointez vers l'image...";
    
    Debug.Log("ARController démarré sur : " + gameObject.name);
}

    public void OnImageFound()
    {
        if (!hasAsked)
        {
            hasAsked = true;
            StartCoroutine(SimulateAI());
        }
    }

    public void OnImageLost()
    {
        hasAsked = false;
        if (displayText != null)
            displayText.text = "Pointez vers l'image...";
    }

    IEnumerator SimulateAI()
    {
        if (displayText != null)
            displayText.text = "Image détectée ! Analyse...";

        yield return new WaitForSeconds(2f);

        string[] responses = {
            "Rubik's Cube : Puzzle 3D inventé en 1974 par Ernő Rubik.",
            "Objet détecté : Cube coloré à 6 faces et 26 pièces mobiles.",
            "IA : Ce puzzle a plus de 43 quintillions de combinaisons !",
            "Rubik's Cube : Jouet le plus vendu au monde."
        };

        int index = Random.Range(0, responses.Length);
        if (displayText != null)
            displayText.text = responses[index];
    }
}