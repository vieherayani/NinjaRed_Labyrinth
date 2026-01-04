using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class SceneChanger : MonoBehaviour
{
    public string sceneToLoad;
    public Text messageText;
    public float delayBeforeLoad = 2f;

    private bool hasTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered) return;

        if (other.CompareTag("Player"))
        {
            hasTriggered = true;

            CharacterMovement player = other.GetComponent<CharacterMovement>();

            if (player == null) return;

            if (player.score < 20)
            {
                messageText.text = "Kamu mengumpulkan cukup obat!";
            }
            else
            {
                messageText.text = "Kamu mengumpulkan semua obat!";
            }

            messageText.gameObject.SetActive(true);
        }
    }

}
