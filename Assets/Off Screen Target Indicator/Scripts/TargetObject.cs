using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TargetObject : MonoBehaviour
{
    //public UIManager ui;
    public Color color = Color.red;
    public Sprite inScreenImage, offScreenImage;
    private void Start()
    {
        UIManager.Instance.AddTargetIndicator(gameObject, color, inScreenImage, offScreenImage);
    }
}
