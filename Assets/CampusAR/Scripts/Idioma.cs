using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

namespace CampusAR
{
    // Idioma de la app (español / inglés). Los textos del proyecto están escritos en español; en inglés se
    // traducen al vuelo con esta tabla (LocalizadorIdioma recorre los textos de la escena). Se guarda la elección.
    public static class Idioma
    {
        public const string Pref = "campusar.idioma";
        static bool? ingles;
        public static event Action Cambio;

        public static bool Ingles
        {
            get
            {
                if (ingles == null)
                {
                    try { ingles = PlayerPrefs.GetString(Pref, "es") == "en"; } catch { ingles = false; }
                }
                return ingles.Value;
            }
        }

        public static void Fijar(bool en)
        {
            if (Ingles == en) return;
            ingles = en;
            try { PlayerPrefs.SetString(Pref, en ? "en" : "es"); PlayerPrefs.Save(); } catch { }
            if (Cambio != null) Cambio();
        }

        public static void Alternar() { Fijar(!Ingles); }

        // Texto listo para mostrar en el idioma actual (el original está en español).
        public static string Tr(string es)
        {
            return Ingles ? Traducir(es) : es;
        }

        static Dictionary<string, string> exactas;
        static List<KeyValuePair<Regex, string>> patrones;
        static List<KeyValuePair<Regex, string>> fragmentos;
        static readonly Dictionary<string, string> cache = new Dictionary<string, string>();

        public static string Traducir(string es)
        {
            if (string.IsNullOrEmpty(es)) return es;
            string r;
            if (cache.TryGetValue(es, out r)) return r;
            Preparar();
            string clave = es.Trim();
            if (exactas.TryGetValue(clave, out r)) { cache[es] = r; return r; }
            r = es;
            foreach (var p in patrones) r = p.Key.Replace(r, p.Value);
            foreach (var f in fragmentos) r = f.Key.Replace(r, f.Value);
            if (cache.Count > 800) cache.Clear();
            cache[es] = r;
            return r;
        }

