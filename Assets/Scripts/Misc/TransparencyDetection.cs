using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TransparencyDetection : MonoBehaviour
{
    [Range(0f, 1f)]
    [SerializeField] private float transparencyAmout = 0.8f;
    [SerializeField] private float fadeTime = 0.5f;

    private SpriteRenderer _spriteRenderer;

    private const float FULL_NON_TRANSPARENT = 1.0f;



    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }


    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.gameObject.GetComponent<Player>())
        {
            if(collider is CapsuleCollider2D)
            {
                StartCoroutine(FadeRoutine(_spriteRenderer, fadeTime, _spriteRenderer.color.a, transparencyAmout));
            }
            
        }
    }

    private void OnTriggerExit2D(Collider2D collider)
    {
        if (collider.gameObject.GetComponent<Player>())
        {
            if (collider is CapsuleCollider2D)
            {
                StartCoroutine(FadeRoutine(_spriteRenderer, fadeTime, _spriteRenderer.color.a, FULL_NON_TRANSPARENT));
            }
        }
    }


    private IEnumerator FadeRoutine(SpriteRenderer _spriteRenderer, float fadetime, float startTransparencyAmout, float targetTransparencyAmout)
    {
        float elapsedTime = 0f;

        while (elapsedTime < fadeTime)
        {
            elapsedTime += Time.deltaTime;
            float newAlpha = Mathf.Lerp(startTransparencyAmout, targetTransparencyAmout, elapsedTime / fadetime);
            _spriteRenderer.color = new Color(_spriteRenderer.color.r, _spriteRenderer.color.g, _spriteRenderer.color.b, newAlpha);

            yield return null;

        }
    }

}
