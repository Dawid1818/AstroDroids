//Code for SettingsScreenGum
using AstroDroids.Components.Controls;
using AstroDroids.Components.Custom;
using Gum;
using Gum.Converters;
using Gum.DataTypes;
using Gum.GueDeriving;
using Gum.Managers;
using Gum.StateAnimation.Runtime;
using Gum.Wireframe;
using GumRuntime;
using RenderingLibrary.Graphics;
using System.Linq;
namespace AstroDroids.Screens;
[global::Gum.DataTypes.GumElement("SettingsScreenGum")]
partial class SettingsScreenGum : global::Gum.Forms.Controls.FrameworkElement
{
    #if UNITY_5_3_OR_NEWER && !GUM_NO_UNITY_ENGINE
    [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
    #else
    [System.Runtime.CompilerServices.ModuleInitializer]
    #endif
    public static void RegisterRuntimeType()
    {
        var template = new global::Gum.Forms.VisualTemplate((vm, createForms) =>
        {
            var visual = new global::Gum.GueDeriving.ContainerRuntime();
            var element = ObjectFinder.Self.GetRequiredElementSave("SettingsScreenGum");
            element.SetGraphicalUiElement(visual, RenderingLibrary.SystemManagers.Default);
            if(createForms) visual.FormsControlAsObject = new SettingsScreenGum(visual);
            visual.Width = 0;
            visual.WidthUnits = global::Gum.DataTypes.DimensionUnitType.RelativeToParent;
            visual.Height = 0;
            visual.HeightUnits = global::Gum.DataTypes.DimensionUnitType.RelativeToParent;
            return visual;
        });
        global::Gum.Forms.Controls.FrameworkElement.DefaultFormsTemplates[typeof(SettingsScreenGum)] = template;
        ElementSaveExtensions.RegisterGueInstantiation("SettingsScreenGum", () => 
        {
            var gue = template.CreateContent(null, true) as InteractiveGue;
            return gue;
        });
    }
    public enum Animations
    {
    }

    Animations? _animationsState;
    public Animations? AnimationsState
    {
        get => _animationsState;
        set
        {
            _animationsState = value;
            if(value != null)
            {
                if(Visual.Categories.ContainsKey("Animations"))
                {
                    var category = Visual.Categories["Animations"];
                    var state = category.States.Find(item => item.Name == value.ToString());
                    this.Visual.ApplyState(state);
                }
                else
                {
                    var category = ((global::Gum.DataTypes.ElementSave)this.Visual.Tag).Categories.FirstOrDefault(item => item.Name == "Animations");
                    var state = category.States.Find(item => item.Name == value.ToString());
                    this.Visual.ApplyState(state);
                }
            }
        }
    }
    public ContainerRuntime ButtonContainer { get; protected set; }
    public ButtonGlow ControlsBtn { get; protected set; }
    public ButtonGlow AudioBtn { get; protected set; }
    public ButtonGlow GraphicsBtn { get; protected set; }
    public HorizontalList LanguageList { get; protected set; }
    public ButtonGlow BackBtn { get; protected set; }


    #region Animation Fields
    public AnimationRuntime Enter {get; protected set;}
    public AnimationRuntime Leave {get; protected set;}
    #endregion
    public SettingsScreenGum(InteractiveGue visual) : base(visual)
    {
    }
    public SettingsScreenGum()
    {



    }
    protected override void ReactToVisualChanged()
    {
        base.ReactToVisualChanged();
        ButtonContainer = this.Visual?.GetGraphicalUiElementByName("ButtonContainer") as global::Gum.GueDeriving.ContainerRuntime;
        ControlsBtn = global::Gum.Forms.GraphicalUiElementFormsExtensions.FindFormsControl<ButtonGlow>(this.Visual,"ControlsBtn");
        AudioBtn = global::Gum.Forms.GraphicalUiElementFormsExtensions.FindFormsControl<ButtonGlow>(this.Visual,"AudioBtn");
        GraphicsBtn = global::Gum.Forms.GraphicalUiElementFormsExtensions.FindFormsControl<ButtonGlow>(this.Visual,"GraphicsBtn");
        LanguageList = global::Gum.Forms.GraphicalUiElementFormsExtensions.FindFormsControl<HorizontalList>(this.Visual,"LanguageList");
        BackBtn = global::Gum.Forms.GraphicalUiElementFormsExtensions.FindFormsControl<ButtonGlow>(this.Visual,"BackBtn");
        Enter = this.Visual.GetAnimation("Enter");
        Leave = this.Visual.GetAnimation("Leave");
        CustomInitialize();
    }
    //Not assigning variables because Object Instantiation Type is set to By Name rather than Fully In Code
    public void ApplyLocalization()
    {
        this.AudioBtn.Text = GumService.Default.LocalizationService.Translate("T_Audio");
        this.BackBtn.Text = GumService.Default.LocalizationService.Translate("T_Return");
        this.ControlsBtn.Text = GumService.Default.LocalizationService.Translate("T_Controls");
        this.GraphicsBtn.Text = GumService.Default.LocalizationService.Translate("T_Graphics");
        this.LanguageList.LeftLabelText = GumService.Default.LocalizationService.Translate("T_Language");
    }
    partial void CustomInitialize();
}
