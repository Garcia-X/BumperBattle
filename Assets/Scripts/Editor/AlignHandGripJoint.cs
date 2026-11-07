
using UnityEngine;
using UnityEditor;

public static class AlignHandGripJoint
{
    [MenuItem("Tools/BumperBattle/Align Selected Hand Grip")]
    private static void AlignSelectedHandGrip()
    {
        GameObject[] selected = Selection.gameObjects;

        if (selected.Length != 2)
        {
            Debug.LogError(
                "Select exactly two objects: the forearm and its HandGrip."
            );
            return;
        }

        ConfigurableJoint joint = null;
        Transform grip = null;

        foreach (GameObject obj in selected)
        {
            ConfigurableJoint candidate =
                obj.GetComponent<ConfigurableJoint>();

            if (candidate != null)
                joint = candidate;
            else
                grip = obj.transform;
        }

        if (joint == null || grip == null)
        {
            Debug.LogError(
                "Selection must contain one forearm with a ConfigurableJoint and one HandGrip."
            );
            return;
        }

        if (joint.connectedBody == null)
        {
            Debug.LogError("Assign the vehicle Rigidbody first.");
            return;
        }

        Undo.RecordObject(joint, "Align Hand Grip Joint");

        Vector3 worldGrip = grip.position;

        joint.autoConfigureConnectedAnchor = false;

        joint.anchor =
            joint.transform.InverseTransformPoint(worldGrip);

        joint.connectedAnchor =
            joint.connectedBody.transform.InverseTransformPoint(worldGrip);

        EditorUtility.SetDirty(joint);

        Debug.Log(
            "Hand grip aligned successfully: " + joint.name
        );
    }
}
