using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;

public class UserAuth : MonoBehaviour
{
    [Header("UI")]
    public TMP_InputField usernameInput;
    public TMP_InputField passwordInput;
    public TMP_Text messageText;

    private string filePath;

    [System.Serializable]
    public class UserData
    {
        public string username;
        public string password;
    }

    [System.Serializable]
    public class UserList
    {
        public List<UserData> users = new List<UserData>();
    }

    private UserList userList = new UserList();

    void Start()
    {
        filePath = Path.Combine(Application.persistentDataPath, "users.json");
        Debug.Log(filePath);
        LoadUsers();
    }

    // REGISTER
    public void Register()
    {
        string username = usernameInput.text;
        string password = passwordInput.text;

        if (username == "" || password == "")
        {
            messageText.text = "Enter Username and Password";
            return;
        }

        // Check existing user
        foreach (UserData user in userList.users)
        {
            if (user.username == username)
            {
                messageText.text = "User already exists";
                return;
            }
        }

        // Add new user
        UserData newUser = new UserData();
        newUser.username = username;
        newUser.password = password;

        userList.users.Add(newUser);

        SaveUsers();

        messageText.text = "Registration Successful";
    }

    // LOGIN
    public void Login()
    {
        string username = usernameInput.text;
        string password = passwordInput.text;

        foreach (UserData user in userList.users)
        {
            if (user.username == username && user.password == password)
            {
                messageText.text = "Login Successful";
                return;
            }
        }

        messageText.text = "Invalid Username or Password";
    }

    // SAVE JSON
    void SaveUsers()
    {
        string json = JsonUtility.ToJson(userList, true);
        File.WriteAllText(filePath, json);
    }

    // LOAD JSON
    void LoadUsers()
    {
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            userList = JsonUtility.FromJson<UserList>(json);
        }
        else
        {
            userList = new UserList();
        }
    }
}