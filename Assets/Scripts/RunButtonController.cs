using UnityEngine;

public class RunButtonController : MonoBehaviour
{
    public CommandQueue commands;
    public TMPro.TMP_InputField codeInput;
    
    public void Run()
    {
        ScriptParser.Parse(codeInput.text, commands);

    }
}
