using TMPro;

public class NumberText : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI Text;
    [SerializeField] string Prefix, Suffix;
    [SerializeField] bool Round;
    [SerializeField] float Multiplier = 1f;

    public void SetText(int value)
    {
        Text.text = Prefix + Mathf.RoundToInt(value * Multiplier) + Suffix;
    }
    
    public void SetText(float value)
    {
        float newValue = Round ? Mathf.Round(value * Multiplier) : value * Multiplier;
        Text.text = Prefix + newValue + Suffix;
    }
}
