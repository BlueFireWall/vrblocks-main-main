
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;

[CustomEditor(typeof(EmoteBoard))]
public class EmoteBoardMenu : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        EmoteBoard emoteBoard = (EmoteBoard)target;

        if (GUILayout.Button("MoveForward"))
        {
            emoteBoard.Emote(EmoteBoard.Emotes.MoveForward);
        }

        if (GUILayout.Button("RotateRight"))
        {
            emoteBoard.Emote(EmoteBoard.Emotes.RotateRight);
        }

        if (GUILayout.Button("RotateLeft"))
        {
            emoteBoard.Emote(EmoteBoard.Emotes.RotateLeft);
        }

        if (GUILayout.Button("Jump"))
        {
            emoteBoard.Emote(EmoteBoard.Emotes.Jump);
        }

        if (GUILayout.Button("Success"))
        {
            emoteBoard.Emote(EmoteBoard.Emotes.Success);
        }

        if (GUILayout.Button("Failure"))
        {
            emoteBoard.Emote(EmoteBoard.Emotes.Failure);
        }

        if (GUILayout.Button("Happy"))
        {
            emoteBoard.Emote(EmoteBoard.Emotes.Happy);
        }

        if (GUILayout.Button("Sad"))
        {
            emoteBoard.Emote(EmoteBoard.Emotes.Sad);
        }
    }
}
#endif

public class EmoteBoard : MonoBehaviour
{
    public enum Emotes
    {
        MoveForward,
        RotateRight,
        RotateLeft,
        Jump,
        Success,
        Failure,
        Happy,
        Sad
    }

    [System.NonSerialized]
    public Dictionary<Emotes, Sprite> emoteSprites =
        new Dictionary<Emotes, Sprite>();

    [System.NonSerialized]
    public Queue<Sprite> board =
        new Queue<Sprite>();

    public float emoteLifeTime = 2.0f;

    public GameObject forwardArrow;

    private void Start()
    {
        Sprite[] sprites =
            Resources.LoadAll<Sprite>("StatusIcons/");

        if (sprites.Length < 8)
        {
            Debug.LogError(
                "EmoteBoard: Expected at least 8 sprites in Resources/StatusIcons."
            );

            return;
        }

        emoteSprites.Clear();

        emoteSprites.Add(Emotes.MoveForward, sprites[0]);
        emoteSprites.Add(Emotes.RotateLeft, sprites[1]);
        emoteSprites.Add(Emotes.RotateRight, sprites[2]);
        emoteSprites.Add(Emotes.Jump, sprites[3]);
        emoteSprites.Add(Emotes.Success, sprites[4]);
        emoteSprites.Add(Emotes.Failure, sprites[5]);
        emoteSprites.Add(Emotes.Happy, sprites[6]);
        emoteSprites.Add(Emotes.Sad, sprites[7]);
    }

    public void Emote(Emotes em)
    {
        StartCoroutine(InsertEmote(em));
    }

    public IEnumerator InsertEmote(Emotes em)
    {
        if (!emoteSprites.TryGetValue(em, out Sprite sprite))
        {
            Debug.LogWarning(
                "EmoteBoard: Sprite not found for emote " + em
            );

            yield break;
        }

        board.Enqueue(sprite);

        UpdateBoard();

        yield return new WaitForSeconds(emoteLifeTime);

        if (board.Count > 0)
        {
            board.Dequeue();
        }

        UpdateBoard();
    }

    private void Update()
    {
        Camera mainCamera = Camera.main;

        if (mainCamera != null)
        {
            transform.LookAt(mainCamera.transform);
        }
    }

    private void UpdateBoard()
    {
        Debug.Log("EmoteBoard.UpdateBoard() called");

        foreach (Transform child in transform)
        {
            Debug.Log(
                "EmoteBoard.UpdateBoard: destroying " +
                child.gameObject.name
            );

            Destroy(child.gameObject);
        }

        Vector3 offset = new Vector3(0.0f, 0.3f, 0.0f);

        foreach (Sprite sprite in board)
        {
            Debug.Log(
                "EmoteBoard.UpdateBoard: instantiating " +
                sprite.name
            );

            GameObject emoteContainer =
                new GameObject(sprite.name);

            SpriteRenderer spriteRenderer =
                emoteContainer.AddComponent<SpriteRenderer>();

            spriteRenderer.sprite = sprite;

            emoteContainer.transform.SetParent(transform);

            emoteContainer.transform.position =
                transform.position + offset;

            emoteContainer.transform.rotation =
                transform.rotation;

            emoteContainer.transform.localScale =
                new Vector3(0.1f, 0.1f, 0.1f);

            offset += new Vector3(0.25f, 0.0f, 0.0f);
        }
    }
}
