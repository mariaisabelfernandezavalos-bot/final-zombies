using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;
using System.Collections;

public class IntroVideoManager : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public string escenaDelJuego = "MainTerrain";

    public GameObject pantallaCarga;

    private bool yaCambioEscena = false;

    void Start()
    {
        if (pantallaCarga != null)
            pantallaCarga.SetActive(false);

        if (videoPlayer == null)
            videoPlayer = GetComponent<VideoPlayer>();

        videoPlayer.loopPointReached += TerminoVideo;
        videoPlayer.Play();
    }

    void TerminoVideo(VideoPlayer vp)
    {
        IrAlJuego();
    }

    public void SaltarIntro()
    {
        IrAlJuego();
    }

    void IrAlJuego()
    {
        if (yaCambioEscena) return;

        yaCambioEscena = true;

        if (pantallaCarga != null)
            pantallaCarga.SetActive(true);

        StartCoroutine(CargarEscena());
    }

    IEnumerator CargarEscena()
    {
        AsyncOperation carga = SceneManager.LoadSceneAsync(escenaDelJuego);

        while (!carga.isDone)
        {
            yield return null;
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Escape))
        {
            IrAlJuego();
        }
    }
}