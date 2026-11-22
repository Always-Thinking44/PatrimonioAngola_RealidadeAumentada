using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Modo foco: esconde o painel de texto, centra/amplia o monumento e mostra o título por cima dele.
/// Carregar de novo volta ao normal. Colocar no botão BtnFoco.
/// </summary>
public class FocoMonumento : MonoBehaviour
{
    [Header("Elementos")]
    public RectTransform colunaDireita;
    public RectTransform moldura;
    public RectTransform[] esconder;       // painel de texto (fundo + coluna esquerda)
    public TMP_Text tituloFoco;            // título que aparece por cima do monumento

    [Header("Ícone do botão")]
    public Image icone;
    public Sprite spriteExpandir;
    public Sprite spriteRecolher;

    [Header("Modo foco")]
    public float xMinFoco = 0.2f;
    public float xMaxFoco = 0.8f;
    public float tamanhoMolduraFoco = 800f;
    public float descerMolduraFoco = 40f;   // espaço livre em cima para o título
    public float duracao = 0.35f;

    bool foco;
    bool guardado;
    float xMinNormal, xMaxNormal, tamanhoNormal, yNormal;
    float t;                                // 0 = normal, 1 = foco
    Coroutine anim;

    void Guardar()
    {
        if (guardado || colunaDireita == null || moldura == null) return;
        xMinNormal = colunaDireita.anchorMin.x;
        xMaxNormal = colunaDireita.anchorMax.x;
        tamanhoNormal = moldura.sizeDelta.x;
        yNormal = moldura.anchoredPosition.y;
        guardado = true;
    }

    void Awake() { Guardar(); }

    public void Alternar()
    {
        Guardar();
        foco = !foco;
        if (icone != null) icone.sprite = foco ? spriteRecolher : spriteExpandir;
        SincronizarTitulo();
        if (anim != null) StopCoroutine(anim);
        anim = StartCoroutine(Animar(foco ? 1f : 0f));
    }

    void Update()
    {
        if (foco) SincronizarTitulo();      // se mudar de monumento em modo foco
    }

    void SincronizarTitulo()
    {
        if (tituloFoco == null || MonumentUI.Instance == null || MonumentUI.Instance.titulo == null) return;
        if (tituloFoco.text != MonumentUI.Instance.titulo.text)
            tituloFoco.text = MonumentUI.Instance.titulo.text;
    }

    IEnumerator Animar(float alvo)
    {
        float inicio = t;
        float tempo = 0f;
        while (tempo < duracao)
        {
            tempo += Time.unscaledDeltaTime;
            t = Mathf.Lerp(inicio, alvo, Mathf.SmoothStep(0f, 1f, tempo / duracao));
            Aplicar();
            yield return null;
        }
        t = alvo;
        Aplicar();
        anim = null;
    }

    void Aplicar()
    {
        if (colunaDireita == null || moldura == null) return;
        var min = colunaDireita.anchorMin; min.x = Mathf.Lerp(xMinNormal, xMinFoco, t); colunaDireita.anchorMin = min;
        var max = colunaDireita.anchorMax; max.x = Mathf.Lerp(xMaxNormal, xMaxFoco, t); colunaDireita.anchorMax = max;

        float s = Mathf.Lerp(tamanhoNormal, tamanhoMolduraFoco, t);
        moldura.sizeDelta = new Vector2(s, s);
        var pos = moldura.anchoredPosition; pos.y = Mathf.Lerp(yNormal, yNormal - descerMolduraFoco, t); moldura.anchoredPosition = pos;

        foreach (var r in esconder)
        {
            if (r == null) continue;
            var cg = r.GetComponent<CanvasGroup>();
            if (cg == null) cg = r.gameObject.AddComponent<CanvasGroup>();
            cg.alpha = 1f - t;
            cg.blocksRaycasts = t < 0.5f;
            cg.interactable = t < 0.5f;
        }

        if (tituloFoco != null)
        {
            var cg = tituloFoco.GetComponent<CanvasGroup>();
            if (cg == null) cg = tituloFoco.gameObject.AddComponent<CanvasGroup>();
            cg.alpha = t;
            cg.blocksRaycasts = false;
            cg.interactable = false;
        }
    }

    // Ao fechar o painel, volta tudo ao normal
    void OnDisable()
    {
        if (anim != null) { StopCoroutine(anim); anim = null; }
        if (!guardado) return;
        foco = false; t = 0f;
        if (icone != null && spriteExpandir != null) icone.sprite = spriteExpandir;
        Aplicar();
    }
}
