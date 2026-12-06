using Unity.VisualScripting;
using UnityEngine;

public class ButtonInteract : MonoBehaviour
{

    public Sprite sprite;
    public Sprite hoverSprite;
    private SpriteRenderer renderer;


    void Awake()
    {
        renderer = GetComponent<SpriteRenderer>();
    }

    public void EnterHover()
    {
        renderer.sprite = hoverSprite;
    }

    public void ExitHover()
    {
        renderer.sprite = sprite;
    }
}
