using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace JiJungUtils
{
    public static class KeybindUtils
    {
        public static void Subscribe(InputAction action, Action<InputAction.CallbackContext> performed = null, Action<InputAction.CallbackContext> canceled = null)
        {
            if (performed != null) action.performed += performed;
            if (canceled != null) action.canceled += canceled;
        }

        public static void Unsubscribe(InputAction action, Action<InputAction.CallbackContext> callback)
        {
            action.performed -= callback;
            action.canceled -= callback;
        }

        public static void RebindKey(InputAction action, Action onComplete = null, string compositePart = null)
        {
            int bindingIndex;

            action.Disable();

            if (!string.IsNullOrEmpty(compositePart))
            {
                bindingIndex = -1;
                for (int i = 0; i < action.bindings.Count; i++)
                {
                    var binding = action.bindings[i];
                    if (binding.isComposite || !binding.isPartOfComposite) continue;
                    if (binding.name.Equals(compositePart, StringComparison.OrdinalIgnoreCase))
                    {
                        bindingIndex = i;
                        break;
                    }
                }

                if (bindingIndex == -1)
                {
                    Debug.LogWarning($"No composite part '{compositePart}' found in {action.name}");
                    return;
                }
            }
            else
            {
                // Single key binding
                bindingIndex = -1;
                for (int i = 0; i < action.bindings.Count; i++)
                {
                    if (action.bindings[i].isComposite) continue;
                    if (action.bindings[i].path.Contains("<Keyboard>"))
                    {
                        bindingIndex = i;
                        break;
                    }
                }

                if (bindingIndex == -1)
                {
                    Debug.LogWarning($"No keyboard binding found for {action.name}");
                    return;
                }
            }

            // Start interactive rebinding
            var rebind = action.PerformInteractiveRebinding(bindingIndex)
                .WithCancelingThrough("<Keyboard>/escape")
                .OnComplete(operation =>
                {
                    action.Enable();
                    operation.Dispose();
                    Debug.Log($"[{action.name}] key rebound successfully.");
                    onComplete?.Invoke();
                })
                .OnCancel(operation =>
                {
                    action.Enable();
                    operation.Dispose();
                    Debug.Log($"[{action.name}] rebinding canceled (Escape pressed).");
                })
                .Start();
        }

        public static string GetCurrentBinding(InputAction action, string compositePart = null)
        {
            if (!string.IsNullOrEmpty(compositePart))
            {
                for (int i = 0; i < action.bindings.Count; i++)
                {
                    var binding = action.bindings[i];
                    if (!binding.isComposite && binding.isPartOfComposite && binding.name.Equals(compositePart, StringComparison.OrdinalIgnoreCase))
                    {
                        return binding.ToDisplayString();
                    }
                }
                return null;
            }
            else
            {
                for (int i = 0; i < action.bindings.Count; i++)
                {
                    if (!action.bindings[i].isComposite)
                        return action.bindings[i].ToDisplayString();
                }
                return null;
            }
        }
    }
}
