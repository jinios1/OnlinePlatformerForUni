using System;
using System.Collections.Generic;
using UnityEngine;

public class GUIManager : MonoBehaviour
{
    [Serializable]
    public enum MenuType
    {
        MainScreen,
        Settings,
        OnlineMenu,
        HostMenu,
        LobbyList

    }
    private Dictionary<MenuType,UIMenu> Menus=new Dictionary<MenuType,UIMenu>();

    [SerializeField] private MenuType _currentMenu;

    public static GUIManager Instance { get; private set; }
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(this);
        }
        foreach(UIMenu menu in GetComponentsInChildren<UIMenu>())
        {
            Menus.Add(menu.Key, menu);
            menu.DisableMenu();
        }
      
    }
    private void Start()
    {
        Menus[_currentMenu].EnableMenu();
    }
  
    public void TurnOffMenu(MenuType toDisable, MenuType toTurnOn)
    {
        if (_currentMenu != toDisable) return;
        SwitchMenu(toTurnOn);
    }
    public void SwitchMenu(MenuType toEnable)
    {
        Menus[_currentMenu].DisableMenu();
        _currentMenu = toEnable;
        Menus[_currentMenu].EnableMenu();
    }
}
