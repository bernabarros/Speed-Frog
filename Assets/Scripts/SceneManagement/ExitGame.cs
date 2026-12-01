using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class ExitGame : MonoBehaviour
{
    [SerializeField] private InputActionReference _exitAction;

    // Update is called once per frame
    void Update()
    {
        if(_exitAction.action.triggered)
        {
            
            #if UNITY_EDITOR
                EditorApplication.ExitPlaymode();
            #else
                Application.Quit();
            #endif
        }
    }
}
