using System;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using static System.Net.Mime.MediaTypeNames;

public class ToDoList : MonoBehaviour
{
    [SerializeField] List<Task> tasks = new List<Task>();
    [SerializeField] TMP_Text listTxt;

    [SerializeField] TMP_InputField inputMinutes;
    [SerializeField] TMP_InputField inputTask;

    [SerializeField] Button taskBtnPrefab;
    [SerializeField] Transform parent;
    List<Button> buttons = new List<Button>();
    public void AddTask()
    {
        if (inputTask.text != "" && inputMinutes.text != "")
        {
            tasks.Add(new Task(inputTask.text, float.Parse(inputMinutes.text)));
            UpdateText();
            inputTask.text = "";
            inputMinutes.text = "";
        }
    }

    public void RemoveTask()
    {
        if (tasks.Count > 0)
        {
            tasks.RemoveAt(0);
            UpdateText();
        } 
    }

    public void RemoveTask(int index)
    {
        if (tasks.Count > index)
        {
            tasks.RemoveAt(index);
            UpdateText();
        }
    }
    void Update()
    {
        listTxt = GetComponent<TMP_Text>();
    }

    void UpdateText()
    {
        listTxt.text = ""; //Tar bort allt text.
        for (int i = 0; i < buttons.Count; i++)
        {
            Destroy(buttons[i].gameObject);
        }
        buttons.Clear();

        for (int i = 0; i < tasks.Count; i++) //Går igenom varje task
        {
            // Skriver ut varje task
            listTxt.text += $"{i + 1},{tasks[i].content} - {tasks[i].time / 60}min\n";
            Button newButton = Instantiate(taskBtnPrefab, parent);
            newButton.GetComponentInChildren<TMP_Text>().text = $"{i + 1},{tasks[i].content} - {tasks[i].time / 60}min\n";
            newButton.onClick.AddListener(delegate { RemoveTask(i - 1); });
            buttons.Add(newButton);
        }
    }
}
[Serializable]
class Task
{
    public string content;
    public float time;

    public Task(string _content, float _time)
    {
        time = _time;
        content = _content;

    }
}