        static void Preparar()
        {
            if (exactas != null) return;
            exactas = new Dictionary<string, string>();
            patrones = new List<KeyValuePair<Regex, string>>();
            var frag = new List<KeyValuePair<string, string>>();

            // ---- textos completos y fragmentos: (español, inglés) ----
            string[] t = {
                // Inicio
                "Cuatro mascotas. Una facultad cada una.", "Four mascots. One faculty each.",
                "EXPLORAR EN AR", "EXPLORE IN AR",
                "MI RECORRIDO", "MY JOURNEY",
                "AYUDA", "HELP",
                "ENGLISH", "ESPAÑOL",
                "English", "Español",
                // Barra del escáner
                "Inicio", "Home",
                "Mi recorrido", "My journey",
                "Ayuda", "Help",
                "Sonido", "Sound",
                "Buscando…", "Searching…",
                "Apunta a la imagen de la placa\n(no al código QR)", "Point at the plate image\n(not the QR code)",
                "Estación", "Station",
                "Abrir menú", "Open menu",
                "Girar", "Rotate",
                "Parar", "Stop",
                "Caminar", "Walk",
                "Bailar", "Dance",
                "Golpear", "Hit",
                "Escribir", "Type",
                "¿No reconoce la placa? Acércate a 30–60 cm, ilumina la imagen completa y evita reflejos. Mientras tanto puedes consultar la información sin cámara.",
                    "Can't detect the plate? Move to 30–60 cm, light the whole image and avoid glare. Meanwhile you can read the information without the camera.",
                "Ver consejos", "See tips",
                "Información sin cámara", "Info without camera",
                "Se necesita la cámara", "Camera needed",
                "Campus AR Guardians usa la cámara solo para reconocer la imagen de la placa. No guarda fotos ni videos.",
                    "Campus AR Guardians uses the camera only to recognize the plate image. It does not save photos or videos.",
                "Si la rechazaste: abre Ajustes del teléfono > Aplicaciones > Campus AR Guardians > Permisos > Cámara y actívala. Luego pulsa Reintentar.",
                    "If you declined it: open your phone Settings > Apps > Campus AR Guardians > Permissions > Camera and turn it on. Then tap Retry.",
                "También puedes consultar la información desde Inicio sin usar la cámara.",
                    "You can also read the information from Home without using the camera.",
                "Reintentar", "Retry",
                "Ver información sin cámara", "View info without camera",
                "Volver a Inicio", "Back to Home",
                // Menú de la estación e información
                "MINI RETO · GANA TU SELLO", "MINI QUIZ · EARN YOUR STAMP",
                "INFORMACIÓN", "INFORMATION",
                "VER LA MASCOTA EN AR", "SEE THE MASCOT IN AR",
                "FACULTAD", "FACULTY",
                "CARRERAS", "PROGRAMS",
                "ATENCIÓN AL VISITANTE", "VISITOR SERVICES",
                "ATENCIÓN", "SERVICE",
                "MAPA", "MAP",
                "VOLVER", "BACK",
                "Volver", "Back",
                "Facultad", "Faculty",
                "Carreras", "Programs",
                "Mapa", "Map",
                "Atención", "Service",
                "Mascota: ", "Mascot: ",
                "Sello: obtenido", "Stamp: earned",
                "Sello: pendiente", "Stamp: pending",
                "Mascota de la estación: ", "Station mascot: ",
                "Sitio web (requiere internet)", "Website (requires internet)",
                "Elige una carrera y abre sus documentos oficiales. Los botones abren el navegador y requieren internet.",
                    "Choose a program and open its official documents. The buttons open the browser and need internet.",
                "Malla curricular (página oficial)", "Curriculum (official page)",
                "Malla curricular", "Curriculum",
                "Certificaciones", "Certifications",
                "Áreas de especialización", "Specialization areas",
                "Información obtenida de fuentes oficiales de Universidad ESAN. Los planes y documentos pueden ser actualizados por la universidad.",
                    "Information from official Universidad ESAN sources. Plans and documents may be updated by the university.",
                "Cómo llegar", "How to get there",
                "Abrir mapa (requiere internet)", "Open map (requires internet)",
                "Contacto: ", "Contact: ",
                "Horario: ", "Hours: ",
                " — enlace pendiente", " — link pending",
                "[PENDIENTE de aprobación]", "[PENDING approval]",
                "Plano: ", "Map: ",
                "Información de facultades", "Faculty information",
                "Elige una estación. No necesitas la cámara.", "Choose a station. You don't need the camera.",
                // Ayuda
                "Entendido, volver", "Got it, go back",
                "Entendido, abrir la cámara", "Got it, open the camera",
                "QR e imagen AR no son lo mismo", "QR and AR image are not the same",
                "• El código QR de la placa abre información básica en el navegador del teléfono, sin esta app.",
                    "• The plate's QR code opens basic information in the phone's browser, without this app.",
                "• La imagen grande de la placa, con la mascota, es la que reconoce esta app con la cámara.",
                    "• The large plate image, with the mascot, is the one this app recognizes with the camera.",
                "Cómo usar la cámara", "How to use the camera",
                "1. Pulsa Explorar en AR. Si el teléfono pide acceso a la cámara, acéptalo: solo se usa para reconocer la placa.",
                    "1. Tap Explore in AR. If the phone asks for camera access, accept it: it is only used to recognize the plate.",
                "2. Apunta a la imagen de la placa, completa dentro de la pantalla, a unos 30–60 cm.",
                    "2. Point at the plate image, fully inside the screen, about 30–60 cm away.",
                "3. Usa buena luz y evita reflejos o sombras sobre la imagen.",
                    "3. Use good light and avoid glare or shadows on the image.",
                "4. Si pierdes la imagen, vuelve a enfocarla: la mascota regresa y lo que tengas abierto sigue disponible.",
                    "4. If you lose the image, point at it again: the mascot comes back and whatever you had open is still available.",
                "Sellos e insignia", "Stamps and badge",
                "Responde bien el mini reto de cada estación para obtener su sello. Con los 4 sellos se desbloquea la insignia final.",
                    "Answer each station's mini quiz correctly to earn its stamp. With all 4 stamps the final badge unlocks.",
                // Reto
                "Mini reto — ", "Mini quiz — ",
                "Mini reto", "Mini quiz",
                "Confirmar respuesta", "Confirm answer",
                "Intentar de nuevo", "Try again",
                "Ver mi recorrido", "See my journey",
                "¡Correcto!", "Correct!",
                "Casi.", "Almost.",
                "Revisa la pista y vuelve a intentarlo.", "Check the hint and try again.",
                "Pista:", "Hint:",
                "Insignia «", "Badge «",
                "»: OBTENIDA. Puedes repetir el reto sin sellos extra.", "»: EARNED. You can repeat the quiz without extra stamps.",
                "»: OBTENIDA.", "»: EARNED.",
                "Supera este reto corto para obtener la insignia «", "Pass this short quiz to earn the badge «",
                "» y el sello de esta estación.", "» and this station's stamp.",
                "Obtuviste la insignia «", "You earned the badge «",
                "» y el sello de ", "» and the stamp of ",
                "Ya tenías esta insignia; el total no cambia.", "You already had this badge; the total doesn't change.",
                // Recorrido / insignia final
                "Ver mi insignia", "View my badge",
                "Insignia bloqueada", "Badge locked",
                "Reiniciar recorrido", "Reset journey",
                "Pendiente", "Pending",
                "COMPLETADO · insignia «", "COMPLETED · badge «",
                "¡Recorrido completado!", "Journey completed!",
                "Reuniste los 4 sellos: Lobo, Vikingo, Toro y León.\nGracias por conocer las facultades del campus.",
                    "You collected all 4 stamps: Wolf, Viking, Bull and Lion.\nThanks for getting to know the campus faculties.",
                "¿Reiniciar tu recorrido?", "Reset your journey?",
                "Se borrarán los sellos guardados en este teléfono y el contador volverá a 0.",
                    "The stamps saved on this phone will be deleted and the counter will go back to 0.",
                "Cancelar", "Cancel",
                "Sí, reiniciar", "Yes, reset",
                "¡Insignia obtenida!", "Badge earned!",
                "Continuar", "Continue",
                "¡Reuniste las 4! Mira tu insignia final en «Mi recorrido».", "You got all 4! See your final badge in «My journey».",
                // Avisos y estados
                "Primero elige una estación.", "Choose a station first.",
                "Sonido activado", "Sound on",
                "Sonido silenciado", "Sound muted",
                "La insignia se desbloquea con las 4 estaciones.", "The badge unlocks with all 4 stations.",
                "Recorrido reiniciado.", "Journey reset.",
                "Enlace pendiente de aprobación.", "Link pending approval.",
                "Sin conexión: este enlace necesita internet. Tu progreso está a salvo.", "No connection: this link needs internet. Your progress is safe.",
                "Buscando… apunta la cámara a la imagen de la placa.", "Searching… point the camera at the plate image.",
                "No se cargó ninguna placa. Revisa la base de datos y la licencia.", "No plate was loaded. Check the database and the license.",
                "Se detectó otra estación. Vuelve al escáner para cambiar.", "Another station was detected. Go back to the scanner to switch.",
                "Arrastra para girar · Pellizca para agrandar · Toca para que salude", "Drag to rotate · Pinch to resize · Tap to make it wave",
                "Mascota fija en pantalla. Enfoca la placa de nuevo para recolocarla.", "Mascot fixed on screen. Point at the plate again to reposition it.",
                "Detectado: ", "Detected: ",
                "Seguimiento recuperado: ", "Tracking recovered: ",
                // Mascotas, facultades, insignias
                "LOBO", "WOLF", "VIKINGO", "VIKING", "TORO", "BULL", "LEÓN", "LION",
                "Lobo", "Wolf", "Vikingo", "Viking", "Toro", "Bull", "León", "Lion",
                "Administración y Negocios", "Business Administration",
                "Administración y negocios", "Business Administration",
                "Derecho y Ciencias Sociales", "Law and Social Sciences",
                "Estratega", "Strategist", "Innovador", "Innovator", "Analista", "Analyst", "Explorador social", "Social Explorer",
                // Carreras
                "Administración y Finanzas", "Administration and Finance",
                "Administración y Marketing", "Administration and Marketing",
                "Administración y Negocios Internacionales", "Administration and International Business",
                "Comunicación Empresarial y Marketing Digital", "Business Communication and Digital Marketing",
                "Administración", "Administration",
                "Derecho Corporativo", "Corporate Law",
                "Derecho", "Law",
                "Psicología", "Psychology",
                "Economía y Finanzas", "Economics and Finance",
                "Economía y Negocios Internacionales", "Economics and International Business",
                "Economía", "Economics",
                "Ingeniería Industrial y Comercial", "Industrial and Commercial Engineering",
                "Ingeniería de Software", "Software Engineering",
                "Ingeniería de Tecnologías de Información y Sistemas", "Information Technology and Systems Engineering",
                "Ingeniería en Ciencia de Datos", "Data Science Engineering",
                "Ingeniería en Inteligencia Artificial", "Artificial Intelligence Engineering",
                "Ingeniería", "Engineering",
                // Contacto
                "Oficina de Admisión de Pregrado", "Undergraduate Admissions Office",
                "Teléfono: ", "Phone: ",
                "Correo: ", "Email: ",
                "Atención presencial: lunes a viernes, de 10:00 a. m. a 6:45 p. m.", "In-person service: Monday to Friday, 10:00 a.m. to 6:45 p.m.",
                // Resumen de facultad
                "Piensa como quien dirige y toma decisiones.", "Think like someone who leads and makes decisions.",
                "Analiza el caso y comprende a las personas y su entorno.", "Analyze the case and understand people and their surroundings.",
                "Observa los datos y encuentra la mejor lectura.", "Look at the data and find the best reading.",
                "Resuelve el reto y construye una solución.", "Solve the challenge and build a solution.",
                "Estilo del reto: decisión, estrategia o gestión.", "Quiz style: decision, strategy or management.",
                "Estilo del reto: interpretación, caso breve o comportamiento humano.", "Quiz style: interpretation, short case or human behavior.",
                "Estilo del reto: análisis económico o financiero.", "Quiz style: economic or financial analysis.",
                "Estilo del reto: lógica, tecnología o innovación.", "Quiz style: logic, technology or innovation.",
                "En Carreras puedes abrir la malla, las certificaciones y las áreas de especialización de cada carrera en la página oficial.",
                    "In Programs you can open the curriculum, certifications and specialization areas of each program on the official page.",
                // Información de la mascota (burbuja y voz)
                "¡Hola! Soy el Lobo de Administración y Negocios. Aquí aprendes a dirigir empresas, liderar equipos y tomar buenas decisiones. Puedes estudiar Administración, Marketing o Negocios Internacionales.",
                    "Hi! I'm the Wolf of Business Administration. Here you learn to run companies, lead teams and make good decisions. You can study Administration, Marketing or International Business.",
                "¡Hola! Soy el León de Derecho y Ciencias Sociales. Aquí aprendes sobre las leyes, la justicia y el comportamiento de las personas. Puedes estudiar Derecho, Derecho Corporativo o Psicología.",
                    "Hi! I'm the Lion of Law and Social Sciences. Here you learn about laws, justice and human behavior. You can study Law, Corporate Law or Psychology.",
                "¡Hola! Soy el Toro de Economía. Aquí aprendes cómo se mueven el dinero, los precios y los mercados para tomar mejores decisiones. Puedes estudiar Economía, Economía y Finanzas o Economía y Negocios Internacionales.",
                    "Hi! I'm the Bull of Economics. Here you learn how money, prices and markets move so you can make better decisions. You can study Economics, Economics and Finance or Economics and International Business.",
                "¡Hola! Soy el Vikingo de Ingeniería. Aquí aprendes a crear soluciones con tecnología: software, datos, inteligencia artificial y procesos industriales.",
                    "Hi! I'm the Viking of Engineering. Here you learn to create solutions with technology: software, data, artificial intelligence and industrial processes.",
                // Preguntas de los retos
                "¿Qué hace una persona que estudia Administración y Negocios?", "What does a person who studies Business Administration do?",
                "Organiza y dirige empresas", "Organizes and runs companies",
                "Repara computadoras", "Repairs computers",
                "Opera a pacientes", "Operates on patients",
                "Quien estudia Administración aprende a organizar equipos, recursos y empresas para lograr sus metas.",
                    "Whoever studies Administration learns to organize teams, resources and companies to reach their goals.",
                "Piensa en quién dirige un negocio o un equipo de trabajo.", "Think about who runs a business or a work team.",
                "¿Qué estudia el Derecho?", "What does Law study?",
                "Las leyes y las normas para vivir en sociedad", "Laws and rules for living in society",
                "Los planetas y las estrellas", "Planets and stars",
                "Los motores de los autos", "Car engines",
                "El Derecho estudia las leyes y normas que ayudan a que las personas convivan con justicia.",
                    "Law studies the laws and rules that help people live together with justice.",
                "Piensa en jueces, abogados y en las reglas que todos debemos cumplir.", "Think about judges, lawyers and the rules we all must follow.",
                "¿Qué estudia la Economía?", "What does Economics study?",
                "Cómo se usan el dinero y los recursos", "How money and resources are used",
                "Cómo se construyen puentes", "How bridges are built",
                "Cómo se curan las enfermedades", "How diseases are cured",
                "La Economía estudia cómo personas, empresas y países usan el dinero y los recursos para tomar decisiones.",
                    "Economics studies how people, companies and countries use money and resources to make decisions.",
                "Piensa en dinero, precios y en cómo decidimos qué comprar.", "Think about money, prices and how we decide what to buy.",
                "¿Para qué sirve la Ingeniería?", "What is Engineering for?",
                "Para crear soluciones a problemas con tecnología", "To create technology solutions to problems",
                "Para escribir poemas", "To write poems",
                "Para preparar recetas de cocina", "To prepare cooking recipes",
                "La Ingeniería usa la ciencia y la tecnología para crear cosas útiles: apps, máquinas, sistemas y más.",
                    "Engineering uses science and technology to create useful things: apps, machines, systems and more.",
                "Piensa en quien inventa o mejora cosas como apps, puentes o máquinas.", "Think about who invents or improves things like apps, bridges or machines.",
            };
            for (int i = 0; i + 1 < t.Length; i += 2)
            {
                exactas[t[i].Trim()] = t[i + 1];
                if (t[i] == "ENGLISH" || t[i] == "English" || t[i] == "ESPAÑOL" || t[i] == "Español") continue;   // solo botones (texto completo)
                frag.Add(new KeyValuePair<string, string>(t[i], t[i + 1]));
            }

            // ---- textos con números ----
            patrones.Add(P(@"(\d+) de (\d+) sellos", "$1 of $2 stamps"));
            patrones.Add(P(@"Insignia bloqueada \(faltan (\d+)\)", "Badge locked ($1 left)"));
            patrones.Add(P(@"Buscando… (\d+) placas cargadas\. Apunta a la imagen de la placa\.", "Searching… $1 plates loaded. Point at the plate image."));
            patrones.Add(P(@"Sello de (.+?) conseguido\.", "$1 stamp earned."));
            patrones.Add(P(@"No se pudo iniciar la cámara AR \((.*?)\)\. Usa «Información sin cámara»\.", "Could not start the AR camera ($1). Use «Info without camera»."));

            // Fragmentos: las claves más largas primero; los cortos solo como palabra completa.
            frag.Sort((a, b) => b.Key.Length.CompareTo(a.Key.Length));
            fragmentos = new List<KeyValuePair<Regex, string>>();
            foreach (var f in frag)
            {
                string pat = Regex.Escape(f.Key);
                if (f.Key.Length > 0 && char.IsLetter(f.Key[0])) pat = @"(?<!\p{L})" + pat;
                if (f.Key.Length > 0 && char.IsLetter(f.Key[f.Key.Length - 1])) pat = pat + @"(?!\p{L})";
                fragmentos.Add(new KeyValuePair<Regex, string>(new Regex(pat), f.Value.Replace("$", "$$")));
            }
        }

        static KeyValuePair<Regex, string> P(string patron, string reemplazo)
        {
            return new KeyValuePair<Regex, string>(new Regex(patron), reemplazo);
        }
    }
}
