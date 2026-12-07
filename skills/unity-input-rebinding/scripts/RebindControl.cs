using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// One cell of a controls screen: rebinds one binding of one action for one control scheme.
/// If that binding is a composite (WASD), it rebinds each part in turn.
/// Wire: actionReference, controlScheme ("Keyboard&amp;Mouse" or "Gamepad"), label, rebindButton, resetButton.
/// Conflicts within the same scheme raise <see cref="ConflictFound"/>; the default handler swaps the two bindings.
/// </summary>
public sealed class RebindControl : MonoBehaviour
{
    [SerializeField] InputActionReference actionReference;
    [SerializeField] string controlScheme = "Keyboard&Mouse";
    [SerializeField] int compositeOrBindingOffset;            // 0 = first binding of the scheme
    [SerializeField] TMP_Text label;
    [SerializeField] Button rebindButton;
    [SerializeField] Button resetButton;
    [SerializeField] string waitingText = "Press a key…";

    /// <summary>(this action, binding index, other action, other binding index). Return true if handled.</summary>
    public event Func<InputAction, int, InputAction, int, bool> ConflictFound;

    InputActionRebindingExtensions.RebindingOperation operation;

    InputAction Action => actionReference.action;

    void OnEnable()
    {
        rebindButton.onClick.AddListener(StartRebind);
        resetButton.onClick.AddListener(ResetBinding);
        Refresh();
    }

    void OnDisable()
    {
        rebindButton.onClick.RemoveListener(StartRebind);
        resetButton.onClick.RemoveListener(ResetBinding);
        operation?.Cancel();
    }

    int BindingIndex()
    {
        int first = Action.GetBindingIndex(group: controlScheme);
        if (first < 0)
        {
            // Composites carry the group on their parts, not on the header.
            for (int i = 0; i < Action.bindings.Count; i++)
                if (Action.bindings[i].isComposite && i + 1 < Action.bindings.Count &&
                    InputBinding.MaskByGroup(controlScheme).Matches(Action.bindings[i + 1])) { first = i; break; }
        }
        return first < 0 ? -1 : first + compositeOrBindingOffset;
    }

    void StartRebind()
    {
        int index = BindingIndex();
        if (index < 0) { Debug.LogWarning($"{Action.name} has no binding in {controlScheme}", this); return; }
        if (Action.bindings[index].isComposite) index++;     // start at the first part
        Rebind(index);
    }

    void Rebind(int index)
    {
        bool wasEnabled = Action.enabled;
        Action.Disable();
        string previousPath = Action.bindings[index].effectivePath;
        string part = Action.bindings[index].isPartOfComposite ? $" ({Action.bindings[index].name})" : "";
        label.text = waitingText + part;

        operation = Action.PerformInteractiveRebinding(index)
            .WithBindingGroup(controlScheme)
            .WithControlsExcluding("<Mouse>/position")
            .WithControlsExcluding("<Mouse>/delta")
            .WithCancelingThrough("<Keyboard>/escape")
            .WithTimeout(8f)                                  // gamepad players have no Escape
            .OnMatchWaitForAnother(0.1f)
            .OnCancel(op => Finish(op, wasEnabled))
            .OnComplete(op =>
            {
                Finish(op, wasEnabled);
                ResolveConflict(index, previousPath);
                BindingOverrides.Save(Action.actionMap.asset);
                int next = index + 1;
                if (next < Action.bindings.Count && Action.bindings[next].isPartOfComposite) Rebind(next);
            })
            .Start();
    }

    void Finish(InputActionRebindingExtensions.RebindingOperation op, bool wasEnabled)
    {
        op.Dispose();
        operation = null;
        if (wasEnabled) Action.Enable();
        Refresh();
    }

    void ResolveConflict(int index, string previousPath)
    {
        string path = Action.bindings[index].effectivePath;
        foreach (var map in Action.actionMap.asset.actionMaps)
        {
            if (map != Action.actionMap) continue;            // only actions active together; widen if needed
            foreach (var other in map.actions)
            {
                for (int i = 0; i < other.bindings.Count; i++)
                {
                    if (other == Action && i == index) continue;
                    var b = other.bindings[i];
                    if (b.isComposite || b.effectivePath != path || !InputBinding.MaskByGroup(controlScheme).Matches(b)) continue;
                    if (ConflictFound != null && ConflictFound(Action, index, other, i)) return;
                    // Default: swap, giving the other binding the path this one had before the rebind.
                    other.ApplyBindingOverride(i, previousPath);
                    return;
                }
            }
        }
    }

    void ResetBinding()
    {
        int index = BindingIndex();
        if (index < 0) return;
        if (Action.bindings[index].isComposite)
            for (int i = index + 1; i < Action.bindings.Count && Action.bindings[i].isPartOfComposite; i++)
                Action.RemoveBindingOverride(i);
        else
            Action.RemoveBindingOverride(index);
        BindingOverrides.Save(Action.actionMap.asset);
        Refresh();
    }

    public void Refresh()
    {
        int index = BindingIndex();
        label.text = index < 0 ? "-" : Action.GetBindingDisplayString(index);
    }
}
