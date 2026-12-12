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

    [Header("Настройки поиска (можно менять в Inspector)")]
    public int targetGift = 34;

    private Vector2[] initialPositions = new Vector2[10];
    private Vector2 santaInitialPos;
    private Coroutine santaJumpCoroutine;

    void Start()
    {
        SetupSceneAutomatically();
        GenerateNewGifts();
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
        if (Input.GetKeyDown(KeyCode.Space))
        {
            GenerateNewGifts();
            AnimateSanta();
        }
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            Task1_ChargeSleigh(7, 21);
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
    public void GenerateNewGifts()
    {
        ResetVisuals();
        for (int i = 0; i < gifts.Length; i++)
        {
            gifts[i] = Random.Range(1, 51);
            if (giftLabels[i] != null)
            {
                giftLabels[i].text = gifts[i].ToString();
            }
        }
        if (dialogueText != null)
            dialogueText.text = "Новые подарки готовы! Нажми 1, 2 или 3 (Пробел — обновить).";
    }
    public void Task1_ChargeSleigh(int start, int end)
    {
        ResetVisuals();
        int sum = 0;
        for (int i = start; i <= end; i++)
        {
            if (i % 2 == 0)
            {
                sum += i;
            }
        }
        if (dialogueText != null)
            dialogueText.text = $"Задача 1: Сани заряжены! Сумма четных ({start}–{end}) = {sum}";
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
            dialogueText.text = $"Задача 2: Сумма четных подарков = {evenSum}";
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
                dialogueText.text = $"Задача 3: Подарок {targetValue} найден (№{foundIndex + 1}, индекс {foundIndex})!";
            else
                dialogueText.text = $"Задача 3: Подарок {targetValue} не найден (-1).";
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