using System.Collections;
using UnityEngine;

public class LeverManager : MonoBehaviour
{
    public Animator animator;
    private Coroutine serving1;
    private Coroutine serving2;

    public void pullLever(int i){
        if (i == 1){
            serving1 = restart(serving1, "state1");
        } else if (i == 2){
            serving2 = restart(serving2, "state2");
        }
    }

    // Si se vuelve a tirar de la palanca mientras sirve, los 5 segundos empiezan de nuevo
    Coroutine restart(Coroutine serving, string state)
    {
        if (serving != null){
            StopCoroutine(serving);
        }
        return StartCoroutine(serve(state));
    }

    // La palanca queda bajada los 5 segundos que tarda en llenarse la taza (fillMug)
    IEnumerator serve(string state)
    {
        animator.SetInteger(state, 1);
        yield return new WaitForSeconds(5f);
        animator.SetInteger(state, 0);
    }
}
