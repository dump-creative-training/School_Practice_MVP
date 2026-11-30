using System.Collections;
using TMPro;
using UnityEngine;

namespace Prac
{
    public class AddNumText : MonoBehaviour
    {
        private static readonly Vector2 StartPos = new Vector2(100, 0);
        private static readonly Vector2 EndPos = Vector2.zero;
        private const float AnimationTime = 0.1f;
        private const float ShowTime = 0.1f;

        [SerializeField] private TextMeshProUGUI addNumText;
        [SerializeField] private RectTransform targetRect;

        public void Play(int addValue)
        {
            addNumText.SetText($"+ {addValue}");
            targetRect.anchoredPosition = StartPos;

            StartCoroutine(Play());
        }

        private IEnumerator Play()
        {
            float timer = 0;
            while (timer <= AnimationTime)
            {
                timer += Time.deltaTime;
                float t = timer / AnimationTime;
                targetRect.anchoredPosition = Vector2.Lerp(StartPos, EndPos, t);
                yield return null;
            }
            yield return new WaitForSeconds(ShowTime);
            Destroy(gameObject);
        }
    }
}