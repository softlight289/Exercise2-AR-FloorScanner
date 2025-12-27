using UnityEngine;

using UnityEngine.InputSystem;

using UnityEngine.XR.ARFoundation;

using UnityEngine.XR.ARSubsystems;

using System.Collections.Generic;


public class NewInputSystemARPlacer : MonoBehaviour

{

[SerializeField] ARRaycastManager raycastManager;
[SerializeField] GameObject enemy;


// 1. Define an Input Action Reference for the primary touch point (finger 0)

private InputAction primaryContactAction;


private void Awake()

{

// 2. Initialize the InputAction

// We look for a Touch input where the phase is 'Began'.

// This is a minimal setup; in a real project, you'd use a dedicated

// Input Asset for better management.

primaryContactAction = new InputAction(

"PrimaryContact",

type: InputActionType.Button,

binding: "<Touchscreen>/primaryTouch/press"

);


// 3. Subscribe to the 'performed' event, which fires when the press is detected

primaryContactAction.performed += OnPrimaryContact;

}


private void OnEnable()

{

// 4. Enable the action when the script is enabled

primaryContactAction.Enable();

}


private void OnDisable()

{

// 5. Disable the action and unsubscribe when the script is disabled

primaryContactAction.performed -= OnPrimaryContact;

primaryContactAction.Disable();

}


// 6. This method is the callback for the touch 'Began' phase

private void OnPrimaryContact(InputAction.CallbackContext context)

{

// Get the position of the primary touch from the Input System

// We assume the touch position is read from the <Touchscreen>/primaryTouch/position control

Vector2 touchPosition = Touchscreen.current.primaryTouch.position.ReadValue();


// The rest of the logic is the same: raycast and instantiate

List<ARRaycastHit> hits = new List<ARRaycastHit>();


// Note: The ARRaycastManager and other AR classes remain the same.

raycastManager.Raycast(touchPosition, hits, TrackableType.Planes);

if (hits.Count > 0)

{

Instantiate(enemy, hits[0].pose.position, hits[0].pose.rotation);

}

}

}