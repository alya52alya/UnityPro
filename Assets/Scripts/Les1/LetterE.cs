using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LetterE : MonoBehaviour, IClickable
{
    

    private MeshRenderer _meshRenderer;
    private Material _material;
    private Color _opaque;

    private void Awake()
    {
        _meshRenderer = GetComponent<MeshRenderer>();
        _material = _meshRenderer.material;

    }

    public void OnClick()
    {
        Sequence sequence = DOTween.Sequence();

        sequence.Append(_material.DOColor(Color.white, 2f));
        sequence.AppendInterval(1f);
        sequence.Append(_material.DOColor(Color.blue, 2f));

        sequence.Play();
    }
}
