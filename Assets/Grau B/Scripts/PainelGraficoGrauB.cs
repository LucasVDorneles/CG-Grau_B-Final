using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

[RequireComponent(typeof(PanelRenderer))]
public class PainelGraficoGrauB : MonoBehaviour
{
    [SerializeField] private Volume volume;
    private PanelRenderer rendererUI;
    private VolumeProfile profile;
    private Exposure exposure;
    private Tonemapping tone;
    private Bloom bloom;
    private ScreenSpaceAmbientOcclusion ao;
    private DepthOfField dof;
    private ChromaticAberration ca;
    private readonly List<Action> reset = new List<Action>();
    private readonly List<Toggle> effects = new List<Toggle>();
    private VisualElement content;
    private bool comparisonOff;
    private bool[] previousEffects;
    private Button compareButton;
    private static readonly Color Accent = new Color(0.39f, 0.85f, 0.76f);

    private void Awake()
    {
        rendererUI = GetComponent<PanelRenderer>();
        if (volume == null) { Debug.LogError("Painel Grau B: atribua o Volume no Inspector.", this); return; }
        // Volume.profile cria uma instancia privada; nao altera o asset original.
        profile = volume.profile;
        profile.TryGet(out exposure); profile.TryGet(out tone);
        profile.TryGet(out bloom); profile.TryGet(out ao);
        profile.TryGet(out dof); profile.TryGet(out ca);
        rendererUI.RegisterUIReloadCallback(Build);
    }

    private void OnDestroy()
    {
        if (rendererUI != null) rendererUI.UnregisterUIReloadCallback(Build);
        if (profile != null && volume != null && volume.HasInstantiatedProfile() && volume.profile == profile)
        {
            volume.profile = null;
            // Volume.profile instancia os componentes individualmente.
            foreach (var component in profile.components) Destroy(component);
            Destroy(profile);
        }
    }

    private void Build(PanelRenderer renderer, VisualElement root, int version)
    {
        var host = root.Q<VisualElement>("painel-host");
        if (host == null) { Debug.LogError("Painel Grau B: atribua PainelGraficoGrauB.uxml.", this); return; }
        host.Clear(); reset.Clear(); effects.Clear(); comparisonOff = false;
        host.pickingMode = PickingMode.Ignore;
        host.style.alignItems = Align.FlexEnd;
        var opener = new Button { text = "CONFIGURAÇÕES GRÁFICAS  ▾" };
        opener.style.marginBottom = 6; opener.style.height = 38; opener.style.width = 330;
        opener.style.color = Accent; opener.style.backgroundColor = new Color(0.06f,0.09f,0.12f,0.96f);
        host.Add(opener);
        var panel = new VisualElement(); panel.style.width = 330; panel.style.flexShrink = 1; panel.style.minHeight = 0;
        panel.style.backgroundColor = new Color(0.06f,0.09f,0.12f,0.96f); panel.style.color = new Color(.9f,.93f,.95f);
        panel.style.paddingLeft = 12; panel.style.paddingRight = 12; panel.style.paddingTop = 10; panel.style.paddingBottom = 10;
        host.Add(panel);
        opener.clicked += () => { bool open = panel.style.display.value != DisplayStyle.None; panel.style.display = open ? DisplayStyle.None : DisplayStyle.Flex; opener.text = open ? "CONFIGURAÇÕES GRÁFICAS  ▸" : "CONFIGURAÇÕES GRÁFICAS  ▾"; };
        var title = new Label("LABORATÓRIO PBR · HDRP"); title.style.fontSize = 17; title.style.color = Accent; title.style.unityFontStyleAndWeight = FontStyle.Bold; panel.Add(title);
        var subtitle = new Label("Grau B  /  Demonstração em tempo real"); subtitle.style.fontSize = 11; subtitle.style.color = new Color(.7f,.76f,.8f); panel.Add(subtitle);
        var scroll = new ScrollView(ScrollViewMode.Vertical); scroll.style.flexShrink = 1; scroll.style.minHeight = 0; panel.Add(scroll); content = scroll.contentContainer;

        Section("01  ·  HDR E EXPOSIÇÃO");
        if (exposure != null) {
            AddSlider("Exposure (EV100)", 2, 10, exposure.fixedExposure.value, v => { Set(exposure.mode, ExposureMode.Fixed); Set(exposure.fixedExposure,v); }, "0.0");
        } else Missing("Exposure");
        if (tone != null) {
            var initial = tone.mode.value; var row = new VisualElement(); row.style.flexDirection = FlexDirection.Row; content.Add(row);
            var label = new Label("Tone Mapping: " + initial); content.Add(label);
            Action<TonemappingMode> setMode = m => { Set(tone.mode,m); label.text = "Tone Mapping: " + m; };
            foreach (var mode in new[] {TonemappingMode.None,TonemappingMode.Neutral,TonemappingMode.ACES}) { var m = mode; var b = new Button(() => setMode(m)) {text=m.ToString()}; b.style.flexGrow=1; row.Add(b); }
            reset.Add(() => setMode(initial));
        } else Missing("Tonemapping");

        Section("02  ·  BLOOM");
        if (bloom != null) {
            var t = Effect("Bloom", bloom.intensity.value > 0 && bloom.active);
            var s = AddSlider("Intensidade",0,1,bloom.intensity.value,v=>Set(bloom.intensity,t.value?v:0));
            t.RegisterValueChangedCallback(e=>Set(bloom.intensity,e.newValue?s.value:0));
            AddSlider("Threshold",0,2,bloom.threshold.value,v=>Set(bloom.threshold,v));
            AddSlider("Scatter",0,1,bloom.scatter.value,v=>Set(bloom.scatter,v));
        } else Missing("Bloom");

        Section("03  ·  SSAO");
        if (ao != null) {
            var t=Effect("Oclusão ambiental",ao.intensity.value>0 && ao.active);
            var s=AddSlider("Intensidade",0,4,ao.intensity.value,v=>Set(ao.intensity,t.value?v:0));
            t.RegisterValueChangedCallback(e=>Set(ao.intensity,e.newValue?s.value:0));
            AddSlider("Raio",0.25f,2,ao.radius.value,v=>Set(ao.radius,v));
            AddSlider("Força na luz direta",0,1,ao.directLightingStrength.value,v=>Set(ao.directLightingStrength,v));
        } else Missing("Screen Space Ambient Occlusion");

        Section("04  ·  DEPTH OF FIELD");
        if (dof != null) {
            var t=Effect("Profundidade de campo",dof.focusMode.value!=DepthOfFieldMode.Off && dof.active);
            t.RegisterValueChangedCallback(e=>Set(dof.focusMode,e.newValue?DepthOfFieldMode.Manual:DepthOfFieldMode.Off));
            AddSlider("Desfoque distante",0,16,dof.farMaxBlur,v=>dof.farMaxBlur=v);
            float farSpan = Mathf.Max(0.5f, dof.farFocusEnd.value - dof.farFocusStart.value);
            AddSlider("Início do desfoque (m)",3,15,dof.farFocusStart.value,v=>{Set(dof.farFocusStart,v);Set(dof.farFocusEnd,v+farSpan);},"0.0");
        } else Missing("Depth Of Field");

        Section("05  ·  ABERRAÇÃO CROMÁTICA");
        if (ca != null) {
            var t=Effect("Aberração cromática",ca.intensity.value>0 && ca.active);
            var s=AddSlider("Intensidade",0,1,ca.intensity.value,v=>Set(ca.intensity,t.value?v:0),"0.000");
            t.RegisterValueChangedCallback(e=>Set(ca.intensity,e.newValue?s.value:0));
        } else Missing("Chromatic Aberration");

        compareButton=new Button(Compare) {text="DESLIGAR OS 4 EFEITOS"}; compareButton.style.height=32; panel.Add(compareButton);
        var restore=new Button(Restore) {text="RESTAURAR CONFIGURAÇÕES"}; restore.style.height=32; restore.style.color=Accent; panel.Add(restore);
        var note=new Label("A comparação mantém Exposure e Tone Mapping."); note.style.fontSize=10; note.style.whiteSpace=WhiteSpace.Normal; panel.Add(note);
        panel.style.display=DisplayStyle.None; opener.text="CONFIGURAÇÕES GRÁFICAS  ▸";
    }

