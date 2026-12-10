
using UnityEngine;

public class GerenciadorAudio : MonoBehaviour
{
    public static GerenciadorAudio Instance;

    [Header("Volume geral")]
    [Range(0f, 1f)] public float volumeGeral = 1f;

    [Header("Volume das músicas")]
    [Range(0f, 1f)] public float volumeMusica = 0.5f;

    [Header("Volume dos efeitos")]
    [Range(0f, 1f)] public float volumeEfeitos = 1f;

    [Header("Sons do jogador")]
    public AudioClip somPulo;
    public AudioClip somPassos;
    public AudioClip somDash;
    public AudioClip somPisaoInimigo;
    public AudioClip somReceberDano;

    [Header("Sons do Tonhão")]
    public AudioClip somPassosTonhao;
    public AudioClip somBarrigada;

    [Header("Músicas")]
    public AudioClip musicaFase1;
    public AudioClip musicaFase2;
    public AudioClip musicaFase3;
    public AudioClip musicaBoss;

    private AudioSource efeitos;
    private AudioSource passos;
    private AudioSource passosTonhao;
    private AudioSource musica;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        CriarAudioSources();
    }

    private void CriarAudioSources()
    {
        efeitos = gameObject.AddComponent<AudioSource>();
        passos = gameObject.AddComponent<AudioSource>();
        passosTonhao = gameObject.AddComponent<AudioSource>();
        musica = gameObject.AddComponent<AudioSource>();

        efeitos.playOnAwake = false;
        passos.playOnAwake = false;
        passosTonhao.playOnAwake = false;
        musica.playOnAwake = false;

        efeitos.loop = false;
        passos.loop = false;
        passosTonhao.loop = false;
        musica.loop = true;

        efeitos.spatialBlend = 0f;
        passos.spatialBlend = 0f;
        passosTonhao.spatialBlend = 0f;
        musica.spatialBlend = 0f;

        AtualizarVolumes();
    }

    private void AtualizarVolumes()
    {
        if (efeitos != null)
            efeitos.volume = volumeGeral * volumeEfeitos;

        if (passos != null)
            passos.volume = volumeGeral * volumeEfeitos;

        if (passosTonhao != null)
            passosTonhao.volume = volumeGeral * volumeEfeitos;

        if (musica != null)
            musica.volume = volumeGeral * volumeMusica;
    }

    // SONS GERAIS

    public void TocarSom(AudioClip clip)
    {
        if (clip == null || efeitos == null)
            return;

        AtualizarVolumes();
        efeitos.PlayOneShot(clip);
    }

    public void TocarPulo() => TocarSom(somPulo);
    public void TocarDash() => TocarSom(somDash);
    public void TocarPisaoInimigo() => TocarSom(somPisaoInimigo);
    public void TocarDano() => TocarSom(somReceberDano);
    public void TocarBarrigada() => TocarSom(somBarrigada);

    // PASSOS DO JOGADOR

    public void TocarPassos()
    {
        if (somPassos == null || passos == null)
            return;

        if (passos.isPlaying)
            return;

        AtualizarVolumes();

        passos.clip = somPassos;
        passos.Play();
    }

    public void PararPassos()
    {
        if (passos != null)
            passos.Stop();
    }

    // PASSOS DO TONHÃO

    public void TocarPassosTonhao()
    {
        if (somPassosTonhao == null || passosTonhao == null)
            return;

        if (passosTonhao.isPlaying)
            return;

        AtualizarVolumes();

        passosTonhao.clip = somPassosTonhao;
        passosTonhao.loop = false;
        passosTonhao.Play();
    }

    public void PararPassosTonhao()
    {
        if (passosTonhao != null)
            passosTonhao.Stop();
    }

    // MÚSICAS

    public void TocarMusica(AudioClip clip)
    {
        if (clip == null || musica == null)
            return;

        AtualizarVolumes();

        if (musica.clip == clip && musica.isPlaying)
            return;

        musica.Stop();
        musica.clip = clip;
        musica.loop = true;
        musica.Play();
    }

    public void PararMusica()
    {
        if (musica != null)
            musica.Stop();
    }

    public void TocarMusicaFase1() => TocarMusica(musicaFase1);
    public void TocarMusicaFase2() => TocarMusica(musicaFase2);
    public void TocarMusicaFase3() => TocarMusica(musicaFase3);
    public void TocarMusicaBoss() => TocarMusica(musicaBoss);

    // CONTROLE DE VOLUME

    public void DefinirVolumeGeral(float valor)
    {
        volumeGeral = Mathf.Clamp01(valor);
        AtualizarVolumes();
    }

    public void DefinirVolumeMusica(float valor)
    {
        volumeMusica = Mathf.Clamp01(valor);
        AtualizarVolumes();
    }

    public void DefinirVolumeEfeitos(float valor)
    {
        volumeEfeitos = Mathf.Clamp01(valor);
        AtualizarVolumes();
    }

    // TESTE

    [ContextMenu("TESTAR SOM")]
    public void TestarSom()
    {
        if (somPulo == null)
        {
            Debug.LogError("Configure o som de pulo!");
            return;
        }

        TocarSom(somPulo);
    }
}
