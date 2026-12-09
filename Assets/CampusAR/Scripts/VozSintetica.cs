using UnityEngine;

namespace CampusAR
{
    // Voz del teléfono (Android TextToSpeech) en español o inglés según el idioma de la app. No necesita archivos de audio ni internet.
    // En el Editor no suena: solo se escribe en la consola.
    public static class VozSintetica
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        static AndroidJavaObject tts;
        static bool listo, iniciando;
        static string pendiente;

        class Escucha : AndroidJavaProxy
        {
            public Escucha() : base("android.speech.tts.TextToSpeech$OnInitListener") { }
            void onInit(int estado)
            {
                if (estado != 0) { iniciando = false; return; }
                try
                {
                    AplicarIdioma();
                    tts.Call<int>("setSpeechRate", 0.95f);
                    listo = true;
                }
                catch (System.Exception e) { Debug.LogWarning("[CampusAR] Voz: " + e.Message); }
                iniciando = false;
                if (!string.IsNullOrEmpty(pendiente)) { var p = pendiente; pendiente = null; Hablar(p); }
            }
        }

        static void AplicarIdioma()
        {
            string[][] idiomas = Idioma.Ingles
                ? new[] { new[] { "en", "US" }, new[] { "en", "GB" }, new[] { "en", "" } }
                : new[] { new[] { "es", "PE" }, new[] { "es", "MX" }, new[] { "es", "ES" }, new[] { "es", "" } };
            foreach (var l in idiomas)
            {
                using (var loc = new AndroidJavaObject("java.util.Locale", l[0], l[1]))
                {
                    int r = tts.Call<int>("setLanguage", loc);
                    if (r >= 0) break;       // -1 y -2 = idioma no disponible
                }
            }
        }

        static void Iniciar()
        {
            if (tts != null || iniciando) return;
            iniciando = true;
            try
            {
                using (var up = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                {
                    var act = up.GetStatic<AndroidJavaObject>("currentActivity");
                    act.Call("runOnUiThread", new AndroidJavaRunnable(() =>
                    {
                        try { tts = new AndroidJavaObject("android.speech.tts.TextToSpeech", act, new Escucha()); }
                        catch (System.Exception e) { Debug.LogWarning("[CampusAR] Voz no disponible: " + e.Message); iniciando = false; }
                    }));
                }
            }
            catch (System.Exception e) { Debug.LogWarning("[CampusAR] Voz no disponible: " + e.Message); iniciando = false; }
        }
#endif

        // Voz grabada opcional: Resources/Voz/<clave>_en.mp3 y <clave>_es.mp3 (clave = id de la estación, p. ej. "ingenieria").
        // Si el archivo existe, suena ese audio; si no, habla la voz del teléfono.
        static AudioSource fuente;

        static bool ReproducirGrabada(string clave)
        {
            if (string.IsNullOrEmpty(clave)) return false;
            try
            {
                var clip = Resources.Load<AudioClip>("Voz/" + clave + (Idioma.Ingles ? "_en" : "_es"));
                if (clip == null) return false;
                if (fuente == null)
                {
                    var g = new GameObject("VozGrabada");
                    Object.DontDestroyOnLoad(g);
                    fuente = g.AddComponent<AudioSource>();
                    fuente.playOnAwake = false;
                }
                fuente.Stop();
                fuente.clip = clip;
                fuente.volume = 1f;
                fuente.Play();
                return true;
            }
            catch (System.Exception e) { Debug.LogWarning("[CampusAR] Voz grabada: " + e.Message); return false; }
        }

        public static void Hablar(string texto, string clave)
        {
            if (!AudioManager.Activo) return;
            if (ReproducirGrabada(clave)) return;
            Hablar(texto);
        }

        public static void Hablar(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto) || !AudioManager.Activo) return;
            texto = Idioma.Tr(texto);
#if UNITY_ANDROID && !UNITY_EDITOR
            if (tts == null || !listo) { pendiente = texto; Iniciar(); return; }
            try { AplicarIdioma(); tts.Call<int>("speak", texto, 0, null, "campusar"); }   // 0 = QUEUE_FLUSH
            catch (System.Exception e) { Debug.LogWarning("[CampusAR] Voz: " + e.Message); }
#elif UNITY_EDITOR_WIN
            Debug.Log("[CampusAR] (voz) " + texto);
            try
            {
                if (proc != null && !proc.HasExited) proc.Kill();
                string t = texto.Replace("'", " ").Replace("\"", " ").Replace("\n", " ");
                string cmd = "Add-Type -AssemblyName System.Speech; $s=New-Object System.Speech.Synthesis.SpeechSynthesizer; " +
                    "foreach($v in $s.GetInstalledVoices()){ if($v.VoiceInfo.Culture.Name -like '" + (Idioma.Ingles ? "en" : "es") + "*'){ $s.SelectVoice($v.VoiceInfo.Name); break } }; $s.Speak('" + t + "')";
                var psi = new System.Diagnostics.ProcessStartInfo("powershell", "-NoProfile -WindowStyle Hidden -Command \"" + cmd + "\"") { CreateNoWindow = true, UseShellExecute = false };
                proc = System.Diagnostics.Process.Start(psi);
            }
            catch (System.Exception e) { Debug.LogWarning("[CampusAR] Voz (editor): " + e.Message); }
#else
            Debug.Log("[CampusAR] (voz) " + texto);
#endif
        }
#if UNITY_EDITOR_WIN
        static System.Diagnostics.Process proc;
#endif

        public static void Detener()
        {
            if (fuente != null) fuente.Stop();
#if UNITY_ANDROID && !UNITY_EDITOR
            pendiente = null;
            try { if (tts != null && listo) tts.Call<int>("stop"); } catch { }
#elif UNITY_EDITOR_WIN
            try { if (proc != null && !proc.HasExited) proc.Kill(); } catch { }
#endif
        }
    }
}
