using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

//атрибут для блокирования модификаций сериализуемых полей через инспектор 

public class ReadOnlyAttribute : PropertyAttribute { }

#if UNITY_EDITOR


[UnityEditor.CustomPropertyDrawer(typeof( Attribute))]
public class ReadOnlyPropertyDrawer : UnityEditor.PropertyDrawer
{
   public override void OnGUI(Rect position, UnityEditor.SerializedProperty property, GUIContent label)
    {
        GUI.enabled = false;
        UnityEditor.EditorGUI.PropertyField(position, property, label);
        GUI.enabled = true;
    }

}

#endif
