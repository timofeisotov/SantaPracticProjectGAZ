using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SantasScripts : MonoBehaviour
{
 private int[] gifts = new int[10];
 private Image[] giftImages = new Image[10];
 private TextMeshProUGUI[] giftLabels = new TextMeshProUGUI[10];

 private TextMeshProUGUI dialogueText;
 private RectTransform santaTransform;

 [Header("Картинки коробок (перетащи сюда свои 5 спрайтов)")]
 public Sprite[] giftSprites;

 [Header("Настройки поиска")]
 public int targetGift = 34;

 private Vector2[] initialPositions = new Vector2[10];
 private Vector2 santaInitialPos;
 private Coroutine santaJumpCoroutine;

 void Start()
 {
 SetupSceneAutomatically();
 GenerateNewGifts(false);
 ShowWelcomeMessage();
 }

 void SetupSceneAutomatically()
 {
 GameObject santaObj = GameObject.Find("SantaImage");
 if (santaObj != null)
 {
 santaTransform = santaObj.GetComponent<RectTransform>();
 santaInitialPos = santaTransform.anchoredPosition;
 }

 GameObject santaTextObj = GameObject.Find("SantaText");
 if (santaTextObj != null)
 {
 dialogueText = santaTextObj.GetComponent<TextMeshProUGUI>();
 }

 for (int i = 0; i < 10; i++)
 {
 string giftName = "Gift" + (i + 1);
 GameObject giftObj = GameObject.Find(giftName);

 if (giftObj != null)
 {
 giftImages[i] = giftObj.GetComponent<Image>();
 giftImages[i].preserveAspect = true;
 initialPositions[i] = giftImages[i].rectTransform.anchoredPosition;

 TextMeshProUGUI existingLabel = giftObj.GetComponentInChildren<TextMeshProUGUI>();
 if (existingLabel != null)
 {
 giftLabels[i] = existingLabel;
 }
 else
 {
 GameObject labelObj = new GameObject("GiftText" + (i + 1));
 labelObj.transform.SetParent(giftObj.transform, false);

 TextMeshProUGUI tmp = labelObj.AddComponent<TextMeshProUGUI>();
 tmp.alignment = TextAlignmentOptions.Center;
 tmp.fontSize = 28;
 tmp.color = Color.black;
 tmp.fontStyle = FontStyles.Bold;

 RectTransform rt = tmp.GetComponent<RectTransform>();
 rt.anchorMin = Vector2.zero;
 rt.anchorMax = Vector2.one;
 rt.offsetMin = Vector2.zero;
 rt.offsetMax = Vector2.zero;

 giftLabels[i] = tmp;
 }
 }
 }
 }

 void Update()
 {
 if (Input.GetKeyDown(KeyCode.H))
 {
 ShowWelcomeMessage();
 AnimateSanta();
 }

 if (Input.GetKeyDown(KeyCode.Space))
 {
 GenerateNewGifts(true);
 AnimateSanta();
 }

        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            int randomStart = Random.Range(1, 15);
            int randomEnd = Random.Range(randomStart + 4, 31);
            Task1_ChargeSleigh(randomStart, randomEnd);
            AnimateSanta();
        }

 if (Input.GetKeyDown(KeyCode.Alpha2))
 {
 Task2_CountEvenGifts(gifts);
 AnimateSanta();
 }

 if (Input.GetKeyDown(KeyCode.Alpha3))
 {
 Task3_FindGiftIndex(gifts, targetGift);
 AnimateSanta();
 }
 }

 public void ShowWelcomeMessage()
 {
 ResetVisuals();
 if (dialogueText != null)
 {
 dialogueText.text =
 $"Хо-хо-хо! Добро пожаловать на мою фабрику подарков!\n" +
 $"Мои суперспособности:\n" +
 $"[1] — Зарядить сани (сумма четных в случайном диапазоне)\n" +
 $"[2] — Подсветить и сложить все четные подарки\n" +
 $"[3] — Найти подарок №{targetGift}\n" +
 $"[Пробел] — Новые подарки | [H] — Повторить правила";
 }
 }

 void ResetVisuals()
 {
 for (int i = 0; i < giftImages.Length; i++)
 {
 if (giftImages[i] != null)
 {
 giftImages[i].color = Color.white;
 giftImages[i].rectTransform.anchoredPosition = initialPositions[i];
 }
 }
 }

 public void GenerateNewGifts(bool updateDialogue = true)
 {
 ResetVisuals();
 for (int i = 0; i < gifts.Length; i++)
 {
 gifts[i] = Random.Range(1, 51);
 if (giftLabels[i] != null)
 {
 giftLabels[i].text = gifts[i].ToString();
 }

 if (giftImages[i] != null && giftSprites != null && giftSprites.Length > 0)
 {
 giftImages[i].sprite = giftSprites[Random.Range(0, giftSprites.Length)];
 }
 }

 if (Random.value < 0.7f)
 {
 targetGift = gifts[Random.Range(0, gifts.Length)];
 }
 else
 {
 targetGift = Random.Range(1, 51);
 }

 if (updateDialogue && dialogueText != null)
 dialogueText.text = $"Хо-хо! Новая партия подарков готова! Теперь ищем подарок №{targetGift}.\nНажми 1, 2 или 3 (H — помощь).";
 }

 public void Task1_ChargeSleigh(int start, int end)
 {
 ResetVisuals();
 int sum = 0;
        int evenCount = 0;
 for (int i = start; i <= end; i++)
 {
 if (i % 2 == 0)
 {
 sum += i;
                if (evenCount < giftImages.Length && giftImages[evenCount] != null)
                {
                    giftImages[evenCount].color = Color.cyan;
                }
                evenCount++;
            }
        }

        if (dialogueText != null)
            dialogueText.text = $"Сани заряжены! Сумма четных чисел от {start} до {end} = {sum} (нашли {evenCount} чётн.).";
    }

    public void Task2_CountEvenGifts(int[] arr)
 {
 ResetVisuals();
 int evenSum = 0;
 for (int i = 0; i < arr.Length; i++)
 {
 if (arr[i] % 2 == 0)
 {
 evenSum += arr[i];
 if (giftImages[i] != null)
 {
 giftImages[i].color = Color.green;
 }
 }
 }

 if (dialogueText != null)
 dialogueText.text = $"Магия четных чисел! Сумма зеленых подарков = {evenSum}.";
 }

 public void Task3_FindGiftIndex(int[] arr, int targetValue)
 {
 ResetVisuals();
 int foundIndex = -1;
 for (int i = 0; i < arr.Length; i++)
 {
 if (arr[i] == targetValue)
 {
 foundIndex = i;
 if (giftImages[i] != null)
 {
 giftImages[i].color = Color.yellow;
 }
 break;
 }
 }

 if (dialogueText != null)
 {
 if (foundIndex != -1)
 dialogueText.text = $"Нашел! Подарок №{targetValue} лежит на {foundIndex + 1}-м месте (индекс {foundIndex})!";
 else
 dialogueText.text = $"Увы, подарка №{targetValue} в этой партии нет (индекс -1).";
 }
 }

 void AnimateSanta()
 {
 if (santaTransform == null) return;
 if (santaJumpCoroutine != null) StopCoroutine(santaJumpCoroutine);
 santaJumpCoroutine = StartCoroutine(SantaJumpRoutine());
 }

 IEnumerator SantaJumpRoutine()
 {
 float duration = 0.2f;
 float jumpHeight = 20f;
 float elapsed = 0f;

 while (elapsed < duration)
 {
 elapsed += Time.deltaTime;
 float offset = Mathf.Sin((elapsed / duration) * Mathf.PI) * jumpHeight;
 santaTransform.anchoredPosition = santaInitialPos + new Vector2(0, offset);
 yield return null;
 }

 santaTransform.anchoredPosition = santaInitialPos;
 }
}