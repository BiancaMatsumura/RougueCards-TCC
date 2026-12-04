using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Fade : MonoBehaviour
{
    public Animator anim;

    public void StartFade(string cena) 
    {
        StartCoroutine(Load(cena));
    }

    private IEnumerator Load(string novaCena) 
    {
        yield return null;

        anim.SetTrigger("StartFade");

        yield return new WaitForSeconds(1.5f);

        SceneManager.LoadScene(novaCena);

    }

}
