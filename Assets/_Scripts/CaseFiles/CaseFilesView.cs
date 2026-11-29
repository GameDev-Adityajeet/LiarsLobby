using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CaseFilesView : MonoBehaviour
{
    [SerializeField] private TMP_Text summaryText;
    [SerializeField] private RectTransform rowsContainer;
    [SerializeField] private CaseFileRowView rowPrefab;

    private readonly List<GameObject> _rows = new List<GameObject>();
    private ProceduralShapeSpriteProvider _shapes;

    private void OnDestroy()
    {
        if (_shapes != null)
        {
            _shapes.Dispose();
            _shapes = null;
        }
    }

    public void Show(CaseFileModel model)
    {
        if (model == null)
        {
            throw new System.ArgumentNullException(nameof(model));
        }

        if (summaryText == null || rowsContainer == null || rowPrefab == null)
        {
            Debug.LogError("CaseFilesView is missing a reference. Check all three slots.", this);
            return;
        }

        if (_shapes == null)
        {
            _shapes = new ProceduralShapeSpriteProvider();
        }

        foreach (GameObject old in _rows)
        {
            if (old != null)
            {
                old.SetActive(false);
                Destroy(old);
            }
        }

        _rows.Clear();

        summaryText.text = "Dossier  " + model.CluesFound + " / " + model.CluesTotal + " clues";

        foreach (CaseFileCard card in model.Cards)
        {
            CaseFileRowView row = Instantiate(rowPrefab, rowsContainer);
            row.Bind(card, _shapes.Get(card.Guard.Shape));
            _rows.Add(row.gameObject);
        }
    }
}