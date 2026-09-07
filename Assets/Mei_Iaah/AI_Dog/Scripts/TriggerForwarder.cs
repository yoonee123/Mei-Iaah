using UnityEngine;
using Controller;

public class TriggerForwarder : MonoBehaviour
{
    public CreatureAIInput parentAI; // 부모 AI 스크립트 참조

    private void OnTriggerEnter(Collider other)
    {
        if (parentAI != null)
            parentAI.OnChildTriggerEnter(other);
    }

    private void OnTriggerExit(Collider other)
    {
        if (parentAI != null)
            parentAI.OnChildTriggerExit(other);
    }
}
