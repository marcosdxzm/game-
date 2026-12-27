using UnityEngine;

[CreateAssetMenu(menuName = "Costa Salvaje/Datos/Diálogo", fileName = "DialogueLine")]
public sealed class DialogueLine : ScriptableObject
{
    public string key = "npc.ambient";
    [TextArea] public string spanishText = "Hola.";
    public int priority = 1;
}
