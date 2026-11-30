
using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class ChickenController : MonoBehaviour
{
    public enum ChickenState
    {
        Hungry,
        Feeding,
        Producing,
        Ready
    }

    [Header("Food and eggs")]
    [SerializeField]
    private GameObject[] foodVisuals = new GameObject[6];

    [SerializeField]
    private GameObject[] eggVisuals = new GameObject[6];

    [Header("Status")]
    [SerializeField] private GameObject statusIndicator;
    [SerializeField] private TMP_Text statusText;

    [Header("Timing")]
    [SerializeField] private float feedingInterval = 0.4f;
    [SerializeField] private float productionTime = 10f;

    public ChickenState State { get; private set; }

    public event Action OnFed;
    public event Action OnEggsReady;
    public event Action OnEggsCollected;

    private void Start()
    {
        SetVisuals(foodVisuals, false);
        SetVisuals(eggVisuals, false);

        State = ChickenState.Hungry;
        UpdateStatus("Need feeding");
    }

    public void Feed()
    {
        if (State != ChickenState.Hungry)
            return;

        State = ChickenState.Feeding;

        OnFed?.Invoke();

        StartCoroutine(ProduceEggs());
    }

    private IEnumerator ProduceEggs()
    {
        UpdateStatus("Feeding...");

        foreach (GameObject food in foodVisuals)
        {
            if (food != null)
                food.SetActive(true);

            yield return new WaitForSeconds(feedingInterval);
        }

        State = ChickenState.Producing;

        float remaining = productionTime;

        while (remaining > 0f)
        {
            UpdateStatus(
                $"Eggs in {Mathf.CeilToInt(remaining)}s"
            );

            remaining -= Time.deltaTime;
            yield return null;
        }

        SetVisuals(foodVisuals, false);
        SetVisuals(eggVisuals, true);

        State = ChickenState.Ready;
        UpdateStatus("Eggs ready");

        OnEggsReady?.Invoke();
    }

    public bool TryCollect(ProductInventory inventory)
    {
        if (State != ChickenState.Ready ||
            inventory == null)
        {
            return false;
        }

        // Six visual eggs occupy one inventory slot.
        if (!inventory.TryAdd(ProductType.Egg))
            return false;

        SetVisuals(eggVisuals, false);

        State = ChickenState.Hungry;
        UpdateStatus("Need feeding");

        Debug.Log("Collected 6 eggs.");

        OnEggsCollected?.Invoke();

        return true;
    }

    private void SetVisuals(
        GameObject[] visuals,
        bool visible)
    {
        foreach (GameObject visual in visuals)
        {
            if (visual != null)
                visual.SetActive(visible);
        }
    }

    private void UpdateStatus(string message)
    {
        if (statusIndicator != null)
            statusIndicator.SetActive(true);

        if (statusText != null)
            statusText.text = message;
    }
}
