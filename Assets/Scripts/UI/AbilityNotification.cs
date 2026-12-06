using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

public class AbilityNotification : MonoBehaviour
{
   [SerializeField] private TMP_Text notificationText;
   [SerializeField] private float displayDuration = 2f;

   private Coroutine notificationRoutine;
   
   public void ShowMessage(string message, Color messageColor)
    {
        if(notificationRoutine != null)
        {
            StopCoroutine(notificationRoutine);
        }

        notificationRoutine = StartCoroutine(DisplayMessage(message, messageColor));
    }

    private IEnumerator DisplayMessage(string message, Color messageColor)
    {
        notificationText.text = message;
        notificationText.color = messageColor;

        notificationText.gameObject.SetActive(true);

        yield return new WaitForSeconds(displayDuration);

        notificationText.gameObject.SetActive(false);
        notificationRoutine = null;
    }
}
