using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DoorLvl1_LvL2 : MonoBehaviour
{
    [Header("Настройки UI")]
    public GameObject interactionUI; // Перетащите сюда ваш UI Panel с текстом
    public string interactionMessage = "Нажмите Е, чтобы перейти на следующий уровень";
    public KeyCode interactionKey = KeyCode.E;

    private bool isPlayerNear = false;
    private Text uiText; // Для старого UI Text
    private TMPro.TextMeshProUGUI tmpText; // Раскомментируйте для TextMeshPro

    private void Start()
    {
        // Находим компонент Text внутри переданного UI элемента
        if (interactionUI != null)
        {
            // Скрываем UI при старте игры
            interactionUI.SetActive(false);

            // Пробуем найти компонент Text (обычный UI)
            uiText = interactionUI.GetComponentInChildren<Text>();
            if (uiText != null)
            {
                uiText.text = interactionMessage;
            }

            tmpText = interactionUI.GetComponentInChildren<TMPro.TextMeshProUGUI>();
            if (tmpText != null)
            {
                tmpText.text = interactionMessage;
            }
        }
        else
        {
            Debug.LogWarning("Interaction UI не назначен в инспекторе!");
        }
    }

 
    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.gameObject.GetComponent<Player>())
        {
            isPlayerNear = true;
            interactionUI.SetActive(true);


        }
    }

    private void OnTriggerExit2D(Collider2D collider)
    {
        if (collider.gameObject.GetComponent<Player>())
        {
            isPlayerNear = false;
            interactionUI.SetActive(false);

        }
    }

    private void Update()
    {
        // Если игрок рядом и нажата E
        if (isPlayerNear && Input.GetKeyDown(interactionKey))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }
}