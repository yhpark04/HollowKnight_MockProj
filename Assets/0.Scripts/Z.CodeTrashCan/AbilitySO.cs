using UnityEngine;

[CreateAssetMenu(fileName = "AbilitySO", menuName = "Scriptable Objects/AbilitySO")]
public class AbilitySO : ScriptableObject
{
    public new string name;
    public float cooldownTime;
    public float activeTime;

    public virtual void ActivateSkill(GameObject parent) { } 
}
