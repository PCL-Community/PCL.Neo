using Avalonia.Automation.Peers;
using Avalonia.Controls;
using PCL.Neo.UI.Controls;

namespace PCL.Neo.UI.Automation.Peers;

public class NeoLoadingAutomationPeer(Control owner) : ControlAutomationPeer(owner)
{
    protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.ProgressBar;
    
    protected override string GetClassNameCore() => nameof(NeoLoading);

    protected override string GetNameCore()
    {
        var control = (NeoLoading)Owner;
        var name = base.GetNameCore();
        var text = control.Text;
        var state = control.State.ToString();

        var parts = new[]
        {
            name,
            text,
            state
        };

        return string.Join("，", parts.Where(x => !string.IsNullOrWhiteSpace(x)));
    }
}