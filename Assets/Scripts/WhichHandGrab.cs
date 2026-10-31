using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class FixedGrabHandFinder : XRGrabInteractable
{
    public Transform leftHandAttach;
    public Transform rightHandAttach;

    protected override void OnSelectEntering(SelectEnterEventArgs args)
    {
        if (args.interactorObject.transform.CompareTag("LeftHand"))
        {
            attachTransform = leftHandAttach;
        }
        else if (args.interactorObject.transform.CompareTag("Righthand"))
        {
            attachTransform = rightHandAttach;
        }

        base.OnSelectEntering(args);

    }
}
