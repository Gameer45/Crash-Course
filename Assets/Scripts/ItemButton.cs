using UnityEngine.UI;

public class ItemButton : MonoBehaviour
{
    [SerializeField] Car Player;
    [SerializeField] Button Button;
    [SerializeField] float ResourcesRequired;
    [SerializeField, PrefabOnly] GameObject Prefab;

    public void Verify(float resources)
    {
        Button.interactable = resources >= ResourcesRequired && Player.SpawnPoints.Count != 0;
    }

    public void Place()
    {
        Transform posRoot = Player.SpawnPoints.Dequeue();
        Instantiate(Prefab, posRoot.position, Prefab.transform.rotation);
        Player.SpendResources(ResourcesRequired);
    }
}
