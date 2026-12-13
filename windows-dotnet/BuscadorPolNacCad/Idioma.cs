namespace BuscadorPolNacCad;

/// <summary>
/// Textos de la interfaz en español, inglés, euskera y asturiano (bable).
/// Los datos (denominaciones oficiales y cargos) permanecen en castellano.
/// Misma tabla que Idioma.java: las dos versiones se comportan igual.
/// </summary>
public sealed class Idioma
{
    private readonly Dictionary<string, string> _t;
    public string Codigo { get; }
    private Idioma(string codigo, Dictionary<string, string> t) { Codigo = codigo; _t = t; }
    public string Get(string clave) => _t.TryGetValue(clave, out var v) ? v : clave;

    public static Idioma De(string? codigo) => codigo?.ToLowerInvariant() switch
    {
        "en" or "english" => new Idioma("en", En),
        "eu" or "euskera" or "basque" => new Idioma("eu", Eu),
        "ast" or "bable" or "asturiano" or "asturian" => new Idioma("ast", Ast),
        _ => new Idioma("es", Es),
    };

    private static readonly Dictionary<string, string> Es = new()
    {
        ["titulo"] = "Páginas Amarillas de la Policía Nacional de Cádiz",
        ["fuente"] = "Fuentes: listado oficial de dependencias policiales (sede.policia.gob.es, tipod=1) y webs oficiales policia.es / sede.policia.gob.es / denuncias.policia.es (consultado 2026-12-11). Comprueba siempre el dato en la fuente antes de usarlo.",
        ["resultados"] = "resultados",
        ["sinResultados"] = "Sin resultados para esa búsqueda. Prueba con menos palabras o con --listar.",
        ["prompt"] = "buscar> ",
        ["ayudaInter"] = "Escribe un término (ej: soledad, extranjeria, dni, 091), 'listar', 'servicios', 'personas', 'ayuda' o 'salir'.",
        ["exportado"] = "Exportado a",
        ["cargados"] = "contactos cargados",
        ["uso"] = """
            Uso:
              BuscadorPolNacCad.exe [--idioma es|en|eu|ast] [--datos ruta\contactos.csv]
              BuscadorPolNacCad.exe --listar [--tipo servicio|persona]
              BuscadorPolNacCad.exe --buscar <texto...> [--tipo servicio|persona]
              BuscadorPolNacCad.exe --exportar <fichero.csv> [consulta...]
              BuscadorPolNacCad.exe --pruebas     (pruebas automáticas)
              BuscadorPolNacCad.exe --ayuda
            Sin argumentos arranca el modo interactivo. La búsqueda ignora
            acentos y mayúsculas: «cadiz» encuentra a «Cádiz» y
            «extranjeria» encuentra a «Extranjería».
            """,
    };

    private static readonly Dictionary<string, string> En = new()
    {
        ["titulo"] = "Yellow Pages of the National Police of Cádiz",
        ["fuente"] = "Sources: official list of police stations (sede.policia.gob.es, tipod=1) and the official sites policia.es / sede.policia.gob.es / denuncias.policia.es (checked 2026-12-11). Always verify the data at the source before use.",
        ["resultados"] = "results",
        ["sinResultados"] = "No results for that search. Try fewer words or --listar.",
        ["prompt"] = "search> ",
        ["ayudaInter"] = "Type a term (e.g. soledad, extranjeria, dni, 091), 'listar', 'servicios', 'personas', 'ayuda' or 'salir'.",
        ["exportado"] = "Exported to",
        ["cargados"] = "contacts loaded",
        ["uso"] = """
            Usage:
              BuscadorPolNacCad.exe [--idioma es|en|eu|ast] [--datos path\contactos.csv]
              BuscadorPolNacCad.exe --listar [--tipo servicio|persona]
              BuscadorPolNacCad.exe --buscar <text...> [--tipo servicio|persona]
              BuscadorPolNacCad.exe --exportar <file.csv> [query...]
              BuscadorPolNacCad.exe --pruebas     (automated tests)
              BuscadorPolNacCad.exe --ayuda
            With no arguments it starts interactive mode. Search ignores
            accents and case: "cadiz" finds "Cádiz" and
            "extranjeria" finds "Extranjería".
            """,
    };

    private static readonly Dictionary<string, string> Eu = new()
    {
        ["titulo"] = "Cádizko Polizia Nazionalaren Orri Horiak",
        ["fuente"] = "Iturriak: Polizia Nazionalaren mendekotasunen zerrenda ofiziala (sede.policia.gob.es, tipod=1) eta policia.es / sede.policia.gob.es / denuncias.policia.es webgune ofizialak (2026-12-11ean kontsultatuta). Erabili aurretik beti egiaztatu datua iturrian.",
        ["resultados"] = "emaitza",
        ["sinResultados"] = "Ez dago emaitzarik bilaketa horretarako. Saiatu hitz gutxiagorekin edo --listar aukerarekin.",
        ["prompt"] = "bilatu> ",
        ["ayudaInter"] = "Idatzi termino bat (adib. soledad, extranjeria, dni, 091), 'listar', 'servicios', 'personas', 'ayuda' edo 'salir'.",
        ["exportado"] = "Esportatua hona",
        ["cargados"] = "kontaktu kargatuak",
        ["uso"] = """
            Erabilera:
              BuscadorPolNacCad.exe [--idioma es|en|eu|ast] [--datos bidea\contactos.csv]
              BuscadorPolNacCad.exe --listar [--tipo servicio|persona]
              BuscadorPolNacCad.exe --buscar <testua...> [--tipo servicio|persona]
              BuscadorPolNacCad.exe --exportar <fitxategia.csv> [kontsulta...]
              BuscadorPolNacCad.exe --pruebas     (proba automatikoak)
              BuscadorPolNacCad.exe --ayuda
            Argumenturik gabe modu interaktiboa irekitzen da. Bilaketak
            azentuak eta maiuskulak alde batera uzten ditu: «cadiz»
            hitzak «Cádiz» aurkitzen du.
            """,
    };

    private static readonly Dictionary<string, string> Ast = new()
    {
        ["titulo"] = "Páxines Marielles de la Policía Nacional de Cádiz",
        ["fuente"] = "Fontes: llistáu oficial de dependencies policiales (sede.policia.gob.es, tipod=1) y webs oficiales policia.es / sede.policia.gob.es / denuncias.policia.es (consultáu'l 2026-12-11). Comprueba siempre'l datu na fonte enantes d'usalu.",
        ["resultados"] = "resultaos",
        ["sinResultados"] = "Ensin resultaos pa esa busqueda. Prueba con menos pallabres o con --listar.",
        ["prompt"] = "buscar> ",
        ["ayudaInter"] = "Escribi un términu (ex: soledad, extranjeria, dni, 091), 'listar', 'servicios', 'personas', 'ayuda' o 'salir'.",
        ["exportado"] = "Exportáu a",
        ["cargados"] = "contactos cargaos",
        ["uso"] = """
            Usu:
              BuscadorPolNacCad.exe [--idioma es|en|eu|ast] [--datos ruta\contactos.csv]
              BuscadorPolNacCad.exe --listar [--tipo servicio|persona]
              BuscadorPolNacCad.exe --buscar <testu...> [--tipo servicio|persona]
              BuscadorPolNacCad.exe --exportar <ficheru.csv> [consulta...]
              BuscadorPolNacCad.exe --pruebas     (pruebes automátiques)
              BuscadorPolNacCad.exe --ayuda
            Ensin argumentos arranca'l mou interactivu. La busqueda
            ignora acentos y mayuscules: «cadiz» atopa a «Cádiz».
            """,
    };
}
