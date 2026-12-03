using UnityEngine;

public class Page : Interact_Base
{
    [TextArea(3, 10)]
    public string textInPage;
    public override void Interact()
    {
        
        UIMamager.Instance.ShowPage(true, textInPage);
        UIMamager.Instance.ShowInteractText(false);
    }

    protected override void OnTriggerExit(Collider other)
    {
        base.OnTriggerExit(other);
        if (other.CompareTag("Player"))
        {
            UIMamager.Instance.ShowPage(false, "");
        }
    }
}
