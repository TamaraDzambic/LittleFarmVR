/*
 * Copyright (c) 2026 Vasilije Bursać. All rights reserved.
 *
 * Project: Mobile VR demo with Google Cardboard SDK
 * Course:  Virtual Reality Systems
 *          Faculty of Technical Sciences, University of Novi Sad
 *
 * This file is original code written by the author as teaching
 * material for the course above.
 *
 * Students enrolled in the course may use, modify and extend this
 * code for learning purposes and for completing their academic
 * assignments and projects. This notice must be retained in all
 * copies and modified versions.
 *
 * Republishing or redistributing this code, in original or modified
 * form, as standalone educational material, tutorials or teaching
 * resources is not permitted without prior explicit written
 * permission from the author. Presenting the original implementation
 * as one's own work is not permitted.
 *
 * Third-party components (e.g. the Google Cardboard SDK) are not
 * covered by this notice and remain subject to their respective
 * authorship, copyright and licensing terms.
 * 
 * For permission requests or to report misuse, contact:
 * vasilijebursac@uns.ac.rs
 */

using UnityEngine;

// Editor-only mouse look for testing VR scenes without a headset.
// Moving the mouse rotates the camera like head movement. Has no effect in builds,
// where the Cardboard SDK rotates the camera using the phone's sensors.
public class CameraController : MonoBehaviour
{
    [SerializeField] private float sensitivity = 3.0f;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
#if UNITY_EDITOR
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");

        // Negative mouseY is used because moving the mouse up gives a positive Y value,
        // but rotating the camera up requires a negative rotation around the X axis.
        transform.eulerAngles += new Vector3(-mouseY * sensitivity, mouseX * sensitivity, 0f);
#endif
    }
}
