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
        var name = base.GetNameCore();
        var state = ((NeoLoading)Owner).State.ToString();

        return string.IsNullOrEmpty(name) ? state : $"{name} {state}";
    }
}