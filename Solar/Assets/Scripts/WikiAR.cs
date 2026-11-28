using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

// Wiki en RA del juego Tupac Amaru II 1780.
// Va en el ImageTarget. Sus hijos directos son las categorías (Unidades, Edificios)
// y los hijos de cada categoría son los modelos. Misma mecánica que MultiTargetVuforia:
// Previo/Siguiente recorren en ciclo los modelos de la categoría activa.
// La leyenda se busca en el JSON por el nombre del modelo en la Hierarchy.
public class WikiAR : MonoBehaviour
{
    [SerializeField] private Transform[] categorias;      // 0 = Unidades, 1 = Edificios
    [SerializeField] private TextAsset datosWiki;         // wiki_tupac_amaru.json
    [SerializeField] private TMP_Text textoTitulo;
    [SerializeField] private TMP_Text textoDescripcion;
    [SerializeField] private GameObject panelLeyenda;     // opcional: se oculta si no se ve el target
    [SerializeField] private Material materialPaleta;     // opcional: material Standard con la paleta

    private int categoriaActual;
    private int indiceActual;
    private readonly Dictionary<string, EntradaWiki> entradas = new Dictionary<string, EntradaWiki>();

    [Serializable]
    private class EntradaWiki
    {
        public string id;
        public string nombre;
        public string categoria;
        public string descripcion;
    }

    [Serializable]
    private class ListaWiki
    {
        public EntradaWiki[] entradas;
    }

    void Start()
    {
        // Si no se llenó Categorias en el Inspector, se usan los hijos directos del ImageTarget.
        if (categorias == null || categorias.Length == 0)
        {
            categorias = new Transform[transform.childCount];
            for (int i = 0; i < categorias.Length; i++) categorias[i] = transform.GetChild(i);
        }

        if (datosWiki != null)
        {
            foreach (EntradaWiki e in JsonUtility.FromJson<ListaWiki>(datosWiki.text).entradas)
            {
                entradas[e.id] = e;
            }
        }

        if (materialPaleta != null)
        {
            foreach (Transform categoria in categorias)
            {
                foreach (Renderer r in categoria.GetComponentsInChildren<Renderer>(true))
                {
                    Material[] mats = new Material[r.sharedMaterials.Length];
                    for (int i = 0; i < mats.Length; i++) mats[i] = materialPaleta;
                    r.sharedMaterials = mats;
                }
            }
        }

        MostrarCategoria(0);
    }

    // Botones "Unidades" (0) y "Edificios" (1).
    public void MostrarCategoria(int categoria)
    {
        for (int c = 0; c < categorias.Length; c++)
        {
            categorias[c].gameObject.SetActive(c == categoria);
            for (int i = 0; i < categorias[c].childCount; i++)
            {
                categorias[c].GetChild(i).gameObject.SetActive(false);
            }
        }
        categoriaActual = categoria;
        indiceActual = 0;
        Activar(indiceActual);
    }

    // Botones Previo (-1) y Siguiente (1), igual que ChangeARModel del lab.
    public void ChangeARModel(int index)
    {
        Transform categoria = categorias[categoriaActual];
        int total = categoria.childCount;
        if (total == 0) return;

        categoria.GetChild(indiceActual).gameObject.SetActive(false);
        int nuevo = indiceActual + index;
        if (nuevo < 0)
        {
            nuevo = total - 1;
        }
        else if (nuevo > total - 1)
        {
            nuevo = 0;
        }
        Activar(nuevo);
    }

    // Conectar en DefaultObserverEventHandler: On Target Found (true) / On Target Lost (false).
    public void MostrarLeyenda(bool visible)
    {
        if (panelLeyenda != null) panelLeyenda.SetActive(visible);
    }

    private void Activar(int indice)
    {
        Transform categoria = categorias[categoriaActual];
        if (categoria.childCount == 0) return;

        GameObject modelo = categoria.GetChild(indice).gameObject;
        modelo.SetActive(true);
        indiceActual = indice;

        if (entradas.TryGetValue(modelo.name, out EntradaWiki e))
        {
            textoTitulo.text = $"{e.nombre}  <size=70%>({e.categoria})</size>";
            textoDescripcion.text = e.descripcion;
        }
        else
        {
            textoTitulo.text = modelo.name;
            textoDescripcion.text = "Sin entrada en la wiki todavía.";
        }
    }
}
