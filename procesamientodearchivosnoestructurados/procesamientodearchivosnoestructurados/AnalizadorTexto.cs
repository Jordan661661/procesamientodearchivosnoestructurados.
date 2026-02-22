using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace procesamientodearchivosnoestructurados_
{
    /// <summary>
    /// Clase que contiene la lógica para analizar texto no estructurado.
    /// Separa la lógica de análisis del código de la interfaz de usuario.
    /// </summary>
    public class AnalizadorTexto
    {
        // Expresión regular para obtener palabras (soporta letras Unicode).
        private static readonly Regex WordRegex = new(@"\p{L}+", RegexOptions.Compiled);

        /// <summary>
        /// Lee todo el contenido de un archivo de texto en la ruta indicada.
        /// Lanza FileNotFoundException si el archivo no existe.
        /// Utiliza StreamReader para leer de forma segura y eficiente.
        /// </summary>
        /// <param name="ruta">Ruta completa del archivo .txt</param>
        /// <returns>Contenido completo del archivo como string</returns>
        public string LeerArchivo(string ruta)
        {
            if (string.IsNullOrWhiteSpace(ruta))
                throw new ArgumentException("La ruta no puede estar vacía.", nameof(ruta));

            if (!File.Exists(ruta))
                throw new FileNotFoundException("El archivo no existe.", ruta);

            // Usamos StreamReader dentro de using para asegurar cierre del stream.
            using var reader = new StreamReader(ruta);
            return reader.ReadToEnd();
        }

        /// <summary>
        /// Cuenta el número de líneas en el contenido del texto.
        /// Cuenta líneas separadas por '\n' (maneja CRLF también).
        /// </summary>
        /// <param name="contenido">Texto completo</param>
        /// <returns>Número de líneas (>= 0)</returns>
        public int ContarLineas(string contenido)
        {
            if (string.IsNullOrEmpty(contenido))
                return 0;

            // Split por saltos de línea, ignorando entradas vacías al final.
            var lines = contenido.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
            return lines.Length;
        }

        /// <summary>
        /// Cuenta el número total de palabras en el contenido usando una expresión regular.
        /// Considera como palabra secuencias de letras Unicode (soporta acentos).
        /// </summary>
        /// <param name="contenido">Texto completo</param>
        /// <returns>Total de palabras (>= 0)</returns>
        public int ContarPalabras(string contenido)
        {
            if (string.IsNullOrEmpty(contenido))
                return 0;

            var matches = WordRegex.Matches(contenido);
            return matches.Count;
        }

        /// <summary>
        /// Busca cuántas veces aparece una palabra específica en el contenido.
        /// La búsqueda es insensible a mayúsculas y respeta límites de palabra.
        /// </summary>
        /// <param name="contenido">Texto completo</param>
        /// <param name="palabra">Palabra a buscar</param>
        /// <returns>Número de ocurrencias de la palabra</returns>
        public int BuscarPalabra(string contenido, string palabra)
        {
            if (string.IsNullOrEmpty(contenido) || string.IsNullOrWhiteSpace(palabra))
                return 0;

            // Construimos un regex con límites de palabra y opción ignorecase
            var pattern = $"\\b{Regex.Escape(palabra)}\\b";
            var matches = Regex.Matches(contenido, pattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
            return matches.Count;
        }

        /// <summary>
        /// Obtiene la frecuencia de cada palabra en el contenido.
        /// Devuelve un diccionario donde la clave es la palabra en minúsculas y el valor su frecuencia.
        /// Se utiliza LINQ para agrupar y ordenar.
        /// </summary>
        /// <param name="contenido">Texto completo</param>
        /// <returns>Diccionario palabra -> frecuencia, ordenado por frecuencia descendente</returns>
        public IDictionary<string, int> ObtenerFrecuenciaPalabras(string contenido)
        {
            var result = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            if (string.IsNullOrEmpty(contenido))
                return result;

            var matches = WordRegex.Matches(contenido)
                                   .Cast<System.Text.RegularExpressions.Match>()
                                   .Select(m => m.Value.ToLowerInvariant());

            // Agrupamos y contamos con LINQ
            result = matches.GroupBy(w => w)
                            .ToDictionary(g => g.Key, g => g.Count(), StringComparer.OrdinalIgnoreCase);

            // Orden por frecuencia descendente y devolvemos nuevo diccionario ordenado
            var ordered = result.OrderByDescending(kv => kv.Value)
                                .ToDictionary(kv => kv.Key, kv => kv.Value, StringComparer.OrdinalIgnoreCase);

            return ordered;
        }

        /// <summary>
        /// Guarda los resultados de texto proporcionados en la ruta destino usando StreamWriter.
        /// Sobrescribe el archivo si ya existe.
        /// </summary>
        /// <param name="rutaDestino">Ruta de archivo destino (.txt)</param>
        /// <param name="resultados">Texto de resultados a guardar</param>
        public void GuardarResultados(string rutaDestino, string resultados)
        {
            if (string.IsNullOrWhiteSpace(rutaDestino))
                throw new ArgumentException("La ruta destino no puede estar vacía.", nameof(rutaDestino));

            // Aseguramos que la carpeta destino exista
            var dir = Path.GetDirectoryName(rutaDestino);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            using var writer = new StreamWriter(rutaDestino, false);
            writer.Write(resultados ?? string.Empty);
        }
    }
}
