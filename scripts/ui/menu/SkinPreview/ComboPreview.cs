using System;
using Godot;

public partial class ComboPreview : UIComponent
{
    public static ComboPreview Instance;

    private Label3D label;

    public override void _Ready()
    {
        Instance = this;

        var settings = SettingsManager.Instance.Settings;

        label = GetNode<Label3D>("Label");

        label.Visible = !settings.SuperSimpleHUD;
        if (!settings.SuperSimpleHUD)
        {
            label.Visible = !settings.AltComboCounter;
        }
    }

    public void UpdatePreview(SkinProfile skin = null)
    {
        var settings = SettingsManager.Instance.Settings;
        label.Visible = !settings.SuperSimpleHUD;
        if (!settings.SuperSimpleHUD)
        {
            label.Visible = !settings.AltComboCounter;
        }
    }
}
