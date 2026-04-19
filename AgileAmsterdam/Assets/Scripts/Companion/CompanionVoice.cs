using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

[RequireComponent(typeof(AudioSource))]
public class CompanionVoicePlayer : MonoBehaviour
{
    [SerializeField] private CompanionLocalBridgeClient _bridgeClient;
    [SerializeField] private AudioSource _audioSource;

    [Header("Speech")]
    [SerializeField] private bool interruptCurrentSpeech = false;
    [SerializeField] private bool queueSpeechWhenBusy = true;
    [SerializeField] private bool ignoreExactDuplicateLines = true;

    private readonly Queue<string> _speechQueue = new Queue<string>();
    private Coroutine _processQueueRoutine;
    private bool _isSpeaking = false;
    private string _lastSpokenOrQueuedLine = "";

    private void Awake()
    {
        if (_audioSource == null)
            _audioSource = GetComponent<AudioSource>();

        if (_bridgeClient == null)
            _bridgeClient = GetComponent<CompanionLocalBridgeClient>();
    }

    public void Speak(string text)
    {
        if (string.IsNullOrWhiteSpace(text) || _bridgeClient == null)
            return;

        text = text.Trim();

        if (ignoreExactDuplicateLines && text == _lastSpokenOrQueuedLine)
            return;

        if (interruptCurrentSpeech)
        {
            StopCurrentSpeech();
            _speechQueue.Clear();
            _speechQueue.Enqueue(text);
            _lastSpokenOrQueuedLine = text;
            EnsureQueueProcessorRunning();
            return;
        }

        if (_isSpeaking)
        {
            if (!queueSpeechWhenBusy)
                return;

            _speechQueue.Enqueue(text);
            _lastSpokenOrQueuedLine = text;
            return;
        }

        _speechQueue.Enqueue(text);
        _lastSpokenOrQueuedLine = text;
        EnsureQueueProcessorRunning();
    }

    private void EnsureQueueProcessorRunning()
    {
        if (_processQueueRoutine == null)
        {
            _processQueueRoutine = StartCoroutine(ProcessQueueRoutine());
        }
    }

    private IEnumerator ProcessQueueRoutine()
    {
        while (_speechQueue.Count > 0)
        {
            string nextLine = _speechQueue.Dequeue();
            yield return StartCoroutine(PlayLineRoutine(nextLine));
        }

        _processQueueRoutine = null;
        _lastSpokenOrQueuedLine = "";
    }

    private IEnumerator PlayLineRoutine(string text)
    {
        _isSpeaking = true;

        string encodedText = UnityWebRequest.EscapeURL(text);
        string url = $"{_bridgeClient.BridgeBaseUrl}/tts?text={encodedText}";

        using UnityWebRequest request = UnityWebRequestMultimedia.GetAudioClip(url, AudioType.WAV);
        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("[CompanionVoice] TTS fout: " + request.error);
            _isSpeaking = false;
            yield break;
        }

        AudioClip clip = DownloadHandlerAudioClip.GetContent(request);
        if (clip == null)
        {
            Debug.LogError("[CompanionVoice] Geen geldige audio clip ontvangen.");
            _isSpeaking = false;
            yield break;
        }

        _audioSource.clip = clip;
        _audioSource.Play();

        while (_audioSource != null && _audioSource.isPlaying)
        {
            yield return null;
        }

        _isSpeaking = false;
    }

    private void StopCurrentSpeech()
    {
        _isSpeaking = false;

        if (_audioSource != null && _audioSource.isPlaying)
        {
            _audioSource.Stop();
        }

        if (_processQueueRoutine != null)
        {
            StopCoroutine(_processQueueRoutine);
            _processQueueRoutine = null;
        }
    }

    [ContextMenu("Voice/Clear Speech Queue")]
    public void ClearSpeechQueue()
    {
        _speechQueue.Clear();
        _lastSpokenOrQueuedLine = "";
    }

    [ContextMenu("Voice/Stop Current Speech")]
    public void StopSpeechNow()
    {
        StopCurrentSpeech();
        _speechQueue.Clear();
        _lastSpokenOrQueuedLine = "";
    }
}