    private static void Set<T>(VolumeParameter<T> parameter,T value) { parameter.overrideState=true; parameter.value=value; }
    private void Section(string text) { var l=new Label(text); l.style.marginTop=9; l.style.marginBottom=3; l.style.color=Accent; l.style.unityFontStyleAndWeight=FontStyle.Bold; content.Add(l); }
    private void Missing(string text) { content.Add(new Label("Override ausente: "+text)); }
    private Toggle Effect(string label,bool initial) {
        var t=new Toggle(label); t.SetValueWithoutNotify(initial); content.Add(t); effects.Add(t);
        reset.Add(()=>t.value=initial); return t;
    }
    private Slider AddSlider(string label,float min,float max,float initial,Action<float> apply,string format="0.00") {
        var l=new Label(label+"  "+initial.ToString(format)); content.Add(l);
        var slider=new Slider(min,max); slider.SetValueWithoutNotify(initial); content.Add(slider);
        slider.RegisterValueChangedCallback(e=> { apply(e.newValue); l.text=label+"  "+e.newValue.ToString(format); });
        reset.Add(()=>{slider.SetValueWithoutNotify(initial); apply(initial); l.text=label+"  "+initial.ToString(format);});
        return slider;
    }
    private void Compare() {
        if (!comparisonOff) { previousEffects=new bool[effects.Count]; for(int i=0;i<effects.Count;i++){previousEffects[i]=effects[i].value;effects[i].value=false;} comparisonOff=true; }
        else { for(int i=0;i<effects.Count;i++) effects[i].value=previousEffects[i]; comparisonOff=false; }
        compareButton.text=comparisonOff?"RESTAURAR EFEITOS ANTERIORES":"DESLIGAR OS 4 EFEITOS";
    }
    private void Restore() { foreach(var action in reset) action(); comparisonOff=false; compareButton.text="DESLIGAR OS 4 EFEITOS"; }
}
