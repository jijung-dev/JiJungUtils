using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace JiJungUtils.Extend
{
    public static class InputActionExt
    {
        /// <summary>
        /// Subscribes callbacks to an <see cref="InputAction"/>.
        /// </summary>
        /// <param name="action">The input action to listen to.</param>
        /// <param name="performed">Optional callback invoked when the action is performed.</param>
        /// <param name="canceled">Optional callback invoked when the action is canceled.</param>
        public static void Subscribe(this InputAction action, Action<InputAction.CallbackContext> performed = null, Action<InputAction.CallbackContext> canceled = null)
        {
            if (performed != null) action.performed += performed;
            if (canceled != null) action.canceled += canceled;
        }

        /// <summary>
        /// Unsubscribes callbacks to an <see cref="InputAction"/>.
        /// </summary>
        /// <param name="action">The input action to unsubscribe from.</param>
        /// <param name="callback">The callback to unsubscribe.</param>
        public static void Unsubscribe(this InputAction action, Action<InputAction.CallbackContext> callback)
        {
            action.performed -= callback;
            action.canceled -= callback;
        }

        /// <summary>
        /// Starts an interactive rebind for an InputAction.
        /// Supports both normal bindings and composite parts.
        /// </summary>
        /// <param name="action">The input action to rebind.</param>
        /// <param name="onComplete">Callback when rebinding completes successfully.</param>
        /// <param name="compositePart">Optional composite part name (e.g. "Up", "Down").</param>
        public static void RebindKey(
            this InputAction action,
            Action onComplete = null,
            string compositePart = null)
        {
            if (action == null)
            {
                Debug.LogError("RebindKey() called with null action.");
                return;
            }

            // Prevent rebinding while already rebinding
            if (action.activeControl != null)
            {
                Debug.LogWarning($"[{action.name}] Rebind attempted while already active.");
            }

            action.Disable();

            int bindingIndex = -1;

            // Find binding index
            if (!string.IsNullOrEmpty(compositePart))
            {
                // Composite part mode
                for (int i = 0; i < action.bindings.Count; i++)
                {
                    var b = action.bindings[i];
                    if (b.isComposite || !b.isPartOfComposite) continue;

                    if (b.name.Equals(compositePart, StringComparison.OrdinalIgnoreCase))
                    {
                        bindingIndex = i;
                        break;
                    }
                }

                if (bindingIndex == -1)
                {
                    Debug.LogWarning($"[{action.name}] Composite part '{compositePart}' not found.");
                    action.Enable();
                    return;
                }
            }
            else
            {
                // Normal single key binding
                for (int i = 0; i < action.bindings.Count; i++)
                {
                    var b = action.bindings[i];

                    if (b.isComposite) continue;        // skip composite root
                    if (b.isPartOfComposite) continue;  // skip composite parts
                    if (!b.path.Contains("<Keyboard>")) continue;

                    bindingIndex = i;
                    break;
                }

                if (bindingIndex == -1)
                {
                    Debug.LogWarning($"[{action.name}] No keyboard binding found to rebind.");
                    action.Enable();
                    return;
                }
            }

            // Start the rebind operation
            var rebind = action.PerformInteractiveRebinding(bindingIndex)
                .WithCancelingThrough("<Keyboard>/escape")
                .OnComplete(operation =>
                {
                    action.Enable();
                    operation.Dispose();

                    Debug.Log($"[{action.name}] Rebind complete: {action.GetCurrentBinding(compositePart)}");
                    onComplete?.Invoke();
                })
                .OnCancel(operation =>
                {
                    action.Enable();
                    operation.Dispose();

                    Debug.Log($"[{action.name}] Rebind canceled.");
                });

            rebind.Start();
        }

        /// <summary>
        /// Returns the current binding string for the action.
        /// Supports composite parts (e.g. "Up", "Left").
        /// </summary>
        /// <param name="action">The input action.</param>
        /// <param name="compositePart">Optional composite part name.</param>
        /// <returns>Readable binding string, or null if not found.</returns>
        public static string GetCurrentBinding(
            this InputAction action,
            string compositePart = null)
        {
            if (action == null)
                return null;

            // Composite part case
            if (!string.IsNullOrEmpty(compositePart))
            {
                foreach (var binding in action.bindings)
                {
                    if (!binding.isComposite &&
                        binding.isPartOfComposite &&
                        binding.name.Equals(compositePart, StringComparison.OrdinalIgnoreCase))
                    {
                        return binding.ToDisplayString();
                    }
                }

                return null; // composite part not found
            }

            // Normal binding
            foreach (var binding in action.bindings)
            {
                if (!binding.isComposite && !binding.isPartOfComposite)
                {
                    return binding.ToDisplayString();
                }
            }

            return null;
        }

    }
}
