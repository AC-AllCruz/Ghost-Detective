using UnityEngine;

public class EvidenceManager : MonoBehaviour
{
    public static EvidenceManager instance;

    public void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else Destroy(gameObject);
    }

    public void EvaluateEvidence(InventoryEvidence evidence, bool believe)
    {
        if (evidence.isResolved) return;

        evidence.isResolved = true;

        bool answerCorrect = evidence.evidenceData.isReal == believe;

        if (answerCorrect)
        {
            Debug.Log(
                "Correct : " + evidence.evidenceData.evidenceName);

            UIMamager.Instance.ShowDialogue(evidence.evidenceData.correctDialog, 5f);
        }
        else
        {
            Debug.Log("Wrong Evidence!");

            // TODO
            // GhostManager.instance.StartHunt();


            UIMamager.Instance.ShowDialogue(evidence.evidenceData.wrongDialog, 5f);
            GhostManager.instance.SpawnBossGhost();
        }
        InvatoryManager.instance.RemoveEvidence(evidence);
        InventoryUIManager.Instance.RefreshInventory();
    }
}
