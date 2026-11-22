using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Toque no monumento: pausa / retoma a rotação automática.
/// Colocar na área do monumento (Moldura). Usa o campo 'velocidade' do MonumentUI.
/// </summary>
public class ToqueMonumento : MonoBehaviour, IPointerClickHandler
{
    bool parado;
    float velocidadeGuardada;
    Transform modeloVisto;

    public void OnPointerClick(PointerEventData eventData)
    {
        var ui = MonumentUI.Instance;
        if (ui == null) return;
        if (parado) Retomar(ui); else Parar(ui);
    }

    void Parar(MonumentUI ui)
    {
        velocidadeGuardada = ui.velocidade;
        ui.velocidade = 0f;
        parado = true;
        modeloVisto = ModeloAtual(ui);
    }

    void Retomar(MonumentUI ui)
    {
        ui.velocidade = velocidadeGuardada;
        parado = false;
    }

    // Se mudar de monumento enquanto está parado, o novo volta a rodar
    void Update()
    {
        if (!parado) return;
        var ui = MonumentUI.Instance;
        if (ui == null) return;
        var m = ModeloAtual(ui);
        if (m != modeloVisto) Retomar(ui);
    }

    static Transform ModeloAtual(MonumentUI ui)
    {
        if (ui.palco == null) return null;
        int layer = LayerMask.NameToLayer(ui.nomeLayer);
        foreach (Transform c in ui.palco)
            if (c.gameObject.layer == layer && c.GetComponentInChildren<Renderer>() != null) return c;
        return null;
    }

    // Ao fechar o painel, garante que a rotação não fica presa
    void OnDisable()
    {
        if (!parado) return;
        var ui = MonumentUI.Instance;
        if (ui != null) ui.velocidade = velocidadeGuardada;
        parado = false;
    }
}
