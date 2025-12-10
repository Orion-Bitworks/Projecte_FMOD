using FMODUnity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class AudioController : MonoBehaviour
{
    // Apunta a los eventos del FMOD añadidos
    [Header("Eventos")]
    [SerializeField] FMODUnity.EventReference mainSong;
    [SerializeField] FMODUnity.EventReference mainSFX;

    // Variables para las instancias de los eventos añadidos
    private FMOD.Studio.EventInstance mainSongInstance;
    private FMOD.Studio.EventInstance mainSFXInstance;

    // Apunta a los paneles a mostrar / ocultar
    [Header("Paneles")]
    [SerializeField] GameObject gamePanel;
    [SerializeField] GameObject pausePanel;

    // Apunta a los sliders del menú de pausa
    [Header("Sliders")]
    [SerializeField] Slider generalSlider;
    [SerializeField] Slider musicSlider;
    [SerializeField] Slider sfxSlider;
    [SerializeField] Slider pitchSlider;
    [SerializeField] Slider distortionSlider;

    // Variables para las VCAs del FMOD configuradas
    private FMOD.Studio.VCA generalVCA;
    private FMOD.Studio.VCA musicVCA;
    private FMOD.Studio.VCA sfxVCA;

    // Variable para saber si el juego ha sido pausado o no
    private bool wasPaused = false;

    private void Start()
    {
        // Creamos instancias de los eventos
        mainSongInstance = FMODUnity.RuntimeManager.CreateInstance(mainSong);
        mainSFXInstance = FMODUnity.RuntimeManager.CreateInstance(mainSFX);

        // Le hacemos un set a los parámetros de la canción principal y iniciamos la canción
        mainSongInstance.setParameterByName("Main Song Distortion", 0f);
        mainSongInstance.setParameterByName("Main Song Pitch", 0.5f);
        mainSongInstance.start();

        // Obtenemos las VCAs correspondientes
        generalVCA = FMODUnity.RuntimeManager.GetVCA("vca:/General");
        musicVCA = FMODUnity.RuntimeManager.GetVCA("vca:/Music");
        sfxVCA = FMODUnity.RuntimeManager.GetVCA("vca:/SFX");

        // Ponemos los sliders en la posición que tiene en el FMOD
        if (generalVCA.getVolume(out float generalVolume) == FMOD.RESULT.OK) generalSlider.value = generalVolume;
        if (musicVCA.getVolume(out float musicVolume) == FMOD.RESULT.OK) musicSlider.value = musicVolume;
        if (sfxVCA.getVolume(out float sfxVolume) == FMOD.RESULT.OK) sfxSlider.value = sfxVolume;
        if (mainSongInstance.getParameterByName("Main Song Pitch", out float distortionPitch) == FMOD.RESULT.OK) pitchSlider.value = distortionPitch;
        if (mainSongInstance.getParameterByName("Main Song Distortion", out float distortionValue) == FMOD.RESULT.OK) distortionSlider.value = distortionValue;

        // Definimos los sliders para que ejecuten las funciones cuando cambian de valor
        generalSlider.onValueChanged.AddListener(OnGeneralAudioChanged);
        musicSlider.onValueChanged.AddListener(OnMusicAudioChanged);
        sfxSlider.onValueChanged.AddListener(OnSFXAudioChanged);
        pitchSlider.onValueChanged.AddListener(OnPitchChanged);
        distortionSlider.onValueChanged.AddListener(OnDistortionChanged);
    }

    private void Update()
    {
        // Si se pulsa escape en el panel de juego, cambiamos al panel de pausa, y si la música no estaba pausada
        // con el botón de pausa, la pausamos. También pausamos el volumen de los sfx.
        if (Input.GetKeyDown(KeyCode.Escape) && gamePanel.activeSelf)
        {
            gamePanel.SetActive(false);
            pausePanel.SetActive(true);
            if (mainSongInstance.getPaused(out bool paused) == FMOD.RESULT.OK)
            {
                if (!paused)
                {
                    mainSongInstance.setPaused(true);
                }
                else wasPaused = true;
            }
            mainSFXInstance.setPaused(true);
        }
        // Si se pulsa escape en el panel de pausa, volvemos al panel de juego, y si sabemos que cuando hemos pausado
        // la música estaba pausada, no la reactivamos, en el otro caso si. También reactivamos el volumen de los sfx.
        else if (Input.GetKeyDown(KeyCode.Escape) && pausePanel.activeSelf) {
            gamePanel.SetActive(true);
            pausePanel.SetActive(false);
            if (!wasPaused) mainSongInstance.setPaused(false);
            wasPaused = false;
            mainSFXInstance.setPaused(false);
        }
    }

    #region buttons
    // Se llama desde un botón, activa un sonido aleatorio del efecto MultiInstrument configurado en FMOD.
    public void PlayRandomSound()
    {
        mainSFXInstance.start();
    }

    // Se llama desde un botón, pausa o reanuda la reproducción de la música de fondo.
    public void PauseAndResumeMainSong()
    {
        if (mainSongInstance.getPaused(out bool paused) == FMOD.RESULT.OK)
        {
            mainSongInstance.setPaused(!paused);
        }
    }
    #endregion

    #region sliders
    // Se llama desde un slider, cambia el volumen de la VCA general según el valor introducido en el slider.
    public void OnGeneralAudioChanged(float value)
    {
        generalVCA.setVolume(value);
    }

    // Se llama desde un slider, cambia el volumen de la VCA de música según el valor introducido en el slider.
    public void OnMusicAudioChanged(float value)
    {
        musicVCA.setVolume(value);
    }

    // Se llama desde un slider, cambia el volumen de la VCA de SFX según el valor introducido en el slider.
    public void OnSFXAudioChanged(float value)
    {
        sfxVCA.setVolume(value);
    }

    // Se llama desde un slider, cambia el volumen de la VCA de SFX según el valor introducido en el slider.
    public void OnPitchChanged(float value)
    {
        mainSongInstance.setParameterByName("Main Song Pitch", value);
    }

    // Se llama desde un slider, cambia el volumen de la VCA de SFX según el valor introducido en el slider.
    public void OnDistortionChanged(float value)
    {
        mainSongInstance.setParameterByName("Main Song Distortion", value);
    }
    #endregion
}