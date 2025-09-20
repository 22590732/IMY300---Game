using UnityEngine;
using UnityEngine.SceneManagement;

public class Boundaries : MonoBehaviour
{

    public bool MapBounds = false;
    public bool CollidingWithScene = false;
    public bool door = false;
    public bool ToPointAndClick = false;

    [Header("Scene Details (If Any)")]
    public string TargetScene;
    public Vector3 TargetSpawnPoint;

    void Update()
    {
        // W into a scene
        if (Input.GetKeyDown(KeyCode.W) && CollidingWithScene && door)
        {
            SceneChangeLogic();
        }
        // S out of a point and click room
        if (Input.GetKeyDown(KeyCode.S) && door && PlayerMovement.Instance.InPointAndClick)
        {
            SceneChangeLogic();
        }
        if (Input.GetKeyDown(KeyCode.S) && (SceneManager.GetActiveScene().name == "Rooftop" || SceneManager.GetActiveScene().name == "Pub") && door)
        {
            SceneChangeLogic();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {

            if (MapBounds && TargetScene == "Left")
            {
                PlayerMovement.Instance.atLeftBorder = true;
                Sounds.Instance.PlaySFX("BoundaryError");
                Debug.Log("Left Boundary Reached");
            }
            else if (MapBounds && TargetScene == "Right")
            {
                PlayerMovement.Instance.atRightBorder = true;
                Sounds.Instance.PlaySFX("BoundaryError");
                Debug.Log("Right Boundary Reached");
            }
            else if (TargetScene != null)
            {
                CollidingWithScene = true;
            }

            if (CollidingWithScene && !door)
            {
                SceneChangeLogic();
            }

        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (MapBounds && TargetScene == "Left")
            {
                PlayerMovement.Instance.atLeftBorder = false;
            }
            else if (MapBounds && TargetScene == "Right")
            {
                PlayerMovement.Instance.atRightBorder = false;
            }
            else if (TargetScene != null)
            {
                CollidingWithScene = false;
            }
        }
    }

    private void SceneChangeLogic()
    {
        if (ToPointAndClick)
        {
            PlayerMovement.Instance.InPointAndClick = true;
            CursorHandler.Instance.SetCursorToMagnifyingGlass();
        }
        else
        {
            PlayerMovement.Instance.InPointAndClick = false;
            CursorHandler.Instance.SetCursorToDefault();
        }

        SceneChanger.Instance.SpawnPoint = TargetSpawnPoint;
        SceneChanger.Instance.targetScene = TargetScene;
        SceneChanger.Instance.ChangeScene();
    }
}
