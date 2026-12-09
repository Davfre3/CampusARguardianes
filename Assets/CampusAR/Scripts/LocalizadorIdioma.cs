using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CampusAR
{
    // Aplica el idioma elegido a todos los textos de la escena. Los textos se escriben en español; aquí se
    // recuerda el original de cada uno para poder volver al español sin perder nada. Se crea solo al abrir la app.
    public class LocalizadorIdioma : MonoBehaviour
    {
        class Rastro { public string original; public string mostrado; }
        readonly Dictionary<TMP_Text, Rastro> rastros = new Dictionary<TMP_Text, Rastro>();
        float proximo;
        static LocalizadorIdioma instancia;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Crear()
        {
            if (instancia != null) return;
            var g = new GameObject("LocalizadorIdioma");
            DontDestroyOnLoad(g);
            instancia = g.AddComponent<LocalizadorIdioma>();
        }

        void OnEnable() { Idioma.Cambio += Aplicar; SceneManager.sceneLoaded += AlCargar; }
        void OnDisable() { Idioma.Cambio -= Aplicar; SceneManager.sceneLoaded -= AlCargar; }

        void AlCargar(Scene s, LoadSceneMode m) { rastros.Clear(); Aplicar(); }

        void Update()
        {
            if (Time.unscaledTime < proximo) return;
            proximo = Time.unscaledTime + 0.2f;
            Aplicar();
        }

        void Aplicar()
        {
            bool en = Idioma.Ingles;
            // En español no hay nada que traducir: solo se vigila si algún texto debe volver a su original.
            if (!en && rastros.Count == 0) return;
            var todos = FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (var t in todos)
            {
                if (t == null) continue;
                Rastro r;
                if (!rastros.TryGetValue(t, out r))
                {
                    if (!en) continue;
                    r = new Rastro { original = t.text, mostrado = t.text };
                    rastros[t] = r;
                }
                else if (t.text != r.mostrado) r.original = t.text;   // el código escribió un texto nuevo
                string deseado = en ? Idioma.Traducir(r.original) : r.original;
                if (t.text != deseado) t.text = deseado;
                r.mostrado = deseado;
            }
            if (!en) rastros.Clear();
            if (rastros.Count > 400)
            {
                var muertos = new List<TMP_Text>();
                foreach (var k in rastros.Keys) if (k == null) muertos.Add(k);
                foreach (var k in muertos) rastros.Remove(k);
            }
        }
    }
}
