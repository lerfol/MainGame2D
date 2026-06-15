using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;
public class VictoryChecker : MonoBehaviour
{
    [Header("Переход после победы")]
    public bool restartOnAnyKey = true; // Перезагрузка по любой клавише

    [Header("UI Счётчик")]
    public TextMeshProUGUI counterText;
    public string counterFormat = "Врагов осталось: {0}"; // Формат текста

    [Header("Настройки врагов")]
    public string enemyTag = "Enemy"; // Тег всех врагов
    public int totalEnemies = 8; // Общее количество врагов в сцене

    [Header("Настройки победы")]
    public GameObject victoryPanel; // UI панель с надписью "Вы победили"
    public float fadeDuration = 1.5f; // Длительность затухания экрана
    public bool autoLoadNextScene = false; // Автоматически загружать следующую сцену
    public string nextSceneName = "MainMenu"; // Имя следующей сцены
    public float delayBeforeLoad = 3f; // Задержка перед загрузкой следующей сцены

    [Header("Эффекты")]
    public Image fadeImage; // Черное изображение для затухания (опционально)
    public AudioClip victorySound; // Звук победы (опционально)

    
    

    private int enemiesRemaining; // Сколько врагов осталось
    private int enemiesAlive;
    private bool isVictory = false;
    private AudioSource audioSource;

    void Start()
    {
        // Находим всех врагов с тегом "Enemy"
        GameObject[] enemies = GameObject.FindGameObjectsWithTag(enemyTag);
        enemiesAlive = enemies.Length;

        Debug.Log($"Найдено врагов: {enemiesAlive} из {totalEnemies}");

        // Проверяем, совпадает ли количество
        if (enemiesAlive != totalEnemies)
        {
            Debug.LogWarning($"Ожидалось {totalEnemies} врагов, но найдено {enemiesAlive}. Проверьте теги!");
        }

        // Скрываем панель победы в начале
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(false);
        }

        // Подсчитываем начальное количество врагов
        GameObject[] allEnemies = GameObject.FindGameObjectsWithTag(enemyTag);
        enemiesRemaining = allEnemies.Length;
        totalEnemies = enemiesRemaining; // Обновляем общее количество

        // Обновляем счётчик на экране
        UpdateCounterUI();

        // Если есть fadeImage, делаем его прозрачным
        if (fadeImage != null)
        {
            Color color = fadeImage.color;
            color.a = 0;
            fadeImage.color = color;
            fadeImage.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        // Проверяем, не победили ли уже
        if (isVictory) return;

        // Ищем живых врагов (опционально, можно не вызывать каждый кадр)
        CheckAllEnemiesDead();

    }

    // Обновляет текст на экране
    void UpdateCounterUI()
    {
        if (counterText != null)
        {
            counterText.text = string.Format(counterFormat, enemiesRemaining);
        }
    }


    void CheckAllEnemiesDead()
    {
        // Находим всех врагов с тегом
        GameObject[] enemies = GameObject.FindGameObjectsWithTag(enemyTag);

        // Если врагов не осталось
        if (enemies.Length == 0)
        {
            Victory();
        }
    }

    // Этот метод должен вызываться каждый раз, когда враг умирает
    public void EnemyDied()
    {
        if (isVictory) return;

        enemiesRemaining--; // Вместо enemiesAlive--
        UpdateCounterUI();  // Добавить эту строку

        Debug.Log($"Враг уничтожен! Осталось: {enemiesRemaining}");

        if (enemiesRemaining <= 0)
        {
            Victory();
        }
    }

    void Victory()
    {
        if (isVictory) return;
        isVictory = true;

        Debug.Log("ПОБЕДА! Все враги уничтожены!");

        if (counterText != null)
        {
            counterText.text = "ПОБЕДА!";
            counterText.color = Color.green;
        }

        // Показываем панель с надписью
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);
            StartCoroutine(FadeOutAndComplete());
        }
        else
        {
            // Если нет UI панели, просто запускаем затухание экрана
            StartCoroutine(FadeOutAndLoadScene());
        }

        Debug.Log("POCHTI");

        StartCoroutine(WaitAndLoad());

    }

    IEnumerator WaitAndLoad()
    {
        Debug.Log("DOshlo");
        // Ждём 3 секунды
        yield return new WaitForSecondsRealtime(3f);
        Debug.Log("3 second left");

        // Загружаем первую сцену
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 2);
    }


    IEnumerator FadeOutAndComplete()
    {
        // Ждем 1 секунду перед началом затухания
        yield return new WaitForSeconds(1f);

        // Затухаем экран (если есть fadeImage)
        if (fadeImage != null)
        {
            yield return StartCoroutine(FadeImage(1f, fadeDuration));
        }

        // Ждем или переходим дальше
        if (autoLoadNextScene && !string.IsNullOrEmpty(nextSceneName))
        {
            yield return new WaitForSeconds(delayBeforeLoad);
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            // Просто останавливаем игру или оставляем сообщение
            Time.timeScale = 0; // Останавливаем время
            Debug.Log("Игра завершена победа!");
        }
    }

    IEnumerator FadeOutAndLoadScene()
    {
        // Создаем fadeImage если его нет
        if (fadeImage == null)
        {
            CreateFadeImage();
        }

        yield return StartCoroutine(FadeImage(1f, fadeDuration));

        if (autoLoadNextScene && !string.IsNullOrEmpty(nextSceneName))
        {
            yield return new WaitForSeconds(delayBeforeLoad);
            SceneManager.LoadScene(nextSceneName);
        }
    }

    IEnumerator FadeImage(float targetAlpha, float duration)
    {
        if (fadeImage == null) yield break;

        fadeImage.gameObject.SetActive(true);
        float startAlpha = fadeImage.color.a;
        float time = 0;

        while (time < duration)
        {
            time += Time.deltaTime;
            float alpha = Mathf.Lerp(startAlpha, targetAlpha, time / duration);
            Color color = fadeImage.color;
            color.a = alpha;
            fadeImage.color = color;
            yield return null;
        }

        Color finalColor = fadeImage.color;
        finalColor.a = targetAlpha;
        fadeImage.color = finalColor;
    }

    void CreateFadeImage()
    {
        // Создаем Canvas если его нет
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObj = new GameObject("VictoryCanvas");
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();
        }

        // Создаем Image для затухания
        GameObject fadeObj = new GameObject("FadeImage");
        fadeObj.transform.SetParent(canvas.transform, false);

        fadeImage = fadeObj.AddComponent<Image>();
        fadeImage.color = Color.black;
        fadeImage.raycastTarget = false;

        // Растягиваем на весь экран
        RectTransform rect = fadeImage.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        fadeImage.gameObject.SetActive(false);
    }
        
    // Для отладки - показывает количество живых врагов
    void OnGUI()
    {
        if (!isVictory && enemiesAlive >= 0)
        {
            GUI.Label(new Rect(10, 10, 200, 30), $"Врагов осталось: {enemiesAlive}/{totalEnemies}");
        }
    }
}